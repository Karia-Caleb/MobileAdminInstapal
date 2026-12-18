using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TestNAVBAR.Controllers
{
    public class CustomerEnquiriesController: Controller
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
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult CustomerEnquiries()
        {
            return View();
        }


        [NoDirectAccessAttribute]
     
        public ActionResult CloseMessage(string id)
        {
            string sql = "";
            bool flag = false;
            string messagetosend = "";
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            DateTime getdate = DateTime.Now;
            string dt = getdate.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            //("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                //data["id"] = id;
                //string recipients = collection["customerphone"];
                data["response"] = "";
                data["responsetime"] = dt.ToString();
                data["responded"] = "2";
                data["responder"] = MyGlobalVariables.username; ;
                where["messageid"] = id;
                sql = Logic.DMLogic.UpdateString("customerenquiries", data, where);
                flag = Blogic.RunNonQuery(sql);
                if (flag)
                {
                    
                        response.Add("The customer enquiry has been responded to and closed successfully.");
                        _successfailview = "ChurchRegistrationSuccess";
                   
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
        public ActionResult ReplyEnquiry(string id)
        {
            string _viewToDisplayData = "Error";
            if (id != null)
            {
                //ModifyRegisteredUser
                _viewToDisplayData = "ReplyEnquiry";
                string messageid = id.ToString();
                sql = " select * from customerenquiries WHERE messageid= '" + messageid + "'";
                rd = Blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            ViewData["id"] = rd["messageid"];
                            ViewData["customerphone"] = rd["customerphone"];
                            ViewData["enquiry"] = rd["enquiry"];
                            ViewData["reponse"] = rd["response"];                         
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
        public ActionResult ReplyEnquiry(FormCollection collection, string id)
        {
            string sql = "";
            bool flag = false;
            string messagetosend = "";
            List<string> errors = new List<string>();
            List<string> response = new List<string>();
            DateTime getdate = DateTime.Now;
            string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                //data["id"] = id;
                string recipients = collection["customerphone"];
                data["response"] = collection["response"];
                data["responsetime"] =dt.ToString() ;
                data["responded"] = "1";
                data["responder"]= "ADMIN";
                where["messageid"] = id;
                sql = Logic.DMLogic.UpdateString("customerenquiries", data, where);
                flag = Blogic.RunNonQuery(sql);
                if (flag)
                {
                    if (SendSms(collection["response"], recipients) == "Success")
                    {
                        response.Add("The message has been send successfully.");
                        _successfailview = "ChurchRegistrationSuccess";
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
        public ActionResult Remindermessages(string id)
        {
            DateTime getdate = DateTime.Now;
            string _viewToDisplayData = "";
            if (id != null)
            {
                _viewToDisplayData = "Remindermessages";
                string uniqueID = id.ToString();
                sql = "  select * from AdminMessages order by messageid DESC"; 
                rd = Blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {
                            ViewData["customerphone"] = rd["customerphone"];
                            ViewData["sendtime"] = rd["sendtime"];
                            ViewData["sender"] = rd["sender"];
                            ViewData["adminmessage"] = rd["adminmessage"];

                        }
                    }
                }
            }
            else
            {
                //report the record selection criteria was not right.
                _viewToDisplayData = "Remindermessages";
            }

            return View(_viewToDisplayData);
        }
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult RespondedEnquiries()
        {
            return View();
        }

      

        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult SendMessage()
        {
            return View();
        }
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult SendMessage(FormCollection collection)
        {
            string sql = "";
            string sql1 = "";
            bool flag = false;
            string messagetosend = "";
            string _action = collection[3];
            DateTime getdate = DateTime.Now;
            string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            Dictionary<string, string> data = new Dictionary<string, string>();
            List<string> errors = new List<string>();
            List<string> response = new List<string>();           
            ViewData["customerphone"] = collection["customerphone"];
            ViewData["adminmessage"] = collection["adminmessage"];


            if (_action == "SendToOne")
            {
                string No = collection["customerphone"];
                if (collection["customerphone"].ToString().Length == 0)
                {
                    errors.Add("You must ADD the Phone Number.Its Mandatory");
                }
                sql1 = "select phonenumber from Loanusers where phonenumber='" + No + "'";
                string codeExists = Blogic.RunStringReturnStringValue(sql1);

                if (codeExists == "" && codeExists != "0")
                {
                    errors.Add("Please MAKE SURE the Phone Number is valid. This Phone Number does not exist.");
                }


                if (collection["adminmessage"].ToString().Length == 0)
                {
                    errors.Add("You must ADD the message.Its Mandatory");
                }

                if (errors.Count > 0)
                {
                    _successfailview = "SendMessage";
                    ViewData["customerphone"] = collection["customerphone"];
                    ViewData["adminmessage"] = collection["adminmessage"];
                }
                else
                {
                    try
                    {
                        data["customerphone"] = collection["customerphone"];
                        data["adminmessage"] = collection["adminmessage"];
                        data["sendtime"] = dt.ToString();
                        data["sent"] = "1";
                        data["sender"] = "ADMIN";
                        sql = Logic.DMLogic.InsertString("AdminMessages", data);

                        flag = Blogic.RunNonQuery(sql);
                        if (flag)
                        {
                            messagetosend = collection["adminmessage"];
                            if (SendSms(messagetosend, collection["customerphone"]) == "Success")
                            {
                                response.Add("The message has been send successfully.");
                                _successfailview = "ChurchRegistrationSuccess";
                            }

                        }
                    }
                    catch
                    {
                        _successfailview = "ErrorPage";
                    }
                }
            }
            else if (_action == "SendToMany")
            {
                if (collection["adminmessage"].ToString().Length == 0)
                {
                    errors.Add("You must ADD the message.Its Mandatory");
                }

                if (errors.Count > 0)
                {
                    _successfailview = "SendMessage";
                    ViewData["customerphone"] = collection["customerphone"];
                    ViewData["adminmessage"] = collection["adminmessage"];
                }
                else
                {
                
                    string phoneno = collection["customerphone"];
                    messagetosend = collection["adminmessage"];
                    if (SendSms(messagetosend, phoneno) == "Success")
                    {
                        data["customerphone"] = phoneno;
                        data["adminmessage"] = collection["adminmessage"];
                        data["sendtime"] = dt.ToString();
                        data["sent"] = "1";
                        data["sender"] = "ADMIN";
                        sql = Logic.DMLogic.InsertString("AdminMessages", data);

                        flag = Blogic.RunNonQuery(sql);
                        if (flag)
                        {
                            response.Add("The message has been send successfully.");
                            _successfailview = "ChurchRegistrationSuccess";

                        }
                    }
                  
                }
            }

            ////
            ViewData["ModelErrors"] = errors;
            ViewData["Response"] = response;
            return View(_successfailview);
        }//

      
        private string SendSms(string message, string recipient)
        {
            // Specify your login credentials
            string username = "Dominickim";
            string apiKey = "be6914c5028091b9ecfac20d5e2dbeff24317e58d16eabbec09962fc3eb80b34";
            string ffrom = "counterone";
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
                  
                    status = (string)result["status"];

                }
            }
            catch (AfricasTalkingGatewayException e)
            {

                Console.WriteLine("Encountered an error: " + e.Message);

            }


            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                string dt = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture);

                data["customerphone"] = recipient;
                data["message"] = message;
                data["senttime"] = dt.ToString();
                data["enquirytime"] = dt.ToString();
                data["sent"] = status;
                data["sender"] = MyGlobalVariables.username;

                sql = Logic.DMLogic.InsertString("customerenquiries_ALL", data);
                Boolean flag = Blogic.RunNonQuery(sql);

            }

            catch
            {



            }



            return status;
        }




    }
}