using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Draws a circle at the current pen position.
    /// Radius can be a literal, variable name, or expression.
    ///
    /// Syntax:  circle radius
    ///
    /// Examples:
    ///   circle 50
    ///   circle r
    ///   circle count * 10
    /// </summary>
    public class Circleunrestricted : CommandOneParameter, IAppCommand
    {
        private string _radiusToken = "1";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            base.Compile();
            string raw = ParameterList?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(raw))
                throw new CommandException("circle requires 1 parameter:  circle radius");

            // Use the FULL ParameterList as the radius token so that
            // expressions like "count * 10" are evaluated correctly.
            // Previously only parts[0] was taken which broke expressions.
            _radiusToken = raw;
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("Circleunrestricted requires AppStoredProgram.");

            int radius = prog.ResolveInt(_radiusToken);
            if (radius < 1) throw new CommandException("Circle radius must be greater than 0.");
            ((BenitaAppCanvas)prog._myCanvas).Circle(radius, false);
        }
    }
}