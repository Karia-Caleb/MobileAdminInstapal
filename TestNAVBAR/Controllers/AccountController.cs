using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using DotNetOpenAuth.AspNet;
using Microsoft.Web.WebPages.OAuth;
using WebMatrix.WebData;
using TestNAVBAR.Filters;
using TestNAVBAR.Utilities;
using System.Web;
using TestNAVBAR.Models;
//using TestNAVBAR.U 
using System.Data.SqlClient;
using System.Net;
using System.Globalization;

//using Microsoft.Reporting;
//using Microsoft.Repor;ting.WinForms;

namespace TestNAVBAR.Controllers
{
	

      public class MyGlobalVariables
	  {
			public static Dictionary<string, string> userrights = new Dictionary<string, string>();
			public static Dictionary<string, string> userrightsx = new Dictionary<string, string>();
			public static Dictionary<string, string> userclass = new Dictionary<string, string>();
			private Utilities.Users ulogicx = new Utilities.Users();
			public TestNAVBAR.Models.ListDatabaseElements bp = new TestNAVBAR.Models.ListDatabaseElements();



			public static string username;
	  }






    [Authorize]
	  [InitializeSimpleMembership]

	  public class AccountController : Controller
	  {
        String employerId = "";
        String query = "";
        string _viewToDisplay = "";
			string SMS_Message = "";
			string Email_Message = "";
			string viewstr = "";
			string OTP_Key = "";
			string _GivenOTP = "";
			string OTPController = "";
			BusinessLogic.Users userdata = new BusinessLogic.Users();
			Logic.TCPLogic tcplogic = new Logic.TCPLogic();
			BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();
		    private Utilities.Users ulogic=new Utilities.Users();
			//
			// GET: /Account/Login

			[AllowAnonymous]

			public ActionResult Login(string returnUrl)
			{
				  if (OTPController == "true")
				  {
						return RedirectToAction("OTP", "Home");


				  }
				  else
				  {
						ViewBag.ReturnUrl = returnUrl;
						return View();
				  }

			}

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			//[NoDirectAccessAttribute]
			public ActionResult Login(LoginModel model, string returnUrl, FormCollection collection)
			{

				  //test.start();

				  string Username = model.UserName;
				  string password = model.Password;
				  string EncyptedPassword = "";
				  string StrEncrypted = "";
				  string strUsername = "";
				  string Email1 = "";
				  string Email2 = "";
				  String Mobile1 = "";
				  String Mobile2 = "";
				  int db_id = 0;
				  string strPassword = "";
				  string dbid = "";
				  string userlevels = "";
				  string userclass = "";
				  string userfullnames = "";
				  string fname = "";
				  string lname = "";

				  string firstimelogin = "";
				  //--------------------------------

				  //--------------------------------
				  List<string> errors = new List<string>();
				  Dictionary<string, string> data = new Dictionary<string, string>();

				  MyGlobalVariables.userrights = new Dictionary<string, string>();

				  MyGlobalVariables.username = "";

				  //retain values while posting errors

				  //check if its change of password

				  string collectioncount = "";

				  collectioncount = collection.Count.ToString();





				  if (string.Compare("6", collectioncount.ToString(), false) == 0)

				  {
						//start
						string sql = "";
						bool flag = false;

						List<string> response = new List<string>();
						ViewData["username"] = collection["username"];
						ViewData["currentpassword"] = collection["currentpassword"];
						ViewData["newpassword"] = collection["newpassword"];
						ViewData["confirmnewpassword"] = collection["confirmnewpassword"];

						string _successfailview = "changepassword";

						if (collection["username"].ToString().Length == 0)
						{
							  errors.Add("You must ADD the username.Its Mandatory");
						}

						string codeExists = Blogic.RunStringReturnStringValue("select username from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");

						if (codeExists == "" && codeExists == "0")
						{
							  errors.Add("Please MAKE SURE the username name exist.");
						}

						string passwordc = Blogic.RunStringReturnStringValue("select Password from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
						string FullNames = Blogic.RunStringReturnStringValue("select FullNames from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
						string mobileno = Blogic.RunStringReturnStringValue("select Mobile1 from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
						string mobileno2 = Blogic.RunStringReturnStringValue("select Mobile2 from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
						string EncyptedPasswordc = userdata.EncyptString(collection["currentpassword"].ToString().Trim());
						string StrEncryptedc = EncyptedPasswordc.ToString();


						if (string.Compare(passwordc, StrEncryptedc.ToString(), false) == 1)
						{

							  errors.Add("The current password you entered is not valid.Please enter the correct password you were given");

						}

						if (collection["newpassword"].ToString().Length == 0)
						{
							  errors.Add("You must ADD the new password.");
						}

						if (collection["confirmnewpassword"].ToString().Length == 0)
						{
							  errors.Add("You must confirm the new password.");
						}


						if (string.Compare(collection["newpassword"].ToString().Trim(), collection["confirmnewpassword"].ToString().Trim(), false) == 1)
						{

							  errors.Add("The new password does not match with the confirm new password.Please try again");

						}





						//Stationcode
						//string stationCode = Blogic.RunStringReturnStringValue("select stationcode from tbUsers WHERE username = 'admin'"); ;

						if (errors.Count > 0)
						{
							  _successfailview = "changepassword";
							  ViewData["username"] = collection["username"];
							  ViewData["currentpassword"] = collection["currentpassword"];
							  ViewData["newpassword"] = collection["newpassword"];
							  ViewData["confirmnewpassword"] = collection["confirmnewpassword"];
						}
						else
						{
							  try
							  {
									DateTime getdate = DateTime.Now;
									string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
									Dictionary<string, string> data1 = new Dictionary<string, string>();
									string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
									Dictionary<string, string> where = new Dictionary<string, string>();




									string rawpassword = collection["newpassword"].ToString().Trim();
									string encPasswordc = userdata.EncyptString(collection["newpassword"].ToString().Trim());

									data1["firstimelogin"] = "0";
									string recipients = (mobileno + "," + mobileno2);
									data1["password"] = encPasswordc.ToString().Trim();
									//-----------------------------------------------------------
									data1["CreateBy"] = "ADMIN";
									data1["CreateDate"] = dt.ToString();
									where["username"] = collection["username"];
									sql = Logic.DMLogic.UpdateString("tbUsers", data1, where);
									flag = Blogic.RunNonQuery(sql);
									if (flag)
									{
										  HttpContext.Session["changepassword"] = "no";
										  response.Add("Password changed succesfully successfully.");
										  _successfailview = "Login";


										  //string messagetosend = "Dear " + FullNames + "password.Your  new password is " + rawpassword;

										  //SendSms(messagetosend, recipients);
									}
							  }
							  catch
							  {
									_successfailview = "changepassword";
							  }
						}
						ViewData["ModelErrors"] = errors;
						ViewData["Response"] = response;
						return View(_successfailview);


						//end start
				  }




				  if (!string.IsNullOrEmpty(HttpContext.Session["view"] as string))
				  {
						viewstr = HttpContext.Session["view"].ToString();
				  }

				  if (viewstr != "OTP")
				  {
						ViewData["UserName"] = collection["UserName"];
						ViewData["Password"] = collection["Password"];
			


						if (collection["UserName"].ToString().Length == 0)
						{
							  errors.Add("The User name is MANDATORY.");
						}

						if (collection["Password"].ToString().Length == 0)
						{
							  errors.Add("The password is MANDATORY.");
						}
						string record_data = "SELECT * FROM tbUsers where Username='" + Username + "'";
						SqlDataReader reader = Blogic.RunQueryReturnDataReader(record_data);
						using (reader)

							  if (reader != null && reader.HasRows)
							  {
									_viewToDisplay = "OTP";
									HttpContext.Session["view"] = _viewToDisplay.ToString();
									while (reader.Read())
									{
										  string _strEmployerIDSelection = "";
										  dbid = reader["id"].ToString();
										  db_id = int.Parse(dbid);
										  strUsername = reader["UserName"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["UserName"];
										  strPassword = reader["Password"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["Password"];
										  Email1 = reader["Email1"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["Email1"];
										  Email2 = reader["Email2"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["Email2"];
										  Mobile1 = reader["Mobile1"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["Mobile1"];
										  Mobile2 = reader["Mobile2"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["Mobile2"];
										  userlevels = reader["userlevel"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["userlevel"];
										  userclass = reader["UserClass"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["UserClass"];

										  firstimelogin = reader["firstimelogin"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["firstimelogin"];
										  fname = reader["FullNames"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["FullNames"];
										  Session["fullnames"] = fname.ToString();
										  string cid = reader["employerid"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["employerid"];
										  Session["company"] = Blogic.RunStringReturnStringValue("select companyname from [dbo].[Employers] where ID='" + cid + "'");
										  // HttpContext.Session["Employerid"] = reader["EmployerId"];
										  EncyptedPassword = userdata.EncyptString(password);
										  StrEncrypted = EncyptedPassword.ToString();
										  HttpContext.Session["admincontroller"] = "";
							query = "";
                            HttpContext.Session["employerId"] = cid;
                           employerId= reader["employerid"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["employerid"];
							HttpContext.Session["employerId"] = employerId;
                          
                            if (userclass == "1")
										  {
												HttpContext.Session["admincontroller"] = 1;

												HttpContext.Session["employerId"] = cid;
										  }
										  else
										  { HttpContext.Session["employerId"] = reader["employerid"]; }
										  if (HttpContext.Session["employerId"].ToString() == "0")
										  {
										  }
										  else
										  {
												_strEmployerIDSelection = "ID='" + System.Web.HttpContext.Current.Session["employerId"].ToString() + "'";

										  }

										  HttpContext.Session["selectedemployer"] = _strEmployerIDSelection.ToString();
									}
							  }
							  else
							  {
									_viewToDisplay = "Login";
									errors.Add("The username is not valid.Please verify and login again.");
									ViewData["ModelErrors"] = errors;
									HttpContext.Session["view"] = null;
									return View(_viewToDisplay);
							  }

						//in preceding methods make sure you set the variable 		
						//HttpContext.Session["view"] = null;	
						if (string.Compare(strPassword, StrEncrypted.ToString(), false) == 0)
						{

							  //lets check if he is a fisrt time login 

							  //_ChangePasswordPartial

							  if (firstimelogin.ToString().Trim().Contains('1'))
							  {

									HttpContext.Session["changepassword"] = "yes";

									_viewToDisplay = "changepassword";

									ViewData["ModelErrors"] = errors;
									HttpContext.Session["view"] = null;
									return View(_viewToDisplay);


							  }


							  OTPController = "true";
							  HttpContext.Session["otpcontroller"] = OTPController;
							  if (OTPController == "true")
							  {
									_viewToDisplay = "OTP";

									Random generator = new Random();
									OTP_Key = generator.Next(0, 1000000).ToString("D6");
									//OTP_Key="123456";
									string messagetoadmin = "Your One Time Password for accessing the admin portal is  " + OTP_Key;
									SendSms(messagetoadmin, Mobile1);
									HttpContext.Session["otpcontroller"] = OTPController;
									HttpContext.Session["password"] = strPassword;
									HttpContext.Session["username"] = strUsername;
									HttpContext.Session["mobile1"] = Mobile1;
									HttpContext.Session["mobile2"] = Mobile2;
									HttpContext.Session["Email1"] = Email1;
									HttpContext.Session["Email2"] = Email2;
									HttpContext.Session["id"] = db_id;
									//update the OTP password
									string sql = "UPDATE tbUsers SET OTP='" + OTP_Key + "',employerid='"+ employerId +"' WHERE ID='" + db_id + "'";
									Blogic.RunNonQuery(sql);
									//send the EMail or SMS
									Email_Message = "Your One Time Password is " + OTP_Key + ".Please use the OTP Key to access the portal";
									SMS_Message = "Your One Time Password is " + OTP_Key + ".Please use the OTP Key to access the Internet portal";
									//-----------------------
									if (Email1.Length > 0)
									{
										  sql = "";

										  sql = "Insert into OutEmail(Email,Message,EncyptedMessage)VALUES('" + Email1 + "','" + Email_Message + "','" + userdata.EncyptString(SMS_Message) + "') ";
										  Blogic.RunNonQuery(sql);


									}

									if (Email2.Length > 0)
									{
										  sql = "";
										  sql = "Insert into OutEmail(Email,Message,EncyptedMessage)VALUES('" + Email2 + "','" + Email_Message + "','" + userdata.EncyptString(SMS_Message) + "') ";
										  Blogic.RunNonQuery(sql);
									}


									if (Mobile1.Length > 0)
									{
										  sql = "";
										  sql = "Insert into OutSMS(Phone,Message,EncyptedMessage)VALUES('" + Mobile1 + "','" + SMS_Message + "','" + userdata.EncyptString(SMS_Message) + "') ";
										  Blogic.RunNonQuery(sql);

									}

									if (Mobile2.Length > 0)
									{
										  sql = "";
										  sql = "Insert into OutSMS(Phone,Message,EncyptedMessage)VALUES('" + Mobile2 + "','" + SMS_Message + "','" + userdata.EncyptString(SMS_Message) + "') ";
										  Blogic.RunNonQuery(sql);
									}

									//--------------------------------------
									//set the session[view]
									HttpContext.Session["view"] = "OTP";
							  }
							  //redirect the page to the OTP page                           
						}
						else
						{
							  _viewToDisplay = "Login";
							  errors.Add("The password you entered is not valid.Please try to login in again.");
							  ViewData["ModelErrors"] = errors;
							  HttpContext.Session["view"] = null;
							  return View(_viewToDisplay);
						}

				  }            
			//If its OTS stuff
			      
			else
			{


				string _userssession = HttpContext.Session["username"].ToString();
                query = "employerid='" + HttpContext.Session["employerId"].ToString() + "'";

                string record_data = "SELECT * FROM tbUsers WHERE Username='" + _userssession + "' AND OTP='" + collection["otpassword"].ToString() + "' AND " + query;

                SqlDataReader reader = Blogic.RunQueryReturnDataReader(record_data);
				using (reader)

					if (reader != null && reader.HasRows)
					{
						while (reader.Read())
						{
							_viewToDisplay = "OTP";
							HttpContext.Session["view"] = _viewToDisplay.ToString();
							dbid = reader["id"].ToString();
							db_id = int.Parse(dbid);
							strUsername = reader["UserName"].GetType() == System.DBNull.Value.GetType() ? "" : (string)reader["UserName"];
							HttpContext.Session["view"] = null;

							//audit trail

							try
							{

								MyGlobalVariables.username = strUsername;

								Boolean status = userdata.SessionRights(strUsername, ref MyGlobalVariables.userrights);

								HttpContext.Session["userrights"] = MyGlobalVariables.userrights;

							}

							catch
							{

							}
							TestNAVBAR.Models.ListDatabaseElements bp = new TestNAVBAR.Models.ListDatabaseElements();
							string res = bp.getrights();


							HttpContext.Session["UserHostName"] = Environment.MachineName;
							HttpContext.Session["UserHostAddress"] = Dns.GetHostAddresses(Environment.MachineName)[0].ToString();
							HttpContext.Session["UserHostAddress"] = Request.UserHostAddress.ToString();
							string[] computer_name = Dns.GetHostEntry(Request.ServerVariables["remote_addr"]).HostName.Split(new Char[] { '.' });
							string ecname = Environment.MachineName;
							string txtComputerName = computer_name[0].ToString();
							HttpContext.Session["UserHostName"] = txtComputerName;


							//string ipadd = GetUser_IP();
							try
							{

								Utilities.Users.ManageAuditTrail(strUsername.ToString(), (string)HttpContext.Session["mobile1"], "MainOffice", "User logged in: " + strUsername.ToString(), "LOGIN", (string)HttpContext.Session["UserHostAddress"], (string)HttpContext.Session["UserHostName"]);
							}

							catch
							{

							}
							return RedirectToAction("Index", "Home");
						}
					}
					else
					{
						_viewToDisplay = "Login";
						errors.Add("The OTP is not a valid one.Please check what you received on your Email or phone as a text message.");
						ViewData["ModelErrors"] = errors;
						HttpContext.Session["view"] = null;
						return View(_viewToDisplay);
					}
			}
				  return View(_viewToDisplay);
			}
			//

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			public ActionResult changepassword(FormCollection collection)
			{
				  string sql = "";
				  bool flag = false;
				  List<string> errors = new List<string>();
				  List<string> response = new List<string>();
				  ViewData["username"] = collection["username"];
				  ViewData["currentpassword"] = collection["currentpassword"];
				  ViewData["newpassword"] = collection["newpassword"];
				  ViewData["confirmnewpassword"] = collection["confirmnewpassword"];

				  string _successfailview = "changepassword";

				  if (collection["username"].ToString().Length == 0)
				  {
						errors.Add("You must ADD the username.Its Mandatory");
				  }

				  string codeExists = Blogic.RunStringReturnStringValue("select username from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");

				  if (codeExists == "" && codeExists == "0")
				  {
						errors.Add("Please MAKE SURE the username name exist.");
				  }

				  string password = Blogic.RunStringReturnStringValue("select Password from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
				  string FullNames = Blogic.RunStringReturnStringValue("select FullNames from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
				  string mobileno = Blogic.RunStringReturnStringValue("select Mobile1 from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
				  string mobileno2 = Blogic.RunStringReturnStringValue("select Mobile2 from tbUsers WHERE username = '" + collection["username"].ToString().Trim() + "'");
				  string EncyptedPassword = userdata.EncyptString(password);
				  string StrEncrypted = EncyptedPassword.ToString();


				  if (string.Compare(collection["currentpassword"].ToString().Trim(), StrEncrypted.ToString(), false) == 1)
				  {

						errors.Add("The current password you entered is not valid.Please enter the correct password you were given");

				  }

				  if (collection["newpassword"].ToString().Length == 0)
				  {
						errors.Add("You must ADD the new password.");
				  }

				  if (collection["confirmnewpassword"].ToString().Length == 0)
				  {
						errors.Add("You must confirm the new password.");
				  }


				  if (string.Compare(collection["newpassword"].ToString().Trim(), collection["confirmnewpassword"].ToString().Trim(), false) == 1)
				  {

						errors.Add("The new password does not match with the confirm new password.Please try again");

				  }





				  //Stationcode
				  string stationCode = Blogic.RunStringReturnStringValue("select stationcode from tbUsers WHERE username = 'admin'"); ;

				  if (errors.Count > 0)
				  {
						_successfailview = "changepassword";
						ViewData["username"] = collection["username"];
						ViewData["currentpassword"] = collection["currentpassword"];
						ViewData["newpassword"] = collection["newpassword"];
						ViewData["confirmnewpassword"] = collection["confirmnewpassword"];
				  }
				  else
				  {
						try
						{
							  DateTime getdate = DateTime.Now;
							  string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
							  Dictionary<string, string> data = new Dictionary<string, string>();
							  string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
							  Dictionary<string, string> where = new Dictionary<string, string>();





							  string encPassword = userdata.EncyptString(collection["newpassword"].ToString());

							  data["firstimelogin"] = "0";
							  string recipients = (mobileno + "," + mobileno2);
							  data["password"] = encPassword.ToString().Trim();
							  //-----------------------------------------------------------
							  data["CreateBy"] = "ADMIN";
							  data["CreateDate"] = dt.ToString();
							  where["username"] = collection["username"];
							  sql = Logic.DMLogic.UpdateString("tbUsers", data, where);
							  flag = Blogic.RunNonQuery(sql);
							  if (flag)
							  {
									response.Add("Password changed succesfully successfully.");
									_successfailview = "Login";


									string messagetosend = "Dear " + FullNames + " your temporary password is  " + encPassword + ". Kindly use this to sign in and change your password.";

									SendSms(messagetosend, recipients);
							  }
						}
						catch
						{
							  _successfailview = "changepassword";
						}
				  }
				  ViewData["ModelErrors"] = errors;
				  ViewData["Response"] = response;
				  return View(_successfailview);
			}

			public string GetUser_IP()
			{
				  string VisitorsIPAddr = string.Empty;
				  if (System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
				  {
						VisitorsIPAddr = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
				  }
				  else if (System.Web.HttpContext.Current.Request.UserHostAddress.Length != 0)
				  {
						VisitorsIPAddr = System.Web.HttpContext.Current.Request.UserHostAddress;
				  }
				  return VisitorsIPAddr;
			}
			// POST: /Account/LogOff

			[HttpPost]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult LogOff()
			{

				  Session.Abandon();
				  Session.Clear();
				  Response.Cookies.Clear();

				  WebSecurity.Logout();

				  return RedirectToAction("Index", "Home");
			}

			[HttpGet]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult OTP()
			{
				  return View();
			}

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult OTP(FormCollection collection)
			{
				  WebSecurity.Logout();

				  return RedirectToAction("Index", "Home");
			}


			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult Manage(ManageMessageId? message)
			{
				  ViewBag.StatusMessage =
					  message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
					  : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
					  : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
					  : "";
				  ViewBag.HasLocalPassword = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
				  ViewBag.ReturnUrl = Url.Action("Manage");
				  return View();
			}

			//
			// POST: /Account/Manage

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult Manage(LocalPasswordModel model)
			{
				  bool hasLocalAccount = OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
				  ViewBag.HasLocalPassword = hasLocalAccount;
				  ViewBag.ReturnUrl = Url.Action("Manage");
				  if (hasLocalAccount)
				  {
						if (ModelState.IsValid)
						{
							  // ChangePassword will throw an exception rather than return false in certain failure scenarios.
							  bool changePasswordSucceeded;
							  try
							  {
									changePasswordSucceeded = WebSecurity.ChangePassword(User.Identity.Name, model.OldPassword, model.NewPassword);
							  }
							  catch (Exception)
							  {
									changePasswordSucceeded = false;
							  }

							  if (changePasswordSucceeded)
							  {
									return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
							  }
							  else
							  {
									ModelState.AddModelError("", "The current password is incorrect or the new password is invalid.");
							  }
						}
				  }
				  else
				  {
						// User does not have a local password so remove any validation errors caused by a missing
						// OldPassword field
						ModelState state = ModelState["OldPassword"];
						if (state != null)
						{
							  state.Errors.Clear();
						}

						if (ModelState.IsValid)
						{
							  try
							  {
									WebSecurity.CreateAccount(User.Identity.Name, model.NewPassword);
									return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
							  }
							  catch (Exception e)
							  {
									ModelState.AddModelError("", e);
							  }
						}
				  }

				  // If we got this far, something failed, redisplay form
				  return View(model);
			}

			//
			// POST: /Account/ExternalLogin

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult ExternalLogin(string provider, string returnUrl)
			{
				  return new ExternalLoginResult(provider, Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
			}

			//
			// GET: /Account/ExternalLoginCallback

			[AllowAnonymous]
			public ActionResult ExternalLoginCallback(string returnUrl)
			{
				  AuthenticationResult result = OAuthWebSecurity.VerifyAuthentication(Url.Action("ExternalLoginCallback", new { ReturnUrl = returnUrl }));
				  if (!result.IsSuccessful)
				  {
						return RedirectToAction("ExternalLoginFailure");
				  }

				  if (OAuthWebSecurity.Login(result.Provider, result.ProviderUserId, createPersistentCookie: false))
				  {
						return RedirectToLocal(returnUrl);
				  }

				  if (User.Identity.IsAuthenticated)
				  {
						// If the current user is logged in add the new account
						OAuthWebSecurity.CreateOrUpdateAccount(result.Provider, result.ProviderUserId, User.Identity.Name);
						return RedirectToLocal(returnUrl);
				  }
				  else
				  {
						// User is new, ask for their desired membership name
						string loginData = OAuthWebSecurity.SerializeProviderUserId(result.Provider, result.ProviderUserId);
						ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(result.Provider).DisplayName;
						ViewBag.ReturnUrl = returnUrl;
						return View("ExternalLoginConfirmation", new RegisterExternalLoginModel { UserName = result.UserName, ExternalLoginData = loginData });
				  }
			}

			//
			// POST: /Account/ExternalLoginConfirmation

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult ExternalLoginConfirmation(RegisterExternalLoginModel model, string returnUrl)
			{
				  string provider = null;
				  string providerUserId = null;

				  if (User.Identity.IsAuthenticated || !OAuthWebSecurity.TryDeserializeProviderUserId(model.ExternalLoginData, out provider, out providerUserId))
				  {
						return RedirectToAction("Manage");
				  }

				  if (ModelState.IsValid)
				  {
						// Insert a new user into the database
						using (UsersContext db = new UsersContext())
						{
							  UserProfile user = db.UserProfiles.FirstOrDefault(u => u.UserName.ToLower() == model.UserName.ToLower());
							  // Check if user already exists
							  if (user == null)
							  {
									// insert name into the profile table
									db.UserProfiles.Add(new UserProfile { UserName = model.UserName });
									db.SaveChanges();
									OAuthWebSecurity.CreateOrUpdateAccount(provider, providerUserId, model.UserName);
									OAuthWebSecurity.Login(provider, providerUserId, createPersistentCookie: false);

									return RedirectToLocal(returnUrl);
							  }
							  else
							  {
									ModelState.AddModelError("UserName", "User name already exists. Please enter a different user name.");
							  }
						}
				  }

				  ViewBag.ProviderDisplayName = OAuthWebSecurity.GetOAuthClientData(provider).DisplayName;
				  ViewBag.ReturnUrl = returnUrl;
				  return View(model);
			}

			//
			// GET: /Account/ExternalLoginFailure

			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			public ActionResult ExternalLoginFailure()
			{
				  return View();
			}

			//[HttpPost]
			//[AllowAnonymous]
			//[ValidateAntiForgeryToken]
			//[NoDirectAccessAttribute]
			//[ChildActionOnly]


			[AllowAnonymous]
			[ChildActionOnly]
			//[NoDirectAccessAttribute]
			public ActionResult ExternalLoginsList(string returnUrl)
			{
				  ViewBag.ReturnUrl = returnUrl;
				  return PartialView("_ExternalLoginsListPartial", OAuthWebSecurity.RegisteredClientData);
			}
			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]
			[ChildActionOnly]
			public ActionResult RemoveExternalLogins()
			{
				  ICollection<OAuthAccount> accounts = OAuthWebSecurity.GetAccountsFromUserName(User.Identity.Name);
				  List<ExternalLogin> externalLogins = new List<ExternalLogin>();
				  foreach (OAuthAccount account in accounts)
				  {
						AuthenticationClientData clientData = OAuthWebSecurity.GetOAuthClientData(account.Provider);

						externalLogins.Add(new ExternalLogin
						{
							  Provider = account.Provider,
							  ProviderDisplayName = clientData.DisplayName,
							  ProviderUserId = account.ProviderUserId,
						});
				  }

				  ViewBag.ShowRemoveButton = externalLogins.Count > 1 || OAuthWebSecurity.HasLocalAccount(WebSecurity.GetUserId(User.Identity.Name));
				  return PartialView("_RemoveExternalLoginsPartial", externalLogins);
			}
			[HttpPost]
			[AllowAnonymous]
			[ValidateAntiForgeryToken]
			[NoDirectAccessAttribute]

			#region Helpers
			private ActionResult RedirectToLocal(string returnUrl)
			{
				  if (Url.IsLocalUrl(returnUrl))
				  {
						return Redirect(returnUrl);
				  }
				  else
				  {
						return RedirectToAction("Index", "Home");
				  }
			}

			public enum ManageMessageId
			{
				  ChangePasswordSuccess,
				  SetPasswordSuccess,
				  RemoveLoginSuccess,
			}

			internal class ExternalLoginResult : ActionResult
			{
				  public ExternalLoginResult(string provider, string returnUrl)
				  {
						Provider = provider;
						ReturnUrl = returnUrl;
				  }

				  public string Provider { get; private set; }
				  public string ReturnUrl { get; private set; }

				  public override void ExecuteResult(ControllerContext context)
				  {
						OAuthWebSecurity.RequestAuthentication(Provider, ReturnUrl);
				  }
			}

			private static string ErrorCodeToString(MembershipCreateStatus createStatus)
			{
				  // See http://go.microsoft.com/fwlink/?LinkID=177550 for
				  // a full list of status codes.
				  switch (createStatus)
				  {
						case MembershipCreateStatus.DuplicateUserName:
							  return "User name already exists. Please enter a different user name.";

						case MembershipCreateStatus.DuplicateEmail:
							  return "A user name for that e-mail address already exists. Please enter a different e-mail address.";

						case MembershipCreateStatus.InvalidPassword:
							  return "The password provided is invalid. Please enter a valid password value.";

						case MembershipCreateStatus.InvalidEmail:
							  return "The e-mail address provided is invalid. Please check the value and try again.";

						case MembershipCreateStatus.InvalidAnswer:
							  return "The password retrieval answer provided is invalid. Please check the value and try again.";

						case MembershipCreateStatus.InvalidQuestion:
							  return "The password retrieval question provided is invalid. Please check the value and try again.";

						case MembershipCreateStatus.InvalidUserName:
							  return "The user name provided is invalid. Please check the value and try again.";

						case MembershipCreateStatus.ProviderError:
							  return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

						case MembershipCreateStatus.UserRejected:
							  return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator.";

						default:
							  return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator.";
				  }
			}
			#endregion

			[NonAction]
			private string SendSms(string message, string recipient)
			{
				  // Specify your login credentials
				  //$username = "counterone";
				  //$apikey = "10b4a8f1a8927cb21d21c370e42a6e1a08a1832112800a731300c1c488831da0";
				  string username = "Dominickim";
				  string apiKey = "be6914c5028091b9ecfac20d5e2dbeff24317e58d16eabbec09962fc3eb80b34";
				  string status = "";

				  // Create a new instance of our awesome gateway class
				  AfricasTalkingGateway gateway = new AfricasTalkingGateway(username, apiKey);
				  // Any gateway errors will be captured by our custom Exception class below,
				  // so wrap the call in a try-catch block   
				  try
				  {

						// Thats it, hit send and we'll take care of the rest
						string from = "counterone";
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
	  }
}
