using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;   // <-- now it will work
using BOOSE;

namespace BariduleBOOSEappTests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Test_MoveTo_UpdatesPenPosition()
        {
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);

            canvas.MoveTo(120, 150);

            Assert.AreEqual(120, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
        }

        [TestMethod]
        public void Test_DrawTo_UpdatesPenPosition()
        {
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);

            canvas.DrawTo(300, 400);

            Assert.AreEqual(300, canvas.Xpos);
            Assert.AreEqual(400, canvas.Ypos);
        }

        [TestMethod]
        public void Test_MultilineProgram()
        {
            BenitaAppCanvas canvas = new BenitaAppCanvas(800, 600);
            var factory = new BenitaAppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);

            string code = @"
                moveto 100,100
                drawto 200,200
                moveto 50,50
            ";

            parser.ParseProgram(code);
            program.Run();

            Assert.AreEqual(50, canvas.Xpos);
            Assert.AreEqual(50, canvas.Ypos);
        }
    }
}
