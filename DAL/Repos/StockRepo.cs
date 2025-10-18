using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class StockRepo : Repo, IRepo<Stock, int, Stock>, IStock
    {
        public Stock Add(Stock obj)
        {
            db.Stocks.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.Stocks.Remove(data);
            return db.SaveChanges() > 0;
        }

        public Stock Edit(Stock obj)
        {
            var data = View(obj.StockId);
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public Stock View(int id)
        {
            return db.Stocks.Find(id);
        }

        public List<Stock> View()
        {
            return db.Stocks.ToList();

        }

        public object GetBySubItemId(int subItemId)
        {
            var data = (from s in db.Stocks
                        join si in db.SubItemCodes on s.SubItemId equals si.SubItemId
                        where s.SubItemId == subItemId
                        select new
                        {
                            s.StockId,
                            si.SubItemCodeNo,
                            si.SubItemName,
                            si.Unit,
                            s.StockQuantity
                        }).FirstOrDefault();

            return data;
        }
    }
}
