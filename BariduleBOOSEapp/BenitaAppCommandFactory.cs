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
        /// <summary>
        /// Creates a command object for a parsed keyword.
        /// </summary>
        /// <param name="commandType"> The command name typed by the user</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">Throw when the command name is null</exception>
        public override ICommand MakeCommand(string commandType)
        {        

            // i made the command lowercase so that it helps me eliminate case sensitivity issues
            if (commandType == null) throw new ArgumentNullException(nameof(commandType));
            commandType = commandType.Trim().ToLowerInvariant();

            //movement
            if (commandType == ("moveto"))
                return new MoveTounrestricted();
            if (commandType == "drawto")
                return new DrawTo();
            //shapes
            if (commandType == "tri")
                return new Triunrestricted();            
            if (commandType == "circle") 
                return new Circleunrestricted();
            if (commandType == "rect")
                return new Rectunrestricted();          
            //colour
            if (commandType == "pen")
                return new SetPenColourCommand();
            if (commandType == "setcolour")
                return new SetPenColourCommand();
            //write
            if (commandType == "write")
                return new WriteTextCommand();
            //conditionals
            if (commandType == "int")
                return new IntUnrestricted();
            if (commandType == "real")
                return new RealUnrestricted();
            if (commandType == "bool")
                return new BoolUnrestricted();



            //if it's still not recognised, fall back to BOOSE default handling
            return base.MakeCommand(commandType);
        }   
        
    }
}
