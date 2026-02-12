using Microsoft.AspNetCore.Mvc;
using Tradeapp.Model;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Identity.Client;

namespace Tradeapp.Controllers
{
    public class HomeController : Controller
    {
        List<Class1> products;


        public HomeController()
        {
            products = new List<Class1>();
            products.Add(new Class1 { PId = 1, Name = "iPhone 17 Pro", Price = 120000, imgpath = "1.jpeg" });
            products.Add(new Class1 { PId = 2, Name = "iPhone 16 Pro max", Price = 1100000, imgpath = "2.jpeg" });
            products.Add(new Class1 { PId = 3, Name = "iPhone 11 mini", Price = 10030, imgpath = "3.jpeg" });
            products.Add(new Class1 { PId = 4, Name = "iPhone 11 mini", Price = 10030, imgpath = "4.jpeg" });

        }
        public IActionResult Index()
        {
            //SqlConnection sqlConnection = new SqlConnection();
            //sqlConnection.ConnectionString = " Integrated Security =SSPI;Persist Security Info=False;Initial Catalog= WEBBING;Data Source=(localdb)\MSSQLLocalDB;TrustServerCertificate=True ";
            //sqlConnection.Open();
            //SqlCommand sqlCommand = new SqlCommand();
            //sqlCommand.CommandText = "SELECT name FROM sys.tables WHERE name = 'ITEMS';";
            //sqlCommand.Connection = sqlConnection;
            //SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            //DataSet dataSet = new DataSet();
            //sqlDataAdapter.Fill(dataSet);




            //Class1 meth = new Class1();
            //{
            //    meth.Name = "Imac and ipad ";
            //    meth.Price = 120000;
            //}



            //List<Class1> content = new List<Class1>();

            //content.Add(new Class1 { Name = "iPhone 17 Pro", Price = 120000 });


            //ViewBag.ContentList = content;

            TempData["Name"] = "IPhone gadgets";
            TempData["Description"] = "This is product made by apple";






            //List<Productseller> content1 = new List<Productseller>();
            //content1.Add(new Productseller
            //{
            //    product = new Class1 { Name = "iPhone 17 Pro", Price = 120000 },
            //    seller = new Seller { Sellerid = 1, SellerAddress = "chennai" }
            //});



            return View(products);


        }
        public IActionResult About()

        {
            Class1 content = new Class1() { Name = "iPhone 17 Pro", Price = 120000 };

            Seller value = new Seller();
            value.Sellerid = 1;
            value.SellerAddress = "chennai";

            return View((value, content));
        }

        public IActionResult Details(int Id)
        {
            TempData["Description"] = "This is product made by apple";
            Class1 values = new Class1();
            if (products != null)
            {
                values = products.Where(x => x.PId == Id).FirstOrDefault();
            }
            return View(values);

        }
        public IActionResult Forms()
        {
            return View();
        }

        public IActionResult Edit()
        {


            Class1 items = new Class1();
            return View(items);
        }

        [HttpPost]
        public IActionResult Savedata(Class1 post)
        {

            try
            {
                
                    SqlConnection sqlConnection = new SqlConnection();
                    sqlConnection.ConnectionString = " Integrated Security =SSPI;Persist Security Info=False;Initial Catalog= WEBBING;Data Source=(localdb)\\MSSQLLocalDB;TrustServerCertificate=True ";
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand();
                    sqlCommand.CommandText = "INSERT INTO APPS1(PNAME,PPRICE,IMGP)VALUES(@PName,@PPrice,@Imgp)";
                    sqlCommand.Connection = sqlConnection;
                    sqlCommand.Parameters.AddWithValue("@PName", post.Name);
                    sqlCommand.Parameters.AddWithValue("@PPrice", post.Price);
                    sqlCommand.Parameters.AddWithValue("@Imgp", post.imgpath);

                    int VALUE = sqlCommand.ExecuteNonQuery();

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


             
            return View("Edit");
            
        }
        [HttpPost]
        public IActionResult Delete(Class1 post)
        {
            return View("Edit");
        }
        [HttpPost]
        public IActionResult Update(Class1 post)
        {
            return View("Edit");
        }
    }

}