using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for drawing commands.
    /// Sets private fields directly via reflection to isolate command logic 
    /// from the complexity of the full parser.
    /// </summary>
    [TestClass]
    public class DrawingCommandTests
    {
        /// <summary>
        /// Helper to create a fresh program with a mock canvas.
        /// </summary>
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(500, 500));

        /// <summary>
        /// Robust helper to set private fields on our command classes.
        /// Searches both the current class and base classes to find the field.
        /// </summary>
        private static void SetField(object obj, string fieldName, object value)
        {
            // Search current class
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            // Search base classes if not found
            if (f == null && obj.GetType().BaseType != null)
            {
                f = obj.GetType().BaseType.GetField(fieldName,
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
            }

            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");
            f.SetValue(obj, value);
        }

        // ── MoveTounrestricted ────────────────────────────────────────────────

        [TestMethod]
        public void MoveTo_LiteralCoordinates_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new MoveTounrestricted();
            SetField(cmd, "_xToken", "100");
            SetField(cmd, "_yToken", "200");
            prog.Add(cmd); // Registering links the program to the command

            cmd.Execute();
            // Pass if no exception thrown
        }

        [TestMethod]
        public void MoveTo_VariableCoordinates_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("px", 75);
            prog.SetVar("py", 150);

            var cmd = new MoveTounrestricted();
            SetField(cmd, "_xToken", "px");
            SetField(cmd, "_yToken", "py");
            prog.Add(cmd);

            cmd.Execute();
        }

        [TestMethod]
        public void MoveTo_ExpressionInX_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("i", 3);

            var cmd = new MoveTounrestricted();
            SetField(cmd, "_xToken", "i * 50");
            SetField(cmd, "_yToken", "100");
            prog.Add(cmd);

            cmd.Execute();
        }

        // ── Circleunrestricted ────────────────────────────────────────────────

        [TestMethod]
        public void Circle_LiteralRadius_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new Circleunrestricted();
            SetField(cmd, "_radiusToken", "50");
            prog.Add(cmd);

            cmd.Execute();
        }

        [TestMethod]
        public void Circle_VariableRadius_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("r", 30);

            var cmd = new Circleunrestricted();
            SetField(cmd, "_radiusToken", "r");
            prog.Add(cmd);

            cmd.Execute();
        }

        [TestMethod]
        [ExpectedException(typeof(StoredProgramException))] // Unrestricted ResolveInt throws this for invalid math
        public void Circle_InvalidMath_ThrowsException()
        {
            var prog = MakeProgram();
            var cmd = new Circleunrestricted();
            SetField(cmd, "_radiusToken", "invalid + 10");
            prog.Add(cmd);

            cmd.Execute();
        }

        // ── Rectunrestricted ──────────────────────────────────────────────────

        [TestMethod]
        public void Rect_LiteralDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            var cmd = new Rectunrestricted();
            SetField(cmd, "_widthToken", "100");
            SetField(cmd, "_heightToken", "50");
            prog.Add(cmd);

            cmd.Execute();
        }

        [TestMethod]
        public void Rect_VariableDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("w", 80);
            prog.SetVar("h", 40);

            var cmd = new Rectunrestricted();
            SetField(cmd, "_widthToken", "w");
            SetField(cmd, "_heightToken", "h");
            prog.Add(cmd);

            cmd.Execute();
        }

        [TestMethod]
        public void Rect_ExpressionDimensions_ExecutesWithoutError()
        {
            var prog = MakeProgram();
            prog.SetVar("size", 20);

            var cmd = new Rectunrestricted();
            SetField(cmd, "_widthToken", "size * 2");
            SetField(cmd, "_heightToken", "size + 10");
            prog.Add(cmd);

            cmd.Execute();
        }
    }
}