using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares or updates a real (double) variable in a BOOSE script.
    ///
    /// Syntax:
    ///   real name              (declares with default value 0.0)
    ///   real name = value
    ///   real name = expression
    ///
    /// Examples:
    ///   real another           → another = 0.0
    ///   real speed = 12.5
    ///   real circ = 2 * pi * radius
    /// </summary>
    public class RealUnrestricted : Command, IAppCommand
    {
        private string _varName = "";
        private string _valueText = "0";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string raw = ParameterList?.Trim() ?? "";

            int eqIndex = raw.IndexOf('=');

            if (eqIndex < 0)
            {
                // No '=' — declaration only, default to 0.0
                _varName = raw.Trim();
                _valueText = "0";
            }
            else
            {
                _varName = raw.Substring(0, eqIndex).Trim();
                _valueText = raw.Substring(eqIndex + 1).Trim();
            }

            if (string.IsNullOrWhiteSpace(_varName))
                throw new CommandException("real variable name cannot be empty.");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("RealUnrestricted requires AppStoredProgram.");

            double value = prog.ResolveDouble(_valueText);
            prog.SetVar(_varName, value);
        }
    }
}