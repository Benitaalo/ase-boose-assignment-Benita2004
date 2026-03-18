using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Extends BOOSE's ICommand with Undo/Redo capability.
    /// This is the core of the Command Design Pattern implemented in this project.
    ///
    /// Any command whose effect can be reversed should implement this interface.
    /// The CommandHistory class (the Invoker) stores these and calls Undo/Redo
    /// when the user clicks the Undo or Redo buttons.
    /// </summary>
    public interface IUndoableCommand : ICommand
    {
        /// <summary>Reverses the effect of the most recent Execute() call.</summary>
        void Undo();

        /// <summary>True if this command currently holds state that can be undone.</summary>
        bool CanUndo { get; }
    }
}