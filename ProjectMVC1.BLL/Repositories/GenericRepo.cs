using Microsoft.EntityFrameworkCore;
using ProjectMVC1.BLL.Interfaces;
using ProjectMVC1.DAL.Contexts;
using ProjectMVC1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMVC1.BLL.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T :class
    {
        private readonly ProjectMVC1DbContext dbContext;

        public GenericRepo(ProjectMVC1DbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void Add(T item)
        {
            dbContext.Add(item);
            //return dbContext.SaveChanges();
        }

        public void Delete(T item)
        {
            dbContext.Remove(item);
            //return dbContext.SaveChanges();
        }

        public IEnumerable<T> GetAll()
        {
            if(typeof(T) == typeof(Employee)){
                return (IEnumerable<T>)dbContext.Employees.Include(e => e.Department);
            }
            return dbContext.Set<T>().ToList(); //Error need constrain on T to be class
        }

        public T GetById(int id)
        {
           return dbContext.Set<T>().Find(id);
        }

        public void Update(T item)
        {
            dbContext.Update(item);
            //return dbContext.SaveChanges();
        }
    }
}
