namespace Beacon.WorldMapEditor.Models.Generation;

/// <summary>Every setting, in the order the config file holds them.</summary>
public static class SettingFields
{
    public static IReadOnlyList<SettingField> All { get; } =
    [
        new(
            Name: "seed",
            Group: "World bounds",
            IsWhole: true,
            Get: settings => settings.Seed,
            With: (settings, value) => settings with { Seed = (int)value }
        ),
        new(
            Name: "width",
            Group: "World bounds",
            IsWhole: true,
            Get: settings => settings.Width,
            With: (settings, value) => settings with { Width = (int)value }
        ),
        new(
            Name: "topY",
            Group: "World bounds",
            IsWhole: true,
            Get: settings => settings.TopY,
            With: (settings, value) => settings with { TopY = (int)value }
        ),
        new(
            Name: "bottomY",
            Group: "World bounds",
            IsWhole: true,
            Get: settings => settings.BottomY,
            With: (settings, value) => settings with { BottomY = (int)value }
        ),
        new(
            Name: "highestY",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.HighestY,
            With: (settings, value) => settings with { HighestY = (int)value }
        ),
        new(
            Name: "lowestY",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.LowestY,
            With: (settings, value) => settings with { LowestY = (int)value }
        ),
        new(
            Name: "mountainWidthMin",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainWidthMin,
            With: (settings, value) => settings with { MountainWidthMin = (int)value }
        ),
        new(
            Name: "mountainWidthMax",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainWidthMax,
            With: (settings, value) => settings with { MountainWidthMax = (int)value }
        ),
        new(
            Name: "peakSharpness",
            Group: "Mountains",
            IsWhole: false,
            Get: settings => settings.PeakSharpness,
            With: (settings, value) => settings with { PeakSharpness = value }
        ) { KeepsDecimal = true },
        new(
            Name: "roughness",
            Group: "Roughness",
            IsWhole: false,
            Get: settings => settings.Roughness,
            With: (settings, value) => settings with { Roughness = value }
        ),
        new(
            Name: "maxStep",
            Group: "Limits",
            IsWhole: true,
            Get: settings => settings.MaxStep,
            With: (settings, value) => settings with { MaxStep = (int)value }
        ),
    ];
}
