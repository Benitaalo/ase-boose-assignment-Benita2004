using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements an unrestricted FOR loop supporting positive AND negative steps.
    ///
    /// Syntax:
    ///   for varName = start to end
    ///   for varName = start to end step stepValue
    ///
    /// Examples:
    ///   for count = 1 to 20 step 2     (counts up)
    ///   for count = 20 to 1 step -2    (counts down)
    /// </summary>
    public class ForUnrestricted : Command, IAppCommand
    {
        private string _varName = "i";
        private string _startToken = "1";
        private string _endToken = "1";
        private string _stepToken = "1";

        private int _endForIndex = -1;
        private bool _initialised = false;

        internal string VarName => _varName;
        internal string StepToken => _stepToken;

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            // ParameterList: "count = 1 to 20 step 2"
            string raw = ParameterList?.Trim() ?? "";
            string[] parts = raw.Split(new char[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 5)
                throw new CommandException("for syntax:  for i = 1 to 10  or  for i = 1 to 10 step 2");

            _varName = parts[0];
            // parts[1] == "="
            _startToken = parts[2];
            // parts[3] == "to"
            _endToken = parts[4];
            _stepToken = (parts.Length >= 7 && parts[5].ToLower() == "step") ? parts[6] : "1";
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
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
            int end = prog.ResolveInt(_endToken);
            int step = prog.ResolveInt(_stepToken);

            // For positive step: exit when current > end
            // For negative step: exit when current < end
            bool done = step >= 0 ? current > end : current < end;

            if (done)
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
                if (commands[i] is ForUnrestricted) depth++;
                if (commands[i] is EndForUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endfor' found for 'for'.");
        }
    }
}