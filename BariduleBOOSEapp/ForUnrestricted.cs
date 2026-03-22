using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command handles my unrestricted for loop.
    /// I use it to support loops with both positive and negative step values,
    /// so it can count upwards or downwards depending on the step entered.
    /// </summary>
    public class ForUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// Stores the loop variable name.
        /// </summary>
        private string _varName = "i";

        /// <summary>
        /// Stores the start value or expression for the loop.
        /// </summary>
        private string _startToken = "1";

        /// <summary>
        /// Stores the end value or expression for the loop.
        /// </summary>
        private string _endToken = "1";

        /// <summary>
        /// Stores the step value or expression for the loop.
        /// </summary>
        private string _stepToken = "1";

        /// <summary>
        /// Stores the index of the matching endfor command.
        /// </summary>
        private int _endForIndex = -1;

        /// <summary>
        /// I use this to track whether the loop variable has already been initialised.
        /// </summary>
        private bool _initialised = false;

        /// <summary>
        /// Exposes the loop variable name so related loop commands can access it.
        /// </summary>
        internal string VarName => _varName;

        /// <summary>
        /// Exposes the step token so related loop commands can access it.
        /// </summary>
        internal string StepToken => _stepToken;

        /// <summary>
        /// I leave this empty because I handle parameter parsing myself in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the for command.
        /// I split the parameter list and extract the loop variable,
        /// start value, end value, and optional step value.
        /// </summary>
        public override void Compile()
        {
            // I trim the parameter text first so extra spaces do not affect parsing
            string raw = ParameterList?.Trim() ?? "";

            // Then I split it into parts using spaces and tabs
            string[] parts = raw.Split(new char[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);

            // A valid for loop must contain enough parts for variable, start, and end values
            if (parts.Length < 5)
                throw new CommandException("for syntax:  for i = 1 to 10  or  for i = 1 to 10 step 2");

            // I store the loop variable name
            _varName = parts[0];

            // parts[1] should be "="
            _startToken = parts[2];

            // parts[3] should be "to"
            _endToken = parts[4];

            // If a step value is provided, I use it, otherwise I default to 1
            _stepToken = (parts.Length >= 7 && parts[5].ToLower() == "step") ? parts[6] : "1";
        }

        /// <summary>
        /// This method executes the for loop.
        /// I initialise the loop variable on the first run,
        /// check whether the loop should continue,
        /// and if it is finished I move execution past the matching endfor.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("ForUnrestricted requires AppStoredProgram.");

            // The first time this runs, I find and store the matching endfor index
            if (_endForIndex < 0)
            {
                int myIndex = prog.Counter - 1;
                _endForIndex = FindMatchingEndFor(myIndex + 1, prog.Commands);
            }

            // I only initialise the loop variable once at the start of the loop
            if (!_initialised)
            {
                prog.SetVar(_varName, prog.ResolveInt(_startToken));
                _initialised = true;
            }

            // I resolve the current loop value, the end value, and the step value
            int current = prog.ResolveInt(_varName);
            int end = prog.ResolveInt(_endToken);
            int step = prog.ResolveInt(_stepToken);

            // If the step is positive, the loop ends when current goes above end
            // If the step is negative, the loop ends when current goes below end
            bool done = step >= 0 ? current > end : current < end;

            if (done)
            {
                // I reset initialisation so the loop can work properly again if reused
                _initialised = false;

                // Then I jump execution to the command after the matching endfor
                prog.Counter = _endForIndex + 1;
            }
        }

        /// <summary>
        /// This helper method searches forward to find the matching endfor command.
        /// I use depth tracking so nested for loops are handled correctly.
        /// </summary>
        /// <param name="startIndex">The index to start searching from.</param>
        /// <param name="commands">The full list of commands in the program.</param>
        /// <returns>The index of the matching endfor command.</returns>
        private static int FindMatchingEndFor(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one for/endfor block
            int depth = 1;

            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is ForUnrestricted) depth++;
                if (commands[i] is EndForUnrestricted)
                {
                    depth--;

                    // When depth reaches 0, I have found the correct matching endfor
                    if (depth == 0) return i;
                }
            }

            // If no matching endfor is found, I throw an error
            throw new CommandException("No matching 'endfor' found for 'for'.");
        }
    }
}