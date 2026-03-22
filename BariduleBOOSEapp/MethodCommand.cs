using BOOSE;
using System;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command handles method definitions in my BOOSE program.
    /// I use it to identify the method name, register where the method starts,
    /// and skip over the method body during normal execution until it is called.
    /// </summary>
    public class MethodCommand : Command, IAppCommand
    {
        /// <summary>
        /// Stores the name of the method being defined.
        /// </summary>
        private string _methodName = "";

        /// <summary>
        /// Stores the index of the matching endmethod command.
        /// </summary>
        private int _endMethodIndex = -1;

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the method definition.
        /// I extract the method name from the parameter list,
        /// whether or not a return type is included.
        /// </summary>
        public override void Compile()
        {
            // I get the raw parameter string and trim it first
            string paramString = (this.ParameterList ?? "").Trim();

            // Then I split it into parts using spaces and commas
            string[] parts = paramString.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            // If a return type is included, I take the next part as the method name
            if (parts.Length >= 2 && (parts[0].ToLowerInvariant() == "int" || parts[0].ToLowerInvariant() == "real"))
            {
                _methodName = parts[1].ToLowerInvariant();
            }
            else if (parts.Length >= 1)
            {
                // Otherwise I take the first part as the method name
                _methodName = parts[0].ToLowerInvariant();
            }

            // If no method name is found, I throw an error
            if (_methodName.Length == 0)
                throw new CommandException("method requires a name, e.g.: method int drawSquare");
        }

        /// <summary>
        /// This method executes the method definition.
        /// I register the method location and then skip over the method body
        /// so it does not run immediately during normal program flow.
        /// </summary>
        public override void Execute()
        {
            // I get the AppStoredProgram instance linked to this command
            var prog = AppStoredProgram.GetFor(this);

            if (prog == null)
                throw new CommandException("MethodCommand requires AppStoredProgram.");

            // I work out the index of this method definition
            int myIndex = prog.Counter - 1;

            // The first time this runs, I find the matching endmethod
            if (_endMethodIndex < 0)
                _endMethodIndex = FindMatchingEndMethod(myIndex + 1, prog.Commands);

            // I register the method using the definition line index
            // so CallCommand can find the method and its parameters correctly
            prog.RegisterMethod(_methodName, myIndex);

            // Then I skip over the method body until it is actually called
            prog.Counter = _endMethodIndex + 1;
        }

        /// <summary>
        /// This helper method searches forward to find the matching endmethod command.
        /// I use depth tracking so nested method definitions are handled correctly.
        /// </summary>
        /// <param name="startIndex">The index to start searching from.</param>
        /// <param name="commands">The full list of commands in the program.</param>
        /// <returns>The index of the matching endmethod command.</returns>
        private static int FindMatchingEndMethod(int startIndex, IReadOnlyList<ICommand> commands)
        {
            // I start at depth 1 because I am already inside one method/endmethod block
            int depth = 1;

            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is MethodCommand) depth++;
                if (commands[i] is EndMethodCommand)
                {
                    depth--;

                    // When depth reaches 0, I have found the correct matching endmethod
                    if (depth == 0) return i;
                }
            }

            // If no matching endmethod is found, I throw an error
            throw new CommandException("No matching 'endmethod' found for 'method'.");
        }
    }
}