using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the end of a FOR loop. Increments (or decrements) the loop variable
    /// by the step value, then jumps back to the matching for.
    /// </summary>
    public class EndForUnrestricted : Command, IAppCommand
    {
        private int _forIndex = -1;

        public override void CheckParameters(string[] parameterList) { }
        public override void Compile() { }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("EndForUnrestricted requires AppStoredProgram.");

            if (_forIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _forIndex = FindMatchingFor(myIndex - 1, prog.Commands);
            }

            var forCmd = (ForUnrestricted)prog.Commands[_forIndex];

            int current = prog.ResolveInt(forCmd.VarName);
            int step = prog.ResolveInt(forCmd.StepToken);

            // Apply step (works for both positive and negative)
            prog.SetVar(forCmd.VarName, current + step);

            prog.Counter = _forIndex;
        }

        private static int FindMatchingFor(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i >= 0; i--)
            {
                if (commands[i] is EndForUnrestricted) depth++;
                if (commands[i] is ForUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'for' found for 'endfor'.");
        }
    }
}