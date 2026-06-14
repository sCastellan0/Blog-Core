using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository
{
    public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
    {
         private readonly ApplicationDbContext _db;
        public CategoriaRepository(ApplicationDbContext db) : base(db)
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

        public void update(Categoria categoria)
        {                                               //expression lambda    
            var objDesdeDb= _db.Categorias.FirstOrDefault(s => s.Id == categoria.Id); 
            objDesdeDb.Nombre = categoria.Nombre;
            objDesdeDb.Orden = categoria.Orden;
            
            //_db.SaveChanges();


        }
    }
}
