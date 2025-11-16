using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    // This class implements move to command without restrictions
    public class  MoveTounrestricted :CommandTwoParameters
    {
        public override void Execute()
        {
            base.Execute();
            ((BenitaAppCanvas)Canvas).MoveTo(Paramsint[0], Paramsint[1]);
        }
    }
}
