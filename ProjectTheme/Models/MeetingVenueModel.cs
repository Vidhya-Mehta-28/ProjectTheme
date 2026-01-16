using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class MeetingVenueModel
    {
        [Key]
        [Required]
        public int MeetingVenueID { get; set; }

        [Required(ErrorMessage ="Meeting venue name")]
        [MaxLength(25)]
        public string MeetingVenueName { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
    }
}
