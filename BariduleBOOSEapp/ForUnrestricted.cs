using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements an unrestricted FOR loop for BOOSE scripts.
    /// Syntax:
    ///   for varName = start to end
    ///   for varName = start to end step stepValue
    /// </summary>
    public class ForUnrestricted : Command, IAppCommand
    {
        private string _varName    = "i";
        private string _startToken = "1";
        private string _endToken   = "1";
        private string _stepToken  = "1";

        private int  _endForIndex = -1;
        private bool _initialised = false;

        internal string VarName   => _varName;
        internal string StepToken => _stepToken;

        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Parses: varName = startVal to endVal [step stepVal]</summary>
        public override void Compile()
        {
            // ParameterList for "for i = 1 to 10" is "i = 1 to 10"
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[]{' ','\t'}, System.StringSplitOptions.RemoveEmptyEntries);

            // Minimum: i = 1 to 10  (5 tokens)
            if (parts.Length < 5)
                throw new CommandException("for syntax:  for i = 1 to 10  or  for i = 1 to 10 step 2");

            _varName    = parts[0];
            // parts[1] is "="
            _startToken = parts[2];
            // parts[3] is "to"
            _endToken   = parts[4];
            _stepToken  = (parts.Length >= 7 && parts[5].ToLower() == "step") ? parts[6] : "1";
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("ForUnrestricted requires AppStoredProgram.");

            if (_endForIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _endForIndex = FindMatchingEndFor(myIndex + 1, prog.Commands);
            }

            if (!_initialised)
            {
                prog.SetVar(_varName, prog.ResolveInt(_startToken));
                _initialised = true;
            }

            int current = prog.ResolveInt(_varName);
            int end     = prog.ResolveInt(_endToken);

            if (current > end)
            {
                _initialised = false;
                prog.Counter = _endForIndex + 1;
            }
        }

        private static int FindMatchingEndFor(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is ForUnrestricted)    depth++;
                if (commands[i] is EndForUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endfor' found for 'for'.");
        }
    }
}
