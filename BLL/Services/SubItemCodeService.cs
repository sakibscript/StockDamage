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
    public class SubItemCodeService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<SubItemCode, SubItemCodeDTO>();
                cfg.CreateMap<SubItemCodeDTO, SubItemCode>();
            });
            return new Mapper(config);
        }

        public static SubItemCodeDTO Add(SubItemCodeDTO sd)
        {
            var repo = DataAccessFactory.SubItemCodeData();
            var data = repo.Add(GetMapper().Map<SubItemCode>(sd));
            return GetMapper().Map<SubItemCodeDTO>(data);
        }

        public static SubItemCodeDTO View(int id)
        {
            var repo = DataAccessFactory.SubItemCodeData();
            var data = repo.View(id);
            return GetMapper().Map<SubItemCodeDTO>(data);
        }

        public static List<SubItemCodeDTO> View()
        {
            var repo = DataAccessFactory.SubItemCodeData();
            var data = repo.View();
            return GetMapper().Map<List<SubItemCodeDTO>>(data);
        }

        public static SubItemCodeDTO Edit(SubItemCodeDTO sd)
        {
            var repo = DataAccessFactory.SubItemCodeData();
            var data = repo.Edit(GetMapper().Map<SubItemCode>(sd));
            return GetMapper().Map<SubItemCodeDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.SubItemCodeData();
            return repo.Delete(id);
        }
    }
}
