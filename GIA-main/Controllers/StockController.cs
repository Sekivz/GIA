using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using GIA.Data;
using GIA.Models;

namespace GIA.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void CargarDatosInicialesSiEstaVacia()
        {
            if (!_context.Productos.Any())
            {
                _context.Productos.AddRange(
                    new Producto { Nombre = "Fertilizante Orgánico NPK (50kg)", CategoriaId = 1, Stock = 30, Precio = 35000 },
                    new Producto { Nombre = "Semillas de Tomate Limachino (100g)", CategoriaId = 2, Stock = 45, Precio = 12500 },
                    new Producto { Nombre = "Kit Riego por Goteo 100 Metros", CategoriaId = 3, Stock = 8, Precio = 89900 },
                    new Producto { Nombre = "Sustrato Turba Orgánica 25L", CategoriaId = 1, Stock = 15, Precio = 8500 },
                    new Producto { Nombre = "Fungicida / Insecticida Ecológico 1L", CategoriaId = 1, Stock = 5, Precio = 4000 }
                );
                _context.SaveChanges();
            }

            if (!_context.Usuarios.Any())
            {
                _context.Usuarios.Add(new Usuario
                {
                    Nombre = "Administrador del Sistema",
                    Username = "admin",
                    PasswordHash = HashPassword("123"),
                    Rol = "Administrador"
                });
                _context.SaveChanges();
            }
        }

        private bool EsAdmin()
        {
            return HttpContext.Session.GetString("Rol") == "Administrador";
        }

        public IActionResult Index()
        {
            CargarDatosInicialesSiEstaVacia();
            var productos = _context.Productos.ToList();
            return View("Index", productos);
        }

        public IActionResult Tienda() => RedirectToAction("Index");
        public IActionResult Tratos() => RedirectToAction("Index");

        public IActionResult Inventario()
        {
            CargarDatosInicialesSiEstaVacia();
            if (!EsAdmin())
            {
                TempData["ErrorAcceso"] = "Acceso denegado. Se requieren permisos de Administrador.";
                return RedirectToAction("Login");
            }
            var productos = _context.Productos.ToList();
            return View(productos);
        }

        public IActionResult Despacho()
        {
            if (!EsAdmin())
            {
                TempData["ErrorAcceso"] = "Acceso denegado. Se requieren permisos de Administrador.";
                return RedirectToAction("Login");
            }
            ViewBag.DespachosList = _context.Despachos.ToList();
            return View();
        }

        public IActionResult Configuracion()
        {
            if (!EsAdmin())
            {
                TempData["ErrorAcceso"] = "Acceso denegado. Se requieren permisos de Administrador.";
                return RedirectToAction("Login");
            }
            ViewBag.UsuariosList = _context.Usuarios.ToList();
            return View();
        }

        public IActionResult Login()
        {
            CargarDatosInicialesSiEstaVacia();
            return View();
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            TempData["ExitoLogin"] = "Sesión cerrada correctamente.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ProcesarVenta(int productoId, int cantidad, string cliente)
        {
            try
            {
                var producto = _context.Productos.Find(productoId);

                if (producto == null)
                {
                    TempData["ErrorVenta"] = "El producto no existe en el inventario.";
                    return RedirectToAction("Index");
                }

                if (producto.Stock < cantidad)
                {
                    TempData["ErrorVenta"] = $"Stock insuficiente. Quedan solo {producto.Stock} unidades.";
                    return RedirectToAction("Index");
                }

                decimal subtotal = producto.Precio * cantidad;
                decimal costoEnvio = subtotal >= 10000 ? 0 : 2500;
                decimal total = subtotal + costoEnvio;

                producto.Stock -= cantidad;
                _context.Productos.Update(producto);

                var venta = new Venta
                {
                    ProductoId = productoId,
                    Cliente = string.IsNullOrWhiteSpace(cliente) ? "Cliente General" : cliente,
                    Cantidad = cantidad,
                    Total = total,
                    Fecha = DateTime.Now
                };
                _context.Ventas.Add(venta);

                var despacho = new Despacho
                {
                    Guia = "G-" + Random.Shared.Next(1000, 9999),
                    Destino = string.IsNullOrWhiteSpace(cliente) ? "Entrega General" : $"Cliente: {cliente}",
                    Empresa = "Despacho Agrícola Expreso",
                    Estado = "En Preparación",
                    Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                };
                _context.Despachos.Add(despacho);

                _context.SaveChanges();

                string msjEnvio = costoEnvio == 0 ? "¡Envío GRATIS aplicado!" : "Costo de envío: $2.500.";
                TempData["ExitoVenta"] = $"¡Compra realizada con éxito! Subtotal: ${subtotal:N0} | {msjEnvio} | Total: ${total:N0}. Guía de despacho: {despacho.Guia}";
            }
            catch (Exception ex)
            {
                TempData["ErrorVenta"] = $"Error al procesar la compra: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddProducto(string nombre, int categoriaId, int stock, decimal precio)
        {
            if (!EsAdmin()) return RedirectToAction("Login");

            var producto = new Producto
            {
                Nombre = nombre,
                CategoriaId = categoriaId,
                Stock = stock,
                Precio = precio
            };

            _context.Productos.Add(producto);
            _context.SaveChanges();

            TempData["ExitoInventario"] = "Producto registrado con éxito.";
            return RedirectToAction("Inventario");
        }

        [HttpPost]
        public IActionResult EditarProducto(int id, string nombre, int stock, decimal precio)
        {
            if (!EsAdmin()) return RedirectToAction("Login");

            var prod = _context.Productos.Find(id);
            if (prod != null)
            {
                prod.Nombre = nombre;
                prod.Stock = stock;
                prod.Precio = precio;
                _context.Productos.Update(prod);
                _context.SaveChanges();
                TempData["ExitoInventario"] = $"Producto '#PROD-{id}' actualizado correctamente.";
            }

            return RedirectToAction("Inventario");
        }

        [HttpPost]
        public IActionResult EliminarProducto(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login");

            var prod = _context.Productos.Find(id);
            if (prod != null)
            {
                _context.Productos.Remove(prod);
                _context.SaveChanges();
                TempData["ExitoInventario"] = "Producto eliminado del inventario.";
            }

            return RedirectToAction("Inventario");
        }

        [HttpPost]
        public IActionResult RegistrarDespacho(string destino, string empresa, string estado)
        {
            if (!EsAdmin()) return RedirectToAction("Login");

            var despacho = new Despacho
            {
                Guia = "G-" + Random.Shared.Next(1000, 9999),
                Destino = destino,
                Empresa = empresa,
                Estado = estado,
                Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            _context.Despachos.Add(despacho);
            _context.SaveChanges();

            TempData["ExitoDespacho"] = "Guía de despacho registrada correctamente.";
            return RedirectToAction("Despacho");
        }

        [HttpPost]
        public IActionResult RegistrarCuenta(string nombre, string username, string password, string rol)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorRegistro"] = "El nombre de usuario y la contraseña son obligatorios.";
                return RedirectToAction("Login");
            }

            bool usuarioExiste = _context.Usuarios.Any(u => u.Username.ToLower() == username.ToLower());
            if (usuarioExiste)
            {
                TempData["ErrorRegistro"] = $"El nombre de usuario '{username}' ya se encuentra registrado.";
                return RedirectToAction("Login");
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = string.IsNullOrWhiteSpace(nombre) ? username : nombre,
                Username = username,
                PasswordHash = HashPassword(password),
                Rol = string.IsNullOrWhiteSpace(rol) ? "Trabajador" : rol
            };

            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();

            TempData["ExitoRegistro"] = $"¡Cuenta creada con éxito para {nuevoUsuario.Nombre} ({nuevoUsuario.Rol})! Contraseña encriptada en base de datos. Ya puedes iniciar sesión.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult IniciarSesion(string username, string password)
        {
            string passHashInput = HashPassword(password);

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Username == username && u.PasswordHash == passHashInput);

            if (usuario != null)
            {
                HttpContext.Session.SetString("Usuario", usuario.Username);
                HttpContext.Session.SetString("Nombre", usuario.Nombre);
                HttpContext.Session.SetString("Rol", usuario.Rol);

                TempData["ExitoLogin"] = $"Bienvenido, {usuario.Nombre} ({usuario.Rol}).";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Nombre de usuario o contraseña incorrectos.";
            return View("Login");
        }

        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToHexString(bytes);
            }
        }
    }
}
