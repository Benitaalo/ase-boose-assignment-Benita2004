using BOOSE;
using System.Collections.Generic;
using System.Diagnostics;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command marks the else branch of an if statement.
    /// If execution reaches this command naturally, it means the if condition was true,
    /// so I skip over the else block and jump to the matching endif.
    /// </summary>
    public class ElseUnrestricted : Command, IAppCommand
    {
        /// <summary>
        /// I leave this empty because this command does not take parameters.
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// No compile logic is needed for this command.
        /// </summary>
        public override void Compile() { }

        /// <summary>
        /// This method executes the else command.
        /// If execution gets here directly, I move the program counter forward
        /// to skip the else body and continue after the matching endif.
        /// </summary>
        public override void Execute()
        {
            // I use this.Program first because it should always be the exact StoredProgram
            // instance currently running this command.
            // I only fall back to GetFor if needed.
            AppStoredProgram appProg = this.Program as AppStoredProgram
                                   ?? AppStoredProgram.GetFor(this);

            if (appProg == null)
                throw new CommandException("ElseUnrestricted requires AppStoredProgram.");

            // I write debug output here so I can trace how the else branch is being handled
            Debug.WriteLine($"[ELSE-DEBUG] Hit Else. Counter={appProg.Counter}. Scanning for EndIf...");

            // I find the matching endif and jump the counter to that position
            int targetIndex = FindEndIf(appProg.Counter, appProg.Commands);

            Debug.WriteLine($"[ELSE-DEBUG] Jumping Counter to {targetIndex}.");
            appProg.Counter = targetIndex;
        }

        /// <summary>
        /// This helper method searches forward to find the matching endif command.
        /// I also track nested if statements so the correct endif is matched.
        /// </summary>
        /// <param name="startIndex">The index to start searching from.</param>
        /// <param name="commands">The full list of program commands.</param>
        /// <returns>The index to continue execution from after the matching endif.</returns>
        private int FindEndIf(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one if/else block
            int depth = 1;

            for (int i = startIndex; i < commands.Count; i++)
            {
                var cmd = commands[i];
                string typeName = cmd.GetType().Name.ToLower();

                // Here I identify nested if commands
                bool isIf = cmd is BOOSE.If || (typeName.Contains("if") && !typeName.Contains("endif"));

                // Here I identify the end of an if block
                bool isEnd = cmd is BOOSE.End || typeName.Contains("endif") || typeName == "end";

                if (isIf)
                    depth++;
                else if (isEnd)
                {
                    depth--;

                    // When depth returns to 0, I have found the matching endif
                    if (depth == 0)
                    {
                        Debug.WriteLine($"    -> EndIf at {i}, jumping to {i + 1}");
                        return i + 1;
                    }
                }
            }

            // If no matching endif is found, I return the end of the command list
            return commands.Count;
        }
    }
}