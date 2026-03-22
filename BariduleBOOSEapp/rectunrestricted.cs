using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Draws a rectangle at the current pen position.
    /// Width and height can be literals, variables, or expressions.
    ///
    /// Syntax:  rect width height
    ///
    /// Examples:
    ///   rect 100 50
    ///   rect w h
    ///   rect count * 10 50
    /// </summary>
    public class Rectunrestricted : CommandTwoParameters, IAppCommand
    {
        private string _widthToken = "1";
        private string _heightToken = "1";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            base.Compile();
            string raw = ParameterList?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(raw))
                throw new CommandException("rect requires 2 parameters:  rect width height");

            // Try comma-separated first (e.g. "rect 100,50")
            string[] commaParts = raw.Split(',');
            if (commaParts.Length >= 2)
            {
                _widthToken = commaParts[0].Trim();
                _heightToken = commaParts[1].Trim();
                return;
            }

            // Space-separated: last token = height, everything before = width
            // This supports expressions e.g. "count * 10 50"
            string[] parts = raw.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new CommandException("rect requires 2 parameters:  rect width height");

            _heightToken = parts[parts.Length - 1];
            _widthToken = string.Join(" ", parts, 0, parts.Length - 1).Trim();
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("Rectunrestricted requires AppStoredProgram.");

            int width = prog.ResolveInt(_widthToken);
            int height = prog.ResolveInt(_heightToken);
            ((BenitaAppCanvas)prog._myCanvas).Rect(width, height, false);
        }
    }
}