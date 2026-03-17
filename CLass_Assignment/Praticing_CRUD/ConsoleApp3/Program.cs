using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ConsoleApp3.categoryCRUD;


using ConsoleApp3.model;
using ConsoleApp3.exception;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductCRUD pro = new ProductCRUD();

            Product p = new Product()
            {
                productName = "banana",
                categoryId = 1,
                productId = 2


            };
            pro.addProduct(p);



        }
    }
}

