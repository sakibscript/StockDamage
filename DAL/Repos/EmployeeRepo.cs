using DAL.EF.Tables;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class EmployeeRepo : Repo, IRepo<Employee, int, Employee>
    {
        public Employee Add(Employee obj)
        {
            db.Employees.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public bool Delete(int id)
        {
            var data = View(id);
            db.Employees.Remove(data);
            return db.SaveChanges() > 0;
        }

        public Employee Edit(Employee obj)
        {
            var data = View(obj.EmployeeId);
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return obj;
        }

        public Employee View(int id)
        {
            return db.Employees.Find(id);
        }

        public List<Employee> View()
        {
            return db.Employees.ToList();
        }
    }
}
