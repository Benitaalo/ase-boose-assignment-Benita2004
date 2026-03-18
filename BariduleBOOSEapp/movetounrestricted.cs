using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Moves the pen to an absolute position without drawing.
    /// Syntax:  moveto x y
    ///
    /// x and y can be literals, variable names, or expressions.
    /// Examples:
    ///   moveto 100 200
    ///   moveto xPos yPos
    ///   moveto i * 50 100
    /// </summary>
    public class MoveTounrestricted : CommandTwoParameters, IAppCommand
    {
        private string _xToken = "0";
        private string _yToken = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            base.Compile();
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[] { ' ', ',', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new CommandException("moveto requires 2 parameters:  moveto x y");

            // Last token is always y (a single value like 100 or yPos)
            // Everything before it is x (supports expressions like i * 50)
            _yToken = parts[parts.Length - 1];
            _xToken = string.Join(" ", parts, 0, parts.Length - 1).Trim();
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("MoveTounrestricted requires AppStoredProgram.");

            int x = prog.ResolveInt(_xToken);
            int y = prog.ResolveInt(_yToken);
            ((BenitaAppCanvas)prog._myCanvas).MoveTo(x, y);
        }
    }
}
