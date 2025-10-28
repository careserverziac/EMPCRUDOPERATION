using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace EmployeeCRUDMVC.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please enter employee name")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter designation")]
        [StringLength(100)]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Please enter salary")]
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Please enter department name")]
        [StringLength(50)]
        public string Department { get; set; }
    }
}

