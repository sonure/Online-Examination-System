using System.ComponentModel.DataAnnotations;

namespace Core_shoppingcart.Models
{
    public class Login
    {
        [Key]


        [StringLength(50)]
        [DataType(DataType.EmailAddress, ErrorMessage = "Wrong Email Address")]
        public string Email { get; set; }

        [StringLength(50,MinimumLength =5,ErrorMessage ="Wrong password ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [StringLength(50, MinimumLength = 5, ErrorMessage = "Wrong password ")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password",ErrorMessage = "Password not matched")]
        public string CPassword { get; set; }

    }
}
