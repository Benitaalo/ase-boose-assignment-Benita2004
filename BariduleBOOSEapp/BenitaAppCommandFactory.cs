using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BariduleBOOSEapp
{
    /// <summary>
    /// custom command factory for Benita application
    /// </summary>
    public class BenitaAppCommandFactory : CommandFactory
    {
        public override ICommand MakeCommand(string commandType)
        {        

            // i made the command lowercase so that it helps me eliminate case sensitivity issues
            if (commandType == null) throw new ArgumentNullException(nameof(commandType));
            commandType = commandType.Trim().ToLowerInvariant();



            // i am just checking the command name and ensuring it's returning the right object 
            
            if (commandType == ("moveto"))
                return new MoveTounrestricted();

            if (commandType == "drawto")
                return new DrawTo();

            if (commandType == "tri")
                return new Triunrestricted();  
            
            if (commandType == "circle") 
                return new Circleunrestricted();

            if (commandType == "rect")
                return new Rectunrestricted();

            if (commandType == "write")
                return new Write();

            if (commandType == "pen")
                return new SetPenColourCommand();

            if (commandType == "setcolour")
                return new SetPenColourCommand();

            if (commandType == "write")
                return new WriteTextCommand();



            //if it's still not recognised, fall back to BOOSE default handling
            return base.MakeCommand(commandType);
        }   
        
    }
}
