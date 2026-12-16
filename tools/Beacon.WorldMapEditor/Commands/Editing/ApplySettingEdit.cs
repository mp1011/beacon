namespace Beacon.WorldMapEditor.Commands.Editing;

/// <summary>
/// Applies what was typed into a setting and regenerates the world. An edit that is not a number or breaks a rule is
/// kept in <see cref="EditorState.Rejected"/> and applied once other edits make it valid, so that a minimum can be
/// raised past its maximum before the maximum is. When there are drawn tiles to lose it asks first, and a refusal
/// drops the edit.
/// </summary>
public sealed class ApplySettingEdit(ValidateWorldGenerationSettings validate, GenerateWorld generateWorld)
{
    public void Execute(EditorState state, SettingField field, string text, Func<bool> confirmErase)
    {
        if (state.Settings is not { } current)
        {
            return;
        }

        var waiting = new Dictionary<string, RejectedEdit>(state.Rejected);
        state.Rejected[field.Name] = new RejectedEdit(text, Error: "");
        var settings = ApplyRejected(state, settings: current);
        if (settings == current)
        {
            return;
        }

        if (state.Painted.Count > 0 && !confirmErase())
        {
            waiting.Remove(field.Name);
            state.Rejected.Clear();
            foreach (var (name, edit) in waiting)
            {
                state.Rejected.Add(key: name, value: edit);
            }

            return;
        }

        generateWorld.Execute(state, settings);
        state.Dirty = true;
    }

    /// <summary>
    /// The settings with every waiting edit that can be applied, removing those and recording why the rest cannot.
    /// </summary>
    private WorldGenerationSettings ApplyRejected(EditorState state, WorldGenerationSettings settings)
    {
        var waiting = SettingFields.All.Where(field => state.Rejected.ContainsKey(field.Name)).ToList();

        // All at once first: two edits may only be valid together.
        WorldGenerationSettings? together = settings;
        foreach (var field in waiting)
        {
            together = together is null ? null : Read(field, state.Rejected[field.Name].Text, settings: together);
        }

        if (together is not null && validate.Execute(together) is null)
        {
            state.Rejected.Clear();
            return together;
        }

        var progressed = true;
        while (progressed)
        {
            progressed = false;
            foreach (var field in waiting)
            {
                if (!state.Rejected.TryGetValue(key: field.Name, value: out var edit))
                {
                    continue;
                }

                var candidate = Read(field, edit.Text, settings);
                var error = candidate is null
                    ? $"{field.Name} must be a {(field.IsWhole ? "whole " : "")}number"
                    : validate.Execute(candidate);
                if (error is null)
                {
                    settings = candidate!;
                    state.Rejected.Remove(field.Name);
                    progressed = true;
                }
                else
                {
                    state.Rejected[field.Name] = edit with { Error = error };
                }
            }
        }

        return settings;
    }

    /// <summary>The settings with the field set to the number in the text, or null if it holds none.</summary>
    private static WorldGenerationSettings? Read(SettingField field, string text, WorldGenerationSettings settings)
    {
        if (field.IsWhole)
        {
            return int.TryParse(
                s: text,
                style: NumberStyles.Integer,
                provider: CultureInfo.InvariantCulture,
                result: out var whole
            )
                ? field.With(settings, whole)
                : null;
        }

        return double.TryParse(
            s: text,
            style: NumberStyles.Float,
            provider: CultureInfo.InvariantCulture,
            result: out var number
        ) && double.IsFinite(number)
            ? field.With(settings, number)
            : null;
    }
}
