namespace FestivalSystem.Services
{
    /// <summary>
    /// Thrown when the user's data breaks a business rule
    /// (duplicate email, wrong weekly hours, wrong number of genres...).
    /// The Controller catches it and shows the message to the user.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}