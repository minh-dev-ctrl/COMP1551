using System.Data;
using FestivalSystem.Models;
using Microsoft.Data.SqlClient;

namespace FestivalSystem.DataAccess
{
    /// <summary>
    /// SQL Server implementation of IPersonRepository.
    /// This is the ONLY place in the program that contains SQL commands.
    /// </summary>
    // Design notes for this class:
    // 1. Every method opens its own short-lived connection. This is cheap because ADO.NET
    //    keeps a pool of connections and reuses them behind the scenes.
    // 2. Methods that change several tables use ONE transaction, so the database
    //    never contains half-saved data.
    // 3. SqlException is not caught here. The error travels up to the PersonController,
    //    which turns it into a message for the user.
    // 4. A person is stored as one row in Person plus one row in a role table
    //    (Performer, Crew or Vendor), which matches the inheritance in the Models.
    public class SqlPersonRepository : IPersonRepository
    {

        /// <summary>Inserts a person and its role details in ONE transaction.</summary>
        public int Add(Person person)
        {
            // 'using var' closes and releases the connection automatically at the end of the method,
            // even when an error happens, so connections are never left open.
            using var connection = DatabaseConfig.CreateConnection();
            connection.Open();

            // A transaction groups several SQL commands: all succeed, or none is saved.
            // It is needed here because one person is stored in more than one table.
            using var transaction = connection.BeginTransaction();
            try
            {
                // OUTPUT INSERTED.PersonID returns the auto-generated ID of the new row
                const string sql = @"
                    INSERT INTO Person (Name, Telephone, Email, Role)
                    OUTPUT INSERTED.PersonID
                    VALUES (@Name, @Telephone, @Email, @Role);";

                using var command = new SqlCommand(sql, connection, transaction);

                // Parameters (@Name...) keep the user's text separate from the SQL command,
                // which prevents SQL injection. Text is never glued into the SQL string.
                command.Parameters.AddWithValue("@Name", person.Name);
                command.Parameters.AddWithValue("@Telephone", person.Telephone);
                command.Parameters.AddWithValue("@Email", person.Email);
                command.Parameters.AddWithValue("@Role", person.Role);

                // ExecuteScalar runs the command and returns the first value: the new PersonID
                int newId = (int)command.ExecuteScalar()!;

                // The same connection and transaction objects are passed on, so the role rows
                // belong to the same all-or-nothing operation as the Person row above.
                // Save the role-specific part (Performer / Crew / Vendor tables)
                InsertRoleDetails(connection, transaction, newId, person);

                // Only now are all the changes saved permanently
                transaction.Commit();
                return newId;
            }
            catch
            {
                transaction.Rollback();   // undo everything if any step failed
                throw;                    // pass the error up to the caller
            }
        }

        // The three read methods share one private method (LoadPeople) with different filters

        public Person? GetById(int personId)
        {
            // FirstOrDefault returns null when the list is empty (ID not found)
            return LoadPeople(null, personId).FirstOrDefault();
        }

        public List<Person> GetAll()
        {
            return LoadPeople(null, null);
        }

        public List<Person> GetByRole(string role)
        {
            return LoadPeople(role, null);
        }

        /// <summary>Updates one person. Returns false if the ID does not exist.</summary>
        public bool Update(Person person)
        {
            using var connection = DatabaseConfig.CreateConnection();
            connection.Open();

            // Same reason as in Add: several tables are changed, so use one transaction
            using var transaction = connection.BeginTransaction();
            try
            {
                // The Role column is NOT updated: a person cannot change role after creation
                const string sql = @"
                    UPDATE Person
                    SET Name = @Name, Telephone = @Telephone, Email = @Email
                    WHERE PersonID = @PersonId;";

                using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Name", person.Name);
                command.Parameters.AddWithValue("@Telephone", person.Telephone);
                command.Parameters.AddWithValue("@Email", person.Email);
                command.Parameters.AddWithValue("@PersonId", person.PersonId);

                // ExecuteNonQuery returns how many rows were changed; 0 = ID not found
                if (command.ExecuteNonQuery() == 0)
                {
                    transaction.Rollback();
                    return false;
                }

                // Update the role table too (Performer, Crew or Vendor). It uses the same transaction,
                // so a failure here also cancels the change already made to the Person row above.
                UpdateRoleDetails(connection, transaction, person);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Deletes one person. The child rows (Performer, Crew, Vendor and the link tables)
        /// are removed automatically by ON DELETE CASCADE in the database.
        /// </summary>
        public bool Delete(int personId)
        {
            using var connection = DatabaseConfig.CreateConnection();
            connection.Open();

            // No transaction needed: this is a single command, and it is already all-or-nothing
            using var command = new SqlCommand("DELETE FROM Person WHERE PersonID = @PersonId;", connection);
            command.Parameters.AddWithValue("@PersonId", personId);

            // More than 0 deleted rows means the person existed
            return command.ExecuteNonQuery() > 0;
        }

        // Used by the Service layer before saving. The database also has a UNIQUE constraint on Email,
        // so even if this check were skipped, a duplicate email could never be stored.
        public bool EmailExists(string email, int? excludePersonId = null)
        {
            using var connection = DatabaseConfig.CreateConnection();
            connection.Open();

            // When editing, we ignore the person's own row, so they can keep their email.
            // When adding, excludePersonId is null and the second condition is always true.
            const string sql = @"
                SELECT COUNT(*) FROM Person
                WHERE Email = @Email
                  AND (@ExcludeId IS NULL OR PersonID <> @ExcludeId);";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Email", email);

            // A C# null cannot be sent to SQL Server directly, it must be converted to DBNull.Value
            command.Parameters.AddWithValue("@ExcludeId", (object?)excludePersonId ?? DBNull.Value);

            return (int)command.ExecuteScalar()! > 0;
        }

        /// <summary>
        /// Loads people from the database. Both filters are optional:
        /// role = null means all roles, personId = null means all people.
        /// </summary>
        private List<Person> LoadPeople(string? role, int? personId)
        {
            // The result list. It holds Performer, Crew and Vendor objects, all seen as Person
            // (polymorphism), so the callers do not need to know the exact type of each item.
            var people = new List<Person>();

            using var connection = DatabaseConfig.CreateConnection();
            connection.Open();

            // One query joins the 3 role tables. A person only has data in ONE of them,
            // so the other columns come back as NULL (that is what LEFT JOIN does).
            // The "@Role IS NULL OR ..." pattern turns a filter off when its value is null.
            const string sql = @"
                SELECT p.PersonID, p.Name, p.Telephone, p.Email, p.Role,
                       pf.Fee,
                       c.HourlyRate, c.EmploymentType, c.WeeklyHours,
                       v.BusinessName
                FROM Person p
                LEFT JOIN Performer pf ON pf.PersonID = p.PersonID
                LEFT JOIN Crew c       ON c.PersonID  = p.PersonID
                LEFT JOIN Vendor v     ON v.PersonID  = p.PersonID
                WHERE (@Role IS NULL OR p.Role = @Role)
                  AND (@PersonId IS NULL OR p.PersonID = @PersonId)
                ORDER BY p.PersonID;";

            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Role", (object?)role ?? DBNull.Value);
                command.Parameters.AddWithValue("@PersonId", (object?)personId ?? DBNull.Value);

                using var reader = command.ExecuteReader();

                // Read() moves to the next row and returns false when there are no more rows
                while (reader.Read())
                {
                    // The numbers are column positions in the SELECT above (0 = PersonID)
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string telephone = reader.GetString(2);
                    string email = reader.GetString(3);
                    string personRole = reader.GetString(4);

                    // Create the correct child class depending on the Role column.
                    // Genres and categories are empty for now; they are filled in below.
                    // Column order of the SELECT above: 0 PersonID, 1 Name, 2 Telephone, 3 Email, 4 Role,
                    // 5 Fee, 6 HourlyRate, 7 EmploymentType, 8 WeeklyHours, 9 BusinessName.
                    // Columns 5-9 come from the role tables, so only the columns of the matching role have values.
                    if (personRole == "Performer")
                    {
                        people.Add(new Performer(id, name, telephone, email,
                            reader.GetDecimal(5), Array.Empty<string>()));
                    }
                    else if (personRole == "Crew")
                    {
                        // The database stores the type as text, so convert it back to the enum
                        people.Add(new Crew(id, name, telephone, email,
                            reader.GetDecimal(6),
                            Enum.Parse<EmploymentType>(reader.GetString(7)),
                            reader.GetInt32(8)));
                    }
                    else if (personRole == "Vendor")
                    {
                        people.Add(new Vendor(id, name, telephone, email,
                            reader.GetString(9), Array.Empty<string>()));
                    }
                }
            } // the reader is closed here, so the connection can run another query

            // Second step: load genres / categories (many-to-many link tables).
            // They need separate queries because one person can have several of them,
            // and joining them above would repeat the same person on several rows.
            FillGenres(connection, people);
            FillCategories(connection, people);

            return people;
        }

        /// <summary>Loads the genres of every performer in the list.</summary>
        // Genres are loaded for ALL performers with one query, instead of one query per person.
        // This keeps the number of database calls small (it avoids the so-called N+1 problem).
        private static void FillGenres(SqlConnection connection, List<Person> people)
        {
            // Key = PersonID, value = the genre names of that person
            var genresByPerson = new Dictionary<int, List<string>>();

            // JOIN with Genre turns the GenreID numbers of the link table into readable names
            const string sql = @"
                SELECT pg.PersonID, g.GenreName
                FROM PerformerGenre pg
                JOIN Genre g ON g.GenreID = pg.GenreID
                ORDER BY g.GenreName;";

            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);

                    // Create the list the first time we meet this person
                    if (!genresByPerson.ContainsKey(id))
                        genresByPerson[id] = new List<string>();
                    genresByPerson[id].Add(reader.GetString(1));
                }
            }

            // Give each performer its genres. OfType keeps only the Performer objects.
            foreach (var performer in people.OfType<Performer>())
            {
                if (genresByPerson.TryGetValue(performer.PersonId, out var genres))
                    performer.SetGenres(genres);
            }
        }

        /// <summary>Loads the product categories of every vendor in the list.</summary>
        // Same approach as FillGenres: one query for every vendor in the list.
        private static void FillCategories(SqlConnection connection, List<Person> people)
        {
            // Same idea as FillGenres, but for vendors and their product categories
            var categoriesByPerson = new Dictionary<int, List<string>>();

            const string sql = @"
                SELECT vc.PersonID, pc.CategoryName
                FROM VendorCategory vc
                JOIN ProductCategory pc ON pc.CategoryID = vc.CategoryID
                ORDER BY pc.CategoryName;";

            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    if (!categoriesByPerson.ContainsKey(id))
                        categoriesByPerson[id] = new List<string>();
                    categoriesByPerson[id].Add(reader.GetString(1));
                }
            }

            foreach (var vendor in people.OfType<Vendor>())
            {
                if (categoriesByPerson.TryGetValue(vendor.PersonId, out var categories))
                    vendor.SetProductCategories(categories);
            }
        }

        /// <summary>Inserts the row in Performer / Crew / Vendor (plus link tables).</summary>
        // Each branch writes into the table of one role. The link tables (PerformerGenre, VendorCategory)
        // are filled by SaveGenres / SaveCategories, because they hold several rows for one person.
        private static void InsertRoleDetails(SqlConnection connection, SqlTransaction transaction,
                                              int personId, Person person)
        {
            // Pattern matching: "person is Performer performer" checks the real type of the object
            // and, if it matches, gives us a variable of that type to read its own properties.
            if (person is Performer performer)
            {
                using var command = new SqlCommand(
                    "INSERT INTO Performer (PersonID, Fee) VALUES (@PersonId, @Fee);",
                    connection, transaction);
                command.Parameters.AddWithValue("@PersonId", personId);
                AddDecimal(command, "@Fee", performer.Fee, 10);
                command.ExecuteNonQuery();

                SaveGenres(connection, transaction, personId, performer.Genres);
            }
            else if (person is Crew crew)
            {
                const string sql = @"
                    INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours)
                    VALUES (@PersonId, @HourlyRate, @EmploymentType, @WeeklyHours);";

                using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@PersonId", personId);
                AddDecimal(command, "@HourlyRate", crew.HourlyRate, 8);
                // The enum is saved as its name ("FullTime" / "PartTime"), as the CHECK constraint expects
                command.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType.ToString());
                command.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                command.ExecuteNonQuery();
            }
            else if (person is Vendor vendor)
            {
                using var command = new SqlCommand(
                    "INSERT INTO Vendor (PersonID, BusinessName) VALUES (@PersonId, @BusinessName);",
                    connection, transaction);
                command.Parameters.AddWithValue("@PersonId", personId);
                command.Parameters.AddWithValue("@BusinessName", vendor.BusinessName);
                command.ExecuteNonQuery();

                SaveCategories(connection, transaction, personId, vendor.ProductCategories);
            }
            else
            {
                throw new ArgumentException("Unknown person type.");
            }
        }

        /// <summary>Updates the role-specific table. Link rows are deleted and re-inserted.</summary>
        // Mirror of InsertRoleDetails: updates the role table and rebuilds the link rows
        // of the many-to-many tables (genres / categories).
        private static void UpdateRoleDetails(SqlConnection connection, SqlTransaction transaction,
                                              Person person)
        {
            if (person is Performer performer)
            {
                using var command = new SqlCommand(
                    "UPDATE Performer SET Fee = @Fee WHERE PersonID = @PersonId;",
                    connection, transaction);
                AddDecimal(command, "@Fee", performer.Fee, 10);
                command.Parameters.AddWithValue("@PersonId", performer.PersonId);
                command.ExecuteNonQuery();

                // Simplest safe way to edit a many-to-many list: remove old links, add the new ones
                using var clear = new SqlCommand(
                    "DELETE FROM PerformerGenre WHERE PersonID = @PersonId;", connection, transaction);
                clear.Parameters.AddWithValue("@PersonId", performer.PersonId);
                clear.ExecuteNonQuery();

                SaveGenres(connection, transaction, performer.PersonId, performer.Genres);
            }
            else if (person is Crew crew)
            {
                const string sql = @"
                    UPDATE Crew
                    SET HourlyRate = @HourlyRate, EmploymentType = @EmploymentType, WeeklyHours = @WeeklyHours
                    WHERE PersonID = @PersonId;";

                using var command = new SqlCommand(sql, connection, transaction);
                AddDecimal(command, "@HourlyRate", crew.HourlyRate, 8);
                command.Parameters.AddWithValue("@EmploymentType", crew.EmploymentType.ToString());
                command.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);
                command.Parameters.AddWithValue("@PersonId", crew.PersonId);
                command.ExecuteNonQuery();
            }
            else if (person is Vendor vendor)
            {
                using var command = new SqlCommand(
                    "UPDATE Vendor SET BusinessName = @BusinessName WHERE PersonID = @PersonId;",
                    connection, transaction);
                command.Parameters.AddWithValue("@BusinessName", vendor.BusinessName);
                command.Parameters.AddWithValue("@PersonId", vendor.PersonId);
                command.ExecuteNonQuery();

                // Same "remove old links, add the new ones" approach as for the performer genres
                using var clear = new SqlCommand(
                    "DELETE FROM VendorCategory WHERE PersonID = @PersonId;", connection, transaction);
                clear.Parameters.AddWithValue("@PersonId", vendor.PersonId);
                clear.ExecuteNonQuery();

                SaveCategories(connection, transaction, vendor.PersonId, vendor.ProductCategories);
            }
        }

        /// <summary>
        /// For each genre name: create it in the Genre table if it does not exist yet,
        /// then link it to the performer in PerformerGenre.
        /// </summary>
        private static void SaveGenres(SqlConnection connection, SqlTransaction transaction,
                                       int personId, IEnumerable<string> genres)
        {
            // Step 1 (IF NOT EXISTS): add the genre name only if it is new, so the Genre table
            //        never contains the same name twice (it also has a UNIQUE constraint).
            // Step 2 (INSERT ... SELECT): look up the GenreID and create the link row.
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM Genre WHERE GenreName = @Name)
                    INSERT INTO Genre (GenreName) VALUES (@Name);

                INSERT INTO PerformerGenre (PersonID, GenreID)
                SELECT @PersonId, GenreID FROM Genre WHERE GenreName = @Name;";

            // The same command text runs once for every genre of the performer
            // A new command object is created for each genre, because every genre needs its own
            // parameter values (the connection and the transaction are reused).
            foreach (string genre in genres)
            {
                using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Name", genre);
                command.Parameters.AddWithValue("@PersonId", personId);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Same idea as SaveGenres, for vendor product categories.</summary>
        private static void SaveCategories(SqlConnection connection, SqlTransaction transaction,
                                           int personId, IEnumerable<string> categories)
        {
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM ProductCategory WHERE CategoryName = @Name)
                    INSERT INTO ProductCategory (CategoryName) VALUES (@Name);

                INSERT INTO VendorCategory (PersonID, CategoryID)
                SELECT @PersonId, CategoryID FROM ProductCategory WHERE CategoryName = @Name;";

            // One command per category, for the same reason as in SaveGenres.
            foreach (string category in categories)
            {
                using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Name", category);
                command.Parameters.AddWithValue("@PersonId", personId);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Adds a money parameter with an explicit precision and 2 decimal places,
        /// so values like 25.50 are never rounded or cut by ADO.NET.
        /// </summary>
        private static void AddDecimal(SqlCommand command, string name, decimal value, byte precision)
        {
            // Precision = total number of digits, Scale = digits after the decimal point.
            // They must match the DECIMAL(10,2) / DECIMAL(8,2) columns of the database tables.
            var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = 2;
            parameter.Value = value;
        }
    }
}
