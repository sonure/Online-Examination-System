using System.ComponentModel.DataAnnotations;

namespace Core_shoppingcart.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [StringLength(50, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        [Display(Name ="Product name")]
        public string PName { get; set; }



        [StringLength(50, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        [Display(Name = "Company name")]
        public string PCName { get; set; }

        public int price { get; set; }
        [Display(Name ="Inventory Date")]
        public DateTime InvDate { get; set; }
        [StringLength(40)]
        public string PImage { get; set; }


        [StringLength(150, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        [Display(Name = "short Description")]
        public string SDescription { get; set; }

        [StringLength(150, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        [Display(Name = "long Description")]
        public string LDescription { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "min 3 Char required")]
        public string slug { get; set; }

        public int CategoryId { get; set; }
         public Category Category { get; set; }
    }
} 
