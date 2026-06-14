using BlogCoreSolution.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository
{
    public interface IUsuarioRepository 
    {

        AplicationUser Obtenerusuario(string IdUsuario);
        IEnumerable<AplicationUser> ObtenerTodos(string idUsuarioActual);
        void BloquarUsuario(string IdUsuario);
        void DesbloquearUsuario(string IdUsuario);

       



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
