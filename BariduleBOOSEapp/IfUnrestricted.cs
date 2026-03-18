using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Implements an IF conditional block for BOOSE scripts.
    /// Syntax:
    ///   if condition
    ///     ... body ...
    ///   endif
    ///
    ///   if condition
    ///     ...
    ///   else
    ///     ...
    ///   endif
    /// </summary>
    public class IfUnrestricted : Command, IAppCommand
    {
        private string _conditionText = "";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            _conditionText = ParameterList?.Trim() ?? "";
            if (_conditionText.Length == 0)
                throw new CommandException("if requires a condition,  e.g.: if count < 5");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("IfUnrestricted requires AppStoredProgram.");

            if (!prog.EvaluateCondition(_conditionText))
            {
                int myIndex = prog.Counter - 1;
                int jumpTo  = FindElseOrEndIf(myIndex + 1, prog.Commands);
                prog.Counter = jumpTo + 1;
            }
        }

        private static int FindElseOrEndIf(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is IfUnrestricted)    depth++;
                if (commands[i] is EndIfUnrestricted) { depth--; if (depth == 0) return i; }
                if (commands[i] is ElseUnrestricted && depth == 1) return i;
            }
            throw new CommandException("No matching 'endif' found for 'if'.");
        }
    }
}
