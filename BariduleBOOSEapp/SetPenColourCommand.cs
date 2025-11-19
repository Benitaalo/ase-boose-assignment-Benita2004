using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Command for <c>setpencolour</c> which sets the pen colour using 3 integer parameters for r,g,b values.
    /// </summary>
    /// <remarsk>
    /// Expects exactly three integer parameters: red, green, blue values (0-255).
    /// </remarsk>  
    public class SetPenColourCommand : CommandThreeParameters
    {
        /// <summary>
        /// Applies the pen colour to the canvas using the three integer parameters from <see cref="CommandThreeParameters.Paramsint"/>.
        /// </summary>
        /// <exception cref="BOOSEException"> Ensures user enters 3 integers</exception>
        public override void Execute()
        {
            base.Execute();

            if (Paramsint == null || Paramsint.Length < 3)
                throw new BOOSEException("Setpencolourcommand requires exactly 3 integers: r,g,b");

            this.Canvas.PenColour = new[] { Paramsint[0], Paramsint[1], Paramsint[2]};
        }
    }
}
