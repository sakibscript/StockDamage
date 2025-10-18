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
    public class StockDamageService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<StockDamage, StockDamageDTO>();
                cfg.CreateMap<StockDamageDTO, StockDamage>();
            });
            return new Mapper(config);
        }

        public static StockDamageDTO Add(StockDamageDTO sd)
        {
            var repo = DataAccessFactory.StockDamageData();
            var data = repo.Add(GetMapper().Map<StockDamage>(sd));
            return GetMapper().Map<StockDamageDTO>(data);
        }

        public static StockDamageDTO View(int id)
        {
            var repo = DataAccessFactory.StockDamageData();
            var data = repo.View(id);
            return GetMapper().Map<StockDamageDTO>(data);
        }

        public static List<StockDamageDTO> View()
        {
            var repo = DataAccessFactory.StockDamageData();
            var data = repo.View();
            return GetMapper().Map<List<StockDamageDTO>>(data);
        }

        public static StockDamageDTO Edit(StockDamageDTO sd)
        {
            var repo = DataAccessFactory.StockDamageData();
            var data = repo.Edit(GetMapper().Map<StockDamage>(sd));
            return GetMapper().Map<StockDamageDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.StockDamageData();
            return repo.Delete(id);
        }

        public static bool SaveStockDamages(List<StockDamageDTO> damageEntries)
        {
            var repo = DataAccessFactory.StockDamageFeatures();
            var entityList = GetMapper().Map<List<StockDamage>>(damageEntries);
            bool result = repo.Save(entityList);

            return result;
        }

    }
}
