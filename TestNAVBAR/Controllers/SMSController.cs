using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace TestNAVBAR.Controllers
{
	  public class SMSController : Controller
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
			//
			// GET: /SMS/

			public ActionResult Index()
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult CallLogs()
			{

				  return View();
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult othersms()
			{

				  return View();
			}

			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult CallLogs(FormCollection collection)
			{
				  string _viewtoDisplay = "CallLogs";
				  string _action = collection[4];
				  if (_action == "Load")
				  {
						//-------------------------
						_viewtoDisplay = "CallLogDates";
						List<string> errors = new List<string>();
						ViewData["ModelErrors"] = errors;
						string _startdate = collection["bp.startdate"];
						string _enddate = collection["bp.enddate"];
						string _mpesano = collection["customerphone"];

						string _SQLSelectionCriteria = "";

						if (collection["bp.startdate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the start Date.");
						}

						if (collection["bp.enddate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the End Date.");
						}

						//if (collection["customerphone"].ToString().Length == 0)
						//{
						//    errors.Add("You must Indicate the MPESA No.");
						//}

						if (collection["bp.startdate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = " WHERE CallDate>='" + _startdate + "'";
						}

						if (collection["bp.enddate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND CallDate<='" + _enddate + "'";
						}

						if (collection["customerphone"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND customerPhone='" + _mpesano + "'";
						}

						System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();
						// ----------------------------


				  }
				  return View(_viewtoDisplay);
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult SMSLogs()
			{
				  return View();
			}
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult SMSLogs(FormCollection collection)
			{
				  string _viewtoDisplay = "SMSLogs";
				  string _action = collection[4];
				  if (_action == "Load")
				  {
						//-------------------------
						_viewtoDisplay = "MpesaDates";
						List<string> errors = new List<string>();
						ViewData["ModelErrors"] = errors;
						string _startdate = collection["bp.startdate"];
						string _enddate = collection["bp.enddate"];
						string _mpesano = collection["mpesano"];

						string _SQLSelectionCriteria = "";

						if (collection["bp.startdate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the start Date.");
						}

						if (collection["bp.enddate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the End Date.");
						}

						//if (collection["mpesano"].ToString().Length == 0)
						//{
						//    errors.Add("You must Indicate the MPESA No.");
						//}
						if (collection["bp.startdate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = " WHERE datelogged>='" + _startdate + "'";
						}

						if (collection["bp.enddate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND datelogged<='" + _enddate + "'";
						}

						if (collection["mpesano"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND phonenumber='" + _mpesano + "'";
						}

						System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();

				  }
				  return View(_viewtoDisplay);
			}

			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult PrintCallLogs(string id)
			{
				  return View();
			}

			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult PrintSMSLogs(string id)
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult LoanUsers()
			{
				  return View();
			}

			//''''''''''''''''



			public ActionResult SendMessagephone(string myParam)
			{
				  Session["phonenumber"] = myParam;
				  return View();



			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult SendMessagephone(FormCollection collection)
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
							  _successfailview = "SendMessagephone";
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
												_successfailview = "LoanUsers";
										  }

									}
							  }
							  catch
							  {
									_successfailview = "ErrorPage";
							  }
						}
				  }//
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
									data["sent"] = "2";
									data["sender"] = "ADMIN";
									sql = Logic.DMLogic.InsertString("AdminMessages", data);
							  }
							  response.Add("The message has been send successfully.");
							  _successfailview = "ChurchRegistrationSuccess";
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
						string dt = DateTime.Now.ToString("dd/MM/yyyyhh:mm:ss", CultureInfo.InvariantCulture);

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








			//'''''''''''''''''


			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult LoanUsers(FormCollection collection)
			{
				  string _viewtoDisplay = "LoanUsers";
				  string _action = collection[4];
				  if (_action == "Load")
				  {
						//-------------------------
						_viewtoDisplay = "LoanUsersDates";
						List<string> errors = new List<string>();
						ViewData["ModelErrors"] = errors;
						string _startdate = collection["bp.startdate"];
						string _enddate = collection["bp.enddate"];
						string _mpesano = collection["mpesano"];

						string ftodate = Convert.ToDateTime(_startdate).ToString("yyyy-MM-dd");
						_startdate = ftodate;

						string ftenddate = Convert.ToDateTime(_enddate).ToString("yyyy-MM-dd");
						_enddate = ftenddate;

						string _SQLSelectionCriteria = "";

						if (collection["bp.startdate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the start Date.");
						}

						if (collection["bp.enddate"].ToString().Length == 0)
						{
							  errors.Add("You must Indicate the End Date.");
						}

						//if (collection["mpesano"].ToString().Length == 0)
						//{
						//    errors.Add("You must Indicate the MPESA No.");
						//}


						//Build SQL Selection criteria to pass as a single session value
						if (collection["bp.startdate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = " WHERE datecreated>='" + _startdate + "'";
						}

						if (collection["bp.enddate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND datecreated<='" + _enddate + "'";
						}

						if (collection["mpesano"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND phonenumber='" + _mpesano + "'";
						}

						System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();
						// ----------------------------


				  }
				  return View(_viewtoDisplay);
			}

			static string CustomerPic = "";
			static string slip1 = "";
			static string slip2 = "";
			static string slip3 = "";
			static string iprs = "";


			public ActionResult customerimage()
			{
				  var arr = Convert.FromBase64String(CustomerPic);
				  return this.File(arr, "image/png", "image.png");
			}



			public ActionResult pslip1()
			{
				  var arr = Convert.FromBase64String(slip1);
				  return this.File(arr, "image/png", "image.png");
			}

			public ActionResult pslip2()
			{
				  var arr = Convert.FromBase64String(slip2);
				  return this.File(arr, "image/png", "image.png");
			}


			public ActionResult pslip3()
			{
				  var arr = Convert.FromBase64String(slip3);
				  return this.File(arr, "image/png", "image.png");
			}
			public ActionResult iprss()
			{
				  var arr = Convert.FromBase64String(iprs);
				  return this.File(arr, "image/png", "image.png");
			}

			public string myphotox(string phoneno)
			{

				  {
						byte pass = 0;
						string strData = "";
						string sql = "select customerphoto from loanusers where phonenumber='" + phoneno + "'";
						SqlDataReader rd2 = Blogic.RunQueryReturnDataReader(sql);
						using (rd2)
						{
							  if (rd2 != null && rd2.HasRows)
							  {
									while (rd2.Read())
									{

										  byte[] byteData = (byte[])rd2[0];
										  strData = System.Text.Encoding.UTF8.GetString(byteData);



									}
							  }
						}

						return strData;
				  }
			}

			public string myphotopayslip(string phoneno)
			{

				  {
						byte pass = 0;
						string strData = "";
						string sql = "select payslip1 from loanusers where phonenumber='" + phoneno + "'";
						SqlDataReader rd2 = Blogic.RunQueryReturnDataReader(sql);
						using (rd2)
						{
							  if (rd2 != null && rd2.HasRows)
							  {
									while (rd2.Read())
									{

										  byte[] byteData = (byte[])rd2[0];
										  strData = System.Text.Encoding.UTF8.GetString(byteData);



									}
							  }
						}

						return strData;
				  }
			}


			public string getimages(byte[] byteData)
			{


				  string strData = "";

				  {


						strData = System.Text.Encoding.UTF8.GetString(byteData);



						return strData;
				  }
			}
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult ViewLoanUser(FormCollection collection, string id)
			{
				  string sql = "";
				  string messagetosend = "";
				  Dictionary<string, string> data = new Dictionary<string, string>();
				  bool flag = false;
				  string userid = id;
				  List<string> errors = new List<string>();
				  List<string> response = new List<string>();

				  ViewData["acceptrejectflag"] = collection["acceptrejectflag"];
				  ViewData["firstname"] = collection["firstname"];
				  ViewData["phonenumber"] = collection["phonenumber"];

				  //Reject flag
				  string RejectFlag = collection["acceptrejectflag"];
				  string gquery = "select phonenumber from loanusers WHERE userid= '" + userid + "'";
				  string recipients = Blogic.RunStringReturnStringValue(gquery);

						//get the HRACCEPTREJECTFLAG
						if (collection["selectedAR"].ToUpper() == "REJECT")
						{
							  //save the record and send the customer a message..Redirect to view.
							  data["approved"] = "0";
							  recipients = (collection["phonenumber"]);
							  where["userid"] = id;
							  sql = Logic.DMLogic.UpdateString("loanusers", data, where);
							  flag = Blogic.RunNonQuery(sql);
							  if (flag)
							  {
							  response.Add("The user has been Rejected successfully");
							  _successfailview = "ChurchRegistrationSuccess";
							  //Notify client of instapal set verdict
							  messagetosend = " Dear " + collection["firstname"] + " Your account verification  has been Unsuccessful .Your credit data was insufficient.Thanks.";
									SendSms(messagetosend, recipients);
							  }
						}
						else

						if (collection["selectedAR"].ToUpper() == "ACCEPT")
						{

							  data["approved"] = "1";
							  recipients = (collection["phonenumber"]);
							  where["userid"] = id;
							  sql = Logic.DMLogic.UpdateString("loanusers", data, where);
							  flag = Blogic.RunNonQuery(sql);
							  if (flag)
							  {
							  response.Add("The user has been Approved successfully");
							  _successfailview = "ChurchRegistrationSuccess";
							  //Notify client of instapal set verdict
							  messagetosend = "Dear  " + collection["firstname"] + "  your account verification has been successful.Kindly proceed on the mobile application and submit your loan application for consideration.Thanks";
									SendSms(messagetosend, recipients);
							  }
						}

				  //end of acceptrejectflag not equal to reject.
				  ViewData["ModelErrors"] = errors;
				  ViewData["Response"] = response;
				  return View(_successfailview);
			}
	  




	  [NoDirectAccessAttribute]
	  [AcceptVerbs(HttpVerbs.Get)]
	  public ActionResult ViewLoanUser(string id)
	  {
			string _viewToDisplayData = "Error";
			if (id != null)
			{
				  _viewToDisplayData = "ViewLoanUser";
				  string uniqueID = id.ToString();
				  sql = " select * from LoanUsers WHERE userid= '" + uniqueID + "'";
				  rd = Blogic.RunQueryReturnDataReader(sql);
				  using (rd)
				  {
						if (rd != null && rd.HasRows)
						{
							  while (rd.Read())
							  {
									// ViewData["id"] = rd["id"];
									// ViewData["id"] = rd["id"];
									ViewData["Netpay"] = rd["Netpay"];
									ViewData["Bankname"] = rd["Bankname"];
									ViewData["Bankaccount"] = rd["Bankaccount"];
									ViewData["suretyname"] = rd["suretyname"];
									ViewData["suretyIDNO"] = rd["suretyIDNO"];
									ViewData["Suretycontact"] = rd["Suretycontact"];
									ViewData["salaryaccount"] = rd["salaryaccount"];
									ViewData["employername"] = rd["employername"];
									ViewData["firstname"] = rd["firstname"];
									ViewData["lastname"] = rd["lastname"];
									ViewData["supervisorname"] = rd["supervisorname"];
									ViewData["supervisorcontact"] = rd["supervisorcontact"];
									ViewData["refereename"] = rd["refereename"];
									ViewData["iprsgender"] = rd["iprsgender"];
									ViewData["iprsfirstname"] = rd["iprsfirstname"];
									ViewData["iprsothername"] = rd["iprsothername"];
									ViewData["iprssurname"] = rd["iprssurname"];
									ViewData["iprsdateofbirth"] = rd["iprsdateofbirth"];
									ViewData["refereeno"] = rd["refereeno"];
									ViewData["emailaddress"] = rd["emailaddress"];
									ViewData["phonenumber"] = rd["phonenumber"];
									ViewData["dateofbirth"] = rd["dateofbirth"];
									ViewData["phonenumber"] = rd["phonenumber"];
									ViewData["dateofbirth"] = rd["dateofbirth"];
									ViewData["facebook"] = rd["FacebookLink"];
									ViewData["gmail"] = rd["GoogleLink"];
									ViewData["gender"] = rd["gender"];
									ViewData["photo"] = rd["customerphoto"];
									ViewData["facebook_email"] = rd["facebook_email"];
									ViewData["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
									ViewData["deliquencystatuscode"] = rd["deliquencystatuscode"];
									ViewData["crbcreditscore"] = rd["crbcreditscore"];
									ViewData["iprscheckdescription"] = rd["iprscheckdescription"];
									Session["userphonex"] = "";
									Session["userphonex"] = rd["phonenumber"].ToString();
									// imageBytes = System.Text.Encoding.ASCII.GetBytes(rd["payslip1"].ToString());
									slip1 = getimages((byte[])rd["payslip1"]);
									slip2 = getimages((byte[])rd["payslip2"]);
									slip3 = getimages((byte[])rd["payslip3"]);
									iprs = getimages((byte[])rd["iprsphoto"]);
									CustomerPic = getimages((byte[])rd["CustomerPic"]);

							  }
						}
				  }
			}
			else
			{

				  //report the record selection criteria was not right.
				  _viewToDisplayData = "ErrorPage";
			}

			ViewData["customerphoto"] = myphotox(ViewData["phonenumber"].ToString());



			return View(_viewToDisplayData);
	  }


	  //--------------------------------------------------------------search Logic here-----------------------------------------------------------------
	  [ChildActionOnly]
	  [AcceptVerbs(HttpVerbs.Get)]
	  public ActionResult CallLogDates()
	  {
			System.Web.HttpContext.Current.Session["_selectedOption"] = "calllogs";
			return PartialView("_CallLogDates");
	  }

	  [AcceptVerbs(HttpVerbs.Post)]
	  public ActionResult CallLogDates(FormCollection collection)
	  {
			string _viewtoDisplay = "";
			List<string> errors = new List<string>();
			ViewData["ModelErrors"] = errors;
			string _startdate = collection["bp.startdate"];
			string _enddate = collection["bp.enddate"];
			string _mpesano = collection["customerphone"];
			string _action = collection[4];

			string _SQLSelectionCriteria = "";

			if (collection["bp.startdate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the start Date.");
			}

			if (collection["bp.enddate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the End Date.");
			}

			if (collection["customerphone"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the MPESA No.");
			}

			if (errors.Count > 0)
			{
			}
			else
			{
				  _SQLSelectionCriteria = null;
				  if (System.Web.HttpContext.Current.Session["_selectedOption"].ToString() == "calllogs")
				  {
						_viewtoDisplay = "CallLogs";
				  }


				  if (_action == "Load")
				  {
						//Build SQL Selection criteria to pass as a single session value
						_viewtoDisplay = "CallLogDates";
						if (collection["bp.startdate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = " WHERE CallDate>='" + _startdate + "'";
						}

						if (collection["bp.enddate"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND CallDate<='" + _enddate + "'";
						}

						if (collection["customerphone"].ToString().Length > 0)
						{
							  _SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND customerPhone='" + _mpesano + "'";
						}
				  }

				  System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();

				  //check if to print the report or Load the report to the dataGrid view depending on actions Print or Load
				  if (_action == "Print")
				  {
						//Call print method
				  }
				  else
				  {
						//call Load method to the grid in question
				  }
			}
			return View(_viewtoDisplay);
	  }


	  [AcceptVerbs(HttpVerbs.Get)]
	  public ActionResult MpesaDates()
	  {
			System.Web.HttpContext.Current.Session["_selectedOption"] = "mpesalogs";
			return PartialView("_MpesaDates");
	  }

	  [AcceptVerbs(HttpVerbs.Post)]
	  public ActionResult MpesaDates(FormCollection collection)
	  {
			string _viewtoDisplay = "";
			List<string> errors = new List<string>();
			ViewData["ModelErrors"] = errors;
			string _startdate = collection["bp.startdate"];
			string _enddate = collection["bp.enddate"];
			string _mpesano = collection["mpesano"];
			string _action = collection[4];

			string _SQLSelectionCriteria = "";

			if (collection["bp.startdate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the start Date.");
			}

			if (collection["bp.enddate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the End Date.");
			}

			if (collection["mpesano"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the MPESA No.");
			}

			if (errors.Count > 0)
			{
			}
			else
			{
				  _SQLSelectionCriteria = null;
				  if (System.Web.HttpContext.Current.Session["_selectedOption"].ToString() == "mpesalogs")
				  {
						_viewtoDisplay = "SMSLogs";
				  }
				  //Build SQL Selection criteria to pass as a single session value
				  if (collection["bp.startdate"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = " WHERE datelogged>='" + _startdate + "'";
				  }

				  if (collection["bp.enddate"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND datelogged<='" + _enddate + "'";
				  }

				  if (collection["mpesano"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND phonenumber='" + _mpesano + "'";
				  }

				  System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();

				  //check if to print the report or Load the report to the dataGrid view depending on actions Print or Load
				  if (_action == "Print")
				  {
						//Call print method
				  }
				  else
				  {
						//call Load method to the grid in question
				  }
			}
			return View(_viewtoDisplay);
	  }
	  [AcceptVerbs(HttpVerbs.Get)]
	  public ActionResult LoanUsersDates()
	  {
			System.Web.HttpContext.Current.Session["_selectedOption"] = "loanusers";
			return PartialView("_LoanUsersDates");
	  }

	  [AcceptVerbs(HttpVerbs.Post)]
	  public ActionResult LoanUsersDates(FormCollection collection)
	  {
			string _viewtoDisplay = "";
			List<string> errors = new List<string>();
			ViewData["ModelErrors"] = errors;
			string _startdate = collection["bp.startdate"];
			string _enddate = collection["bp.enddate"];
			string _mpesano = collection["mpesano"];
			string _action = collection[4];

			string _SQLSelectionCriteria = "";
			string _SQLSelectionCriteriaWithoutPhone = "";

			if (collection["bp.startdate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the start Date.");
			}

			if (collection["bp.enddate"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the End Date.");
			}

			if (collection["mpesano"].ToString().Length == 0)
			{
				  errors.Add("You must Indicate the MPESA No.");
			}

			if (errors.Count > 0)
			{
			}
			else
			{
				  _SQLSelectionCriteria = null;
				  _SQLSelectionCriteriaWithoutPhone = null;
				  if (System.Web.HttpContext.Current.Session["_selectedOption"].ToString() == "loanusers")
				  {
						_viewtoDisplay = "LoanUsers";
				  }
				  //Build SQL Selection criteria to pass as a single session value
				  if (collection["bp.startdate"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = " WHERE datecreated>='" + _startdate + "'";
						_SQLSelectionCriteriaWithoutPhone = " WHERE datecreated>='" + _startdate + "'";
				  }

				  if (collection["bp.enddate"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = _SQLSelectionCriteria + " " + " AND datecreated<='" + _enddate + "'";
						_SQLSelectionCriteriaWithoutPhone = _SQLSelectionCriteriaWithoutPhone + " " + " AND datecreated<='" + _enddate + "'";
				  }

				  if (collection["mpesano"].ToString().Length > 0)
				  {
						_SQLSelectionCriteria = _SQLSelectionCriteria + " " + "  AND phonenumber='" + _mpesano + "'";
				  }

				  System.Web.HttpContext.Current.Session["SQLSelectionCriteria"] = _SQLSelectionCriteria.ToString();
				  System.Web.HttpContext.Current.Session["SQLSelectionCriteriaWithoutPhone"] = _SQLSelectionCriteriaWithoutPhone.ToString();

				  //check if to print the report or Load the report to the dataGrid view depending on actions Print or Load
				  if (_action == "Print")
				  {
						//Call print method
				  }
				  else
				  {
						//call Load method to the grid in question
				  }
			}
			return View(_viewtoDisplay);
	  }


}

}
