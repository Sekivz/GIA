using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace GIA.Services
{
    // Modelos requeridos alineados al Diccionario de Datos
    public class UsuarioModel { public int Id { get; set; } public string Nombre { get; set; } = ""; public string Username { get; set; } = ""; public string Rol { get; set; } = ""; }
    public class ProductoModel { public int Id { get; set; } public string Nombre { get; set; } = ""; public int CategoriaId { get; set; } public string CategoriaNombre { get; set; } = ""; public int Stock { get; set; } public decimal Precio { get; set; } }
    public class CategoriaModel { public int Id { get; set; } public string Nombre { get; set; } = ""; }

    public class InventarioService
    {
        private readonly string _conexion;

        public InventarioService(IConfiguration configuration)
        {
            _conexion = configuration.GetConnectionString("BddAgricola") ?? "";
        }

        // ==========================================
        // SEGURIDAD: CONTROL DE ACCESO SEGURO
        // ==========================================
        public UsuarioModel? ValidarUsuario(string username, string password)
        {
            using var con = new MySqlConnection(_conexion);
            con.Open();
            // Comandos Parametrizados puros para mitigar Inyección SQL
            using var cmd = new MySqlCommand("SELECT Id, Nombre, Username, Rol FROM Usuarios WHERE Username = @u AND Password = @p", con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new UsuarioModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nombre = reader["Nombre"].ToString() ?? "",
                    Username = reader["Username"].ToString() ?? "",
                    Rol = reader["Rol"].ToString() ?? ""
                };
            }
            return null;
        }

        // ==========================================
        // OPERACIÓN CRÍTICA: AGREGAR STOCK E HISTORIAL
        // ==========================================
        public bool RegistrarIngresoStock(int productoId, int cantidad)
        {
            if (cantidad <= 0) return false;

            using var con = new MySqlConnection(_conexion);
            con.Open();
            using var tx = con.BeginTransaction(); // Transacción para garantizar integridad

            try
            {
                // 1. Actualizar el stock del producto de forma incremental
                using var cmdUpdate = new MySqlCommand("UPDATE Productos SET Stock = Stock + @cant WHERE Id = @id", con, tx);
                cmdUpdate.Parameters.AddWithValue("@cant", cantidad);
                cmdUpdate.Parameters.AddWithValue("@id", productoId);
                cmdUpdate.ExecuteNonQuery();

                // 2. Insertar de manera automática la traza en la tabla historial con la estampa de tiempo
                using var cmdHistorial = new MySqlCommand("INSERT INTO HistorialStock (ProductoId, CantidadIncrementada, FechaHora) VALUES (@id, @cant, NOW())", con, tx);
                cmdHistorial.Parameters.AddWithValue("@id", productoId);
                cmdHistorial.Parameters.AddWithValue("@cant", cantidad);
                cmdHistorial.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                return false;
            }
        }

        // ==========================================
        // METODOS COMPLEMENTARIOS CRUD (LISTADOS)
        // ==========================================
        public List<ProductoModel> ObtenerProductos()
        {
            var lista = new List<ProductoModel>();
            using var con = new MySqlConnection(_conexion);
            con.Open();
            using var cmd = new MySqlCommand("SELECT p.Id, p.Nombre, p.Stock, p.Precio, p.CategoriaId, c.Nombre as CategoriaNombre FROM Productos p INNER JOIN Categorias c ON p.CategoriaId = c.Id", con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ProductoModel
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Nombre = reader["Nombre"].ToString() ?? "",
                    Stock = Convert.ToInt32(reader["Stock"]),
                    Precio = Convert.ToDecimal(reader["Precio"]),
                    CategoriaId = Convert.ToInt32(reader["CategoriaId"]),
                    CategoriaNombre = reader["CategoriaNombre"].ToString() ?? ""
                });
            }
            return lista;
        }

        public List<CategoriaModel> ObtenerCategorias()
        {
            var lista = new List<CategoriaModel>();
            using var con = new MySqlConnection(_conexion);
            con.Open();
            using var cmd = new MySqlCommand("SELECT Id, Nombre FROM Categorias", con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new CategoriaModel { Id = Convert.ToInt32(reader["Id"]), Nombre = reader["Nombre"].ToString() ?? "" });
            }
            return lista;
        }
    }
}
