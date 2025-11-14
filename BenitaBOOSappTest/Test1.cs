using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;   // gives access to BenitaAppCanvas + commands
using BOOSE;

namespace BariduleBOOSEappTests
{
    [TestClass]     // <--- REQUIRED
    public class Test1
    {
        [TestMethod]    // <--- REQUIRED
        public void Test_MoveTo_UpdatesPenPosition()
        {
            // Arrange
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);

            // Act
            canvas.MoveTo(120, 150);

            // Assert
            Assert.AreEqual(120, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
        }

        [TestMethod]
        public void Test_DrawTo_UpdatesPenPosition()
        {
            // Arrange
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);

            // Act
            canvas.DrawTo(300, 400);

            // Assert
            Assert.AreEqual(300, canvas.Xpos);
            Assert.AreEqual(400, canvas.Ypos);
        }

        [TestMethod]
        public void Test_MultilineProgram_RunsCorrectly()
        {
            // Arrange
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);
            CommandFactory factory = new BenitaAppCommandFactory();
            StoredProgram program = new StoredProgram(canvas);
            Parser parser = new Parser(factory, program);

            string script =
                "moveto 50,50\n" +
                "drawto 100,100\n" +
                "circle 20";

            // Act
            parser.ParseProgram(script);
            program.Run();

            // Assert final pen location from last command (circle does NOT move pen)
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(100, canvas.Ypos);
        }
    }
}
