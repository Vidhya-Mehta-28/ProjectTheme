using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectTheme.Models
{
    public class MeetingTypeModel
    {
        [Key]
        [Required]
        public int MeetingTypeID { get; set; }

        [Required(ErrorMessage ="Meeting type is required")]
        [MaxLength(25)]
        public string MeetingTypeName { get; set; }
        public string Remarks { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Created { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Modified { get; set; }
    }
}
