using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class SubItemCodeRepo : Repo, IRepo<SubItemCode, int, SubItemCode>
    {
        public SubItemCode Add(SubItemCode obj)
        {
            db.SubItemCodes.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.SubItemCodes.Remove(data);
            return db.SaveChanges() > 0;
        }

        public SubItemCode Edit(SubItemCode obj)
        {
            var data = View(obj.SubItemId);
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public SubItemCode View(int id)
        {
            return db.SubItemCodes.Find(id);
        }

        public List<SubItemCode> View()
        {
            return db.SubItemCodes.ToList();
        }
    }
}
