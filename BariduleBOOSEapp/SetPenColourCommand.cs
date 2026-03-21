using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Upgraded Pen Command.
    /// Resolves both hardcoded numbers AND variable names (like 'red') 
    /// into actual RGB values before setting the canvas color.
    /// </summary>
    public class SetPenColourCommand : Command
    {
        private string _rExp, _gExp, _bExp;

        public override void CheckParameters(string[] parameterList)
        {
            // Validation is safely handled inside Compile to avoid BOOSE base-class restrictions
        }

        public override void Compile()
        {
            // 1. Force BOOSE to populate the 'this.Parameters' array.
            // We wrap it in a try-catch because the base library will throw an error 
            // when it sees a variable name like 'red'. We ignore the error and keep the array!
            try
            {
                base.Compile();
            }
            catch { }

            // 2. Safety Check: If BOOSE completely failed to make the array, stop gracefully.
            if (this.Parameters == null || this.Parameters.Length == 0)
            {
                throw new CommandException("Pen command requires exactly 3 parameters (R, G, B).");
            }

            // 3. Extract the parameters regardless of how the user typed them (with or without spaces)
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
                _rExp = this.Parameters[0]?.Replace(",", "").Trim() ?? "0";
                _gExp = this.Parameters[1]?.Replace(",", "").Trim() ?? "0";
                _bExp = this.Parameters[2]?.Replace(",", "").Trim() ?? "0";
                return;
            }

            throw new CommandException("Pen command requires exactly 3 parameters (R, G, B).");
        }

        public override void Execute()
        {
            if (this.Program is AppStoredProgram appProg)
            {
                // Magic happens here: ResolveInt will look at "_rExp".
                // If it is "255", it returns 255. 
                // If it is the variable "red", it looks inside your unrestricted memory and pulls out 255!
                int r = appProg.ResolveInt(_rExp);
                int g = appProg.ResolveInt(_gExp);
                int b = appProg.ResolveInt(_bExp);

                // Ensure RGB values stay within the valid 0-255 range to prevent crashes
                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));
                b = Math.Max(0, Math.Min(255, b));

                // Apply the exact color to your canvas
                appProg._myCanvas.SetColour(r, g, b);
            }
        }
    }
}