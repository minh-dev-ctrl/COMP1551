namespace FestivalSystem.Controllers
{
    /// <summary>
    /// Result of an action (add, edit, delete...). The Controller returns this
    /// object instead of throwing errors, so the View only has to read
    /// Success and Message and show them to the user
    /// </summary>
    public class OperationResult
    {
        /// <summary>True if the action worked.</summary>
        public bool Success { get; }

        /// <summary>Text for the user (an error explanation or a success note).</summary>
        public string Message { get; }

        protected OperationResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static OperationResult Ok(string message = "") => new OperationResult(true, message);

        public static OperationResult Fail(string message) => new OperationResult(false, message);
    }

    /// <summary>
    /// Same as OperationResult, but it also carries data
    /// (for example the list of people that was loaded).
    /// </summary>
    public class OperationResult<T> : OperationResult
    {
        public T? Data { get; }

        private OperationResult(bool success, string message, T? data)
            : base(success, message)
        {
            Data = data;
        }

        public static OperationResult<T> Ok(T data, string message = "")
            => new OperationResult<T>(true, message, data);

        // 'new' hides the Fail method of the base class, because here Fail must return OperationResult<T>
        public static new OperationResult<T> Fail(string message)
            => new OperationResult<T>(false, message, default);
    }
}