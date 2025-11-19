using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// Command for <c>movetounrestricted x,y</c> which moves the pen to the specified coordinates without restrictions.
    /// </summary>
    /// <remarks>
    /// Expects exactly two integer parameters: x and y coordinates.
    /// </remarks>
    public class  MoveTounrestricted :CommandTwoParameters
    {
        /// <summary>
        /// Parses <c>x</c>, <c>y</c> coordinates and moves the pen to the specified location without restrictions.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            ((BenitaAppCanvas)Canvas).MoveTo(Paramsint[0], Paramsint[1]);
        }
    }
}
