using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// This test class checks my user-defined method commands.
    /// I use it to test MethodCommand, EndMethodCommand, and CallCommand
    /// to make sure methods are registered, skipped correctly, and executed when called.
    /// </summary>
    [TestClass]
    public class MethodCommandTests
    {
        /// <summary>
        /// This helper method creates a fresh AppStoredProgram with a test canvas.
        /// I use it so each test starts with a clean program state.
        /// </summary>
        /// <returns>A new AppStoredProgram instance for testing.</returns>
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        /// <summary>
        /// This helper method sets a private field on an object using reflection.
        /// I use it in my tests so I can inject values directly into command objects.
        /// </summary>
        /// <param name="obj">The object whose field I want to set.</param>
        /// <param name="fieldName">The name of the private field.</param>
        /// <param name="value">The value to assign.</param>
        private static void SetField(object obj, string fieldName, object value)
        {
            // I use reflection here to access private fields directly
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);

            // I make sure the field exists before setting it
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");

            // Then I assign the test value to the field
            f.SetValue(obj, value);
        }

        /// <summary>
        /// This test checks that when I define a method and call it once,
        /// the method body runs once.
        /// </summary>
        [TestMethod]
        public void Call_DefinedMethod_BodyExecutesOnce()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            // I define a method called addone
            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            // The method body increments counter
            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            // Then I call the method once
            var callCmd = new CallCommand();
            SetField(callCmd, "_methodName", "addone");
            prog.Add(callCmd);

            // Counter should increase by 1
            prog.Run();
            Assert.AreEqual("1", prog.GetVarValue("counter"));
        }

        /// <summary>
        /// This test checks that if I call the same method twice,
        /// the method body executes twice.
        /// </summary>
        [TestMethod]
        public void Call_MethodTwice_BodyExecutesTwice()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            // I define the method once
            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            // The method body increments counter
            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            // I call the method twice
            var call1 = new CallCommand();
            SetField(call1, "_methodName", "addone");
            prog.Add(call1);

            var call2 = new CallCommand();
            SetField(call2, "_methodName", "addone");
            prog.Add(call2);

            // Counter should increase twice
            prog.Run();
            Assert.AreEqual("2", prog.GetVarValue("counter"));
        }

        /// <summary>
        /// This test checks that calling a method that was never defined
        /// throws a CommandException.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Call_UndefinedMethod_ThrowsCommandException()
        {
            var prog = MakeProgram();

            // I attempt to call a method that does not exist
            var callCmd = new CallCommand();
            SetField(callCmd, "_methodName", "doesnotexist");
            prog.Add(callCmd);

            // This should throw an exception when the program runs
            prog.Run();
        }

        /// <summary>
        /// This test checks that a method definition on its own is skipped
        /// and does not execute unless it is explicitly called.
        /// </summary>
        [TestMethod]
        public void Method_DefinitionSkipped_WithoutCall()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            // I define a method
            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            // The method body would increment counter if it ran
            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            // Because there is no call, the method body should be skipped
            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("counter"));
        }
    }
}