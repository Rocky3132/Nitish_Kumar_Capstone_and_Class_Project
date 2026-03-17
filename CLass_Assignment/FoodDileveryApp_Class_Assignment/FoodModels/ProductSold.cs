using FoodModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FoodModels
{
   
       
    public class ProductSold
    {
        public int ProductId { get; set; }
        public int SaleId { get; set; }

        public int Qty { get; set; }

        public decimal TotalProductAmount { get; set; }

        public string Status { get; set; }
    }


}

