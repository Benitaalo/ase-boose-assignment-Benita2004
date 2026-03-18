using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for the Command Design Pattern:
    /// CommandHistory (Invoker), ClearCanvasCommand (Concrete Command).
    /// Each test calls Clear() first to ensure no state bleeds in from other tests.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class CommandPatternTests
    {
        /// <summary>Runs before every test to ensure a clean state.</summary>
        [TestInitialize]
        public void Setup() => CommandHistory.Instance.Clear();

        /// <summary>A fresh CommandHistory starts with nothing to undo.</summary>
        [TestMethod]
        public void CommandHistory_FreshInstance_CannotUndo()
        {
            Assert.IsFalse(CommandHistory.Instance.CanUndo);
        }

        /// <summary>After executing a command, CanUndo becomes true.</summary>
        [TestMethod]
        public void CommandHistory_AfterExecute_CanUndo()
        {
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            Assert.IsTrue(CommandHistory.Instance.CanUndo);
        }

        /// <summary>After undoing, CanRedo becomes true.</summary>
        [TestMethod]
        public void CommandHistory_AfterUndo_CanRedo()
        {
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Undo();
            Assert.IsTrue(CommandHistory.Instance.CanRedo);
        }

        /// <summary>After redoing, CanUndo is true and CanRedo is false.</summary>
        [TestMethod]
        public void CommandHistory_AfterRedo_StateCorrect()
        {
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Undo();
            CommandHistory.Instance.Redo();
            Assert.IsTrue(CommandHistory.Instance.CanUndo);
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }

        /// <summary>Clear() empties both stacks.</summary>
        [TestMethod]
        public void CommandHistory_Clear_BothStacksEmpty()
        {
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Clear();
            Assert.IsFalse(CommandHistory.Instance.CanUndo);
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }

        /// <summary>Executing a new command after undo clears the redo stack.</summary>
        [TestMethod]
        public void CommandHistory_NewActionAfterUndo_ClearsRedoStack()
        {
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Undo();
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }
    }
}