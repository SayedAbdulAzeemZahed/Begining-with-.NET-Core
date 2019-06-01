using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Crud_with_.NetCore.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        [Column(TypeName ="nvarchar(250)")]
        [Required(ErrorMessage ="This Feild is Required")]
        [DisplayName("Full Name")]
        public String FullName { get; set; }
        [Column(TypeName = "nvarchar(10)")]
        [DisplayName("Empt. Code")]
        public String EmpCode  { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public String Position { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        [DisplayName("Office  Location")]
        public String OfficeLocation { get; set; }
    }
}
