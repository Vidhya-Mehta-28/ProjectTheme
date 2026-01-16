using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class StaffModel
    {
        [Key]
        [Required]
        public int StaffID { get; set; }
        public int DepartmentID { get; set; }

        [Required(ErrorMessage ="Staff name is required")]
        [MaxLength(25)]
        public string StaffName { get; set; }

        [Required(ErrorMessage ="Mobile no is required")]
        [MaxLength(10)]
        public int MobileNo { get; set; }

        [Required(ErrorMessage ="Email is required")]
        [RegularExpression(@"^\S+@\S+\.\S+$")]
        public string EmailAddress { get; set; }
        public string? Remarks { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
    }
}
