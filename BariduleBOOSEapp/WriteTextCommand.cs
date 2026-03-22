using BOOSE;
using System;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// This command writes text onto the canvas.
    /// I allow it to display either plain text, a variable value, or the result of an expression.
    /// </summary>
    public class WriteTextCommand : Command, IAppCommand
    {
        /// <summary>
        /// Stores the text or expression entered after the write command.
        /// </summary>
        private string _textExp;

        /// <summary>
        /// I leave this empty because I handle parsing manually in Compile().
        /// </summary>
        /// <param name="parameterList">The parameter list passed into the command.</param>
        public override void CheckParameters(string[] parameterList) { }

        /// <summary>
        /// This method compiles the write command.
        /// I store everything after the write keyword so it can be evaluated later.
        /// </summary>
        public override void Compile()
        {
            // I take everything after the write keyword and trim extra spaces
            _textExp = (this.ParameterList ?? "").Trim();

            // The write command must contain something to display
            if (string.IsNullOrEmpty(_textExp))
                throw new CommandException("write requires text or a math expression.");
        }

        /// <summary>
        /// This method executes the write command.
        /// I decide whether the input is a string literal, an expression, or a variable value,
        /// then I draw the final result onto the canvas.
        /// </summary>
        public override void Execute()
        {
            // I only continue if the command is linked to my AppStoredProgram
            if (this.Program is AppStoredProgram appProg)
            {
                string textToDraw;

                // If the input is wrapped in quotes, I treat it as plain text
                if (_textExp.StartsWith("\"") && _textExp.EndsWith("\""))
                {
                    textToDraw = _textExp.Trim('"');
                }
                else
                {
                    // Otherwise I first try to evaluate it as an expression
                    try
                    {
                        textToDraw = appProg.EvaluateExpression(_textExp);
                    }
                    catch
                    {
                        // If that fails, I fall back to looking it up as a normal variable
                        textToDraw = appProg.GetVarValue(_textExp);
                    }
                }

                // Then I write the final result onto the canvas
                appProg._myCanvas.WriteText(textToDraw);
            }
        }
    }
}