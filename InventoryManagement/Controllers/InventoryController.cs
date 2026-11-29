
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using InventoryManagement.Models;
using InventoryManagement.Data;
using System.Data;

namespace InventoryManagement.Controllers
{
    public class InventoryController : Controller
    {
        private readonly DBConnection _db;

        public InventoryController(DBConnection db)
        {
            _db = db;
        }

        // SELECT: Display all products
        public IActionResult Index()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection con = _db.GetConnection())
            {
                string query = "SELECT * FROM Products";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        ProductName = reader["ProductName"].ToString()!,
                        Category = reader["Category"].ToString()!,
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        Price = Convert.ToDecimal(reader["Price"])
                    });
                }
            }

            return View(products);
        }

        // INSERT: Display Add Product form
        public IActionResult Create()
        {
            return View();
        }

        // INSERT: Save new product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            using (SqlConnection con = _db.GetConnection())
            {
                string query = @"INSERT INTO Products
                (ProductName, Category, Quantity, Price)
                VALUES
                (@ProductName, @Category, @Quantity, @Price)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@ProductName", SqlDbType.VarChar, 100).Value = product.ProductName;
                cmd.Parameters.Add("@Category", SqlDbType.VarChar, 100).Value = product.Category;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = product.Quantity;
                cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;

                cmd.Parameters["@Price"].Precision = 10;
                cmd.Parameters["@Price"].Scale = 2;

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
