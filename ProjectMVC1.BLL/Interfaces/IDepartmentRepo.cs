using ProjectMVC1.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectMVC1.BLL.Interfaces
{
    public interface IDepartmentRepo:IGenericRepo<Department>
    {
        ////Before Generic
        
        //IEnumerable<Department> GetAll();
        //Department GetById(int id);

        //int Add (Department department);
        //int Update (Department department);
        //int Delete (Department department);
       
    }
}
