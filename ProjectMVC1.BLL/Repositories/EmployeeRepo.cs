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
    public class EmployeeRepo : GenericRepo<Employee>, IEmployeeRepo
    {
        private readonly ProjectMVC1DbContext dbContext;

        //This ctor dbcontext inj is because error 
        //Error is because clr will generate here parameterless ctor then chaining it to same at parent but there is no parameterless ctor at parent 
        //creating parameterless ctor at parent will be wrong cause i will not do the inj 
        //so the solution is inj here dbcontext will not be injected twice it's just the same inj
        public EmployeeRepo(ProjectMVC1DbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }

        #region Before Generic
        //private readonly ProjectMVC1DbContext dbContext;

        //public EmployeeRepo(ProjectMVC1DbContext dbContext)
        //{
        //    this.dbContext = dbContext;
        //}
        //public int Add(Employee employee)
        //{
        //    throw new NotImplementedException();
        //}

        //public int Delete(Employee employee)
        //{
        //    throw new NotImplementedException();
        //}

        //public IEnumerable<Employee> GetAll()
        //{
        //    throw new NotImplementedException();
        //}

        //public Employee GetById(int id)
        //{
        //    throw new NotImplementedException();
        //}

        //public int Update(Employee employee)
        //{
        //    throw new NotImplementedException();
        //}
        #endregion
        public IQueryable<Employee> GetEmployeesByAddress(string address)
           => dbContext.Employees.Where(e => e.Address == address);

        public IQueryable<Employee> GetEmployeesByName(string name)
        => dbContext.Employees.Where(e => e.Name.ToLower().Contains(name.ToLower()));



    }
}
