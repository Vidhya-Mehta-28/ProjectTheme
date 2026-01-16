using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class DepartmentModel
    {
        [Key]
        [Required]
        public int DepartmentID { get; set; }

        [Required(ErrorMessage ="Name is required")]
        [MaxLength(25)]
        public string DepartmentName { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
    }
}


