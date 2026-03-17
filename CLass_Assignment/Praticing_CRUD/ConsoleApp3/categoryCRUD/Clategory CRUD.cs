using ConsoleApp3.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.Net;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Data;
using System.Security.Cryptography;


namespace ConsoleApp3.categoryCRUD
{
    internal class Category_CRUD
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MyConn"].ConnectionString);

        public void addcategory(category c)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand($"insert into categories values ('" + c.name + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();

        }
        public string UpdateCategory(category c)
        {
            try{
                con.Open();
                SqlCommand cmd = new SqlCommand(
              "UPDATE Categories SET [name] = '" + c.name + "' WHERE id = " + c.id,
              con);
                cmd.ExecuteNonQuery();
                return "success";


            }
            catch (Exception ex){ 

                return ex.Message; ;
            }
            finally
            {
                con.Close(); 
            }

        }
        public string  DeleteCategory(int id)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM  categories WHERE id='" + id + "'", con);
                cmd.ExecuteNonQuery();
                return "sucess";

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
        public List<category> read()
        {
            SqlDataAdapter da = new SqlDataAdapter("select  * from  categories", con);
            DataTable table= new DataTable();
            da.Fill(table);
            List<category> anss=new List<category>();
            foreach (DataRow  drow in table.Rows )
            {

                category c= new category();
                c.id = int.Parse(drow["id"].ToString());
                c.name = drow["name"].ToString();
                anss.Add(c);


            }
            return anss;
        }
            
     }
}

