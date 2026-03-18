namespace BariduleBOOSEapp
{
    /// <summary>
    /// Defines the contract for storing and resolving BOOSE variables.
    /// Implemented by AppStoredProgram.
    /// Having this as an interface means unit tests and other classes
    /// can depend on the abstraction rather than the concrete class.
    /// </summary>
    public interface IVariableStore
    {
        /// <summary>Returns true if a variable with the given name has been declared.</summary>
        /// <param name="name">Variable name (case-insensitive).</param>
        bool VariableExists(string name);

        /// <summary>Returns the current value of a variable as a string.</summary>
        /// <param name="name">Variable name.</param>
        string GetVarValue(string name);

        /// <summary>Creates or updates a variable with the given value.</summary>
        /// <param name="name">Variable name.</param>
        /// <param name="value">Value to store (int, double, bool, int[], double[]).</param>
        void SetVar(string name, object value);

        /// <summary>
        /// Resolves a token to an integer at runtime.
        /// Accepts: a plain integer literal, a variable name, or an expression.
        /// </summary>
        int ResolveInt(string token);

        /// <summary>
        /// Resolves a token to a double at runtime.
        /// Accepts: a plain double literal, a variable name, or an expression.
        /// </summary>
        double ResolveDouble(string token);

        /// <summary>Evaluates a condition expression and returns a bool result.</summary>
        bool EvaluateCondition(string conditionText);
    }
}