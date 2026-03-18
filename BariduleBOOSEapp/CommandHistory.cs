using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements the Command Design Pattern's Invoker role.
    ///
    /// Maintains an undo stack and a redo stack of IUndoableCommand objects.
    /// The Form calls Execute(), Undo(), and Redo() on this class — it never
    /// calls command.Execute() or command.Undo() directly.
    ///
    /// Also uses the Singleton pattern so there is exactly one shared history
    /// for the whole application. Access it via CommandHistory.Instance.
    /// </summary>
    public class CommandHistory
    {
        // ── Singleton ────────────────────────────────────────────────────────────
        private static CommandHistory _instance;

        /// <summary>Gets the single application-wide CommandHistory instance.</summary>
        public static CommandHistory Instance => _instance ??= new CommandHistory();

        // Private constructor — prevents external instantiation.
        private CommandHistory() { }

        // ── Stacks ───────────────────────────────────────────────────────────────
        private readonly Stack<IUndoableCommand> _undoStack = new();
        private readonly Stack<IUndoableCommand> _redoStack = new();

        // ── Public API ───────────────────────────────────────────────────────────

        /// <summary>
        /// Clears both undo and redo stacks.
        /// Call this before running a new BOOSE program so stale history is removed.
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        /// <summary>
        /// Executes an undoable command and records it on the undo stack.
        /// Clears the redo stack because a new action invalidates any future redo steps.
        /// </summary>
        /// <param name="command">Command to execute and record.</param>
        public void Execute(IUndoableCommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
        }

        /// <summary>
        /// Undoes the most recently executed command and moves it to the redo stack.
        /// Does nothing if there is nothing to undo.
        /// </summary>
        public void Undo()
        {
            if (_undoStack.Count == 0) return;
            IUndoableCommand cmd = _undoStack.Pop();
            cmd.Undo();
            _redoStack.Push(cmd);
        }

        /// <summary>
        /// Re-executes the most recently undone command.
        /// Does nothing if there is nothing to redo.
        /// </summary>
        public void Redo()
        {
            if (_redoStack.Count == 0) return;
            IUndoableCommand cmd = _redoStack.Pop();
            cmd.Execute();
            _undoStack.Push(cmd);
        }

        /// <summary>True when there is at least one command that can be undone.</summary>
        public bool CanUndo => _undoStack.Count > 0;

        /// <summary>True when there is at least one command that can be redone.</summary>
        public bool CanRedo => _redoStack.Count > 0;
    }
}