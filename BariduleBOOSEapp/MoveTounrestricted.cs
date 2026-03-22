using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command moves the pen to a new position without drawing.
    /// The x and y values can be numbers, variables, or expressions.
    /// </summary>
    public class MoveTounrestricted : CommandTwoParameters, IAppCommand
    {
        /// <summary>
        /// Stores the x position value or expression.
        /// </summary>
        private string _xToken = "0";

        /// <summary>
        /// Stores the y position value or expression.
        /// </summary>
        private string _yToken = "0";

        /// <summary>
        /// I leave this empty because I handle parameter parsing myself in Compile().
        /// </summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the moveto command.
        /// I extract the x and y values, allowing expressions for x if needed.
        /// </summary>
        public override void Compile()
        {
            // I call the base compile so BOOSE initial setup still runs
            base.Compile();

            // I trim the parameter text to remove extra spaces
            string raw = ParameterList?.Trim() ?? "";

            // Then I split it into parts using spaces, commas, or tabs
            string[] parts = raw.Split(new char[] { ' ', ',', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            // The command must have at least two parameters
            if (parts.Length < 2)
                throw new CommandException("moveto requires 2 parameters:  moveto x y");

            // I treat the last part as y
            _yToken = parts[parts.Length - 1];

            // Everything before that becomes x (this allows expressions like "i * 50")
            _xToken = string.Join(" ", parts, 0, parts.Length - 1).Trim();
        }

        /// <summary>
        /// This method executes the moveto command.
        /// I resolve the x and y values and move the pen to that position.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("MoveTounrestricted requires AppStoredProgram.");

            // I resolve both x and y values, whether they are literals, variables, or expressions
            int x = prog.ResolveInt(_xToken);
            int y = prog.ResolveInt(_yToken);

            // Then I move the pen to the new position without drawing
            ((BenitaAppCanvas)prog._myCanvas).MoveTo(x, y);
        }
    }
}