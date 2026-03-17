using FoodModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FoodModels
{
    public  class Sale
    {
        public int SaleId { get; set; }
        public int TotalAmount {  get; set; }
     
       public int UserId { get; set; }
        
        public DateTime Date { get; set; }
       public SaleStatus Status { get; set; }

    }
}