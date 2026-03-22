using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command sets the pen colour on the canvas.
    /// I allow the user to enter either direct RGB numbers or variable names
    /// that resolve to RGB values at runtime.
    /// </summary>
    public class SetPenColourCommand : Command
    {
        /// <summary>
        /// Stores the red value or expression.
        /// </summary>
        private string _rExp, _gExp, _bExp;

        /// <summary>
        /// I leave validation empty here because I handle it manually in Compile()
        /// to avoid BOOSE's built-in restrictions.
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList)
        {
            // I handle validation manually in Compile so variable-based colour values still work
        }

        /// <summary>
        /// This method compiles the pen command.
        /// I extract the three RGB values and support both comma-separated
        /// and space-separated input.
        /// </summary>
        public override void Compile()
        {
            // I call the base compile first so BOOSE tries to fill the Parameters array
            // If BOOSE rejects variable names, I ignore that error and continue with my own logic
            try
            {
                base.Compile();
            }
            catch { }

            // If BOOSE did not populate the parameter array at all, I stop with an error
            if (this.Parameters == null || this.Parameters.Length == 0)
            {
                throw new CommandException("Pen command requires exactly 3 parameters (R, G, B).");
            }

            // If the user entered the values in one comma-separated string,
            // I split them into red, green, and blue
            if (this.Parameters.Length == 1 && this.Parameters[0] != null && this.Parameters[0].Contains(","))
            {
                string[] split = this.Parameters[0].Split(',');

                if (split.Length >= 3)
                {
                    _rExp = split[0].Trim();
                    _gExp = split[1].Trim();
                    _bExp = split[2].Trim();
                    return;
                }
            }
            else if (this.Parameters.Length >= 3)
            {
                // Otherwise I take the first three separate parameters
                _rExp = this.Parameters[0]?.Replace(",", "").Trim() ?? "0";
                _gExp = this.Parameters[1]?.Replace(",", "").Trim() ?? "0";
                _bExp = this.Parameters[2]?.Replace(",", "").Trim() ?? "0";
                return;
            }

            // If I still do not have three usable values, the syntax is invalid
            throw new CommandException("Pen command requires exactly 3 parameters (R, G, B).");
        }

        /// <summary>
        /// This method executes the pen command.
        /// I resolve the RGB values, keep them within the valid range,
        /// and then apply the colour to the canvas.
        /// </summary>
        public override void Execute()
        {
            // I only continue if this command is linked to my AppStoredProgram
            if (this.Program is AppStoredProgram appProg)
            {
                // I resolve each colour component so literals, variables, or expressions can all work
                int r = appProg.ResolveInt(_rExp);
                int g = appProg.ResolveInt(_gExp);
                int b = appProg.ResolveInt(_bExp);

                // I clamp the values to the valid RGB range so invalid values do not cause problems
                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));
                b = Math.Max(0, Math.Min(255, b));

                // Then I apply the colour to the canvas
                appProg._myCanvas.SetColour(r, g, b);
            }
        }
    }
}