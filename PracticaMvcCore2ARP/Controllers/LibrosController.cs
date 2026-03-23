using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2ARP.Models;
using PracticaMvcCore2ARP.Repositories;
using PracticaMvcCore2ARP.Extensions;
using PracticaMvcCore2ARP.Filters;

namespace PracticaMvcCore2ARP.Controllers
{
    public class LibrosController : Controller
    {
        private RepositoryLibros repo;

        public LibrosController(RepositoryLibros repo)
        {
            this.repo = repo;
        }


        public async Task<IActionResult> Index(int? idcategoria)
        {
            if (idcategoria != null)
            {
                List<Libros> libros = await this.repo.GetLibrosByIdCategoria(idcategoria.Value);
                return View(libros);
            }
            else
            {
                List<Libros> libros = await this.repo.GetLibrosAsync();
                return View(libros);
            }
        }

        public async Task<IActionResult> Detalles(int idlibro)
        {
            Libros libro = await this.repo.GetLibroByIdAsync(idlibro);
            return View(libro);
        }

        public IActionResult Carrito()
        {
            return View();
        }

        public async Task<IActionResult> AñadirCarrito(int idlibro)
        {
            List<Libros> carrito;
            if (HttpContext.Session.GetObject<List<Libros>>("CARRITO") != null)
            {
                carrito = HttpContext.Session.GetObject<List<Libros>>("CARRITO");
                Libros l = await this.repo.GetLibroByIdAsync(idlibro);
                carrito.Add(l);
                HttpContext.Session.SetObject("CARRITO", carrito);
            }
            else
            {
                carrito = new List<Libros>();
                Libros l = await this.repo.GetLibroByIdAsync(idlibro);
                carrito.Add(l);
                HttpContext.Session.SetObject("CARRITO", carrito);
            }

            return RedirectToAction("Index", "Libros");
        }
        [AuthorizeLibros]
        public async Task<IActionResult> Comprar()
        {
            List<Libros> carrito = HttpContext.Session.GetObject<List<Libros>>("CARRITO");
            await this.repo.CreatePedido(carrito);
            HttpContext.Session.SetObject("CARRITO", new List<Libros>());
            return RedirectToAction("ComprasUsuario", "Libros");
        }

        public async Task<IActionResult> ComprasUsuario()
        {
            List<VistaPedidos> pedidos = await this.repo.GetComprasUsuarioAsync();
            return View(pedidos);
        }
        [AuthorizeLibros]
        public async Task<IActionResult> Perfil()
        {
            return View();
        }

        public async Task<IActionResult> EliminarCarrito(int id)
        {
            List<Libros> carritoLibros = HttpContext.Session.GetObject<List<Libros>>("CARRITO");
            Libros l = await this.repo.GetLibroByIdAsync(id);

            for (int i = 0; i <= carritoLibros.Count; i++)
            {
                if (carritoLibros[i].IdLibro == id)
                {
                    carritoLibros.RemoveAt(i);
                    break;
                }
            }
            HttpContext.Session.SetObject("CARRITO", carritoLibros);
            return RedirectToAction("Carrito", "Libros");
        }
    }
}
