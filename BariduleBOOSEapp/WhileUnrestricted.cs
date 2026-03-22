using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements an unrestricted WHILE loop for BOOSE scripts.
    /// Syntax:
    ///   while condition
    ///     ... body ...
    ///   endwhile
    /// </summary>
    public class WhileUnrestricted : Command, IAppCommand
    {
        internal string _conditionText = "";
        private int _endWhileIndex = -1;

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            _conditionText = ParameterList?.Trim() ?? "";
            if (string.IsNullOrEmpty(_conditionText) && Parameters != null)
                _conditionText = string.Join(" ", Parameters);
            if (_conditionText.Length == 0)
                throw new CommandException("while requires a condition,  e.g.: while count < 10");
        }

        public override void Execute()
        {
            // Try both lookup methods — GetFor works for app, Program fallback works for tests
            AppStoredProgram prog = AppStoredProgram.GetFor(this)
                                 ?? this.Program as AppStoredProgram;
            if (prog == null)
                throw new CommandException("WhileUnrestricted requires AppStoredProgram.");

            // Use injected _conditionText if ParameterList is empty (unit tests)
            string condStr = this.ParameterList;
            if (string.IsNullOrEmpty(condStr) && this.Parameters != null)
                condStr = string.Join(" ", this.Parameters);
            if (string.IsNullOrEmpty(condStr))
                condStr = _conditionText;

            if (_endWhileIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _endWhileIndex = FindMatchingEndWhile(myIndex + 1, prog.Commands);
            }

            if (!prog.EvaluateCondition(condStr))
                prog.Counter = _endWhileIndex + 1;
        }

        private static int FindMatchingEndWhile(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is WhileUnrestricted) depth++;
                if (commands[i] is EndWhileUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endwhile' found for 'while'.");
        }
    }
}