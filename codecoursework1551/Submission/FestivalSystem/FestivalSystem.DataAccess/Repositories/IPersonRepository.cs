using FestivalSystem.Models;

namespace FestivalSystem.DataAccess
{
    /// <summary>
    /// Contract for everything that talks to the database about people.
    /// The Service layer depends on THIS interface, not on SQL Server,
    /// so the business logic stays independent from the database code.
    /// </summary>
    public interface IPersonRepository
    {
        /// <summary>Inserts a new person (and role details). Returns the new PersonID.</summary>
        int Add(Person person);

        /// <summary>Gets one person by ID, or null if the ID does not exist.</summary>
        Person? GetById(int personId);

        /// <summary>Gets everyone (all roles).</summary>
        List<Person> GetAll();

        /// <summary>Gets only one role: "Performer", "Crew" or "Vendor".</summary>
        List<Person> GetByRole(string role);

        /// <summary>Updates an existing person. Returns false if the ID does not exist.</summary>
        bool Update(Person person);

        /// <summary>Deletes a person by ID. Returns false if the ID does not exist.</summary>
        bool Delete(int personId);

        /// <summary>
        /// Checks whether an email is already used.
        /// excludePersonId lets us ignore the person being edited (so they can keep their own email).
        /// </summary>
        bool EmailExists(string email, int? excludePersonId = null);
    }
}