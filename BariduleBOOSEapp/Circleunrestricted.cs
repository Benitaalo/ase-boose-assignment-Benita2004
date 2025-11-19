using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
 {
///<summary>
/// Command for <c>circleunrestricted r</c> which draws a circle on the BenitaAppCanvas with no restriction on radius.
///</summary>
///<remarks>
///Expects exactly one integer parameter: radius.
///outlines circle at current pen position.
///</remarks>

    public class Circleunrestricted : CommandOneParameter
    {
        /// <summary>
        /// Validates parameters and executes the circleunrestricted command.
        /// </summary>
        /// <param name="parameterList">One item: the radius as text</param>
        /// <exception cref="BOOSEException">Thrown if more than on parameter is supplied, if the value is not an integer or if the parsed radius is less than 1</exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameters == null || parameters.Length > 1)
                throw new BOOSEException("Circleunrestricted command requires exactly 1 integer parameter: radius");

            if (!int.TryParse(parameterList[0], out int radius))
                throw new BOOSEException("Circleunrestricted command requires an integer parameter for radius.");

            if (radius < 1)
                throw new BOOSEException("Circle radius has to be greater than 0.");

            // executes the command by drawing the circle using the validated radius
            base.Execute();
            ((BenitaAppCanvas)Canvas).Circle(Paramsint[0]);
        }

    }
}