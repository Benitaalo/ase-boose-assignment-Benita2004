using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Command for <c>rect w,h</c> draws a rectangle on the BenitaAppCanvas with given width and height.
    /// </summary>
    /// <remarks>
    /// Unrestricted (allows any integre vales for width and height no 150 cap).
    /// Also checks width and height are positive integers greater.
    /// </remarks>

    public class Rectunrestricted : CommandTwoParameters
    {
        /// <summary>
        /// Parses <c>rect w,h</c> command parameters, checks they are integers and draws rectangle on canvas.
        /// </summary>
        /// <exception cref="BOOSEException">Thrown if there are not two integers or if user enters any dimension less than 1</exception>
        public override void Execute()
        {
            base.Execute();
            int w = Paramsint[0];
            int h = Paramsint[1];
             if (w < 1 || h < 1)
                throw new BOOSEException("Rectangle width and height have to be greater than 0.");

             if (parameters == null || parameters.Length < 2)
                throw new BOOSEException("Rectangle command requires exactly 2 integer parameters: width and height");

            ((BenitaAppCanvas)Canvas).Rect(Paramsint[0], Paramsint[1]);
        }
    }
}
