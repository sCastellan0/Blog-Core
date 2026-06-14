using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository
{
    public class SliderRepository : Repository<Slider>, ISliderRepository
    {
         private readonly ApplicationDbContext _db;
        public SliderRepository(ApplicationDbContext db) : base(db)
        {
        
            _db = db;
        }

        public IEnumerable<SelectListItem> GetListaCategorias()
        {
            return _db.Categorias.Select(c => new SelectListItem
            {
                Text = c.Nombre,
                Value = c.Id.ToString()
            });
        }

        public void update(Slider slider)
        {                                               //expression lambda    
            var objDesdeDb= _db.Sliders.FirstOrDefault(s => s.Id == slider.Id); 
            objDesdeDb.Nombre = slider.Nombre;
            objDesdeDb.Estado = slider.Estado;
            objDesdeDb.UrlImagen = slider.UrlImagen;
            
            //_db.SaveChanges();


        }
    }
}
