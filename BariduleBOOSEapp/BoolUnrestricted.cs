using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Declares or updates a boolean variable in a BOOSE script.
    /// Syntax:  bool name = true/false/expression
    /// </summary>
    public class BoolUnrestricted : Command, IAppCommand
    {
        private string _varName   = "";
        private string _valueText = "false";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string raw = ParameterList?.Trim() ?? "";
            int eqIndex = raw.IndexOf('=');
            if (eqIndex < 0)
                throw new CommandException("bool syntax:  bool name = value");

            _varName   = raw.Substring(0, eqIndex).Trim();
            _valueText = raw.Substring(eqIndex + 1).Trim();
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("BoolUnrestricted requires AppStoredProgram.");

            bool value;
            if (bool.TryParse(_valueText, out bool lit))
                value = lit;
            else
                value = prog.EvaluateCondition(_valueText);

            prog.SetVar(_varName, value);
        }
    }
}
