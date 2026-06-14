using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository
{
    public interface IContenedorTrabajo : IDisposable // se usa para liberar los recursos de la memoria

    {
        // Aqui se deben ir agregando los diferentes repositorios 

        ICategoriaRepository Categoria { get; }
        IArticuloRepository Articulo { get; }
        ISliderRepository Slider { get; }
        IUsuarioRepository Usuario { get; }


        void Save(); 
    }
}
