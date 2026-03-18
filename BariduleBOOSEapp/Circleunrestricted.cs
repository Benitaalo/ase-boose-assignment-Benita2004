using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Draws a circle at the current pen position.
    /// Syntax:  circle radius
    /// </summary>
    public class Circleunrestricted : CommandOneParameter, IAppCommand
    {
        private string _radiusToken = "1";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            base.Compile();
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[]{' ',',','\t'}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 1)
                throw new CommandException("circle requires 1 parameter:  circle radius");
            _radiusToken = parts[0];
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("Circleunrestricted requires AppStoredProgram.");
            int radius = prog.ResolveInt(_radiusToken);
            if (radius < 1) throw new CommandException("Circle radius must be greater than 0.");
            ((BenitaAppCanvas)prog._myCanvas).Circle(radius, false);
        }
    }
}
