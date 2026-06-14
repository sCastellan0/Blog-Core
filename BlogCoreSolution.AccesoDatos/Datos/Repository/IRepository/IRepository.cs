using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository
{
    // Esta es una interfaz generica que se va a implementar en cada uno de los repositorios
    public interface IRepository<T> where T : class 
    {
        T Get(int Id);


        // esto es un metodo flexible porque permite filtrar, ordenar y agregar propiedades de navegación
        IEnumerable<T> GetAll( //aqui es el lista de registro
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string? includeProperties = null

            );

        T GetFirstOrDefault( // Aqui se obtiene un solo registro, el primero que cumpla con la condicion
            Expression<Func<T, bool>> filter = null,
            string? includeProperties = null

            );

        void Add(T entity); // aqui se agrega un nuevo registro a la base de datos
        void Remove(int id); // aqui se elimina un registro de la base de datos, se le pasa el objeto completo
        void Update(T entity);  // aqui se actualiza un registro de la base de datos, se le pasa el objeto completo


    }
}
