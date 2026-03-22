using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command handles while loops in my BOOSE program.
    /// I use it to repeatedly run a block of code while a condition remains true.
    /// </summary>
    public class WhileUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the condition text for the while loop.
        /// I also keep it internal so it can be accessed during testing if needed.
        /// </summary>
        internal string _conditionText = "";

        /// <summary>
        /// Stores the index of the matching endwhile command.
        /// </summary>
        private int _endWhileIndex = -1;

        /// <summary>
        /// I leave this empty because I handle parameter parsing myself in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the while command.
        /// I extract and store the condition text that will be evaluated during execution.
        /// </summary>
        public override void Compile()
        {
            // I first try to get the condition directly from the parameter list
            _conditionText = ParameterList?.Trim() ?? "";

            // If that is empty, I rebuild it from the Parameters array
            if (string.IsNullOrEmpty(_conditionText) && Parameters != null)
                _conditionText = string.Join(" ", Parameters);

            // A while loop must always have a condition
            if (_conditionText.Length == 0)
                throw new CommandException("while requires a condition,  e.g.: while count < 10");
        }

        /// <summary>
        /// This method executes the while command.
        /// I evaluate the condition and, if it is false, I jump to the command after the matching endwhile.
        /// </summary>
        public override void Execute()
        {
            // I try both lookup methods here.
            // GetFor works in the main app, while Program fallback helps in tests.
            AppStoredProgram prog = AppStoredProgram.GetFor(this)
                                 ?? this.Program as AppStoredProgram;

            if (prog == null)
                throw new CommandException("WhileUnrestricted requires AppStoredProgram.");

            // I rebuild the condition string if needed.
            // This also allows injected values to work properly during testing.
            string condStr = this.ParameterList;

            if (string.IsNullOrEmpty(condStr) && this.Parameters != null)
                condStr = string.Join(" ", this.Parameters);

            if (string.IsNullOrEmpty(condStr))
                condStr = _conditionText;

            // The first time this runs, I find and store the matching endwhile index
            if (_endWhileIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _endWhileIndex = FindMatchingEndWhile(myIndex + 1, prog.Commands);
            }

            // If the condition is false, I skip the loop body
            if (!prog.EvaluateCondition(condStr))
                prog.Counter = _endWhileIndex + 1;
        }

        /// <summary>
        /// This helper method searches forward to find the matching endwhile command.
        /// I use depth tracking so nested while loops are handled correctly.
        /// </summary>
        /// <param name="startIndex">The index to start searching from.</param>
        /// <param name="commands">The full list of commands in the program.</param>
        /// <returns>The index of the matching endwhile command.</returns>
        private static int FindMatchingEndWhile(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one while/endwhile block
            int depth = 1;

            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is WhileUnrestricted) depth++;
                if (commands[i] is EndWhileUnrestricted)
                {
                    depth--;

                    // When depth reaches 0, I have found the correct matching endwhile
                    if (depth == 0) return i;
                }
            }

            // If no matching endwhile is found, I throw an error
            throw new CommandException("No matching 'endwhile' found for 'while'.");
        }
    }
}