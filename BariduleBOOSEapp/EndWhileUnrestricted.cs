using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command marks the end of a while loop.
    /// When it executes, I move the program counter back to the matching while command
    /// so the loop condition can be checked again.
    /// </summary>
    public class EndWhileUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the index of the matching while command.
        /// I keep it once found so I do not need to search again every time.
        /// </summary>
        private int _whileIndex = -1;

        /// <summary>
        /// I leave this empty because this command does not take any parameters.
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// No compile logic is needed for this command.
        /// </summary>
        public override void Compile() { }

        /// <summary>
        /// This method executes the endwhile command.
        /// I find the matching while command and set the program counter back to it
        /// so the loop can continue correctly.
        /// </summary>
        public override void Execute()
        {
            // I try both lookup methods here.
            // GetFor works in the main app, while Program fallback helps during testing.
            AppStoredProgram prog = AppStoredProgram.GetFor(this)
                                 ?? this.Program as AppStoredProgram;

            if (prog == null)
                throw new CommandException("EndWhileUnrestricted requires AppStoredProgram.");

            // The first time this runs, I search backwards to find the matching while
            if (_whileIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _whileIndex = FindMatchingWhile(myIndex - 1, prog.Commands);
            }

            // I jump back to the matching while command
            // so its condition gets evaluated again on the next loop cycle
            prog.Counter = _whileIndex;
        }

        /// <summary>
        /// This helper method searches backwards to find the matching while command.
        /// I also use depth tracking so nested while loops are handled properly.
        /// </summary>
        /// <param name="startIndex">The index to start searching backwards from.</param>
        /// <param name="commands">The full list of commands in the program.</param>
        /// <returns>The index of the matching while command.</returns>
        private static int FindMatchingWhile(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one while/endwhile block
            int depth = 1;

            for (int i = startIndex; i >= 0; i--)
            {
                if (commands[i] is EndWhileUnrestricted) depth++;
                if (commands[i] is WhileUnrestricted)
                {
                    depth--;

                    // When depth reaches 0, I have found the correct matching while
                    if (depth == 0) return i;
                }
            }

            // If no matching while is found, I throw an error
            throw new CommandException("No matching 'while' found for 'endwhile'.");
        }
    }
}