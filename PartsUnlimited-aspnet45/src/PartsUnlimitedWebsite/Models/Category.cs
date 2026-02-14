using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PartsUnlimited.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }
        //Chacge 1: The Category class has a Name property which is marked as required using the [Required] attribute. This means that when creating or updating a Category, the Name field must be provided and cannot be null or empty. This is important for ensuring that each category has a valid name in the application.
        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public List<Product> Products { get; set; }
    }
}