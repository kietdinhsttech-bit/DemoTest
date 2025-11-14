using System.ComponentModel.DataAnnotations;

namespace DemoWebApp.Models.DTOs
{
    public class UserRequest
    {
        [MaxLength(8, ErrorMessage = "Id tối đa 8 ký tự")]
        public string Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Gender { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}
