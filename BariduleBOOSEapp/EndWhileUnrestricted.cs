using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Marks the end of a WHILE loop block.
    /// On execution it jumps the program counter back to the matching
    /// WhileUnrestricted so its condition is re-evaluated.
    /// </summary>
    public class EndWhileUnrestricted : Command, IAppCommand
    {
        private int _whileIndex = -1;

        /// <summary>No parameters required.</summary>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>Nothing to compile.</summary>
        public override void Compile() { }

        /// <summary>Jumps the program counter back to the matching while command.</summary>
        public override void Execute()
        {
            // Try both lookup methods — GetFor works for app, Program fallback works for tests
            AppStoredProgram prog = AppStoredProgram.GetFor(this)
                                 ?? this.Program as AppStoredProgram;
            if (prog == null)
                throw new CommandException("EndWhileUnrestricted requires AppStoredProgram.");

            if (_whileIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _whileIndex = FindMatchingWhile(myIndex - 1, prog.Commands);
            }

            // Jump back — Run()'s pre-increment means setting Counter = whileIndex
            // causes Commands[whileIndex] (the while) to execute next.
            prog.Counter = _whileIndex;
        }

        /// <summary>Scans backward to find the opening while. Handles nesting via depth.</summary>
        private static int FindMatchingWhile(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i >= 0; i--)
            {
                if (commands[i] is EndWhileUnrestricted) depth++;
                if (commands[i] is WhileUnrestricted) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'while' found for 'endwhile'.");
        }
    }
}