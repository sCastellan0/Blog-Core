using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository
{
    public interface ICategoriaRepository :IRepository<Categoria>
    {
        void update(Categoria categoria); // aqui se actualiza un registro de la base de datos,
                                          // se le pasa el objeto completo

        IEnumerable<SelectListItem> GetListaCategorias();



        // ¿Por qué el método Update NO va en el repositorio genérico?
        /*
        Cada entidad se actualiza de manera diferente
        
        Categoría --> Nombre, Orden
        Post --> Titulo, Contenido, Imagen, Fecha

        Usuario --> Datos distiontos

        No todas las propiedades se deben actualizar, algunas se ignoran, otras se calculas, otras no se tocan nunca

        Evita errores 
        
        Update(entity) genérico --> puede marcar todo como modificado
        
        Riesgo de sobreescribir datos sin querer

         */


    }
}
