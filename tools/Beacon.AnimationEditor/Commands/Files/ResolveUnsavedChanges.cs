namespace Beacon.AnimationEditor.Commands.Files;

/// <summary>
/// Run before the document is closed or replaced. With unsaved changes it asks what to do, saving them if told to.
/// Returns false when the user cancels.
/// </summary>
public sealed class ResolveUnsavedChanges(SaveAnimationDocument saveAnimationDocument)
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
            saveAnimationDocument.Execute(state);
        }

        return choice != UnsavedChoice.Cancel;
    }
}
