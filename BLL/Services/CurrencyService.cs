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
    public class CurrencyService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Currency, CurrencyDTO>();
                cfg.CreateMap<CurrencyDTO, Currency>();
            });
            return new Mapper(config);
        }

        public static CurrencyDTO Add(CurrencyDTO sd)
        {
            var repo = DataAccessFactory.CurrencyData();
            var data = repo.Add(GetMapper().Map<Currency>(sd));
            return GetMapper().Map<CurrencyDTO>(data);
        }

        public static CurrencyDTO View(int id)
        {
            var repo = DataAccessFactory.CurrencyData();
            var data = repo.View(id);
            return GetMapper().Map<CurrencyDTO>(data);
        }

        public static List<CurrencyDTO> View()
        {
            var repo = DataAccessFactory.CurrencyData();
            var data = repo.View();
            return GetMapper().Map<List<CurrencyDTO>>(data);
        }

        public static CurrencyDTO Edit(CurrencyDTO sd)
        {
            var repo = DataAccessFactory.CurrencyData();
            var data = repo.Edit(GetMapper().Map<Currency>(sd));
            return GetMapper().Map<CurrencyDTO>(data);
        }

        public static bool Delete(int id)
        {
            var repo = DataAccessFactory.CurrencyData();
            return repo.Delete(id);
        }
    }
}
