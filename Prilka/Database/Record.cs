using SQLite;

namespace Shitalka.Database
{
    [Table("Records")]
    public class Record
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ProductId { get; set; }

        public double PricePerKg { get; set; }

        public double PricePerUnit { get; set; }

        public string? UnitType { get; set; }

        public double Weight { get; set; }

        public int Quantity { get; set; }

        public double TotalCost { get; set; }

        public DateTime DateAdded { get; set; }
    }
}