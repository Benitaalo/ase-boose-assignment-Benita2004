using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command draws a circle at the current pen position.
    /// The radius can be a number, a variable, or an expression.
    /// </summary>
    public class Circleunrestricted : CommandOneParameter, IAppCommand
    {
        /// <summary>
        /// Stores the radius value or expression entered by the user.
        /// </summary>
        private string _radiusToken = "1";

        /// <summary>
        /// I leave this empty because I handle parameter validation myself in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the circle command.
        /// I store the full parameter as the radius so expressions are handled correctly.
        /// </summary>
        public override void Compile()
        {
            // I still call the base Compile so BOOSE sets up the command properly
            base.Compile();

            // I trim the parameter text to remove unnecessary spaces
            string raw = ParameterList?.Trim() ?? "";

            // If no radius is provided, I throw an error
            if (string.IsNullOrWhiteSpace(raw))
                throw new CommandException("circle requires 1 parameter:  circle radius");

            // I store the entire parameter string so expressions like "count * 10" work correctly
            // instead of only taking the first value
            _radiusToken = raw;
        }

        /// <summary>
        /// This method executes the circle command.
        /// I resolve the radius value and draw the circle on the canvas.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("Circleunrestricted requires AppStoredProgram.");

            // I resolve the radius value, whether it is a literal, variable, or expression
            int radius = prog.ResolveInt(_radiusToken);

            // I ensure the radius is valid before drawing
            if (radius < 1)
                throw new CommandException("Circle radius must be greater than 0.");

            // I call my custom canvas to draw the circle
            ((BenitaAppCanvas)prog._myCanvas).Circle(radius, false);
        }
    }
}