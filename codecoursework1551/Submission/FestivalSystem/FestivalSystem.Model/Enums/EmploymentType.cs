namespace FestivalSystem.Models
{
    /// <summary>
    /// Employment type of a crew member.
    /// Using an enum instead of a string prevents typing mistakes like "Fulltime".
    /// The names must match the values allowed by the CHECK constraint in the database.
    /// </summary>
    public enum EmploymentType
    {
        FullTime,
        PartTime
    }
}