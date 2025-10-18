using DAL.EF.Tables;
using DAL.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class StockDamageRepo : Repo, IRepo<StockDamage, int, StockDamage>, IStockDamage
    {
        public StockDamage Add(StockDamage sd)
        {
            db.StockDamages.Add(sd);
            db.SaveChanges();
            return sd;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.StockDamages.Remove(data);
            return db.SaveChanges() > 0;
        }

        public StockDamage Edit(StockDamage sd)
        {
            var data = View(sd.StockDamageId);
            db.Entry(data).CurrentValues.SetValues(sd);
            db.SaveChanges();
            return sd;
        }

        public StockDamage View(int id)
        {
            return db.StockDamages.Find(id);
        }

        public List<StockDamage> View()
        {
            return db.StockDamages.ToList();
        }

        public bool Save(List<StockDamage> entries)
        {
            try
            {
                string jsonEntries = JsonConvert.SerializeObject(entries);

                var jsonParam = new SqlParameter("@DamageEntries", System.Data.SqlDbType.NVarChar)
                {
                    Value = jsonEntries
                };

                db.Database.ExecuteSqlCommand("EXEC SP_StockDamage_Save @DamageEntries", jsonParam);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving stock damages: " + ex.Message);
                return false;
            }
        }
    }
}
