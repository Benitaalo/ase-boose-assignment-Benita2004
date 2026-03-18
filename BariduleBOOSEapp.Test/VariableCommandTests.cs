using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for variable commands.
    /// Tests Execute() directly by setting our own private fields via reflection,
    /// bypassing the BOOSE parser dependency entirely.
    /// </summary>
    [TestClass]
    public class VariableCommandTests
    {
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        /// <summary>Sets a private field on our own command classes via reflection.</summary>
        private static void SetField(object obj, string fieldName, object value)
        {
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");
            f.SetValue(obj, value);
        }

        private static void Wire(Command cmd, AppStoredProgram prog)
            => prog.Add(cmd);

        // ── IntUnrestricted ───────────────────────────────────────────────────

        [TestMethod]
        public void IntUnrestricted_StoreLiteral_CorrectValue()
        {
            var prog = MakeProgram();
            var cmd = new IntUnrestricted();
            SetField(cmd, "_varName", "count");
            SetField(cmd, "_valueText", "42");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("42", prog.GetVarValue("count"));
        }

        [TestMethod]
        public void IntUnrestricted_UpdateWithExpression_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("count", 5);
            var cmd = new IntUnrestricted();
            SetField(cmd, "_varName", "count");
            SetField(cmd, "_valueText", "count + 3");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("8", prog.GetVarValue("count"));
        }

        [TestMethod]
        public void IntUnrestricted_InitFromVariable_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("source", 99);
            var cmd = new IntUnrestricted();
            SetField(cmd, "_varName", "dest");
            SetField(cmd, "_valueText", "source");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("99", prog.GetVarValue("dest"));
        }

        // ── RealUnrestricted ──────────────────────────────────────────────────

        [TestMethod]
        public void RealUnrestricted_StoreLiteral_CorrectValue()
        {
            var prog = MakeProgram();
            var cmd = new RealUnrestricted();
            SetField(cmd, "_varName", "speed");
            SetField(cmd, "_valueText", "3.14");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("3.14", prog.GetVarValue("speed"));
        }

        [TestMethod]
        public void RealUnrestricted_UpdateWithExpression_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("speed", 2.5);
            var cmd = new RealUnrestricted();
            SetField(cmd, "_varName", "speed");
            SetField(cmd, "_valueText", "speed + 0.5");
            Wire(cmd, prog);
            cmd.Execute();
            double actual = double.Parse(prog.GetVarValue("speed"));
            Assert.AreEqual(3.0, actual, 0.0001);
        }

        // ── BoolUnrestricted ──────────────────────────────────────────────────

        [TestMethod]
        public void BoolUnrestricted_StoreTrueLiteral_IsTrue()
        {
            var prog = MakeProgram();
            var cmd = new BoolUnrestricted();
            SetField(cmd, "_varName", "flag");
            SetField(cmd, "_valueText", "true");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("True", prog.GetVarValue("flag"));
        }

        [TestMethod]
        public void BoolUnrestricted_StoreFalseLiteral_IsFalse()
        {
            var prog = MakeProgram();
            var cmd = new BoolUnrestricted();
            SetField(cmd, "_varName", "flag");
            SetField(cmd, "_valueText", "false");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("False", prog.GetVarValue("flag"));
        }

        [TestMethod]
        public void BoolUnrestricted_ConditionExpression_EvaluatesCorrectly()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);
            var cmd = new BoolUnrestricted();
            SetField(cmd, "_varName", "result");
            SetField(cmd, "_valueText", "x < 10");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.AreEqual("True", prog.GetVarValue("result"));
        }

        // ── ArrayUnrestricted ─────────────────────────────────────────────────

        [TestMethod]
        public void ArrayUnrestricted_IntArray_CreatesCorrectly()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();
            SetField(cmd, "_arrayType", "int");
            SetField(cmd, "_arrayName", "scores");
            SetField(cmd, "_sizeToken", "5");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.IsTrue(prog.VariableExists("scores"));
        }

        [TestMethod]
        public void ArrayUnrestricted_RealArray_CreatesCorrectly()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();
            SetField(cmd, "_arrayType", "real");
            SetField(cmd, "_arrayName", "temps");
            SetField(cmd, "_sizeToken", "3");
            Wire(cmd, prog);
            cmd.Execute();
            Assert.IsTrue(prog.VariableExists("temps"));
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void ArrayUnrestricted_InvalidType_ThrowsCommandException()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();
            SetField(cmd, "_arrayType", "string");
            SetField(cmd, "_arrayName", "names");
            SetField(cmd, "_sizeToken", "3");
            Wire(cmd, prog);
            cmd.Execute();
        }
    }
}