using System;
using System.ComponentModel.DataAnnotations;

namespace PartsUnlimited.Models // ILineItem is used by both CartItem and OrderDetail, so it is defined in the Models folder
{
    public class CartItem : ILineItem // CartItem is used to represent an item in the shopping cart, and it implements the ILineItem interface which defines common properties for line items in both the cart and orders.
    {
        [Key] // The CartItemId property is marked with the [Key] attribute, indicating that it is the primary key for the CartItem entity in the database. This allows Entity Framework to recognize it as the unique identifier for each cart item.
        public int CartItemId { get; set; }

        [Required]
        public string CartId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DateCreated { get; set; }

        public virtual Product Product { get; set; } // The Product property is a navigation property that allows access to the related Product entity. This enables lazy loading of the product details when working with a CartItem, allowing you to retrieve information about the product associated with the cart item when needed.
    }
}