using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares or updates a real (double) variable in a BOOSE script.
    /// Syntax:  real name = value
    /// </summary>
    public class RealUnrestricted : Command, IAppCommand
    {
        private string _varName   = "";
        private string _valueText = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string raw = ParameterList?.Trim() ?? "";
            int eqIndex = raw.IndexOf('=');
            if (eqIndex < 0)
                throw new CommandException("real syntax:  real name = value");

            _varName   = raw.Substring(0, eqIndex).Trim();
            _valueText = raw.Substring(eqIndex + 1).Trim();
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("RealUnrestricted requires AppStoredProgram.");

            double value = prog.ResolveDouble(_valueText);
            prog.SetVar(_varName, value);
        }
    }
}
