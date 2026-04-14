using SQLite;

namespace Shitalka.Database
{
    [Table("Products")]
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int SubcategoryId { get; set; }

        public string Name { get; set; } = "";

        public string Manufacturer { get; set; } = "";

        public string Barcode { get; set; } = "";

        public string Notes { get; set; } = "";

        public double PricePerKg { get; set; }

        public double PricePerUnit { get; set; }

        public double LastTotalCost { get; set; }

        public double LastWeight { get; set; }

        public int LastQuantity { get; set; }
    }
}