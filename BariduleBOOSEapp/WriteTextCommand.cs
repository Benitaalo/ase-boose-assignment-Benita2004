using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;


namespace BariduleBOOSEapp
{
    public class WriteTextCommand : CommandOneParameter
    {
        private string textToWrite = string.Empty;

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

        public override void Execute()
        {
            base.Execute();
            Debug.WriteLine($"WRITE '{textToWrite}'"); // debug output)
            ((BenitaAppCanvas)Canvas).WriteText(textToWrite);
        }
        }
}
