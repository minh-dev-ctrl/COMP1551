namespace FestivalSystem.Models
{
    /// <summary>
    /// A crew member (stage, sound, lighting, security, volunteers).
    /// </summary>
    // Inheritance: a Crew IS-A Person, so it already has Name, Telephone and Email.
    public class Crew : Person
    {
        private decimal _hourlyRate;
        private int _weeklyHours;

        public Crew(int personId, string name, string telephone, string email,
                    decimal hourlyRate, EmploymentType employmentType, int weeklyHours)
            : base(personId, name, telephone, email)   // pass common fields to Person
        {
            HourlyRate = hourlyRate;
            EmploymentType = employmentType;
            WeeklyHours = weeklyHours;
        }

        /// <summary>Pay per hour. Must be greater than 0.</summary>
        public decimal HourlyRate
        {
            get => _hourlyRate;
            set
            {
                // Unlike Performer.Fee, a crew member must always be paid something
                if (value <= 0)
                    throw new ArgumentException("Hourly rate must be greater than 0.");
                _hourlyRate = value;
            }
        }

        /// <summary>FullTime or PartTime (auto-property: no extra rule needed).</summary>
        // An enum already limits the value to the two allowed options
        public EmploymentType EmploymentType { get; set; }

        /// <summary>
        /// Hours per week. Only a basic check here (greater than 0).
        /// The range for FullTime (25-40) and PartTime (1-24) depends on EmploymentType,
        /// so that business rule is checked in the Service layer.
        /// </summary>
        public int WeeklyHours
        {
            get => _weeklyHours;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weekly hours must be greater than 0.");
                _weeklyHours = value;
            }
        }

        // Polymorphism: Crew supplies its own role name and its own details text
        public override string Role => "Crew";

        public override string GetRoleDetails()
        {
            return $"Rate: {HourlyRate:N2}/h | {EmploymentType} | {WeeklyHours} h/week";
        }
    }
}
