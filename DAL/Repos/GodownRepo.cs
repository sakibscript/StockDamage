using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class GodownRepo : Repo, IRepo<Godown, int, Godown>
    {
        public Godown Add(Godown obj)
        {
            db.Godowns.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.Godowns.Remove(data);
            return db.SaveChanges() > 0;
        }

        public Godown Edit(Godown obj)
        {
            var data = View(obj.GodownId);
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public Godown View(int id)
        {
            return db.Godowns.Find(id);
        }

        public List<Godown> View()
        {
            return db.Godowns.ToList();
        }
    }
}
