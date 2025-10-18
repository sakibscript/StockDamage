using DAL.EF.Tables;
using DAL.Interfaces;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<StockDamage, int, StockDamage> StockDamageData()
        {
            return new StockDamageRepo();
        }
        public static IRepo<Godown, int, Godown> GodownData()
        {
            return new GodownRepo();
        }
        public static IRepo<SubItemCode, int, SubItemCode> SubItemCodeData()
        {
            return new SubItemCodeRepo();
        }
        public static IRepo<Stock, int, Stock> StockData()
        {
            return new StockRepo();
        }
        public static IRepo<Currency, int, Currency> CurrencyData()
        {
            return new CurrencyRepo();
        }
        public static IRepo<Employee, int, Employee> EmployeeData()
        {
            return new EmployeeRepo();
        }
        public static IStock StockFeatures()
        {
            return new StockRepo();
        }
        public static IStockDamage StockDamageFeatures()
        {
            return new StockDamageRepo();
        }
    }
}

