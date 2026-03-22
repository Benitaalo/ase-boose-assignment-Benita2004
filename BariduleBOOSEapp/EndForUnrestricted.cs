using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command marks the end of a for loop.
    /// When it runs, I update the loop variable using the step value
    /// and then move execution back to the matching for command.
    /// </summary>
    public class EndForUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the index of the matching for command.
        /// I keep it so I do not need to search for it every time.
        /// </summary>
        private int _forIndex = -1;

        /// <summary>
        /// I leave this empty because this command does not take parameters directly.
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// No compile logic is needed for this command.
        /// </summary>
        public override void Compile() { }

        /// <summary>
        /// This method executes the endfor command.
        /// I find the matching for loop, update the loop variable,
        /// and then jump back to the for statement.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("EndForUnrestricted requires AppStoredProgram.");

            // The first time this runs, I find and store the matching for index
            if (_forIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _forIndex = FindMatchingFor(myIndex - 1, prog.Commands);
            }

            // I get the matching for command so I can access its loop details
            var forCmd = (ForUnrestricted)prog.Commands[_forIndex];

            // I read the current loop variable value
            int current = prog.ResolveInt(forCmd.VarName);

            // I read the step value, which can be positive or negative
            int step = prog.ResolveInt(forCmd.StepToken);

            // Here I update the loop variable by applying the step
            prog.SetVar(forCmd.VarName, current + step);

            // Then I jump back to the for command so the loop condition can be checked again
            prog.Counter = _forIndex;
        }

        /// <summary>
        /// This helper method searches backwards to find the matching for command.
        /// I also track nesting depth so nested for loops are handled correctly.
        /// </summary>
        /// <param name="startIndex">The index to start searching backwards from.</param>
        /// <param name="commands">The full list of commands in the program.</param>
        /// <returns>The index of the matching for command.</returns>
        private static int FindMatchingFor(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one for/endfor block
            int depth = 1;

            for (int i = startIndex; i >= 0; i--)
            {
                if (commands[i] is EndForUnrestricted) depth++;
                if (commands[i] is ForUnrestricted)
                {
                    depth--;

                    // When depth reaches 0, I have found the correct matching for
                    if (depth == 0) return i;
                }
            }

            // If no matching for is found, I throw an error
            throw new CommandException("No matching 'for' found for 'endfor'.");
        }
    }
}