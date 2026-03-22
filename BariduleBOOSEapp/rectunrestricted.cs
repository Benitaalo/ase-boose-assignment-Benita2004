using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command draws a rectangle at the current pen position.
    /// I allow both width and height to be numbers, variables, or expressions.
    /// </summary>
    public class Rectunrestricted : CommandTwoParameters, IAppCommand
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
        /// I leave this empty because I handle parameter parsing myself in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the rect command.
        /// I extract the width and height, supporting both comma-separated and space-separated inputs.
        /// </summary>
        public override void Compile()
        {
            // I call the base compile so BOOSE initial setup still runs
            base.Compile();

            // I trim the parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // I check that parameters were actually provided
            if (string.IsNullOrWhiteSpace(raw))
                throw new CommandException("rect requires 2 parameters:  rect width height");

            // First I check for comma-separated values (e.g. "rect 100,50")
            string[] commaParts = raw.Split(',');

            if (commaParts.Length >= 2)
            {
                _widthToken = commaParts[0].Trim();
                _heightToken = commaParts[1].Trim();
                return;
            }

            // Otherwise I handle space-separated values
            // I take the last value as height
            // and everything before it as width (this supports expressions like "count * 10 50")
            string[] parts = raw.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new CommandException("rect requires 2 parameters:  rect width height");

            _heightToken = parts[parts.Length - 1];
            _widthToken = string.Join(" ", parts, 0, parts.Length - 1).Trim();
        }

        /// <summary>
        /// This method executes the rect command.
        /// I resolve the width and height values and draw the rectangle on the canvas.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("Rectunrestricted requires AppStoredProgram.");

            // I resolve both width and height (they can be literals, variables, or expressions)
            int width = prog.ResolveInt(_widthToken);
            int height = prog.ResolveInt(_heightToken);

            // Then I draw the rectangle without filling it
            ((BenitaAppCanvas)prog._myCanvas).Rect(width, height, false);
        }
    }
}