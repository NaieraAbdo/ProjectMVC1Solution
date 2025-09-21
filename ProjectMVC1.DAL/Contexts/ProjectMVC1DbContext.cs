using Microsoft.EntityFrameworkCore;
using ProjectMVC1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMVC1.DAL.Contexts
{
    public class ProjectMVC1DbContext: DbContext
    {
        public ProjectMVC1DbContext(DbContextOptions<ProjectMVC1DbContext> options):base(options)
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.; Database=ProjectMVC1Db; Trusted_Connection = true; MultipleActiveResultSets= true; ");
        // }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }


    }
}
