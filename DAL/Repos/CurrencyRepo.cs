using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class CurrencyRepo : Repo, IRepo<Currency, int, Currency>
    {
        public Currency Add(Currency obj)
        {
            db.Currencies.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.Currencies.Remove(data);
            return db.SaveChanges() > 0;
        }

        public Currency Edit(Currency obj)
        {
            var data = View(obj.CurrencyId);
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public Currency View(int id)
        {
            return db.Currencies.Find(id);
        }

        public List<Currency> View()
        {
            return db.Currencies.ToList();
        }
    }
}
