using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;

namespace GIA.Controllers;

public class HomeController : Controller
{
    private readonly string _connectionString;

    public HomeController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public IActionResult Index()
    {
        var productos = new List<Dictionary<string, string>>();
        bool conexionExitosa = false;

        using (MySqlConnection conn = new MySqlConnection(_connectionString))
        {
            try
            {
                conn.Open();
                conexionExitosa = true;

                string query = "SELECT id, nombre, categoria, precio, stock FROM producto";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var fila = new Dictionary<string, string>
                            {
                                { "id", reader["id"].ToString()! },
                                { "nombre", reader["nombre"].ToString()! },
                                { "categoria", reader["categoria"].ToString()! },
                                { "precio", reader["precio"].ToString()! },
                                { "stock", reader["stock"].ToString()! }
                            };
                            productos.Add(fila);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                conexionExitosa = false;
                ViewBag.Error = ex.Message;
            }
        }

        ViewBag.ConexionExitosa = conexionExitosa;
        return View(productos);
    }
}