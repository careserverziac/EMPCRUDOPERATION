using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using EmployeeCRUDMVC.Models;

namespace EmployeeApp.Models
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext() : base("name=EmployeeDBContext")
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
