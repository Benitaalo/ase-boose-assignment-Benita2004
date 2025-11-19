using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// TRI command with unrestricted width and height parameters.
    /// Reads two integer parameters: width and height and draws a triangle on the BenitaAppCanvas.
    /// </summary>
    public class Triunrestricted : CommandTwoParameters
    {
        /// <summary>
        /// Parse the two integer parameters for width and height, checking they are greater than 0 then draw the triangle on the canvas.
        /// </summary>
        /// <exception cref="BOOSEException">Thrown if width/height are less than 1 or if two integers were not given</exception>

        public override void Execute()
        {
            // Call base Execute to handle parameter parsing and validation
            base.Execute();
            // Get width and height from parameters
            int w = Paramsint[0];
            int h = Paramsint[1];
            // Validate width and height are greater than 0
            if (w < 1 || h < 1)
                throw new BOOSEException("Triangle width and height have to be greater than 0.");
            // Ensure we have exactly two parameters
            if (parameters == null || parameters.Length < 2)
                throw new BOOSEException("Triangle command requires exactly 2 integer parameters: width and height");
            // Draw the triangle on the canvas
            ((BenitaAppCanvas)Canvas).Tri(Paramsint[0], Paramsint[1]);
        }
    }
}
