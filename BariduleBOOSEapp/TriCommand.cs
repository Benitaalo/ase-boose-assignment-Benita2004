using System;
using BOOSE;

namespace BariduleBOOSEapp
{
    //This class creates a command to draw a triangle on the BenitaAppCanvas
    public class TriCommand : CommandTwoParameters
    {
        public TriCommand() : base()
        {

        }

        public override void Execute()
        {
            base.Execute();

            // gets width and height from user input
            int width = Paramsint[0];
            int height = Paramsint[1];

           

            //draw the triangle using my custom canvas method
            ((BenitaAppCanvas)Canvas).Tri(width, height);
        }
    }
}