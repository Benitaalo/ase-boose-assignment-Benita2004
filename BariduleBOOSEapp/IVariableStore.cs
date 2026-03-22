namespace BariduleBOOSEapp
{
    /// <summary>
    /// This interface defines how variables are stored and resolved in my BOOSE program.
    /// It is implemented by AppStoredProgram so other classes can work with variables
    /// without depending directly on that class.
    /// </summary>
    public interface IVariableStore
    {
        /// <summary>
        /// I use this to check if a variable exists in the program.
        /// </summary>
        /// <param name="name">The variable name.</param>
        bool VariableExists(string name);

        /// <summary>
        /// I use this to get the value of a variable as a string.
        /// </summary>
        /// <param name="name">The variable name.</param>
        string GetVarValue(string name);

        /// <summary>
        /// I use this to create or update a variable with a new value.
        /// </summary>
        /// <param name="name">The variable name.</param>
        /// <param name="value">The value to store.</param>
        void SetVar(string name, object value);

        /// <summary>
        /// I use this to resolve a token into an integer at runtime.
        /// It can be a number, a variable, or an expression.
        /// </summary>
        int ResolveInt(string token);

        /// <summary>
        /// I use this to resolve a token into a double at runtime.
        /// It can be a number, a variable, or an expression.
        /// </summary>
        double ResolveDouble(string token);

        /// <summary>
        /// I use this to evaluate a condition and return a boolean result.
        /// </summary>
        bool EvaluateCondition(string conditionText);
    }
}