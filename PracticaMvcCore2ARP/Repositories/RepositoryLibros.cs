using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2ARP.Data;
using PracticaMvcCore2ARP.Models;
using System.Security.Claims;

namespace PracticaMvcCore2ARP.Repositories
{
    public class RepositoryLibros
    {
        private LibrosContext context;
        private IHttpContextAccessor httpContext;

        public RepositoryLibros(LibrosContext con, IHttpContextAccessor context)
        {
            this.context = con;
            this.httpContext = context;
        }

        public async Task<List<Libros>> GetLibrosAsync()
        {
            List<Libros> libros = new List<Libros>();
            var consulta = from datos in this.context.Libros
                           select datos;
            libros = await consulta.ToListAsync();
            return libros;
        }

        public async Task<List<Generos>> GetLibrosGeneroAsync()
        {
            List<Generos> generos = new List<Generos>();
            var consulta = from datos in this.context.Generos
                           select datos;
            generos = await consulta.ToListAsync();
            return generos;
        }

        public async Task<List<Libros>> GetLibrosByIdCategoria(int idcategoria)
        {
            List<Libros> libros = new List<Libros>();
            var consutla = from datos in this.context.Libros where datos.IdGenero == idcategoria select datos;
            libros = await consutla.ToListAsync();
            return libros;
        }

        public async Task<Libros> GetLibroByIdAsync(int idlibro)
        {
            Libros libros = new Libros();
            var consulta = from datos in this.context.Libros where datos.IdLibro == idlibro select datos;
            libros = await consulta.FirstOrDefaultAsync();
            return libros;
        }

        public async Task CreatePedido (List<Libros> carrito)
        {
            int maxFact = this.context.Pedidos.Max(x => x.IdPedido) + 1;
            int usuario = int.Parse(httpContext.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            foreach (Libros libro in carrito)
            {

                int maxid = this.context.Pedidos.Max(x => x.IdPedido);

                Pedido pedido = new Pedido();
                pedido.IdPedido = maxid + 1;
                pedido.IdFactura = maxFact;
                pedido.Fecha = DateTime.Now;
                pedido.IdLibro = libro.IdLibro;
                pedido.IdUsuario = usuario;
                pedido.Cantidad = 1;
                await this.context.Pedidos.AddAsync(pedido);
                await this.context.SaveChangesAsync();
            }
        }

        public async Task<List<VistaPedidos>> GetComprasUsuarioAsync()
        {
            int usuario = int.Parse(httpContext.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var consulta = from datos in this.context.VistaPedidos where datos.IdUsuario == usuario select datos;
            List<VistaPedidos> pedidos = await consulta.ToListAsync();
            return pedidos;
        }
    }
}
