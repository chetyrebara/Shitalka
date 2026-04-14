using SQLite;
using System.Linq;

namespace Shitalka.Database
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        private static DatabaseService? _instance;
        private static readonly object Lock = new();

        public static DatabaseService Instance
        {
            get
            {
                lock (Lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DatabaseService();
                    }
                    return _instance;
                }
            }
        }

        private DatabaseService()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "shitalka.db3"
            );

            _database = new SQLiteAsyncConnection(dbPath);

            _database.CreateTableAsync<Category>().Wait();
            _database.CreateTableAsync<Subcategory>().Wait();
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<Record>().Wait();
        }

        // ========== КАТЕГОРИИ ==========
        public Task<List<Category>> GetCategoriesAsync()
            => _database.Table<Category>().ToListAsync();

        public Task<int> SaveCategoryAsync(Category category)
            => _database.InsertOrReplaceAsync(category);

        // ========== ПОДКАТЕГОРИИ ==========
        public Task<List<Subcategory>> GetSubcategoriesAsync()
            => _database.Table<Subcategory>().ToListAsync();

        public Task<List<Subcategory>> GetSubcategoriesByCategoryAsync(int categoryId)
            => _database.Table<Subcategory>().Where(x => x.CategoryId == categoryId).ToListAsync();

        public Task<int> SaveSubcategoryAsync(Subcategory subcategory)
            => _database.InsertOrReplaceAsync(subcategory);

        // ========== ПРОДУКТЫ ==========
        public Task<List<Product>> GetProductsAsync()
            => _database.Table<Product>().ToListAsync();

        public async Task<Product?> GetProductAsync(int id)
    => await _database.Table<Product>().FirstOrDefaultAsync(x => x.Id == id);

        public Task<List<Product>> SearchProductsAsync(string query)
            => _database.Table<Product>().Where(x => x.Name.Contains(query)).ToListAsync();

        public Task<int> SaveProductAsync(Product product)
            => _database.InsertOrReplaceAsync(product);

        // ========== ЗАПИСИ ==========
        public Task<List<Record>> GetRecordsAsync()
            => _database.Table<Record>().ToListAsync();

        public Task<List<Record>> GetRecordsByMonthAsync(int year, int month)
            => _database.Table<Record>()
                .Where(x => x.DateAdded.Year == year && x.DateAdded.Month == month)
                .ToListAsync();

        public Task<int> SaveRecordAsync(Record record)
            => _database.InsertAsync(record);

        public async Task<double> GetTotalCostByMonthAsync(int year, int month)
        {
            var records = await _database.Table<Record>()
                .Where(x => x.DateAdded.Year == year && x.DateAdded.Month == month)
                .ToListAsync();

            return records.Sum(x => x.TotalCost);
        }
    }
}