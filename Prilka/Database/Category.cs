using SQLite;

namespace Shitalka.Database
{
    [Table("Categories")]
    public class Category
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Icon { get; set; } = "📦";

        public string Color { get; set; } = "#9E9E9E";
    }
}