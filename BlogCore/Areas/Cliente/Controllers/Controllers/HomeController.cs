using BlogCore.Areas.Admin.Controllers;
using BlogCore.Models;
using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using BlogCoreSolution.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using BlogCoreSolution.Models.ViewModels;
using BlogCoreSolution.Models;
namespace BlogCore.Areas.Cliente.Controllers.Controllers
{
    [Area("Cliente")]
    public class HomeController : Controller
    {
           private readonly IContenedorTrabajo _contenedorTrabajo;
        public HomeController(IContenedorTrabajo contenedorTrabajo)
        {
            _contenedorTrabajo = contenedorTrabajo;
        }

        //Primera version del Index
        //[HttpGet]
        //public IActionResult Index()
        //{
        //    HomeVM homeVM = new HomeVM()
        //    {
        //        Sliders = _contenedorTrabajo.Slider.GetAll(),
        //        ListArticulos = _contenedorTrabajo.Articulo.GetAll(),
        //    };
        //    


        //    return View(homeVM);

        //}
        // Segunda version del index
        [HttpGet]
        public IActionResult Index(int page = 1, int pageSize = 6 )
        {
            var articulos = _contenedorTrabajo.Articulo.AsQueryable();

            //Paginar los resultados
            var paginatedEntries = articulos.Skip((page - 1) * pageSize).Take(pageSize);

            HomeVM homeVM = new HomeVM()
           {
                Sliders = _contenedorTrabajo.Slider.GetAll(),
                ListArticulos = _contenedorTrabajo.Articulo.GetAll(),
                PageIndex = page,
                TotalPages = (int)Math.Ceiling(articulos.Count() / (double)pageSize)
            };
             return View(homeVM);
        }

        [HttpGet]
        public IActionResult Detalle(int id)
        {
            var articuloDesdeDb = _contenedorTrabajo.Articulo.Get(id);
            return View(articuloDesdeDb);
        }


        [HttpGet]
        public IActionResult ResultadoBusqueda(string searchString,int page =  1, int pageSize = 3)
        {
            var articulos = _contenedorTrabajo.Articulo.AsQueryable();
            //filtrar por título si hay un término de búsqueda
            if (!string.IsNullOrEmpty(searchString))
            {
                articulos = articulos.Where(e => e.Nombre.Contains(searchString));
            }
            //paginar los resultados
            var paginatedEntries = articulos.Skip((page-1) *pageSize).Take(pageSize);
            //Crear el modelo para la vista
            var model = new ListaPaginada<Articulo>(paginatedEntries.ToList(), 
                articulos.Count(), page, pageSize, searchString);
            return View(model);

        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
