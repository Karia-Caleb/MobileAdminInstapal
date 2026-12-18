

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;
//using TestNAVBAR.Models;

using System;
using System.Web;
using System.Web.Mvc;
using TestNAVBAR.Models;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Xml;
using BusinessLogic;
using System.Data.SqlClient;

namespace TestNAVBAR.Controllers
{


    public class Index : Controller
    {
        string _successfailview = "";
        string sql = "";
        System.Data.SqlClient.SqlDataReader rd;
        BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();
        Logic.TCPLogic tcplogic = new Logic.TCPLogic();
        Logic.DMLogic bizzlogic = new Logic.DMLogic();
        //[HttpPost]
        //[AllowAnonymous]
        //[ValidateAntiForgeryToken]
        //[NoDirectAccessAttribute]



        public ActionResult GetNewChatPosts()
        {

            var list = GetCustomers();

            return Json(list);
        }


        public List<Customer> GetCustomers()
        {
            BusinessLogic.Users userdata = new BusinessLogic.Users();
            // System.Data.SqlClient.SqlDataReader rd;
            BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();
            {

                {

                    List<Customer> customers = new List<Customer>();
                    string test = ("SELECT TOP 10 * FROM loanapplications");

                    using (SqlDataReader sdr = Blogic.RunQueryReturnDataReader(test))
                    {
                        while (sdr.Read())
                        {
                            customers.Add(new Customer
                            {
                                CustomerId = sdr["loanid"].ToString(),
                                ContactName = sdr["loanref"].ToString(),
                                City = sdr["borrowerid"].ToString(),
                                Country = sdr["borrowerphone"].ToString(),
                                PostalCode = sdr["borrowerphone"].ToString(),
                                Phone = sdr["borrowerphone"].ToString(),
                                Fax = sdr["borrowerphone"].ToString(),
                            });
                        }
                    }
                    //sdr.Close();
                    return customers;
                }
            }
        }

        public class Customer
        {
            public string CustomerId { get; set; }
            public string ContactName { get; set; }
            public string City { get; set; }
            public string Country { get; set; }
            public string PostalCode { get; set; }
            public string Phone { get; set; }
            public string Fax { get; set; }
        }



        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult view360()
        {
            
            return PartialView("_360view");
        }

        [AcceptVerbs(HttpVerbs.Post)]

        public ActionResult view360(FormCollection collection)
        {
            string _viewtoDisplay = "";
            List<string> errors = new List<string>();
            { 
            
            }
            return View(_viewtoDisplay);
        }
        

    

}
}