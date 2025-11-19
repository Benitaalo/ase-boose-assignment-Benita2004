using System;
using BOOSE;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Command for drawing a triangle on the BenitaAppCanvas with given width and height.
    /// </summary>
    /// <remarks>
    /// Expects exactly two integer parameters: width and height.
    /// </remarks>
    public class TriCommand : CommandTwoParameters
    {
        /// <summary>
        /// Constructor for TriCommand
        /// </summary>
        public TriCommand() : base() { }

        /// <summary>
        /// Reads <c>w</c> and <c>h</c> parameters from <see cref="CommandTwoParameters.Paramsint"/> and draws a triangle on the canvas.
        /// </summary>
        public override void Execute()
        {
            base.Execute();

            int width = Paramsint[0];
            int height = Paramsint[1];

           

            //draw the triangle using my custom canvas method
            ((BenitaAppCanvas)Canvas).Tri(width, height);
        }
    }
}