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
    public class StockService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Stock, StockDTO>();
                cfg.CreateMap<StockDTO, Stock>();
            });
            return new Mapper(config);
        }

        public static StockDTO Add(StockDTO sd)
        {
            var repo = DataAccessFactory.StockData();
            var data = repo.Add(GetMapper().Map<Stock>(sd));
            return GetMapper().Map<StockDTO>(data);
        }

        public static StockDTO View(int id)
        {
            var repo = DataAccessFactory.StockData();
            var data = repo.View(id);
            return GetMapper().Map<StockDTO>(data);
        }

        public static List<StockDTO> View()
        {
            var repo = DataAccessFactory.StockData();
            var data = repo.View();
            return GetMapper().Map<List<StockDTO>>(data);
        }

        public static StockDTO Edit(StockDTO sd)
        {
            var repo = DataAccessFactory.StockData();
            var data = repo.Edit(GetMapper().Map<Stock>(sd));
            return GetMapper().Map<StockDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.StockData();
            return repo.Delete(id);
        }
        public static object GetBySubItemId(int subItemId)
        {
            var repo = DataAccessFactory.StockFeatures();
            return repo.GetBySubItemId(subItemId);
        }

    }
}
