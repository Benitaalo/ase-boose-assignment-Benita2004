using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This class manages command history for undo and redo functionality.
    /// I use it as the invoker in the Command Design Pattern, so all commands
    /// are executed through this class rather than being called directly.
    /// It also follows the Singleton pattern so there is only one shared history
    /// across the whole application.
    /// </summary>
    public class CommandHistory
    {
        /// <summary>
        /// I store the single instance of this class here to enforce the Singleton pattern.
        /// </summary>
        private static CommandHistory _instance;

        /// <summary>
        /// This gives access to the single shared instance of CommandHistory.
        /// </summary>
        public static CommandHistory Instance => _instance ??= new CommandHistory();

        /// <summary>
        /// I make the constructor private so no other part of the program can create another instance.
        /// </summary>
        private CommandHistory() { }

        /// <summary>
        /// This stack stores commands that can be undone.
        /// </summary>
        private readonly Stack<IUndoableCommand> _undoStack = new();

        /// <summary>
        /// This stack stores commands that can be redone after being undone.
        /// </summary>
        private readonly Stack<IUndoableCommand> _redoStack = new();

        /// <summary>
        /// This method clears both undo and redo history.
        /// I call this when starting a new program to avoid carrying over old actions.
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        /// <summary>
        /// This method executes a command and stores it in the undo stack.
        /// I also clear the redo stack because once a new action is performed,
        /// previous redo steps are no longer valid.
        /// </summary>
        /// <param name="command">The command to execute and store.</param>
        public void Execute(IUndoableCommand command)
        {
            // I execute the command first
            command.Execute();

            // Then I push it onto the undo stack so it can be undone later
            _undoStack.Push(command);

            // Any redo history is cleared because the sequence has changed
            _redoStack.Clear();
        }

        /// <summary>
        /// This method undoes the most recent command.
        /// If there is nothing to undo, I simply do nothing.
        /// </summary>
        public void Undo()
        {
            // I check if there is anything to undo
            if (_undoStack.Count == 0) return;

            // I pop the most recent command and undo it
            IUndoableCommand cmd = _undoStack.Pop();
            cmd.Undo();

            // Then I move it to the redo stack so it can be redone if needed
            _redoStack.Push(cmd);
        }

        /// <summary>
        /// This method re-executes the most recently undone command.
        /// If there is nothing to redo, I do nothing.
        /// </summary>
        public void Redo()
        {
            // I check if there is anything to redo
            if (_redoStack.Count == 0) return;

            // I pop the command from the redo stack and execute it again
            IUndoableCommand cmd = _redoStack.Pop();
            cmd.Execute();

            // Then I push it back onto the undo stack
            _undoStack.Push(cmd);
        }

        /// <summary>
        /// This property returns true if there is at least one command that can be undone.
        /// </summary>
        public bool CanUndo => _undoStack.Count > 0;

        /// <summary>
        /// This property returns true if there is at least one command that can be redone.
        /// </summary>
        public bool CanRedo => _redoStack.Count > 0;
    }
}