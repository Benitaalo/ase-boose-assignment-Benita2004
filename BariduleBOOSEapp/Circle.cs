using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    public class Circle : CommandOneParameter 
    {
        private int radius; // radius of the circle



        public Circle() : base()
        {
        }

        public Circle(Canvas c, int radius) : base(c) // constructor with canvas and radius
        {
            this.radius = radius;
        }
       
        public override void Execute()
        {
            base.Execute();
            if (IsDouble)
                throw new CanvasException("Circle command requires an integer parameter for radius.");
            radius = Paramsint[0];

            if (radius < 1)
                throw new CanvasException("Circle radius has to be greater than 0.");
            ((BenitaAppCanvas)Canvas).Circle(radius, false); // draw circle on the canvas
        }
    }
    
}
