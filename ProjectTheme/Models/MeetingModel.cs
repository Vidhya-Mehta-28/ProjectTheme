using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class MeetingModel
    {
        [Key]
        [Required]
        public int MeetingID { get; set; }

        [Required(ErrorMessage ="Meeting Date is required")]
        public DateTime MeetingDate { get; set; }
        public int MeetingVenueID { get; set; }
        public int MeetingTypeID { get; set; }
        public int DepartmentID { get; set; }
        public string? MeetingDescription { get; set; }
        public string? DocumentPath { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
        public bool? IsCancelled { get; set; }
        public DateTime? CancellationDateTime { get; set; }
        public string? CancellationReason { get; set; }
    }
}
