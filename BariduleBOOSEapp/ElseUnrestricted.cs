using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the ELSE branch of an IF block.
    ///
    /// If execution reaches this command it means the IF condition was TRUE
    /// and the true-branch has just finished running.
    /// ElseUnrestricted therefore jumps Counter past the matching endif
    /// so the false-branch (else body) is skipped.
    /// </summary>
    public class ElseUnrestricted : Command, IAppCommand
    {
        private int _endIfIndex = -1;

        /// <summary>No parameters required.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Nothing to compile.</summary>
        public override void Compile() { }

        /// <summary>
        /// Skips the else body by jumping Counter past the matching endif.
        /// </summary>
        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("ElseUnrestricted requires AppStoredProgram.");

            if (_endIfIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _endIfIndex = FindMatchingEndIf(myIndex + 1, prog.Commands);
            }

            // Jump past the endif
            prog.Counter = _endIfIndex + 1;
        }

        /// <summary>
        /// Scans forward from startIndex to find the endif that closes this else.
        /// Handles nesting by tracking depth.
        /// </summary>
        private static int FindMatchingEndIf(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is IfUnrestricted)    depth++;
                if (commands[i] is EndIfUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endif' found for 'else'.");
        }
    }
}
