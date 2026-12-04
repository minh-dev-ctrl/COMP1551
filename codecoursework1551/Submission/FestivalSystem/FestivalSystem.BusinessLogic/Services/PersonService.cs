using FestivalSystem.DataAccess;
using FestivalSystem.Models;

namespace FestivalSystem.Services
{
    /// <summary>
    /// Business layer. Applies all business rules BEFORE data reaches the database.
    /// It never contains SQL: it only talks to the repository through the interface.
    /// </summary>
    public class PersonService
    {
        // ---------- Business rule settings (change them here in ONE place) ----------

        /// <summary>Number of genres each performer must have.</summary>
        public const int RequiredGenreCount = 2;

        /// <summary>Number of product categories each vendor must have.</summary>
        public const int RequiredCategoryCount = 3;

        // Allowed weekly hours for each employment type
        private const int FullTimeMinHours = 25;
        private const int FullTimeMaxHours = 40;
        private const int PartTimeMinHours = 1;
        private const int PartTimeMaxHours = 24;

        private static readonly string[] ValidRoles = { "Performer", "Crew", "Vendor" };

        // The repository is given from outside (constructor injection),
        // so this class depends on the interface, not on SQL Server.
        private readonly IPersonRepository _repository;

        public PersonService(IPersonRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>Validates a new person and saves it. Returns the new PersonID.</summary>
        public int AddPerson(Person person)
        {
            ValidateRules(person, excludePersonId: null);
            return _repository.Add(person);
        }

        /// <summary>Returns everyone, all roles.</summary>
        public List<Person> GetAllPeople()
        {
            return _repository.GetAll();
        }

        /// <summary>Returns only one role. The role text is not case sensitive.</summary>
        public List<Person> GetPeopleByRole(string role)
        {
            // Find the official spelling, so "crew" and "CREW" both work
            string? validRole = ValidRoles.FirstOrDefault(
                r => r.Equals(role?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (validRole == null)
                throw new BusinessRuleException("Role must be Performer, Crew or Vendor.");

            return _repository.GetByRole(validRole);
        }

        /// <summary>Returns one person, or null if the ID does not exist.</summary>
        public Person? GetPersonById(int personId)
        {
            ValidateId(personId);
            return _repository.GetById(personId);
        }

        /// <summary>
        /// Validates and updates a person. Returns false if the ID does not exist
        /// (the Controller then shows a friendly "not found" message).
        /// </summary>
        public bool UpdatePerson(Person person)
        {
            ValidateId(person.PersonId);

            // excludePersonId: the person may keep their own email without a "duplicate" error
            ValidateRules(person, excludePersonId: person.PersonId);
            return _repository.Update(person);
        }

        /// <summary>Deletes by ID. Returns false if the ID does not exist.</summary>
        public bool DeletePerson(int personId)
        {
            ValidateId(personId);
            return _repository.Delete(personId);
        }

        /// <summary>IDs start from 1, so zero or negative numbers are rejected early.</summary>
        private static void ValidateId(int personId)
        {
            if (personId <= 0)
                throw new BusinessRuleException("PersonID must be a positive whole number.");
        }

        /// <summary>Runs every rule: common rule first, then the rule of the specific role.</summary>
        private void ValidateRules(Person person, int? excludePersonId)
        {
            if (person == null)
                throw new BusinessRuleException("Person data is missing.");

            // Rule for ALL roles: the email must be unique (this needs a database lookup)
            if (_repository.EmailExists(person.Email, excludePersonId))
                throw new BusinessRuleException(
                    $"The email '{person.Email}' is already used by another person.");

            // Rules that depend on the role. The switch checks the real type of the object.
            switch (person)
            {
                case Performer performer:
                    ValidatePerformer(performer);
                    break;
                case Crew crew:
                    ValidateCrew(crew);
                    break;
                case Vendor vendor:
                    ValidateVendor(vendor);
                    break;
                default:
                    throw new BusinessRuleException("Unknown role type.");
            }
        }

        /// <summary>A performer must have exactly RequiredGenreCount genres.</summary>
        private static void ValidatePerformer(Performer performer)
        {
            if (performer.Genres.Count != RequiredGenreCount)
                throw new BusinessRuleException(
                    $"A performer must have exactly {RequiredGenreCount} different genres " +
                    $"(currently {performer.Genres.Count}).");
        }

        /// <summary>Weekly hours must fit the employment type: FullTime 25-40, PartTime 1-24.</summary>
        private static void ValidateCrew(Crew crew)
        {
            int min = crew.EmploymentType == EmploymentType.FullTime ? FullTimeMinHours : PartTimeMinHours;
            int max = crew.EmploymentType == EmploymentType.FullTime ? FullTimeMaxHours : PartTimeMaxHours;

            if (crew.WeeklyHours < min || crew.WeeklyHours > max)
                throw new BusinessRuleException(
                    $"{crew.EmploymentType} crew must work between {min} and {max} hours per week " +
                    $"(entered {crew.WeeklyHours}).");
        }

        /// <summary>A vendor must have exactly RequiredCategoryCount product categories.</summary>
        private static void ValidateVendor(Vendor vendor)
        {
            if (vendor.ProductCategories.Count != RequiredCategoryCount)
                throw new BusinessRuleException(
                    $"A vendor must have exactly {RequiredCategoryCount} different product categories " +
                    $"(currently {vendor.ProductCategories.Count}).");
        }
    }
}