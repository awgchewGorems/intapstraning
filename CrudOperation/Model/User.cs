using System.ComponentModel.DataAnnotations;

namespace CrudOperation.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
       
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

    }
    public class UpdateUser
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Username { get; set; }
    }
}
