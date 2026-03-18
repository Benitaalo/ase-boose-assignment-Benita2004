using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for drawing commands.
    /// Sets our own private fields directly via reflection to avoid
    /// dependency on the BOOSE parser.
    /// </summary>
    [TestClass]
    public class DrawingCommandTests
    {
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(500, 500));

        private static void SetField(object obj, string fieldName, object value)
        {
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);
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
            prog.Add(cmd);
            cmd.Execute();
            // No exception = pass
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
        [ExpectedException(typeof(CommandException))]
        public void Circle_ZeroRadius_ThrowsCommandException()
        {
            var prog = MakeProgram();
            var cmd = new Circleunrestricted();
            SetField(cmd, "_radiusToken", "0");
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
    }
}