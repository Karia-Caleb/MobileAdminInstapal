using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Mail;
using System.Text;

namespace TestNAVBAR.Controllers
{
    public class EmployersController : Controller
    {
        // GET: /Station/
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
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RegisterEmployers()
        {
            return View();
        }

        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult approveempler()
        {
            return View();
        }


        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RegisterInsurances()
        {
            return View();
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RegisterInsurances(FormCollection collection)
        {
            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            ViewData["name"] = collection["name"];
            ViewData["Location"] = collection["Location"];
            ViewData["ContactPerson"] = collection["ContactPerson"];
            // ViewData["HRemail"] = collection["HRemail"];

            if (collection["name"].ToString().Length == 0)
            {
                errors.Add("You must ADD the name.Its Mandatory");
            }

            string codeExists = Blogic.RunStringReturnStringValue("select * from Insurance WHERE name = '" + collection["name"].ToString().Trim() + "'");

            if (codeExists != "" && codeExists != "0")
            {
                errors.Add("Please MAKE SURE the name are unique for each employer.This name record already exists for another employer.");
            }


            if (collection["Location"].ToString().Length == 0)
            {
                errors.Add("You must ADD the Location.Its Mandatory");
            }

            if (String.IsNullOrEmpty(collection["ContactPerson"]))
            {
                errors.Add("You must ADD the ContactPerson.Its Mandatory for notificiations.");
            }

            //if (String.IsNullOrEmpty(collection["HRemail"]))

            //{
            //    errors.Add("You must ADD the HRemail.Its Mandatory");
            //}

            //Stationcode
            string stationCode = Blogic.RunStringReturnStringValue("select stationcode from Insurance "); ;

            if (errors.Count > 0)
            {
                _successfailview = "RegisterInsurances";
                ViewData["name"] = collection["name"];
                ViewData["Location"] = collection["Location"];
                ViewData["ContactPerson"] = collection["ContactPerson"];
                //   ViewData["HRemail"] = collection["HRemail"];

            }
            else
            {
                try
                {
                    DateTime getdate = DateTime.Now;
                    string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
                    data["name"] = collection["name"];
                    data["Location"] = collection["Location"];
                    data["ContactPerson"] = collection["ContactPerson"];
                    //data["HRemail"] = collection["HRemail"];
                    data["CreateBy"] = "ADMIN";
                    data["CreateDate"] = dt.ToString();
                    sql = Logic.DMLogic.InsertString("Insurance", data);
                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The Insurance  has been created successfully.");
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

        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RegisterBanks()
        {
            return View();
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RegisterBanks(FormCollection collection)
        {
            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            ViewData["Bankname"] = collection["Bankname"];
            ViewData["Location"] = collection["Location"];
            ViewData["Bankcode"] = collection["Bankcode"];
            // ViewData["HRemail"] = collection["HRemail"];

            if (collection["Bankname"].ToString().Length == 0)
            {
                errors.Add("You must ADD the Bankname.Its Mandatory");
            }

            string codeExists = Blogic.RunStringReturnStringValue("select * from Banks WHERE Bankname = '" + collection["Bankname"].ToString().Trim() + "'");

            if (codeExists != "" && codeExists != "0")
            {
                errors.Add("Please MAKE SURE the Bankname are unique for each employer.This Bankname record already exists for another employer.");
            }


            if (collection["Location"].ToString().Length == 0)
            {
                errors.Add("You must ADD the Location.Its Mandatory");
            }

            if (String.IsNullOrEmpty(collection["Bankcode"]))
            {
                errors.Add("You must ADD the Bankcode.Its Mandatory for notificiations.");
            }

            //if (String.IsNullOrEmpty(collection["HRemail"]))

            //{
            //    errors.Add("You must ADD the HRemail.Its Mandatory");
            //}

            //Stationcode
            string stationCode = Blogic.RunStringReturnStringValue("select stationcode from Banks "); ;

            if (errors.Count > 0)
            {
                _successfailview = "RegisterBanks";
                ViewData["Bankname"] = collection["Bankname"];
                ViewData["Location"] = collection["Location"];
                ViewData["Bankcode"] = collection["Bankcode"];
                //   ViewData["HRemail"] = collection["HRemail"];

            }
            else
            {
                try
                {
                    DateTime getdate = DateTime.Now;
                    string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
                    data["Bankname"] = collection["Bankname"];
                    data["Location"] = collection["Location"];
                    data["Bankcode"] = collection["Bankcode"];
                    //data["HRemail"] = collection["HRemail"];
                    data["CreateBy"] = "ADMIN";
                    data["CreateDate"] = dt.ToString();
                    sql = Logic.DMLogic.InsertString("Banks", data);
                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The Banks  has been created successfully.");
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









        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RegisterEmployers(FormCollection collection)
        {
            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            ViewData["companyname"] = collection["companyname"];
            ViewData["website"] = collection["website"];
            ViewData["HRcontact"] = collection["HRcontact"];
            ViewData["HRemail"] = collection["HRemail"];

            ViewData["Physicaladdress"] = collection["Physicaladdress"];
            ViewData["Collectionfee"] = collection["Collectionfee"];
            ViewData["CollectionAccount"] = collection["CollectionAccount"];
            ViewData["companyAccount"] = collection["companyAccount"];

            ViewData["ExpectedSalaryDate"] = collection["ExpectedSalaryDate"];
            ViewData["phoneno"] = collection["phoneno"];
            ViewData["CanprocessSalary"] = collection["CanprocessSalary"];
            ViewData["active"] = collection["active"];

            string CanprocessSalary = collection["CanprocessSalary"];
            string active = collection["CanprocessSalary"];

            string _startdate = collection["bp.startdate"];





            if (collection["bp.startdate"].ToString().Length == 0)
            {
                errors.Add("You must Indicate the start Date.");
            }


            //string usermanagement = collection["admin"];

            if (CanprocessSalary.ToString().Contains("true")) { CanprocessSalary = "1"; } else { CanprocessSalary = "0"; }

            if (active.ToString().Contains("true")) { active = "1"; } else { active = "0"; }


            if (collection["Physicaladdress"].ToString().Length == 0)
            {
                errors.Add("You must ADD the Physicaladdress.Its Mandatory");
            }


            if (collection["Collectionfee"].ToString().Length == 0)
            {
                errors.Add("You must ADD the Collectionfee.Its Mandatory");
            }


            if (collection["companyAccount"].ToString().Length == 0)
            {
                errors.Add("You must ADD the companyAccount.Its Mandatory");
            }

            if (collection["phoneno"].ToString().Length == 0)
            {
                errors.Add("You must ADD the phoneno.Its Mandatory");
            }


            if (collection["companyname"].ToString().Length == 0)
            {
                errors.Add("You must ADD the companyname.Its Mandatory");
            }

            string codeExists = Blogic.RunStringReturnStringValue("select * from Employers WHERE companyname = '" + collection["companyname"].ToString().Trim() + "'");

            if (codeExists != "" && codeExists != "0")
            {
                errors.Add("Please MAKE SURE the companynames are unique for each employer.This companyname record already exists for another employer.");
            }


            if (collection["website"].ToString().Length == 0)
            {
                errors.Add("You must ADD the website.Its Mandatory");
            }

            if (String.IsNullOrEmpty(collection["HRcontact"]))
            {
                errors.Add("You must ADD the HRcontact.Its Mandatory for notificiations.");
            }

            if (String.IsNullOrEmpty(collection["HRemail"]))

            {
                errors.Add("You must ADD the HRemail.Its Mandatory");
            }

            //Stationcode
            string stationCode = Blogic.RunStringReturnStringValue("select stationcode from Employers WHERE username = 'admin'"); ;

            if (errors.Count > 0)
            {
                _successfailview = "RegisterEmployers";
                ViewData["companyname"] = collection["companyname"];
                ViewData["website"] = collection["website"];
                ViewData["HRcontact"] = collection["HRcontact"];
                ViewData["HRemail"] = collection["HRemail"];
                ViewData["Physicaladdress"] = collection["Physicaladdress"];
                ViewData["Collectionfee"] = collection["Collectionfee"];
                ViewData["collectionac"] = collection["collectionac"];
                ViewData["companyAccount"] = collection["companyAccount"];


                ViewData["phoneno"] = collection["phoneno"];
                ViewData["CanprocessSalary"] = collection["CanprocessSalary"];
                ViewData["active"] = collection["active"];

            }
            else
            {
                try
                {
                    DateTime getdate = DateTime.Now;
                    string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
                    data["companyname"] = collection["companyname"];
                    data["website"] = collection["website"];
                    data["HRcontact"] = collection["HRcontact"];
                    data["HRemail"] = collection["HRemail"];
                    data["Physicaladdress"] = collection["Physicaladdress"];
                    data["Collectionfee"] = collection["Collectionfee"];
                    data["CollectionAccount"] = collection["collectionac"];
                    data["companyAccount"] = collection["companyAccount"];
                    data["active"] = active;
                    data["ExpectedSalaryDate"] = collection["bp.startdate"];
                    data["phoneno"] = collection["phoneno"];
                    data["CanprocessSalary"] = CanprocessSalary;
                    data["CreateBy"] = "ADMIN";
                    data["CreateDate"] = dt.ToString();
                    sql = Logic.DMLogic.InsertString("Employers", data);
                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The employer has been created successfully.");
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


        private string SendSms(string message, string recipient)
        {
            string username = "Dominickim";
            string apiKey = "be6914c5028091b9ecfac20d5e2dbeff24317e58d16eabbec09962fc3eb80b34";
            string ffrom = "";
            string status = "";

            // Create a new instance of our awesome gateway class
            AfricasTalkingGateway gateway = new AfricasTalkingGateway(username, apiKey);
            // Any gateway errors will be captured by our custom Exception class below,
            // so wrap the call in a try-catch block   
            try
            {
                // Thats it, hit send and we'll take care of the rest
                dynamic results = gateway.sendMessage(recipient, message);
                foreach (dynamic result in results)
                {
                    //Console.Write((string)result["number"] + ",");
                    //Console.Write((string)result["status"] + ","); // status is either "Success" or "error message"
                    //Console.Write((string)result["messageId"] + ",");
                    //Console.WriteLine((string)result["cost"]);


                    //if (results.IndexOf("Success") == -1)
                    //{
                    //    _successfailview = "SalaryReviewError";
                    //}
                    status = (string)result["status"];

                }
            }
            catch (AfricasTalkingGatewayException e)
            {

                Console.WriteLine("Encountered an error: " + e.Message);

            }
            return status;
        }


        private string Sendemail(string message, string recipient)
        {
            SmtpClient client = new SmtpClient();
            client.Port = 25;
            client.Host = "mail.instapalafrica.com";
            client.EnableSsl = true;
            client.Timeout = 50000;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("notifications@instapalafrica.com", "notif123");

            MailMessage mm = new MailMessage("notifications@instapalafrica.com", recipient, "Re:INSTAPAL NOTIFICATION", message);
            mm.BodyEncoding = UTF8Encoding.UTF8;
            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

            client.Send(mm);
            return "1";
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult approveremployer(FormCollection collection, string id)
        {
            string sql = "";
            bool flag = false;
            string EmailAddress = "";
            string PhoneNumber = "";

            string EmailAddress1 = "";
            string PhoneNumber1 = "";

            string Email_Message = "";
            string SMS_Message = "";
            List<string> errors = new List<string>();
            List<string> response = new List<string>();

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();

                //data["id"] = id;
                ViewData["companyname"] = collection["companyname"];
                ViewData["website"] = collection["website"];
                ViewData["HRcontact"] = collection["HRcontact"];
                ViewData["HRemail"] = collection["HRemail"];

                ViewData["Physicaladdress"] = collection["Physicaladdress"];
                ViewData["Collectionfee"] = collection["Collectionfee"];
                ViewData["CollectionAccount"] = collection["CollectionAccount"];
                ViewData["companyAccount"] = collection["companyAccount"];

                ViewData["ExpectedSalaryDate"] = collection["ExpectedSalaryDate"];
                ViewData["phoneno"] = collection["phoneno"];
                ViewData["CanprocessSalary"] = collection["CanprocessSalary"];
                ViewData["active"] = collection["active"];
                data["isApproved"] = "1";

                //-----------------------------------------------------------
                //------------------generate a password to be send to the user.....
                //Username:
                //Password:
                //Link:
                //extract Stationcode

                string Password = "";

                Random generator = new Random();
                String RandomPassword = generator.Next(0, 1000000).ToString("D6");
                string encPassword = userdata.EncyptString(RandomPassword);

                Password = RandomPassword.ToString().Trim();

                PhoneNumber = collection["phoneno"];
                EmailAddress = collection["HRemail"];

                PhoneNumber1 = collection["phoneno"];
                EmailAddress1 = collection["HRemail"];
                where["id"] = id;
                sql = Logic.DMLogic.UpdateString("Employers", data, where);
                flag = Blogic.RunNonQuery(sql);

                if (flag)
                {


                    //Update users


                    Dictionary<string, string> data2 = new Dictionary<string, string>();
                    Dictionary<string, string> where2 = new Dictionary<string, string>();
                    data2["password"] = Password.ToString().Trim();
                    data2["userlevel"] = "Admin";
                    data2["clientregister"] = "1";
                    data2["salaryadvance"] = "1";
                    data2["parameters"] = "1";
                    data2["parameters"] = "1";
                    data2["usermanagement"] = "1";
                    data2["accounts"] = "1";
                    data2["PasswordChangeFlag"] = "0";
                    string sid = Blogic.RunStringReturnStringValue("select id from Employers where companyname='" + collection["companyname"].ToString() + "'");
                    string username = collection["HRcontact"].ToString();  //Blogic.RunStringReturnStringValue("select username  from tbUsers where employerid='" + sid + "'");

                    data2["password"] = encPassword.ToString().Trim();
                    string recipients = PhoneNumber1;
                    data2["password"] = encPassword.ToString().Trim();
                    //-----------------------------------------------------------
                    where2["employerid"] = sid;
                    sql = Logic.DMLogic.UpdateString("tbUsers", data2, where2);

                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The user has been approved successfully.");
                        _successfailview = "ChurchRegistrationSuccess";


                        string messagetosend = "Dear " + username + " you have been created as an Instapal user for the company: " + collection["companyname"].ToString() + " your password is  " + RandomPassword + " Kindly use the link http://41.215.87.237:30001/Salary/Account/Login ";

                        SendSms(messagetosend, recipients);

                        if (EmailAddress.Length > 0)
                        {
                            sql = "";
                            Email_Message = "Dear " + username.ToString() + "," + Environment.NewLine + "You have been created as an Instapal User under the company  " + collection["companyname"].ToString() + "" + Environment.NewLine + " Your details are as follows" + Environment.NewLine + "Username:" + username.ToString().Trim() + " " + Environment.NewLine + "Password:" + Password.ToString().Trim() + "" + Environment.NewLine + " Kindly use the link  http://41.215.87.237:30001/Salary/Account/Login  " + Environment.NewLine + "Sincerely, "  +Environment.NewLine + "Instapal Team. " + Environment.NewLine + " Note: This is an automatically generated email, Please do not reply. ";

                            Sendemail(Email_Message, EmailAddress);
                        }
                    }
                }

            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            ViewData["Response"] = response;
            return View(_successfailview);

        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult rejectemployer(FormCollection collection, string id)
        {
            string sql = "";
            bool flag = false;
            string EmailAddress = "";
            string PhoneNumber = "";

            string EmailAddress1 = "";
            string PhoneNumber1 = "";

            string Email_Message = "";
            string SMS_Message = "";
            List<string> errors = new List<string>();
            List<string> response = new List<string>();

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();

                //data["id"] = id;
                ViewData["companyname"] = collection["companyname"];
                ViewData["website"] = collection["website"];
                ViewData["HRcontact"] = collection["HRcontact"];
                ViewData["HRemail"] = collection["HRemail"];

                ViewData["Physicaladdress"] = collection["Physicaladdress"];
                ViewData["Collectionfee"] = collection["Collectionfee"];
                ViewData["CollectionAccount"] = collection["CollectionAccount"];
                ViewData["companyAccount"] = collection["companyAccount"];

                ViewData["ExpectedSalaryDate"] = collection["ExpectedSalaryDate"];
                ViewData["phoneno"] = collection["phoneno"];
                ViewData["CanprocessSalary"] = collection["CanprocessSalary"];
                ViewData["active"] = collection["active"];
                data["isApproved"] = "1";

                //-----------------------------------------------------------
                //------------------generate a password to be send to the user.....
                //Username:
                //Password:
                //Link:
                //extract Stationcode

                string Password = "";

                Random generator = new Random();
                String RandomPassword = generator.Next(0, 1000000).ToString("D6");
                string encPassword = userdata.EncyptString(RandomPassword);

                Password = RandomPassword.ToString().Trim();

                PhoneNumber = collection["phoneno"];
                EmailAddress = collection["HRemail"];

                PhoneNumber1 = collection["phoneno"];
                EmailAddress1 = collection["HRemail"];
                where["id"] = id;
                sql = Logic.DMLogic.UpdateString("Employers", data, where);
                flag = Blogic.RunNonQuery(sql);

                if (flag)
                {


                    //Update users


                    data = new Dictionary<string, string>();
                    data["password"] = encPassword.ToString().Trim();
                    data["userlevel"] = "normal";
                    data["clientregister"] = "0";
                    data["parameters"] = "0";
                    data["usermanagement"] = "0";
                    data["accounts"] = "0";
                    data["PasswordChangeFlag"] = "0";
                    string sid = Blogic.RunStringReturnStringValue("select id from Employers where companyname='" + collection["companyname"].ToString() + "'");
                    string username = Blogic.RunStringReturnStringValue("select username  from tbUsers where employerid='" + sid + "'");


                    data["username"] = username + "RJCT";
                    //-----------------------------------------------------------
                    where["employerid"] = sid;
                    sql = Logic.DMLogic.UpdateString("tbUsers", data, where);

                    string recipients = PhoneNumber1;

                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        response.Add("The user has been approved successfully.");
                        _successfailview = "ChurchRegistrationSuccess";


                        string messagetosend = "Dear " + username + " you have been blocked as an Instapal user under the company: " + collection["companyname"].ToString() + " Kindly contact customer care";

                        SendSms(messagetosend, recipients);

                        if (EmailAddress.Length > 0)
                        {
                            sql = "";
                            Email_Message = "Dear " + username.ToString() + "." + Environment.NewLine + "You have been blocked as a INSTAPAL User under the company  " + collection["companyname"].ToString() + "" + Environment.NewLine + " Your details are as follows" + Environment.NewLine + "Username:" + username.ToString().Trim() + " " + Environment.NewLine + ".Kind contact customercare ";

                            Sendemail(Email_Message, EmailAddress);
                        }
                    }
                }

            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            ViewData["Response"] = response;
            return View(_successfailview);

        }



        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult approveremployer(string id)
        {
            string _viewToDisplayData = "Error";
            if (id != null)
            {
                _viewToDisplayData = "approveremployer";
                string uniqueID = id.ToString();
                sql = " select * from Employers WHERE id= '" + uniqueID + "'";
                rd = Blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            ViewData["companyname"] = rd["companyname"];
                            ViewData["website"] = rd["website"];
                            ViewData["HRcontact"] = rd["HRcontact"];
                            ViewData["HRemail"] = rd["HRemail"];
                            ViewData["Physicaladdress"] = rd["Physicaladdress"];
                            ViewData["Collectionfee"] = rd["Collectionfee"];
                            ViewData["CollectionAccount"] = rd["CollectionAccount"];
                            ViewData["companyAccount"] = rd["companyAccount"];
                            ViewData["ExpectedSalaryDate"] = rd["ExpectedSalaryDate"];
                            Session["CanprocessSalary"] = rd["CanprocessSalary"].ToString();
                            Session["active"] = rd["active"].ToString();
                            ViewData["phoneno"] = rd["phoneno"];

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
    [AcceptVerbs(HttpVerbs.Get)]
    public ActionResult rejectemployer(string id)
    {
        string _viewToDisplayData = "Error";
        if (id != null)
        {
            _viewToDisplayData = "rejectemployer";
            string uniqueID = id.ToString();
            sql = " select * from Employers WHERE id= '" + uniqueID + "'";
            rd = Blogic.RunQueryReturnDataReader(sql);
            using (rd)
            {
                if (rd != null && rd.HasRows)
                {
                    while (rd.Read())
                    {
                        ViewData["companyname"] = rd["companyname"];
                        ViewData["website"] = rd["website"];
                        ViewData["HRcontact"] = rd["HRcontact"];
                        ViewData["HRemail"] = rd["HRemail"];
                        ViewData["Physicaladdress"] = rd["Physicaladdress"];
                        ViewData["Collectionfee"] = rd["Collectionfee"];
                        ViewData["CollectionAccount"] = rd["CollectionAccount"];
                        ViewData["companyAccount"] = rd["companyAccount"];
                        ViewData["ExpectedSalaryDate"] = rd["ExpectedSalaryDate"];
                        Session["CanprocessSalary"] = rd["CanprocessSalary"].ToString();
                        Session["active"] = rd["active"].ToString();
                        ViewData["phoneno"] = rd["phoneno"];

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


}

}






