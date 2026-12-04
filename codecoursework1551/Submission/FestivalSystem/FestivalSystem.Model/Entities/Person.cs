using System.Text.RegularExpressions;

namespace FestivalSystem.Models
{
    /// <summary>
    /// Abstract base class for everyone managed by the system.
    /// It holds the common fields and basic validation (encapsulation).
    /// It cannot be instantiated directly; Performer, Crew and Vendor inherit from it.
    /// </summary>
    // 'abstract' prevents creating a plain Person. Every record in the system is a Performer,
    // a Crew member or a Vendor, so this class only holds what all of them share.
    public abstract class Person
    {
        // Other classes can only reach them through the properties below,
        // so no invalid value can be stored without passing the validation.
        private int _personId;
        private string _name = string.Empty;
        private string _telephone = string.Empty;
        private string _email = string.Empty;

        /// <summary>
        /// Creates a person. The values go through the properties below,
        /// so the validation always runs, even inside the constructor.
        /// </summary>
        // 'protected' means only the child classes can call this constructor
        protected Person(int personId, string name, string telephone, string email)
        {
            PersonId = personId;
            Name = name;
            Telephone = telephone;
            Email = email;
        }

        /// <summary>Primary key. 0 means "not saved to the database yet".</summary>
        public int PersonId
        {
            get => _personId;
            set
            {
                if (value < 0)
                    throw new ArgumentException("PersonID cannot be negative.");
                _personId = value;
            }
        }

        /// <summary>Full name. Must not be empty and is limited to 100 characters.</summary>
        public string Name
        {
            get => _name;
            set
            {
                // IsNullOrWhiteSpace also rejects a name made only of spaces
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                if (value.Trim().Length > 100)
                    throw new ArgumentException("Name cannot be longer than 100 characters.");
                _name = value.Trim();
            }
        }

        /// <summary>Phone number: 8-15 digits, may start with '+', spaces and '-' allowed.</summary>
        public string Telephone
        {
            get => _telephone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telephone cannot be empty.");
                // Regular expression: optional '+', then 8 to 15 digits, spaces or dashes
                if (!Regex.IsMatch(value.Trim(), @"^\+?[0-9\s\-]{8,15}$"))
                    throw new ArgumentException("Telephone must contain 8-15 digits (e.g. 0901234567).");
                _telephone = value.Trim();
            }
        }

        /// <summary>Email in a basic format: something@something.something</summary>
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty.");
                // The limit matches the column size NVARCHAR(150) in the database
                if (value.Trim().Length > 150)
                    throw new ArgumentException("Email cannot be longer than 150 characters.");
                // Regular expression: text, one '@', text, a dot, text (no spaces allowed)
                if (!Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("Email format is invalid (e.g. name@example.com).");
                _email = value.Trim();
            }
        }

        /// <summary>Role name. Must match the database values: Performer / Crew / Vendor.</summary>
        public abstract string Role { get; }

        /// <summary>Returns the role-specific information as text (fee, hours, ...).</summary>
        public abstract string GetRoleDetails();

        /// <summary>
        /// One-line description of the person. It calls the abstract method above,
        /// so each child class contributes its own details (polymorphism).
        /// </summary>
        public virtual string GetSummary()
        {
            return $"[{PersonId}] {Name} | {Role} | {Telephone} | {Email} | {GetRoleDetails()}";
        }

        /// <summary>Lets the object print nicely in lists and the debugger.</summary>
        public override string ToString() => GetSummary();
    }
}
