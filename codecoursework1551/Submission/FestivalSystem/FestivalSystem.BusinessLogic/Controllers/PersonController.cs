using FestivalSystem.DataAccess;
using System.Globalization;
using FestivalSystem.Models;
using FestivalSystem.Services;

namespace FestivalSystem.Controllers
{
    /// <summary>
    /// Controller (the "C" in MVC). It receives actions from the Views,
    /// converts the raw text typed by the user into proper data,
    /// calls the Business layer (PersonService) and returns an OperationResult.
    /// It contains NO SQL and it never touches the database directly.
    /// </summary>
    public class PersonController
    {
        // The controller only knows the Service. It does not know the repository or SQL Server.
        private readonly PersonService _service;

        public PersonController(PersonService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }
        /// <summary>
        /// Default constructor used by the Presentation layer. It builds the layers below it
        /// (Repository -> Service), so the Presentation project does not need to know DataAccess.
        /// </summary>
        public PersonController() : this(new PersonService(new SqlPersonRepository()))
        {
        }

        /// <summary>Checks that the database can be reached. Used at start-up by Program.cs.</summary>
        public bool CheckDatabase(out string message)
        {
            return DatabaseConfig.TestConnection(out message);
        }

        // ---------- Rule values, so Views can show hints without knowing the Service ----------
        // A View must not call the Service directly, so these values are passed through here

        public int RequiredGenreCount => PersonService.RequiredGenreCount;
        public int RequiredCategoryCount => PersonService.RequiredCategoryCount;

        /// <summary>
        /// Loads people for the list screen.
        /// roleFilter: "All", "Performer", "Crew" or "Vendor".
        /// </summary>
        public OperationResult<List<Person>> LoadPeople(string roleFilter)
        {
            try
            {
                // "All" is not a real role in the database, so it needs a separate query
                List<Person> people = string.Equals(roleFilter, "All", StringComparison.OrdinalIgnoreCase)
                    ? _service.GetAllPeople()
                    : _service.GetPeopleByRole(roleFilter);

                return OperationResult<List<Person>>.Ok(people);
            }
            catch (BusinessRuleException ex)
            {
                // A business rule was broken: the message is already user-friendly
                return OperationResult<List<Person>>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                // Anything else (for example the database is not running)
                return OperationResult<List<Person>>.Fail(
                    "Could not load data from the database. " + ex.Message);
            }
        }

        /// <summary>
        /// Looks for one person by the ID text typed by the user.
        /// If the ID is not a number or does not exist, a Fail result with a clear message is returned.
        /// </summary>
        public OperationResult<Person> FindPerson(string idText)
        {
            try
            {
                int personId = ParseId(idText);
                Person? person = _service.GetPersonById(personId);

                // The Service returns null when the ID is valid but nobody has it
                if (person == null)
                    return OperationResult<Person>.Fail($"No person found with PersonID {personId}.");

                return OperationResult<Person>.Ok(person);
            }
            catch (ArgumentException ex)
            {
                // The text could not be converted to a valid ID
                return OperationResult<Person>.Fail(ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                return OperationResult<Person>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return OperationResult<Person>.Fail("Could not read from the database. " + ex.Message);
            }
        }

        /// <summary>Adds a performer. All inputs are the raw text typed by the user.</summary>
        // The three Add methods look alike on purpose: each one builds the correct Model object
        // from the raw text and hands it to Save(), so the error handling is written only once.
        public OperationResult<int> AddPerformer(string name, string telephone, string email,
                                                 string feeText, string genresText)
        {
            // The ID is 0 because the database generates the real ID (IDENTITY column)
            return Save(() => new Performer(
                0, name, telephone, email,
                ParseDecimal(feeText, "Fee"),
                SplitList(genresText)));
        }

        /// <summary>Adds a crew member.</summary>
        public OperationResult<int> AddCrew(string name, string telephone, string email,
                                            string hourlyRateText, string employmentTypeText,
                                            string weeklyHoursText)
        {
            // ParseEmploymentType and ParseInt run inside the lambda, so a wrong input throws an
            // ArgumentException, which Save() catches and turns into a normal message for the user.
            return Save(() => new Crew(
                0, name, telephone, email,
                ParseDecimal(hourlyRateText, "Hourly rate"),
                ParseEmploymentType(employmentTypeText),
                ParseInt(weeklyHoursText, "Weekly hours")));
        }

        /// <summary>Adds a vendor.</summary>
        public OperationResult<int> AddVendor(string name, string telephone, string email,
                                              string businessName, string categoriesText)
        {
            return Save(() => new Vendor(
                0, name, telephone, email,
                businessName,
                SplitList(categoriesText)));
        }

        /// <summary>Updates a performer. The role of a person never changes.</summary>
        // The Update methods mirror the Add methods. The difference is the real PersonID
        // (instead of 0), so the Repository knows which row to change.
        public OperationResult UpdatePerformer(int personId, string name, string telephone, string email,
                                               string feeText, string genresText)
        {
            return Update(() => new Performer(
                personId, name, telephone, email,
                ParseDecimal(feeText, "Fee"),
                SplitList(genresText)));
        }

        /// <summary>Updates a crew member.</summary>
        public OperationResult UpdateCrew(int personId, string name, string telephone, string email,
                                          string hourlyRateText, string employmentTypeText,
                                          string weeklyHoursText)
        {
            return Update(() => new Crew(
                personId, name, telephone, email,
                ParseDecimal(hourlyRateText, "Hourly rate"),
                ParseEmploymentType(employmentTypeText),
                ParseInt(weeklyHoursText, "Weekly hours")));
        }

        /// <summary>Updates a vendor.</summary>
        public OperationResult UpdateVendor(int personId, string name, string telephone, string email,
                                            string businessName, string categoriesText)
        {
            return Update(() => new Vendor(
                personId, name, telephone, email,
                businessName,
                SplitList(categoriesText)));
        }

        /// <summary>
        /// Deletes a person. The confirmation question is asked by the View BEFORE this is called.
        /// </summary>
        public OperationResult DeletePerson(int personId)
        {
            try
            {
                bool deleted = _service.DeletePerson(personId);

                // false means no row was removed: the ID did not exist (or was deleted already)
                return deleted
                    ? OperationResult.Ok("Deleted successfully.")
                    : OperationResult.Fail($"No person found with PersonID {personId}. It may have been deleted already.");
            }
            catch (BusinessRuleException ex)
            {
                return OperationResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Could not delete from the database. " + ex.Message);
            }
        }

        /// <summary>
        /// Shared "create and save" flow. The person is created inside the lambda,
        /// so any error while converting text or validating fields is caught here too.
        /// </summary>
        // Func<Person> is a small piece of code passed as a parameter. It lets the three Add
        // methods share one try/catch block instead of repeating it three times.
        private OperationResult<int> Save(Func<Person> createPerson)
        {
            try
            {
                Person person = createPerson();               // Model validation runs here
                int newId = _service.AddPerson(person);       // Business rules + database
                return OperationResult<int>.Ok(newId, $"Saved successfully. The new PersonID is {newId}.");
            }
            catch (ArgumentException ex)
            {
                // Invalid single field (empty name, bad email, text instead of number...)
                return OperationResult<int>.Fail(ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                // Business rule broken (duplicate email, wrong hours, wrong number of genres...)
                return OperationResult<int>.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                // Unexpected problem, for example the database stopped running
                return OperationResult<int>.Fail("Could not save to the database. " + ex.Message);
            }
        }

        /// <summary>
        /// Shared "create and update" flow. If the ID no longer exists,
        /// the Service returns false and we turn it into a friendly message.
        /// </summary>
        // A missing ID is reported with a normal result (not an exception): typing an ID that does
        // not exist is a situation the user can cause, not a program error.
        private OperationResult Update(Func<Person> createPerson)
        {
            try
            {
                Person person = createPerson();               // Model validation runs here
                bool updated = _service.UpdatePerson(person); // Business rules + database

                return updated
                    ? OperationResult.Ok("Updated successfully.")
                    : OperationResult.Fail($"No person found with PersonID {person.PersonId}. It may have been deleted.");
            }
            catch (ArgumentException ex)
            {
                return OperationResult.Fail(ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                return OperationResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Could not update the database. " + ex.Message);
            }
        }

        /// <summary>Converts the ID text to a positive whole number.</summary>
        private static int ParseId(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Please enter a PersonID, or click a row in the table.");

            // TryParse never crashes: it returns false when the text is not a valid number.
            // NumberStyles.None means digits only (no minus sign, no spaces inside).
            if (!int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int id) || id <= 0)
                throw new ArgumentException("PersonID must be a positive whole number (e.g. 3).");

            return id;
        }

        /// <summary>Converts text to decimal. Only digits and one dot are accepted (e.g. 25.50).</summary>
        private static decimal ParseDecimal(string text, string fieldName)
        {
            // InvariantCulture makes the dot the decimal separator on every computer,
            // so "25.50" is read the same way whatever the Windows language is
            if (!decimal.TryParse(text?.Trim(), NumberStyles.AllowDecimalPoint,
                                  CultureInfo.InvariantCulture, out decimal value))
            {
                throw new ArgumentException(
                    $"{fieldName} must be a number (use a dot for decimals, e.g. 25.50).");
            }
            return value;
        }

        /// <summary>Converts text to a whole number (digits only).</summary>
        private static int ParseInt(string text, string fieldName)
        {
            if (!int.TryParse(text?.Trim(), NumberStyles.None,
                              CultureInfo.InvariantCulture, out int value))
            {
                throw new ArgumentException($"{fieldName} must be a whole number (e.g. 30).");
            }
            return value;
        }

        /// <summary>Converts "FullTime" / "PartTime" text to the enum.</summary>
        private static EmploymentType ParseEmploymentType(string text)
        {
            // IsDefined blocks numbers such as "5", which TryParse would otherwise accept
            if (!Enum.TryParse(text?.Trim(), ignoreCase: true, out EmploymentType type)
                || !Enum.IsDefined(type))
            {
                throw new ArgumentException("Please choose an employment type (FullTime or PartTime).");
            }
            return type;
        }

        /// <summary>
        /// Splits "Rock, Indie" into a list. Empty items and duplicates are cleaned
        /// by the Model (SetGenres / SetProductCategories).
        /// </summary>
        private static List<string> SplitList(string text)
        {
            return (text ?? string.Empty).Split(',').ToList();
        }
    }
}
