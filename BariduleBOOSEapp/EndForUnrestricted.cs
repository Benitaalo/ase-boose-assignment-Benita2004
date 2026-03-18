using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the end of a FOR loop block.
    /// Increments the loop variable by the step value, then jumps
    /// the program counter back to the matching ForUnrestricted so
    /// its condition is re-evaluated.
    /// </summary>
    public class EndForUnrestricted : Command, IAppCommand
    {
        private int _forIndex = -1;

        /// <summary>No parameters required.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Nothing to compile.</summary>
        public override void Compile() { }

        /// <summary>
        /// Increments the loop variable then jumps back to the matching for.
        /// </summary>
        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("EndForUnrestricted requires AppStoredProgram.");

            if (_forIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _forIndex = FindMatchingFor(myIndex - 1, prog.Commands);
            }

            // Find the for command so we can read its variable name and step
            var forCmd = (ForUnrestricted)prog.Commands[_forIndex];

            // Increment the loop variable by step
            int current = prog.ResolveInt(forCmd.VarName);
            int step    = prog.ResolveInt(forCmd.StepToken);
            prog.SetVar(forCmd.VarName, current + step);

            // Jump back to the for command — it will re-check the condition
            prog.Counter = _forIndex;
        }

        /// <summary>Scans backward to find the opening for for this endfor.</summary>
        private static int FindMatchingFor(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i >= 0; i--)
            {
                if (commands[i] is EndForUnrestricted) depth++;
                if (commands[i] is ForUnrestricted)    { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'for' found for 'endfor'.");
        }
    }
}
