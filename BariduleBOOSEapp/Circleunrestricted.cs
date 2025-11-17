using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    // This class implements circle command without restrictions on radius while also checking that radius is greater than 0, and exactly 1 integer parameter is provided
    public class Circleunrestricted : CommandOneParameter
    {
        public override void CheckParameters(string[] parameterList)
        {
            if (parameters == null || parameters.Length > 1)
                throw new BOOSEException("Circleunrestricted command requires exactly 1 integer parameter: radius");

            if (!int.TryParse(parameterList[0], out int radius))
                throw new BOOSEException("Circleunrestricted command requires an integer parameter for radius.");

            if (radius < 1)
                throw new BOOSEException("Circle radius has to be greater than 0.");


            base.Execute();
            ((BenitaAppCanvas)Canvas).Circle(Paramsint[0]);
        }

    }
}