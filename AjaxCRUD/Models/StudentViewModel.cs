using System.ComponentModel.DataAnnotations;

namespace AjaxCRUD.Models
{
    public class StudentViewModel
    {
        public int StudentID { get; set; }

        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can be 50 characters at most.")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(50, ErrorMessage = "Email can be 50 characters at most.")]
        public string Email { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentID { get; set; }

        public string DepartmentName { get; set; }
    }
}
