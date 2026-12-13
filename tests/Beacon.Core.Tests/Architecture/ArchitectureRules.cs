namespace Beacon.Core.Tests.Architecture;

/// <summary>
/// The mechanically checkable rules of <c>agent_docs/03_coding_guidelines.md</c>. Each rule returns every offender it
/// finds. Link-compiled into Beacon.Web.Tests.
/// </summary>
internal static class ArchitectureRules
{
    private const int DependencyLimit = 4;

    private const BindingFlags Declared =
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(field => (OpCode)field.GetValue(null)!)
        .ToDictionary(code => code.Value);

    // A namespace or an alias; "using var x = ..." and "using (...)" match neither.
    private static readonly Regex UsingDirective = new(
        @"^\s*(global\s+)?using\s+(static\s+)?((unsafe\s+)?@?\w+\s*=[^;]+|[\w.]+(::[\w.]+)?(<[^;=]*>)?)\s*;");

    /// <summary>Every type written in the assembly's source, nested ones included.</summary>
    public static IReadOnlyList<Type> DeclaredTypes(Assembly assembly) =>
        assembly.GetTypes().Where(type => !IsGenerated(type)).ToList();

    /// <summary>The top-level concrete classes in a <c>Commands</c> namespace.</summary>
    public static IReadOnlyList<Type> Commands(Assembly assembly) =>
        DeclaredTypes(assembly)
            .Where(type => !type.IsNested && type.IsClass && !type.IsAbstract && IsIn(type, folder: "Commands"))
            .Where(type => !typeof(Delegate).IsAssignableFrom(type))
            .ToList();

    public static IReadOnlyList<string> MisshapenCommands(IEnumerable<Type> commands) => (
        from command in commands
        let methods = command.GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(method => method.GetBaseDefinition().DeclaringType != typeof(object))
            .Select(method => method.Name)
            .ToList()
        where methods is not ["Execute"]
        select $"{command.FullName} has [{string.Join(separator: ", ", values: methods)}]").ToList();

    public static IReadOnlyList<string> StatefulCommands(IEnumerable<Type> commands) => (
        from command in commands
        let state = MutableFields(command).Concat(SettableProperties(command)).ToList()
        where state.Count > 0
        select $"{command.FullName} has {string.Join(separator: ", ", values: state)}").ToList();

    public static IReadOnlyList<string> ServiceTypes(IEnumerable<Type> types) =>
        types.Where(type => SimpleName(type).EndsWith(value: "Service", comparisonType: StringComparison.Ordinal))
            .Select(type => type.FullName!)
            .ToList();

    /// <summary>
    /// Static <c>*Extensions</c> classes whose receiver is a Beacon interface but which are not named after it, or are
    /// not in its namespace and source file. Framework interfaces are exempt: their files are not ours.
    /// </summary>
    public static IReadOnlyList<string> MisplacedExtensionClasses(IEnumerable<Type> types)
    {
        var sources = SourceFiles("src").Select(File.ReadAllText).ToList();
        var offenders = new List<string>();

        foreach (var type in types.Where(t => t.IsAbstract && t.IsSealed && t.Name.EndsWith(
            value: "Extensions",
            comparisonType: StringComparison.Ordinal
        )))
        {
            foreach (var receiver in Receivers(type))
            {
                var name = SimpleName(receiver);
                var expected = (name.StartsWith('I') ? name[1..] : name) + "Extensions";
                if (type.Name != expected)
                {
                    offenders.Add($"{type.FullName} extends {name}, so it must be named {expected}");
                }
                else if (type.Namespace != receiver.Namespace)
                {
                    offenders.Add($"{type.FullName} is not in the namespace of {receiver.FullName}");
                }
                else if (!sources.Any(source => Declares(source, kind: "interface", name) && Declares(
                    source,
                    kind: "class",
                    name: expected
                )))
                {
                    offenders.Add($"{type.FullName} is not in the file that declares {name}");
                }
            }
        }

        return offenders;
    }

    public static IReadOnlyList<string> OverLimitConstructors(IEnumerable<Type> types) => (
        from type in types
        where string.IsNullOrWhiteSpace(type.GetCustomAttribute<ExceedsDependencyLimitAttribute>()?.Reason)
        from constructor in type.GetConstructors()
        let count = constructor.GetParameters().Length
        where count > DependencyLimit
        select $"{type.FullName} has {count} constructor parameters").ToList();

    /// <summary>Concrete types in a <c>Commands</c> or <c>Models</c> namespace that are neither registered nor excluded.</summary>
    public static IReadOnlyList<string> UnregisteredTypes(
        Assembly assembly, IServiceCollection services, IReadOnlyDictionary<Type, string> exclusions)
    {
        var registered = services.Select(service => service.ServiceType).ToHashSet();

        return DeclaredTypes(assembly)
            .Where(type => !type.IsNested && !type.IsAbstract && !type.IsInterface)
            .Where(type => IsIn(type, folder: "Commands") || IsIn(type, folder: "Models"))
            .Where(type => !registered.Contains(type) && !exclusions.ContainsKey(type))
            .Select(type => type.FullName!)
            .ToList();
    }

    /// <summary>The 1-based numbers of the lines holding a <c>using</c> directive.</summary>
    public static IReadOnlyList<int> UsingDirectiveLines(IReadOnlyList<string> lines) =>
        Enumerable.Range(start: 1, lines.Count).Where(number => UsingDirective.IsMatch(lines[number - 1])).ToList();

    /// <summary>The using directives outside <c>GlobalUsings.cs</c> under these folders of the repository.</summary>
    public static IReadOnlyList<string> LocalUsings(params string[] folders)
    {
        var root = RepositoryRoot();

        return (
            from file in folders.SelectMany(SourceFiles)
            where Path.GetFileName(file) != "GlobalUsings.cs"
            let lines = File.ReadAllLines(file)
            from number in UsingDirectiveLines(lines)
            select $"{Path.GetRelativePath(relativeTo: root, path: file).Replace(
                oldChar: '\\',
                newChar: '/'
            )}:{number} has \"{lines[number - 1].Trim()}\"").ToList();
    }

    /// <summary>
    /// Classes named <c>XTests</c> with no type <c>X</c> in the namespace they mirror. Tests in an <c>Integration</c>
    /// folder cover behavior spanning several types and mirror none. Exclusions are keyed by the test class's full name.
    /// </summary>
    public static IReadOnlyList<string> UnmirroredTestClasses(
        Assembly tests, Assembly systemUnderTest, IReadOnlyDictionary<string, string> exclusions)
    {
        const string suffix = "Tests";
        var existing = DeclaredTypes(systemUnderTest).Select(type => $"{type.Namespace}.{SimpleName(type)}").ToHashSet();

        return (
            from test in DeclaredTypes(tests)
            where test.IsClass && !test.IsNested && test.Name.EndsWith(
                value: suffix,
                comparisonType: StringComparison.Ordinal
            )
            where !IsIn(type: test, folder: "Integration") && !exclusions.ContainsKey(test.FullName!)
            let mirrored = $"{test.Namespace!.Replace(
                oldValue: $".{suffix}",
                newValue: ""
            )}.{test.Name[..^suffix.Length]}"
            where !existing.Contains(mirrored)
            select $"{test.FullName} has no {mirrored}").ToList();
    }

    /// <summary>Fails with the guideline followed by every offender.</summary>
    public static void AssertNone(string guideline, IReadOnlyList<string> offenders)
    {
        if (offenders.Count > 0)
        {
            Assert.Fail($"{guideline} (03_coding_guidelines.md): {string.Join(separator: "; ", values: offenders)}");
        }
    }

    private static bool IsGenerated(Type type) =>
        type.Name.Contains('<')
        || type.IsDefined(attributeType: typeof(CompilerGeneratedAttribute), inherit: false)
        || (type.DeclaringType is { } outer && IsGenerated(outer));

    private static bool IsIn(Type type, string folder) => type.Namespace?.Split('.').Contains(folder) == true;

    private static string SimpleName(Type type) => type.Name.Split('`')[0];

    /// <summary>
    /// Instance fields that are not readonly. The compiler never marks a captured primary constructor parameter
    /// (<c>&lt;name&gt;P</c>) readonly, so one counts only if something outside the constructors assigns it.
    /// </summary>
    private static IEnumerable<string> MutableFields(Type command)
    {
        for (var type = command; type != typeof(object); type = type.BaseType!)
        {
            foreach (var field in type.GetFields(Declared).Where(f => !f.IsStatic && !f.IsInitOnly))
            {
                if (field.Name.StartsWith('<') && field.Name.EndsWith(
                    value: ">P",
                    comparisonType: StringComparison.Ordinal
                ))
                {
                    if (IsAssignedAfterConstruction(owner: type, field))
                    {
                        yield return $"reassigned constructor parameter {field.Name[1..^2]}";
                    }
                }
                else if (!field.Name.StartsWith('<'))
                {
                    // An auto-property's backing field is left to its property.
                    yield return $"non-readonly field {field.Name}";
                }
            }
        }
    }

    private static IEnumerable<string> SettableProperties(Type command) =>
        command.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(property => property.SetMethod is not null)
            .Select(property => $"settable property {property.Name}");

    // Lambdas, iterators and async methods put their code in nested types, so those are searched too.
    private static bool IsAssignedAfterConstruction(Type owner, FieldInfo field) =>
        owner.GetMethods(Declared).Any(method => Stores(method, field))
        || NestedTypes(owner).Any(nested =>
            nested.GetMethods(Declared).Cast<MethodBase>().Concat(nested.GetConstructors(Declared))
                .Any(method => Stores(method, field)));

    private static IEnumerable<Type> NestedTypes(Type type) =>
        type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)
            .SelectMany(nested => NestedTypes(nested).Prepend(nested));

    /// <summary>Whether the method's IL has a <c>stfld</c> of the field.</summary>
    private static bool Stores(MethodBase method, FieldInfo field)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray() ?? [];

        for (var offset = 0; offset < il.Length;)
        {
            short value = il[offset++];
            if (value == 0xFE)
            {
                value = (short)(0xFE00 | il[offset++]);
            }

            var code = OpCodesByValue[value];
            if (code == OpCodes.Stfld)
            {
                var stored = method.Module.ResolveField(
                    metadataToken: BitConverter.ToInt32(value: il, startIndex: offset),
                    genericTypeArguments: method.DeclaringType!.GetGenericArguments(),
                    genericMethodArguments: method.IsGenericMethod ? method.GetGenericArguments() : null
                );
                if (stored!.MetadataToken == field.MetadataToken)
                {
                    return true;
                }
            }

            offset += code.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(value: il, startIndex: offset),
                _ => 4,
            };
        }

        return false;
    }

    /// <summary>
    /// The Beacon interfaces a static class's methods take first. This sees both <c>this</c> parameters and
    /// <c>extension(...)</c> blocks, which compile to static methods taking the receiver.
    /// </summary>
    private static IEnumerable<Type> Receivers(Type type) =>
        type.GetMethods(Declared)
            .Where(method => !method.IsPrivate && method.GetParameters().Length > 0)
            .Select(method => method.GetParameters()[0].ParameterType)
            .SelectMany(first => first.IsGenericParameter ? first.GetGenericParameterConstraints() : [first])
            .Where(first => first.IsInterface && first.Assembly.GetName().Name!.StartsWith(
                value: "Beacon.",
                comparisonType: StringComparison.Ordinal
            ))
            .Select(first => first.IsGenericType ? first.GetGenericTypeDefinition() : first)
            .Distinct();

    private static bool Declares(string source, string kind, string name) =>
        Regex.IsMatch(input: source, pattern: $@"^[ \t]*(\w+[ \t]+)*{kind}[ \t]+{name}\b", RegexOptions.Multiline);

    private static IEnumerable<string> SourceFiles(string folder) =>
        Directory.EnumerateFiles(
            Path.Combine(RepositoryRoot(), folder),
            searchPattern: "*.cs",
            SearchOption.AllDirectories
        )
            .Where(file => !file.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"));

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Beacon.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException($"Beacon.slnx is not above {AppContext.BaseDirectory}.");
    }
}
