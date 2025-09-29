using AutoMapper;
using ProjectMVC1.DAL.Models;
using ProjectMVC1.PL.ViewModels;

namespace ProjectMVC1.PL.MappingProfiles
{
    public class EmployeeProfile:Profile
    {
        public EmployeeProfile()
        {
            CreateMap<EmployeeViewModel, Employee>().ReverseMap();

        }
    }
}
