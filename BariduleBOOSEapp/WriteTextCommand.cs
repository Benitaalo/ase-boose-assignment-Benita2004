using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;


namespace BariduleBOOSEapp
{
    /// <summary>
    /// This handler implements the WRITE command for writing text on the BenitaAppCanvas at the given pen position.
    /// </summary>

    public class WriteTextCommand : CommandOneParameter
    {
        /// <summary>
        /// Text to write on the canvas(without quotes)
        /// </summary>
        private string textToWrite = string.Empty;

        /// <summary>
        /// This method expects exactly one parameter: the text to write, enclosed in double quotes.
        /// </summary>
        /// <param name="parameters"> Raw parser args:exactly one item required</param>
        /// <exception cref="BOOSEException">Thrown if missing or enclosed in double quotes.</exception>
        public override void CheckParameters(string[] parameters)
        {
           if (parameters == null || parameters.Length == 0)
               throw new BOOSEException("Write requires exactly the text in quotes.");

          var s = parameters[0].Trim();
            if (s.StartsWith("\"") && s.EndsWith("\"") && s.Length >= 2)
            {
                textToWrite = s.Substring(1, s.Length - 2);
            }
            else
            {
                throw new BOOSEException("Write parameter must be enclosed in double quotes.");
            }

        }

        /// <summary>
        /// Renders the text on BenitaAppCanvas and logs it to debug output.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Debug.WriteLine($"WRITE '{textToWrite}'"); // debug output)
            ((BenitaAppCanvas)Canvas).WriteText(textToWrite);
        }
        }
}
