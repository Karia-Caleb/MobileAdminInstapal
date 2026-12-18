using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TestNAVBAR.Controllers
{
    public class AdminFeeController : Controller
    {
        string T24Response = "";
        string selectedchurchbranch = "";
        string _successfailview = "";
        string selectedchurch = "";
        string sql = "";
        Dictionary<string, string> where = new Dictionary<string, string>();
        System.Data.SqlClient.SqlDataReader rd;
        BusinessLogic.Users userdata = new BusinessLogic.Users();
        BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();
        Logic.TCPLogic tcplogic = new Logic.TCPLogic();
        Logic.DMLogic bizzlogic = new Logic.DMLogic();

        public ActionResult Index()
        {
            return View();
        }
        //[NoDirectAccessAttribute]
        //[AcceptVerbs(HttpVerbs.Get)]

        //public ActionResult ModifyRates()
        //{
        //    return View();
        //}
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RegisterAdminFee()
        {
            return View();
        }
        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult RegisterAdminFee(FormCollection collection)
        {
            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            ViewData["adminfee"] = collection["adminfee"];
            ViewData["adminfee"] = collection["adminfee"];

            if (collection["adminfee"].ToString().Length == 0)
            {
                errors.Add("You must ADD the AdminFee.Its Mandatory");
            }

            //Stationcode
            string stationCode = Blogic.RunStringReturnStringValue("select stationcode from Loancodes WHERE username = 'admin'"); ;

            if (errors.Count > 0)
            {
                _successfailview = "RegisterAdminFee";
                ViewData["adminfee"] = collection["adminfee"];
            }
            else
            {
                try
                {
                    DateTime getdate = DateTime.Now;
                    string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
                    data["adminfee"] = collection["adminfee"];

                    //-----------------------------------------------------------
                    data["CreateBy"] = "ADMIN";
                    data["CreateDate"] = dt.ToString();
                    sql = Logic.DMLogic.InsertString("AdminFee", data);
                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The record has been created successfully.");
                        _successfailview = "ChurchRegistrationSuccess";
                    }
                }
                catch
                {
                    _successfailview = "ErrorPage";
                }
            }
            ViewData["ModelErrors"] = errors;
            ViewData["Response"] = response;

            
            return View(_successfailview);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult ModifyRates(string id)
        {
            string _viewToDisplayData = "Error";
            if (id != null)
            {
                //ModifyRegisteredUser
                _viewToDisplayData = "ModifyRates";
                string uniqueID = id.ToString();
                sql = " select * from Loancodes where loantypeid= '" + uniqueID + "'";
                rd = Blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            ViewData["loantypeid"] = rd["loantypeid"];
                            ViewData["loantype"] = rd["loantype"];
                            ViewData["loancode"] = rd["loancode"];
                            ViewData["interestrate"] = rd["interestrate"];
                            ViewData["adminfee"] = rd["adminfee"];


                        }
                    }
                }
            }
            else
            {
                //report the record selection criteria was not right.
                _viewToDisplayData = "ErrorPage";
            }

            return View(_viewToDisplayData);

        }


        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ModifyRates(FormCollection collection, string id)
        {
            string sql = "";
            bool flag = false;
            string EmailAddress = "";
            string PhoneNumber = "";
            string Email_Message = "";
            string SMS_Message = "";
            List<string> errors = new List<string>();

            DateTime getdate = DateTime.Now;
            string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            string _viewToDisplayData = "Error";
            BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data["loantypeid"] = collection["loantypeid"];
                data["interestrate"] = collection["interestrate"].ToString();
                data["adminfee"] = collection["adminfee"].ToString();
                
                sql = "UPDATE Loancodes SET interestrate='" + data["interestrate"] + "',adminfee='" + data["adminfee"] + "' WHERE loantypeid= '" + id + "'";
                flag = Blogic.RunNonQuery(sql);

                if (flag)
                {
                    _viewToDisplayData = "RegisterAdminFee";
                }
            }
            catch
            {
                _viewToDisplayData = "ErrorPage";
            }

            try
            {
                Utilities.Users.ManageAuditTrail(MyGlobalVariables.username, (string)HttpContext.Session["mobile1"], "MAIN OFFICE", "Registered Admin and intr rate for loan id =: " + collection["loantypeid"] + " " + (string)HttpContext.Session["username"], "Parameters", (string)HttpContext.Session["UserHostAddress"], (string)HttpContext.Session["UserHostName"]);
            }

            catch
            {
               
            }

            return View(_viewToDisplayData);
        }

    }


}



