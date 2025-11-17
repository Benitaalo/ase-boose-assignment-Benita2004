using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;

/// <summary>
/// unit tests for basic pen movement and an end to end script using BOOSE
/// </summary>



namespace BariduleBOOSEapp.Test
{

    [TestClass]

        public class PenCommandsTests
        { 
         private static BenitaAppCanvas MakeCanvas() => new BenitaAppCanvas(240, 160);

         [TestMethod]

        // Test that MoveTo should place the pen exactly at (x,y) without drawing
        public void MoveTo_SetsPenPosition()
        {
            var c = MakeCanvas();
            c.MoveTo(50, 75);
            Assert.AreEqual(50, c.Xpos);
            Assert.AreEqual(75, c.Ypos);
        }

        [TestMethod]
        //Test that shows that DrawTo should draw a line from the current pen position to (x,y) and leave the pen at(x,y)

        public void DrawTo_UpdatesPenPosition()
        {
             var c = MakeCanvas();
            c.MoveTo(10, 20);
            c.DrawTo(60, 40);
            Assert.AreEqual(60, c.Xpos);
            Assert.AreEqual(40, c.Ypos);
        }


        [TestMethod]
        // Test that a multiline program ends with the correct pen position

        public void MultilineProgram_EndPenMatches()
        {
            var canvas = MakeCanvas();
            var factory = new BenitaAppCommandFactory();
            var program = new StoredProgram(canvas);
            var parser = new Parser(factory, program);
            var script = @"moveto 0,0

drawto 100,0

drawto 100,50

rect 40,20

moveto 5,5

drawto 2,3";

           parser.ParseProgram(script);
           program.Run();

            Assert.AreEqual(2, canvas.Xpos);
            Assert.AreEqual(3, canvas.Ypos);
        }
    }

}















