using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    // This class implements setpencolour command which sets the pen colour using 3 integer parameters for r,g,b values
    public class SetPenColourCommand : CommandThreeParameters
    {
        public override void Execute()
        {
            base.Execute();

            if (Paramsint == null || Paramsint.Length < 3)
                throw new BOOSEException("Setpencolourcommand requires exactly 3 integers: r,g,b");

            this.Canvas.PenColour = new[] { Paramsint[0], Paramsint[1], Paramsint[2]};
        }
    }
}
