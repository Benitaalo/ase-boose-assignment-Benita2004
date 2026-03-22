using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// This test class checks my variable-related commands.
    /// I test Execute() directly by setting private fields through reflection
    /// so the command logic can be tested without depending on the full BOOSE parser.
    /// </summary>
    [TestClass]
    public class VariableCommandTests
    {
        /// <summary>
        /// This helper method creates a fresh AppStoredProgram with a test canvas.
        /// I use it so each test starts with a clean program state.
        /// </summary>
        /// <returns>A new AppStoredProgram instance for testing.</returns>
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        /// <summary>
        /// This helper method sets a private field on one of my command classes using reflection.
        /// </summary>
        /// <param name="obj">The object whose field I want to update.</param>
        /// <param name="fieldName">The name of the private field.</param>
        /// <param name="value">The value to assign.</param>
        private static void SetField(object obj, string fieldName, object value)
        {
            // I use reflection here to access the private field directly
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);

            // I check that the field exists before trying to set it
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");

            // Then I assign the test value to the field
            f.SetValue(obj, value);
        }

        /// <summary>
        /// This helper method links a command to the program by adding it.
        /// I use this so the command has access to the correct stored program during execution.
        /// </summary>
        /// <param name="cmd">The command to wire to the program.</param>
        /// <param name="prog">The program the command belongs to.</param>
        private static void Wire(Command cmd, AppStoredProgram prog)
            => prog.Add(cmd);

        /// <summary>
        /// This test checks that IntUnrestricted stores a literal integer correctly.
        /// </summary>
        [TestMethod]
        public void IntUnrestricted_StoreLiteral_CorrectValue()
        {
            var prog = MakeProgram();
            var cmd = new IntUnrestricted();

            // I set the variable name and a literal integer value
            SetField(cmd, "_varName", "count");
            SetField(cmd, "_valueText", "42");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.AreEqual("42", prog.GetVarValue("count"));
        }

        /// <summary>
        /// This test checks that IntUnrestricted can update a variable using an expression.
        /// </summary>
        [TestMethod]
        public void IntUnrestricted_UpdateWithExpression_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("count", 5);

            var cmd = new IntUnrestricted();

            // I update count using an expression based on its current value
            SetField(cmd, "_varName", "count");
            SetField(cmd, "_valueText", "count + 3");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.AreEqual("8", prog.GetVarValue("count"));
        }

        /// <summary>
        /// This test checks that IntUnrestricted can initialise a variable from another variable.
        /// </summary>
        [TestMethod]
        public void IntUnrestricted_InitFromVariable_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("source", 99);

            var cmd = new IntUnrestricted();

            // I assign the value of source into dest
            SetField(cmd, "_varName", "dest");
            SetField(cmd, "_valueText", "source");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.AreEqual("99", prog.GetVarValue("dest"));
        }

        /// <summary>
        /// This test checks that RealUnrestricted stores a literal double value correctly.
        /// </summary>
        [TestMethod]
        public void RealUnrestricted_StoreLiteral_CorrectValue()
        {
            var prog = MakeProgram();
            var cmd = new RealUnrestricted();

            // I set a literal real value
            SetField(cmd, "_varName", "speed");
            SetField(cmd, "_valueText", "3.14");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.AreEqual("3.14", prog.GetVarValue("speed"));
        }

        /// <summary>
        /// This test checks that RealUnrestricted can update a value using an expression.
        /// </summary>
        [TestMethod]
        public void RealUnrestricted_UpdateWithExpression_CorrectValue()
        {
            var prog = MakeProgram();
            prog.SetVar("speed", 2.5);

            var cmd = new RealUnrestricted();

            // I increase speed by 0.5 using an expression
            SetField(cmd, "_varName", "speed");
            SetField(cmd, "_valueText", "speed + 0.5");
            Wire(cmd, prog);

            cmd.Execute();

            double actual = double.Parse(prog.GetVarValue("speed"));
            Assert.AreEqual(3.0, actual, 0.0001);
        }

        /// <summary>
        /// This test checks that BoolUnrestricted stores a true literal correctly.
        /// </summary>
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

        /// <summary>
        /// This test checks that BoolUnrestricted stores a false literal correctly.
        /// </summary>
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

        /// <summary>
        /// This test checks that BoolUnrestricted can evaluate a condition expression correctly.
        /// </summary>
        [TestMethod]
        public void BoolUnrestricted_ConditionExpression_EvaluatesCorrectly()
        {
            var prog = MakeProgram();
            prog.SetVar("x", 3);

            var cmd = new BoolUnrestricted();

            // I use a condition expression rather than a direct true/false literal
            SetField(cmd, "_varName", "result");
            SetField(cmd, "_valueText", "x < 10");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.AreEqual("True", prog.GetVarValue("result"));
        }

        /// <summary>
        /// This test checks that ArrayUnrestricted creates an integer array successfully.
        /// </summary>
        [TestMethod]
        public void ArrayUnrestricted_IntArray_CreatesCorrectly()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();

            // I set up an int array with the name scores
            SetField(cmd, "_arrayType", "int");
            SetField(cmd, "_arrayName", "scores");
            SetField(cmd, "_sizeToken", "5");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.IsTrue(prog.VariableExists("scores"));
        }

        /// <summary>
        /// This test checks that ArrayUnrestricted creates a real array successfully.
        /// </summary>
        [TestMethod]
        public void ArrayUnrestricted_RealArray_CreatesCorrectly()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();

            // I set up a real array with the name temps
            SetField(cmd, "_arrayType", "real");
            SetField(cmd, "_arrayName", "temps");
            SetField(cmd, "_sizeToken", "3");
            Wire(cmd, prog);

            cmd.Execute();

            Assert.IsTrue(prog.VariableExists("temps"));
        }

        /// <summary>
        /// This test checks that ArrayUnrestricted throws an exception for an invalid array type.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void ArrayUnrestricted_InvalidType_ThrowsCommandException()
        {
            var prog = MakeProgram();
            var cmd = new ArrayUnrestricted();

            // I deliberately use an unsupported type to confirm the command fails correctly
            SetField(cmd, "_arrayType", "string");
            SetField(cmd, "_arrayName", "names");
            SetField(cmd, "_sizeToken", "3");
            Wire(cmd, prog);

            cmd.Execute();
        }
    }
}