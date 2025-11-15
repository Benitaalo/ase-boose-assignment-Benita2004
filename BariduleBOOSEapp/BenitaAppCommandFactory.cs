using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    public class BenitaAppCommandFactory : CommandFactory
    {
        public override ICommand MakeCommand(string commandType)
        {

            // i made the command lowercase so that it helps me eliminate case sensitivity issues
            if (commandType == null) throw new ArgumentNullException(nameof(commandType));
            commandType = commandType.Trim().ToLowerInvariant();



            // i am just checking the command name and returning the right object
            // the default BOOSE commands i still want to allow
            if (commandType == ("moveto"))
                return new MoveTo();

            if (commandType == "drawto")
                return new DrawTo();


            //my custom commands
            if (commandType == "tri")
                return new TriCommand();           

            if (commandType == "circle") 
                return new Circle();

            if (commandType == "rect")
                return new Rect();

            if (commandType == "write")
                return new Write();

            //if it's still not recognised, fall back to BOOSE default handling
            return base.MakeCommand(commandType);
        }   
        
    }
}
