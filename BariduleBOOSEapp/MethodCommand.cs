using BOOSE;
using System.Collections.Generic;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Defines a named method block in a BOOSE script.
    /// Syntax:
    ///   method methodName
    ///     ... body ...
    ///   endmethod
    /// </summary>
    public class MethodCommand : Command, IAppCommand
    {
        private string _methodName  = "";
        private int _endMethodIndex = -1;

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            _methodName = (ParameterList?.Trim() ?? "").ToLowerInvariant();
            if (_methodName.Length == 0)
                throw new CommandException("method requires a name,  e.g.: method drawSquare");
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this); if (prog == null)
                throw new CommandException("MethodCommand requires AppStoredProgram.");

            int myIndex = prog.Counter - 1;

            if (_endMethodIndex < 0)
                _endMethodIndex = FindMatchingEndMethod(myIndex + 1, prog.Commands);

            prog.RegisterMethod(_methodName, myIndex + 1);
            prog.Counter = _endMethodIndex + 1;
        }

        private static int FindMatchingEndMethod(int startIndex, IReadOnlyList<ICommand> commands)
        {
            int depth = 1;
            for (int i = startIndex; i < commands.Count; i++)
            {
                if (commands[i] is MethodCommand)    depth++;
                if (commands[i] is EndMethodCommand) { depth--; if (depth == 0) return i; }
            }
            throw new CommandException("No matching 'endmethod' found for 'method'.");
        }
    }
}
