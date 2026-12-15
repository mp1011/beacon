namespace Beacon.Analyzers;

/// <summary>
/// The deliberate exceptions to the cast rule, read from agent_docs/cast_exceptions.json. An entry names a type by its
/// full name and, optionally, one of its members; an entry without a reason allows nothing.
/// </summary>
internal sealed class CastExceptions
{
    public const string FileName = "cast_exceptions.json";

    public static readonly CastExceptions None = new(Enumerable.Empty<Entry>());

    private readonly ILookup<string, string?> _membersByType;

    private CastExceptions(IEnumerable<Entry> entries)
    {
        _membersByType = entries
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Type) && !string.IsNullOrWhiteSpace(entry.Reason))
            .ToLookup(keySelector: entry => entry.Type!, elementSelector: entry => entry.Member);
    }

    /// <summary>Reads the exceptions; an error message instead when the file is not valid.</summary>
    public static (CastExceptions Exceptions, string? Error) Read(ImmutableArray<AdditionalText> files, CancellationToken cancellationToken)
    {
        var file = files.FirstOrDefault(f =>
            string.Equals(a: Path.GetFileName(f.Path), b: FileName, comparisonType: StringComparison.OrdinalIgnoreCase));
        var text = file?.GetText(cancellationToken)?.ToString();
        if (text == null)
            return (None, null);

        try
        {
            var serializer = new DataContractJsonSerializer(typeof(Document));
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            var document = (Document?)serializer.ReadObject(stream);
            return (new CastExceptions(document?.Exceptions ?? Enumerable.Empty<Entry>()), null);
        }
        catch (SerializationException exception)
        {
            return (None, exception.Message);
        }
    }

    public bool Allows(string type, string member) =>
        _membersByType[type].Any(allowed => allowed == null || allowed == member);

    [DataContract]
    private sealed class Document
    {
        [DataMember(Name = "exceptions")]
        public Entry[]? Exceptions { get; set; }
    }

    [DataContract]
    private sealed class Entry
    {
        [DataMember(Name = "type")]
        public string? Type { get; set; }

        [DataMember(Name = "member")]
        public string? Member { get; set; }

        [DataMember(Name = "reason")]
        public string? Reason { get; set; }
    }
}
