using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;


namespace BariduleBOOSEapp.Test
{
          /// <summary>
         /// Verifies that pen movement behaviour works as expected on the BenitaAppCanvas.
        /// </summary>

    [TestClass]
        public class PenCommandsTests
        {
        /// <summary>
        /// Creates a new BenitaAppCanvas for testing.
        /// </summary>      
        private static BenitaAppCanvas MakeCanvas() => new BenitaAppCanvas(240, 160);

        /// <summary>
        /// Asserts that <c>MoveTo(x,y)</c> sets <c>Xpos</c> and <c>Ypos</c> exactly to the given coordinates.
        /// </summary>
        /// <remarks>
        /// <c>MoveTo</c> does not draw; it only moves the pen position.
        /// </remarks>
        [TestMethod]       
       public void MoveTo_SetsPenPosition()
        {
            var c = MakeCanvas();
            c.MoveTo(50, 75);
            Assert.AreEqual(50, c.Xpos);
            Assert.AreEqual(75, c.Ypos);
        }

        /// <summary>
        /// Asserts that <c>DrawTo(x,y)</c> updates <c>Xpos</c> and <c>Ypos</c> to the target point after drawing a line.
        /// </summary>
        [TestMethod]       
        public void DrawTo_UpdatesPenPosition()
        {
             var c = MakeCanvas();
            c.MoveTo(10, 20);
            c.DrawTo(60, 40);
            Assert.AreEqual(60, c.Xpos);
            Assert.AreEqual(40, c.Ypos);
        }

        /// <summary>
        /// This parses and runs a multiline program checking final Xpos and Ypos match the last MoveTo/DrawTo commands.
        /// </summary>
        [TestMethod]        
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















