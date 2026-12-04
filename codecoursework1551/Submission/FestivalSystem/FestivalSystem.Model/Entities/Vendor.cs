namespace FestivalSystem.Models
{
    /// <summary>
    /// A food or merchandise vendor. Has a business (stall) name and product categories.
    /// </summary>
    // Inheritance: a Vendor IS-A Person, so it already has Name, Telephone and Email.
    public class Vendor : Person
    {
        private string _businessName = string.Empty;

        // Private list: it can only be changed through SetProductCategories (encapsulation)
        private readonly List<string> _productCategories = new List<string>();

        public Vendor(int personId, string name, string telephone, string email,
                      string businessName, IEnumerable<string> productCategories)
            : base(personId, name, telephone, email)   // pass common fields to Person
        {
            BusinessName = businessName;
            SetProductCategories(productCategories);
        }

        /// <summary>Stall or company name. Must not be empty.</summary>
        // This is different from Person.Name, which is the name of the contact person
        public string BusinessName
        {
            get => _businessName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Business name cannot be empty.");
                // The limit matches the column size NVARCHAR(100) in the database
                if (value.Trim().Length > 100)
                    throw new ArgumentException("Business name cannot be longer than 100 characters.");
                _businessName = value.Trim();
            }
        }

        /// <summary>Read-only view of the product categories.</summary>
        public IReadOnlyList<string> ProductCategories => _productCategories;

        /// <summary>
        /// Replaces all categories. Empty items and duplicates are removed.
        /// The required NUMBER of categories is checked in the Service layer.
        /// </summary>
        public void SetProductCategories(IEnumerable<string> categories)
        {
            if (categories == null)
                throw new ArgumentException("Product categories cannot be null.");

            // Same cleaning steps as the genres of a Performer
            var cleaned = categories
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            _productCategories.Clear();
            _productCategories.AddRange(cleaned);
        }

        // Polymorphism: Vendor supplies its own role name and its own details text
        public override string Role => "Vendor";

        public override string GetRoleDetails()
        {
            return $"Business: {BusinessName} | Categories: {string.Join(", ", _productCategories)}";
        }
    }
}
