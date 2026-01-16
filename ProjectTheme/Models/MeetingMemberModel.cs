using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class MeetingMemberModel
    {
        [Key]
        [Required]
        public int MeetingMemberID { get; set; }
        public int MeetingID { get; set; }
        public int StaffID { get; set; }

        [Required(ErrorMessage ="Attendance required")]
        public bool IsPresent { get; set; }
        public string? Remarks { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
    }
}
