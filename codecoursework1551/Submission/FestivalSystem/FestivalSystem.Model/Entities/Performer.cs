namespace FestivalSystem.Models
{
    /// <summary>
    /// An artist or DJ. Has a fee and one or more genres.
    /// </summary>
    // Inheritance: a Performer IS-A Person, so it already has Name, Telephone and Email.
    public class Performer : Person
    {
        private decimal _fee;

        // The list is private so outside code cannot change it without our checks
        private readonly List<string> _genres = new List<string>();

        public Performer(int personId, string name, string telephone, string email,
                         decimal fee, IEnumerable<string> genres)
            : base(personId, name, telephone, email)   // pass common fields to Person
        {
            Fee = fee;
            SetGenres(genres);
        }

        /// <summary>Performance fee. Cannot be negative.</summary>
        public decimal Fee
        {
            get => _fee;
            set
            {
                // A fee of 0 is allowed (for example a charity performance)
                if (value < 0)
                    throw new ArgumentException("Fee cannot be negative.");
                _fee = value;
            }
        }

        /// <summary>Read-only view of the genres (callers cannot add or remove items).</summary>
        public IReadOnlyList<string> Genres => _genres;

        /// <summary>
        /// Replaces all genres. Empty items and duplicates are removed.
        /// The required NUMBER of genres is a business rule, so it is checked in the Service layer.
        /// </summary>
        public void SetGenres(IEnumerable<string> genres)
        {
            if (genres == null)
                throw new ArgumentException("Genres cannot be null.");

            // Clean the input: remove blanks, trim spaces, remove duplicates
            var cleaned = genres
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Select(g => g.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)   // "rock" and "Rock" count as one
                .ToList();

            // Replace the old list only after the new list is ready
            _genres.Clear();
            _genres.AddRange(cleaned);
        }

        // Polymorphism: the same member name, but each child class gives its own value
        public override string Role => "Performer";

        public override string GetRoleDetails()
        {
            return $"Fee: {Fee:N2} | Genres: {string.Join(", ", _genres)}";
        }
    }
}
