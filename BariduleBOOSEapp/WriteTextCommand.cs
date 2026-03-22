using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Upgraded Write Command.
    /// Evaluates math expressions inline (like 'length * width') before rendering.
    /// </summary>
    public class WriteTextCommand : Command, IAppCommand
    {
        private string _textExp;

        public override void CheckParameters(string[] parameterList) { }

        public override void Compile()
        {
            // Grab everything after the 'write' keyword
            _textExp = (this.ParameterList ?? "").Trim();

            if (string.IsNullOrEmpty(_textExp))
                throw new CommandException("write requires text or a math expression.");
        }

        public override void Execute()
        {
            if (this.Program is AppStoredProgram appProg)
            {
                string textToDraw;

                // 1. If it's a string literal like "Hello", strip the quotes
                if (_textExp.StartsWith("\"") && _textExp.EndsWith("\""))
                {
                    textToDraw = _textExp.Trim('"');
                }
                else
                {
                    // 2. THE BUG FIX: Ask  unrestricted engine to do the math
                   
                    try
                    {
                        textToDraw = appProg.EvaluateExpression(_textExp);
                    }
                    catch
                    {
                        // 3. Fallback to normal variable lookup if it wasn't math
                        textToDraw = appProg.GetVarValue(_textExp);
                    }
                }

                // 4. Draw the final calculated answer to the canvas
                appProg._myCanvas.WriteText(textToDraw);
            }
        }
    }
}