using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBooseapp;
using BOOSE;

namespace BariduleBooseapp.Tests
{
    [TestClass]
    public class CanvasTests
    {
        [TestMethod]
        public void MoveTo_UpdatesCoordinatesCorrectly()
        {
            var canvas = new BenitaAppCanvas(800, 450);

            canvas.MoveTo(100, 150);

            Assert.AreEqual(100, canvas.Xpos, "X position should be updated to 100.");
            Assert.AreEqual(150, canvas.Ypos, "Y position should be updated to 150.");
        }

        [TestMethod]
        public void DrawTo_UpdatesCoordinatesCorrectly()
        {
            var canvas = new BenitaAppCanvas(800, 450);
            canvas.MoveTo(50, 50);
            canvas.DrawTo(200, 300);
            Assert.AreEqual(200, canvas.Xpos, "X position should be updated to 200.");
            Assert.AreEqual(300, canvas.Ypos, "Y position should be updated to 300.");
        }

        [TestMethod]
        public void Run_MultilineProgram_ExecutesWithoutErrors()
        {
            var canvas = new BenitaAppCanvas(800, 450);
            var factory = new BenitaAppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);
            string commands = "moveto 100,100\ncircle 100\nmoveto 130,70\ncircle 50";
            parser.ParseProgram(commands);
            program.Run();
            // If no exceptions are thrown, the test passes
            Assert.IsTrue(true, "Multiline program executed without errors.");
        }
    }
}
