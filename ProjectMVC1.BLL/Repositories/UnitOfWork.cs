using ProjectMVC1.BLL.Interfaces;
using ProjectMVC1.DAL.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMVC1.BLL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProjectMVC1DbContext dbContext;

        public UnitOfWork(ProjectMVC1DbContext dbContext)
        {
            EmployeeRepo = new EmployeeRepo(dbContext);
            DepartmentRepo = new DepartmentRepo(dbContext);
            this.dbContext = dbContext;
        }
        public IEmployeeRepo EmployeeRepo { get; set; }
        public IDepartmentRepo DepartmentRepo { get; set; }

        public int Complete()
        => dbContext.SaveChanges();
        

        public void Dispose()
           => dbContext.Dispose();
        
    }
}
