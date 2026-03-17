using ConsoleApp3.model;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

using ConsoleApp3.exception;


namespace ConsoleApp3.categoryCRUD
{
    internal class ProductCRUD
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString);

        public string addProduct(Product p)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("spInsertProducts", con);
                cmd.CommandType = CommandType.StoredProcedure;
                    

                cmd.Parameters.AddWithValue("@productName", p.productName);
                cmd.Parameters.AddWithValue("@categoryId", p.categoryId);

                cmd.ExecuteNonQuery();
                return "success";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                con.Close();
            }
        }

        public Product updateProduct(Product p)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "update Product set productName=@productName, categoryId=@categoryId WHERE productId=@productId", con);

                cmd.Parameters.AddWithValue("@productName", p.productName);
                cmd.Parameters.AddWithValue("@categoryId", p.categoryId);
                cmd.Parameters.AddWithValue("@productId", p.productId);

                cmd.ExecuteNonQuery();
                return p;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public string deleteP(int id)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete from Product WHERE productId=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                return "success";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Product> getProduct()
        {
            try
            {

                con.Open();
                SqlCommand cmd = new SqlCommand("select * from Product", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                da.Fill(table);
                List<Product> products = new List<Product>();
                foreach (DataRow drow in table.Rows)
                {
                    Product p = new Product()
                    {
                        productId = int.Parse(drow["productId"].ToString()),
                        productName = drow["productName"].ToString(),
                        categoryId = int.Parse(drow["categoryId"].ToString()),

                    };

                    products.Add(p);
                }
                return products;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }







}

