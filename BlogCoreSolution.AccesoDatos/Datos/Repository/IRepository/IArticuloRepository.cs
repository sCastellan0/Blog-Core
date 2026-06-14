using BlogCoreSolution.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository
{
    public interface IArticuloRepository : IRepository<Articulo>
    {
        void update(Articulo articulo); // aqui se actualiza un registro de la base de datos,
                                          // se le pasa el objeto completo

        //Metodo para el buscador
        IQueryable<Articulo> AsQueryable();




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
