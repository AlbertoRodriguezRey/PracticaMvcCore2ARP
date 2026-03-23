using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2ARP.Models;
using PracticaMvcCore2ARP.Repositories;

namespace PracticaMvcCore2ARP.ViewComponents
{
    public class MenuGenerosViewComponent: ViewComponent
    {
        private RepositoryLibros repo;
        public MenuGenerosViewComponent(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Generos> generos = await this.repo.GetLibrosGeneroAsync();
            return View(generos);
        }
    }
}
