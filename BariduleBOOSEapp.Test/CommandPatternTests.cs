using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// This test class checks the Command Design Pattern part of my application.
    /// I use it to test CommandHistory as the invoker and ClearCanvasCommand as the concrete command.
    /// I also clear the shared history before each test so one test does not affect another.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class CommandPatternTests
    {
        /// <summary>
        /// This method runs before every test.
        /// I use it to reset the command history so each test starts with a clean state.
        /// </summary>
        [TestInitialize]
        public void Setup() => CommandHistory.Instance.Clear();

        /// <summary>
        /// This test checks that a new CommandHistory starts with nothing to undo.
        /// </summary>
        [TestMethod]
        public void CommandHistory_FreshInstance_CannotUndo()
        {
            Assert.IsFalse(CommandHistory.Instance.CanUndo);
        }

        /// <summary>
        /// This test checks that after executing a command, undo becomes available.
        /// </summary>
        [TestMethod]
        public void CommandHistory_AfterExecute_CanUndo()
        {
            // I create a test canvas and execute a clear command through the history
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));

            // Then I check that undo is now possible
            Assert.IsTrue(CommandHistory.Instance.CanUndo);
        }

        /// <summary>
        /// This test checks that after undoing a command, redo becomes available.
        /// </summary>
        [TestMethod]
        public void CommandHistory_AfterUndo_CanRedo()
        {
            // I execute a command first so there is something to undo
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));

            // Then I undo it
            CommandHistory.Instance.Undo();

            // Redo should now be possible
            Assert.IsTrue(CommandHistory.Instance.CanRedo);
        }

        /// <summary>
        /// This test checks that after redoing a command,
        /// undo is available again and redo is no longer available.
        /// </summary>
        [TestMethod]
        public void CommandHistory_AfterRedo_StateCorrect()
        {
            // I execute, undo, and then redo the command
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Undo();
            CommandHistory.Instance.Redo();

            // After redo, undo should be true and redo should be false
            Assert.IsTrue(CommandHistory.Instance.CanUndo);
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }

        /// <summary>
        /// This test checks that calling Clear removes both undo and redo history.
        /// </summary>
        [TestMethod]
        public void CommandHistory_Clear_BothStacksEmpty()
        {
            // I execute a command first so the history contains data
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));

            // Then I clear the history
            CommandHistory.Instance.Clear();

            // Both undo and redo should now be unavailable
            Assert.IsFalse(CommandHistory.Instance.CanUndo);
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }

        /// <summary>
        /// This test checks that if I undo a command and then perform a new action,
        /// the redo stack is cleared.
        /// </summary>
        [TestMethod]
        public void CommandHistory_NewActionAfterUndo_ClearsRedoStack()
        {
            // I execute a command and undo it
            var canvas = new BenitaAppCanvas(200, 200);
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));
            CommandHistory.Instance.Undo();

            // Then I execute a new command
            CommandHistory.Instance.Execute(new ClearCanvasCommand(canvas));

            // Redo should be cleared because a new action replaced the old redo path
            Assert.IsFalse(CommandHistory.Instance.CanRedo);
        }
    }
}