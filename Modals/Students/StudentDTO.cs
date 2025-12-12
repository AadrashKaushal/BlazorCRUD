using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Modals.Students
{
    public class StudentDTO
    {
        public string id { get; set; } = "";

        [Required(ErrorMessage ="Name is required .")]
        public string fullName { get; set; } = "";
        [Required(ErrorMessage = "Class Name is required .")]
        public string className { get; set; } = "";

        [Required]
        [Range(1, 1000, ErrorMessage = "Roll Number must be between 1 and 1000")]
        public int rollNo { get; set; }
        public bool isActive { get; set; } = true;

    }
}
