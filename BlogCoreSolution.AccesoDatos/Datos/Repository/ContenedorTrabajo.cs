using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository
{
    public class ContenedorTrabajo : IContenedorTrabajo
    {   // Aqui se esta inyectando el contexto de la base de datos, que es compartido por todos los repositorios
        private readonly ApplicationDbContext _db;

        public ContenedorTrabajo(UserManager<AplicationUser> userManager, ApplicationDbContext db)
        {
            _db = db;

            Categoria = new CategoriaRepository(_db);
            Articulo = new ArticuloRepository(_db);
            Slider = new SliderRepository(_db);
            Usuario = new UsuarioRepository(_db, userManager);
        }
    
        public ICategoriaRepository Categoria { get; private set; }
        public IArticuloRepository Articulo { get; private set; }
        public ISliderRepository Slider { get; private set; }
        public IUsuarioRepository Usuario { get; private set; }

        public void Dispose()
        {
            _db.Dispose(); // liberar los recursos de la memoria, se llama al metodo dispose del contexto de la base de datos
        }

        public void Save() //este metodo es importante porque guarda todo de una sola vez y evita estados de incosistencia
        {
            _db.SaveChanges();
        }
    }
}
