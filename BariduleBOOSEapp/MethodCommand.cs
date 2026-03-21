using BOOSE;
using System;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    public class MethodCommand : Command, IAppCommand
    {
        private string _methodName = "";
        private int _endMethodIndex = -1;

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            string paramString = (this.ParameterList ?? "").Trim();
            string[] parts = paramString.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length >= 2 && (parts[0].ToLowerInvariant() == "int" || parts[0].ToLowerInvariant() == "real"))
            {
                _methodName = parts[1].ToLowerInvariant();
            }
            else if (parts.Length >= 1)
            {
                _methodName = parts[0].ToLowerInvariant();
            }

            if (_methodName.Length == 0)
                throw new CommandException("method requires a name, e.g.: method int drawSquare");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null) throw new CommandException("MethodCommand requires AppStoredProgram.");

            int myIndex = prog.Counter - 1;

            if (_endMethodIndex < 0)
                _endMethodIndex = FindMatchingEndMethod(myIndex + 1, prog.Commands);

            // CRITICAL FIX: Save the index of the definition line so CallCommand finds the variables
            prog.RegisterMethod(_methodName, myIndex);

            prog.Counter = _endMethodIndex + 1;
        }

        private static int FindMatchingEndMethod(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is MethodCommand) depth++;
                if (commands[i] is EndMethodCommand) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endmethod' found for 'method'.");
        }
    }
}