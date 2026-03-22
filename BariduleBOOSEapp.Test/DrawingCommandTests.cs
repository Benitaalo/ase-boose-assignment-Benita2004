using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// This test class checks my drawing commands.
    /// I set private fields directly using reflection so I can test each command on its own
    /// without depending on the full parser.
    /// </summary>
    [TestClass]
    public class DrawingCommandTests
    {
        /// <summary>
        /// This helper method creates a fresh program with a canvas for testing.
        /// I use it so each test starts with a clean setup.
        /// </summary>
        /// <returns>A new AppStoredProgram instance for testing.</returns>
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(500, 500));

        /// <summary>
        /// This helper method sets a private field on a command using reflection.
        /// I search both the current class and its base class so the tests are more reliable.
        /// </summary>
        /// <param name="obj">The object whose field I want to set.</param>
        /// <param name="fieldName">The name of the field to update.</param>
        /// <param name="value">The value to assign to the field.</param>
        private static void SetField(object obj, string fieldName, object value)
        {
            // I first search for the field on the current class
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            // If it is not found there, I also search the base class
            if (f == null && obj.GetType().BaseType != null)
            {
                f = obj.GetType().BaseType.GetField(fieldName,
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
            }

            // I make sure the field exists before trying to assign a value
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");

            // Then I set the field value directly
            f.SetValue(obj, value);
        }

        /// <summary>
        /// This test checks that moveto works with literal x and y coordinates.
        /// The test passes if the command executes without throwing an exception.
        /// </summary>
        [TestMethod]
        public void MoveTo_LiteralCoordinates_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new MoveTounrestricted();

            // I inject literal coordinate values directly into the command
            SetField(cmd, "_xToken", "100");
            SetField(cmd, "_yToken", "200");

            // Adding the command links it to the program
            prog.Add(cmd);

            // The test passes if no exception is thrown here
            cmd.Execute();
        }

        /// <summary>
        /// This test checks that moveto works when x and y are stored in variables.
        /// </summary>
        [TestMethod]
        public void MoveTo_VariableCoordinates_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("px", 75);
            prog.SetVar("py", 150);

            var cmd = new MoveTounrestricted();

            // I use variable names instead of direct numbers
            SetField(cmd, "_xToken", "px");
            SetField(cmd, "_yToken", "py");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that moveto works when the x value is an expression.
        /// </summary>
        [TestMethod]
        public void MoveTo_ExpressionInX_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("i", 3);

            var cmd = new MoveTounrestricted();

            // Here I use an expression for x and a literal value for y
            SetField(cmd, "_xToken", "i * 50");
            SetField(cmd, "_yToken", "100");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that circle works with a literal radius.
        /// </summary>
        [TestMethod]
        public void Circle_LiteralRadius_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new Circleunrestricted();

            // I set a direct radius value
            SetField(cmd, "_radiusToken", "50");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that circle works when the radius comes from a variable.
        /// </summary>
        [TestMethod]
        public void Circle_VariableRadius_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("r", 30);

            var cmd = new Circleunrestricted();

            // I set the radius using a variable name
            SetField(cmd, "_radiusToken", "r");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that circle throws an exception when the radius expression is invalid.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(StoredProgramException))]
        public void Circle_InvalidMath_ThrowsException()
        {
            var prog = MakeProgram();
            var cmd = new Circleunrestricted();

            // I use an invalid expression here so the test confirms the command fails correctly
            SetField(cmd, "_radiusToken", "invalid + 10");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that rect works with literal width and height values.
        /// </summary>
        [TestMethod]
        public void Rect_LiteralDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new Rectunrestricted();

            // I inject direct width and height values
            SetField(cmd, "_widthToken", "100");
            SetField(cmd, "_heightToken", "50");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that rect works when width and height come from variables.
        /// </summary>
        [TestMethod]
        public void Rect_VariableDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("w", 80);
            prog.SetVar("h", 40);

            var cmd = new Rectunrestricted();

            // I use variable names for the dimensions
            SetField(cmd, "_widthToken", "w");
            SetField(cmd, "_heightToken", "h");
            prog.Add(cmd);

            cmd.Execute();
        }

        /// <summary>
        /// This test checks that rect works when the dimensions are expressions.
        /// </summary>
        [TestMethod]
        public void Rect_ExpressionDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("size", 20);

            var cmd = new Rectunrestricted();

            // Here I test expression-based width and height values
            SetField(cmd, "_widthToken", "size * 2");
            SetField(cmd, "_heightToken", "size + 10");
            prog.Add(cmd);

            cmd.Execute();
        }
    }
}