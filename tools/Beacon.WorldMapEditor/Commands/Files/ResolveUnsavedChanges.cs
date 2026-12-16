namespace Beacon.WorldMapEditor.Commands.Files;

/// <summary>
/// Run before the editor closes. With unsaved changes it asks what to do, saving them if told to. Returns false when
/// the user cancels.
/// </summary>
public sealed class ResolveUnsavedChanges(SaveWorld save)
{
    public bool Execute(EditorState state, Func<UnsavedChoice> ask)
    {
        if (!state.Dirty)
        {
            return true;
        }

        var choice = ask();
        if (choice == UnsavedChoice.Save)
        {
            save.Execute(state);
        }

        return choice != UnsavedChoice.Cancel;
    }
}
