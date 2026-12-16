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
            Name: "minSurfaceY",
            Group: "Limits",
            IsWhole: true,
            Get: settings => settings.MinSurfaceY,
            With: (settings, value) => settings with { MinSurfaceY = (int)value }
        ),
        new(
            Name: "maxSurfaceY",
            Group: "Limits",
            IsWhole: true,
            Get: settings => settings.MaxSurfaceY,
            With: (settings, value) => settings with { MaxSurfaceY = (int)value }
        ),
        new(
            Name: "seaFloorY",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.SeaFloorY,
            With: (settings, value) => settings with { SeaFloorY = (int)value }
        ),
        new(
            Name: "mountainCount",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainCount,
            With: (settings, value) => settings with { MountainCount = (int)value }
        ),
        new(
            Name: "mountainMinSpacing",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainMinSpacing,
            With: (settings, value) => settings with { MountainMinSpacing = (int)value }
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
            Name: "mountainHeightMin",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainHeightMin,
            With: (settings, value) => settings with { MountainHeightMin = (int)value }
        ),
        new(
            Name: "mountainHeightMax",
            Group: "Mountains",
            IsWhole: true,
            Get: settings => settings.MountainHeightMax,
            With: (settings, value) => settings with { MountainHeightMax = (int)value }
        ),
        new(
            Name: "peakSharpness",
            Group: "Mountains",
            IsWhole: false,
            Get: settings => settings.PeakSharpness,
            With: (settings, value) => settings with { PeakSharpness = value }
        ) { KeepsDecimal = true },
        new(
            Name: "roughnessAmplitude",
            Group: "Roughness",
            IsWhole: false,
            Get: settings => settings.RoughnessAmplitude,
            With: (settings, value) => settings with { RoughnessAmplitude = value }
        ),
        new(
            Name: "roughnessWavelength",
            Group: "Roughness",
            IsWhole: false,
            Get: settings => settings.RoughnessWavelength,
            With: (settings, value) => settings with { RoughnessWavelength = value }
        ),
        new(
            Name: "roughnessOctaves",
            Group: "Roughness",
            IsWhole: true,
            Get: settings => settings.RoughnessOctaves,
            With: (settings, value) => settings with { RoughnessOctaves = (int)value }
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
