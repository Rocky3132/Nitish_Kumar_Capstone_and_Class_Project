using FoodModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FoodModels
{
    public class Cart
    {
        public int Id { get; set; }

        [ForeignKey("food")]
        public int  FoodId {  get; set; }
        public Food? food {  get; set; }
        public int Qty { get; set; }
        public int Price { get; set; }
        public int TotalAmount { get; set; }
        public int CustomerId { get; set; }
    }
}
