using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    // This class implements rect command without restrictions on size while also checking that width and height are greater than 0, and exactly 2 integer parameters are provided
    
    public class Rectunrestricted : CommandTwoParameters
    {
        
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
