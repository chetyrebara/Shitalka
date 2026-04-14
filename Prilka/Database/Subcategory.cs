using SQLite;

namespace Shitalka.Database
{
    [Table("Subcategories")]
    public class Subcategory
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int CategoryId { get; set; }

        public string Name { get; set; } = "";
    }
}