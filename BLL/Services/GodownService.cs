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
    public class GodownService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Godown, GodownDTO>();
                cfg.CreateMap<GodownDTO, Godown>();
            });
            return new Mapper(config);
        }

        public static GodownDTO Add(GodownDTO sd)
        {
            var repo = DataAccessFactory.GodownData();
            var data = repo.Add(GetMapper().Map<Godown>(sd));
            return GetMapper().Map<GodownDTO>(data);
        }

        public static GodownDTO View(int id)
        {
            var repo = DataAccessFactory.GodownData();
            var data = repo.View(id);
            return GetMapper().Map<GodownDTO>(data);
        }

        public static List<GodownDTO> View()
        {
            var repo = DataAccessFactory.GodownData();
            var data = repo.View();
            return GetMapper().Map<List<GodownDTO>>(data);
        }

        public static GodownDTO Edit(GodownDTO sd)
        {
            var repo = DataAccessFactory.GodownData();
            var data = repo.Edit(GetMapper().Map<Godown>(sd));
            return GetMapper().Map<GodownDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.GodownData();
            return repo.Delete(id);
        }
    }
}
