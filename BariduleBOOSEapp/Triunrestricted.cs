using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command draws a triangle at the current pen position.
    /// I use the width and height values to draw the shape on the canvas.
    /// </summary>
    public class Triunrestricted : CommandTwoParameters, IAppCommand
    {
        /// <summary>
        /// Stores the width value or expression.
        /// </summary>
        private string _widthToken = "1";

        /// <summary>
        /// Stores the height value or expression.
        /// </summary>
        private string _heightToken = "1";

        /// <summary>
        /// I leave this empty because I handle parameter parsing manually in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the tri command.
        /// I extract the width and height values from the parameter list.
        /// </summary>
        public override void Compile()
        {
            // I call the base compile so BOOSE initial setup still runs
            base.Compile();

            // I trim the raw parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // Then I split it using spaces, commas, or tabs
            string[] parts = raw.Split(new char[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // The triangle command must have both width and height
            if (parts.Length < 2)
                throw new CommandException("tri requires 2 parameters:  tri width height");

            _widthToken = parts[0];
            _heightToken = parts[1];
        }

        /// <summary>
        /// This method executes the tri command.
        /// I resolve the width and height values and then draw the triangle.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("Triunrestricted requires AppStoredProgram.");

            // I resolve the width and height values
            int width = prog.ResolveInt(_widthToken);
            int height = prog.ResolveInt(_heightToken);

            // I make sure the canvas is my custom canvas type before drawing
            if (prog._myCanvas is BenitaAppCanvas bCanvas)
                bCanvas.Tri(width, height);
            else
                throw new CommandException("tri requires a BenitaAppCanvas.");
        }
    }
}