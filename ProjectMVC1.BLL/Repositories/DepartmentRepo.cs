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
    public class DepartmentRepo :GenericRepo<Department> ,IDepartmentRepo
    {
        public DepartmentRepo(ProjectMVC1DbContext dbContext):base(dbContext)
        {
            
        }
        #region Before Generic
        //private readonly ProjectMVC1DbContext dbContext;

        //public DepartmentRepo(ProjectMVC1DbContext dbContext)
        //{
        //    this.dbContext = dbContext;
        //}
        //public int Add(Department department)
        //{
        //    dbContext.Add(department);
        //    return dbContext.SaveChanges();
        //}

        //public int Delete(Department department)
        //{
        //    dbContext.Remove(department);
        //    return dbContext.SaveChanges();
        //}

        //public IEnumerable<Department> GetAll()
        //{
        //    return dbContext.Departments.ToList();
        //}

        //public Department GetById(int id)
        //{
        //   return dbContext.Departments.Find(id);

        //}

        //public int Update(Department department)
        //{
        //    dbContext.Update(department);
        //    return dbContext.SaveChanges();
        //}

        #endregion
    }
}
