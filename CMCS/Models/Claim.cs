using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMCS.Models
{
    public class Claim
    {
        public int ClaimID { get; set; }
        public int LecturerID { get; set; }

        [Range(1, 40, ErrorMessage = "Hours worked must be between 1 and 40.")]
        public decimal HoursWorked { get; set; }
        [Range(50, 500, ErrorMessage = "Hourly rate must be between R50 and R500.")]
        public decimal HourlyRate { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal TotalAmount { get; private set;  } 
        public string AdditionalNotes { get; set; }
        public string? ApproverNotes { get; set; }
        public string Status { get; set; }
        public DateTime SubmissionDate { get; set; }

        [ForeignKey("LecturerID")]
        public Lecturer Lecturer { get; set; } = null!;

        public ICollection<ClaimDocument> ClaimDocuments { get; set; } = new List<ClaimDocument>();
    }

    public class ClaimDocument
    {
        [Key]
        public int DocumentID { get; set; }

        [Required]
        public int ClaimID { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string FilePath { get; set; } = null!;

        [Required]
        public DateTime UploadedDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("ClaimID")]
        public Claim Claim { get; set; } = null!;
    }
}
