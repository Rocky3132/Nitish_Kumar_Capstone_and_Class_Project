using FoodModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FoodModels
{
    public class Food
    {
        public int Id { get; set; }

        [ForeignKey("categ")]

        public int CategId { get; set; }
        public Category? categ { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
    }
}
