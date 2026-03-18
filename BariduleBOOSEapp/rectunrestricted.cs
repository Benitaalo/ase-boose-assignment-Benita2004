using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Draws a rectangle at the current pen position.
    /// Syntax:  rect width height
    /// </summary>
    public class Rectunrestricted : CommandTwoParameters, IAppCommand
    {
        private string _widthToken  = "1";
        private string _heightToken = "1";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            base.Compile();
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[]{' ',',','\t'}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
                throw new CommandException("rect requires 2 parameters:  rect width height");
            _widthToken  = parts[0];
            _heightToken = parts[1];
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("Rectunrestricted requires AppStoredProgram.");
            int width  = prog.ResolveInt(_widthToken);
            int height = prog.ResolveInt(_heightToken);
            ((BenitaAppCanvas)prog._myCanvas).Rect(width, height, false);
        }
    }
}
