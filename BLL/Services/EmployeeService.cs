using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class EmployeeService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Employee, EmployeeDTO>();
                cfg.CreateMap<EmployeeDTO, Employee>();
            });
            return new Mapper(config);
        }

        public static EmployeeDTO Add(EmployeeDTO sd)
        {
            var repo = DataAccessFactory.EmployeeData();
            var data = repo.Add(GetMapper().Map<Employee>(sd));
            return GetMapper().Map<EmployeeDTO>(data);
        }

        public static EmployeeDTO View(int id)
        {
            var repo = DataAccessFactory.EmployeeData();
            var data = repo.View(id);
            return GetMapper().Map<EmployeeDTO>(data);
        }

        public static List<EmployeeDTO> View()
        {
            var repo = DataAccessFactory.EmployeeData();
            var data = repo.View();
            return GetMapper().Map<List<EmployeeDTO>>(data);
        }

        public static EmployeeDTO Edit(EmployeeDTO sd)
        {
            var repo = DataAccessFactory.EmployeeData();
            var data = repo.Edit(GetMapper().Map<Employee>(sd));
            return GetMapper().Map<EmployeeDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.EmployeeData();
            return repo.Delete(id);
        }
    }
}
