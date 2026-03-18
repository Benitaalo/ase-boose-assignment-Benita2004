using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares or updates an integer variable in a BOOSE script.
    ///
    /// Syntax:
    ///   int name          (declares with default value 0)
    ///   int name = value
    ///   int name = expression
    ///   int name = otherVariable
    ///
    /// Examples:
    ///   int count         → count = 0
    ///   int count = 42
    ///   int count = count + 1
    /// </summary>
    public class IntUnrestricted : Command, IAppCommand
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
                // No '=' — declaration only, default to 0
                // e.g. "int width"  →  raw = "width"
                _varName = raw.Trim();
                _valueText = "0";
            }
            else
            {
                _varName = raw.Substring(0, eqIndex).Trim();
                _valueText = raw.Substring(eqIndex + 1).Trim();
            }

            if (string.IsNullOrWhiteSpace(_varName))
                throw new CommandException("int variable name cannot be empty.");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("IntUnrestricted requires AppStoredProgram.");

            int value = prog.ResolveInt(_valueText);
            prog.SetVar(_varName, value);
        }
    }
}