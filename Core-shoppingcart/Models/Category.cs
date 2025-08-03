using System.ComponentModel.DataAnnotations;

namespace Core_shoppingcart.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        [StringLength(50,MinimumLength =3,ErrorMessage ="min 3 Char required")]
        [Display(Name ="Category Name")]
        public string CName { get; set; }

             
        [StringLength(50, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        public string slug { get; set; }


    }
}
