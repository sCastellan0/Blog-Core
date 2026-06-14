using BlogCoreSolution.AccesoDatos.Datos.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace BlogCoreSolution.AccesoDatos.Datos.Repository
{
    //Esta clase es la que habla con el entity framework,
    //es la que se encarga de realizar las operaciones CRUD (Create, Read, Update, Delete)
    //en la base de datos
    public class Repository<T> : IRepository<T> where T : class 
    {

        protected readonly DbContext Context;
        internal DbSet<T> dbSet; // esta es la tabla asociada a la entidad, se puede convertir en Categoria,
                                 // simpre va a estar cambiando
                                 // T es lo que va a ser remplazado por la entidad
        public Repository(DbContext Context) // aqui es donde se hace la inyeccion de dependencias
        {
            this.Context = Context;
            this.dbSet = Context.Set<T>(); 

        }

        public void Add(T entity)
        {
       
            dbSet.Add(entity);//aqui se agrega la entidad al contexto, pero no se guaradan
       
        }

        public T Get(int Id)
        {
            return dbSet.Find(Id); // aqui se busca la entidad por su id, y se devuelve
        }

        public IEnumerable<T> GetAll(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string? includeProperties = null)
        {
            // se creara una consulta IQueryable a partir del DbSet del contexto
            IQueryable<T> query = dbSet;

            // se aplica el filtro si se proporciona
            if (filter != null)
            {
                query = query.Where(filter);
            }

            // se incluyen las propiedades de navegación si se proporcionan
            if (includeProperties != null)
            {   // se dividen la cadena de propiedades por coma y se intera sobre ellas
                foreach (var includeProperty in includeProperties
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }
            // se aplica el ordenamiento si se proporciona
            if (orderBy!= null)
            {
                //se ejecuta la función de ordenamiento y se convierte la consulta a una lista a una lista
                return orderBy(query).ToList();
            }
            // Si no se  proporciona ordenamiento, simplemente se convierte la consulta en una lista
            return query.ToList();
        }

        public T? GetFirstOrDefault(Expression<Func<T, bool>> filter = null, string? includeProperties = null)
        {
            // se creara una consulta IQueryable a partir del DbSet del contexto
            IQueryable<T> query = dbSet;

            // se aplica el filtro si se proporciona
            if (filter != null)
            {
                query = query.Where(filter);
            }
            // se incluyen las propiedades de navegación si se proporcionan
            if (includeProperties != null)
            {   // se dividen la cadena de propiedades por coma y se intera sobre ellas
                foreach (var includeProperty in includeProperties
                    .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProperty);
                }
            }

            // Si no se  proporciona ordenamiento, simplemente se convierte la consulta en una lista
            return query.FirstOrDefault();
        }

        public void Remove(int id)
        {
            T entityToRemove = dbSet.Find(id); // aqui se busca la entidad por su id, y se devuelve
            if (entityToRemove != null)
            {
                dbSet.Remove(entityToRemove);
            }

        }


        public void Update(T entity)
        {
            dbSet.Update(entity); // aqui se elimina la entidad del contexto
        }
    }
}
