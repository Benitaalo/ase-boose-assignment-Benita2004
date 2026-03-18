using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Writes text, a variable value, or an expression result onto the canvas.
    ///
    /// Syntax:
    ///   write "hello"          (plain string)
    ///   write variableName     (variable value)
    ///   write length * width   (expression)
    ///
    /// Examples:
    ///   write "Hello World"
    ///   write count
    ///   write length * width
    /// </summary>
    public class WriteTextCommand : Command, IAppCommand
    {
        private string _content = "";

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            _content = ParameterList?.Trim() ?? "";
        }

        public override void Execute()
        {
            var prog = AppStoredProgram.GetFor(this);
            if (prog == null)
                throw new CommandException("WriteTextCommand requires AppStoredProgram.");

            string output;

            if (_content.StartsWith("\"") && _content.EndsWith("\""))
            {
                // Quoted string — strip the quotes
                output = _content.Substring(1, _content.Length - 2);
            }
            else if (prog.VariableExists(_content))
            {
                // Plain variable name
                output = prog.GetVarValue(_content);
            }
            else if (prog.IsExpression(_content))
            {
                // Expression like length * width
                output = prog.EvaluateExpression(_content);
            }
            else
            {
                // Just output whatever was typed
                output = _content;
            }

            if (prog._myCanvas is BenitaAppCanvas bCanvas)
                bCanvas.WriteText(output);
        }
    }
}