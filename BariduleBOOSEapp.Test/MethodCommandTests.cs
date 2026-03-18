using Microsoft.VisualStudio.TestTools.UnitTesting;
using BariduleBOOSEapp;
using BOOSE;
using System.Reflection;

namespace BariduleBOOSEappTests
{
    /// <summary>
    /// Unit tests for user-defined methods:
    /// MethodCommand, EndMethodCommand, CallCommand.
    /// </summary>
    [TestClass]
    public class MethodCommandTests
    {
        private static AppStoredProgram MakeProgram()
            => new AppStoredProgram(new BenitaAppCanvas(200, 200));

        private static void SetField(object obj, string fieldName, object value)
        {
            FieldInfo f = obj.GetType().GetField(fieldName,
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(f, $"Field '{fieldName}' not found on {obj.GetType().Name}");
            f.SetValue(obj, value);
        }

        [TestMethod]
        public void Call_DefinedMethod_BodyExecutesOnce()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            var callCmd = new CallCommand();
            SetField(callCmd, "_methodName", "addone");
            prog.Add(callCmd);

            prog.Run();
            Assert.AreEqual("1", prog.GetVarValue("counter"));
        }

        [TestMethod]
        public void Call_MethodTwice_BodyExecutesTwice()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            var call1 = new CallCommand();
            SetField(call1, "_methodName", "addone");
            prog.Add(call1);

            var call2 = new CallCommand();
            SetField(call2, "_methodName", "addone");
            prog.Add(call2);

            prog.Run();
            Assert.AreEqual("2", prog.GetVarValue("counter"));
        }

        [TestMethod]
        [ExpectedException(typeof(CommandException))]
        public void Call_UndefinedMethod_ThrowsCommandException()
        {
            var prog = MakeProgram();
            var callCmd = new CallCommand();
            SetField(callCmd, "_methodName", "doesnotexist");
            prog.Add(callCmd);
            prog.Run();
        }

        [TestMethod]
        public void Method_DefinitionSkipped_WithoutCall()
        {
            var prog = MakeProgram();
            prog.SetVar("counter", 0);

            var methodCmd = new MethodCommand();
            SetField(methodCmd, "_methodName", "addone");
            prog.Add(methodCmd);

            var body = new IntUnrestricted();
            SetField(body, "_varName", "counter");
            SetField(body, "_valueText", "counter + 1");
            prog.Add(body);

            prog.Add(new EndMethodCommand());

            prog.Run();
            Assert.AreEqual("0", prog.GetVarValue("counter"));
        }
    }
}