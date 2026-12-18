using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TestNAVBAR.Models;


namespace TestNAVBAR.Controllers
{
	  public class SalaryAdvanceController : Controller
	  {
			string _successfailview = "";
			string sql = "";
			string instapal = "";
			string pid = "";
			string selectedchurch = "";
			string selectedchurchbranch = "";
			string selectedbankbranch = "";
			System.Data.SqlClient.SqlDataReader rd;
			Dictionary<string, string> where = new Dictionary<string, string>();
			BusinessLogic.Users userdata = new BusinessLogic.Users();
			BusinessLogic.DataConnections Blogic = new BusinessLogic.DataConnections();
			Logic.TCPLogic tcplogic = new Logic.TCPLogic();
			Logic.DMLogic bizzlogic = new Logic.DMLogic();
			BusinessLogic.HTTPSMS vsendsms = new BusinessLogic.HTTPSMS();
			List<string> errors = new List<string>();
        private readonly string constr = ConfigurationManager.ConnectionStrings["ConString"].ConnectionString;




        //
        // GET: /Loans/

        public ActionResult Index()
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult AppliedSalaryAdvance()
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult LoansPendingReview()
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]

			public ActionResult AcceptedByHRLoans()
			{
				  return View();
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult RejectedByHRLoans()
			{
				  return View();
			}

			public ActionResult LoansRejectedByAttain()
			{
				  return View();
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult LoanUSer()
			{
				  return View();
			}
			[AcceptVerbs(HttpVerbs.Get)]

			public ActionResult LoansAcceptedByAttain()
			{
				  return View();
			}

			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult LoanUser(FormCollection collection)
			{
				  return View("LoanUser");
			}





			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult Buyoffs(FormCollection collection, string id)
			{

				  id = "a";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "Buyoffs";
						@ViewData["status"] = "";
						string _action = collection[9];
						DateTime getdate = DateTime.Now;
						string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);



						if (_action == "committ")
						{
							  //committ
							  sql = "insert into Tb_loanbuyoffs (PayDate,StaffNum,IdNum,PhoneNum,Amount,Balance,Name,Remarks,actionedby,uploaddate) VALUES('" + dt.ToString() + "','" + collection["phonenumber"].ToString() + "','','" + collection["phonenumber"].ToString() + "','" + collection["loanbalance"].ToString() + "','" + collection["loanbalance"].ToString() + "','" + collection["Firstname"].ToString() + "" + collection["lastname"].ToString() + "','BUYOFFS','" + Session["fullnames"].ToString() + "','" + dt.ToString() + "')";
							  Blogic.RunNonQuery(sql);
							  System.Threading.Thread.Sleep(5000);

							  Blogic.RunNonQuery("exec sploanbuyoffpayments");
							  System.Threading.Thread.Sleep(5000);


							  ViewData["status"] = "payment processed succesfully.Please check the status for the individual payments";


							  return View(_viewToDisplayData);

						}
				  }

				  return View(_viewToDisplayData);
			}


			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult Buyoffs(string id)
			{
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "Buyoffs";
						string uniqueID = id.ToString();
						string borrowphone = "";
						Session["loanid"] = id;
						//LOAD NOW
						// sql = " select loanid,borrowerphone phone,employername,loanamount,netamount,baseamount,amounttodisburse,approvername from loanapplications WHERE loanid= '" + uniqueID + "'";
						sql = "select a.Firstname,a.middlename,a.lastname,a.phonenumber,b.loanamount,b.loanbalance,b.principle,b.rateapplied  from LoanUsers a, loanapplications b  WHERE a.phonenumber=b.borrowerphone and loancleared='0' and b.loanid='" + id + "'";
						rd = Blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  ViewData["Firstname"] = rd["Firstname"];
										  ViewData["middlename"] = rd["middlename"];
										  ViewData["lastname"] = rd["lastname"];
										  ViewData["phonenumber"] = rd["phonenumber"];
										  ViewData["loanamount"] = rd["loanamount"];
										  ViewData["principle"] = rd["principle"];
										  ViewData["rateapplied"] = rd["rateapplied"];
										  ViewData["loanbalance"] = rd["loanbalance"];

									}
							  }
						}

				  }
				  else
				  {
						//report the record selection criteria was not right.
						_viewToDisplayData = "Buyoffs";
				  }

				  return View(_viewToDisplayData);

			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult SalaryAdvanceDisbursed()
			{
				  return View();
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult processrepaymentcomitt(string id)
			{
				  id = "";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						_viewToDisplayData = "processrepaymentcomitt";
						string uniqueID = id.ToString();
						string phoneno = "";
						@ViewData["status"] = "";
						List<object> data = new List<object>();
						instapal = System.Configuration.ConfigurationManager.AppSettings["instapal"];
						string sql = "";

						if (HttpContext.Session["Employerid"].ToString() == "11")
						{
							  sql = "select  pid,sum(a.amount) as Totals from Tb_Salarycheckoff GROUP BY  pid";
						}
						else
						{
							  sql = "select a.pid ,sum(a.amount)as Totals from Tb_Salarycheckoff a,employers b  WHERE b. " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + " group by a.pid";
						}	  

						rd = Blogic.RunQueryReturnDataReader(sql);
						using (rd)
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  ViewData["amount"] = rd["amount"];
										  ViewData["pid"] = rd["transID"];
									}
							  }



						return View(_viewToDisplayData);
				  }

				  return View(_viewToDisplayData);
			}


			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult processrepaymentcomitt(FormCollection collection, string id)
			{

				  id = "";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						_viewToDisplayData = "processrepaymentcomitt";
						@ViewData["status"] = "";

						string _action = collection[5];


						if (_action == "committ")
						{
							  //committ
							  Blogic.RunNonQuery("exec spcheckoffpayments");
							  System.Threading.Thread.Sleep(5000);
							  sql = "select sum(amount) from [dbo].[Tb_Salarycheckoff]";
							  string amount = Blogic.RunStringReturnStringValue(sql);
							  if(!(amount.Length ==0))
							  {
									ViewData["status"] = "payment processed succesfully.Please check the status for the individual payments";
							  }
							  else
							  {
									errors.Add("There is no payments to be processed yet.");
									ViewData["ModelErrors"] = errors;
							  }
							 


							  return View(_viewToDisplayData);

						}
				  }

				  return View(_viewToDisplayData);
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult processrepayment(FormCollection collection, string id)
			{

				  id = "a";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						_viewToDisplayData = "processrepayment";
						@ViewData["status"] = "";

						string _action = collection[1];
						if (_action == "Upload")
						{

							  Blogic.RunNonQuery("Truncate table Tb_Salarycheckoff");

							

							  Blogic.RunNonQuery("Update Tb_Salarycheckoff set actionedby='" + Session["fullnames"].ToString() + "'");


							  instapal= System.Configuration.ConfigurationManager.AppSettings["instapal"];
							  string sql = "";
							  List<Dictionary<string, object>> data = new List<Dictionary<string, object>>();
							  if (HttpContext.Session["Employerid"].ToString() == "11")
							  {
									sql = "select sum(amount) from [dbo].[Tb_Salarycheckoff]";
							  }
							  else
							  {
									sql = "select sum(amount) from [dbo].[Tb_Salarycheckoff]  " + System.Web.HttpContext.Current.Session["selectedemployer"].ToString() + "";
							  }
								
							  string amount = Blogic.RunStringReturnStringValue(sql);
							  ViewData["amount"] = amount;
							  if (!(amount.Length == 0))
							  {
									ViewData["status"] = "Payment processed succesfully.Please check the status for the individual payments";
							  }
							  else
							  {
									errors.Add("There is no payments to be processed yet.");
									ViewData["ModelErrors"] = errors;
							  }

						}


				  }

				  return View(_viewToDisplayData);
			}


			private void SaveFileToDatabase(string filePath)
			{
				  String strConnection = "Data Source=41.215.87.237\\EXPRESS08,143;initial catalog=SALARY_ADVANCE;user id=sa;pwd=123456;";

				  String excelConnString = String.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0\"", filePath);
				  //Create Connection to Excel work book 
				  using (OleDbConnection excelConnection = new OleDbConnection(excelConnString))
				  {
						//Create OleDbCommand to fetch data from Excel 
						using (OleDbCommand cmd = new OleDbCommand("Select PayDate,StaffNum,IdNum,PhoneNum,Amount,Balance,Name,Remarks from [payment$]", excelConnection))
						{
							  excelConnection.Open();
							  using (OleDbDataReader dReader = cmd.ExecuteReader())
							  {
									using (SqlBulkCopy sqlBulk = new SqlBulkCopy(strConnection))
									{
										  //Give your Destination table name 
										  sqlBulk.DestinationTableName = "Tb_Salarycheckoff";
										  sqlBulk.WriteToServer(dReader);
									}
							  }
						}
				  }
			}
			private DataTable Import_To_Grid(string FilePath, string Extension, string isHDR)
			{
				  string conStr = "";


				  switch (Extension)
				  {
						case ".xls": //Excel 97-03
									 //conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"]
									 //         .ConnectionString;

							  conStr = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=No;IMEX=1\";", FilePath);
							  break;
						case ".xlsx": //Excel 07
									  //conStr = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=No;IMEX=1\";", FilePath);

							  conStr = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\";", FilePath);
							  break;
				  }
				  conStr = String.Format(conStr, FilePath, isHDR);
				  OleDbConnection connExcel = new OleDbConnection(conStr);
				  OleDbCommand cmdExcel = new OleDbCommand();
				  OleDbDataAdapter oda = new OleDbDataAdapter();
				  DataTable dt = new DataTable();
				  cmdExcel.Connection = connExcel;

				  //Get the name of First Sheet
				  connExcel.Open();
				  DataTable dtExcelSchema;
				  dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
				  string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
				  connExcel.Close();

				  //Read Data from First Sheet
				  connExcel.Open();
				  cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
				  oda.SelectCommand = cmdExcel;
				  oda.Fill(dt);
				  connExcel.Close();
				  return dt;

			}
		
			//''''''''''Viewprocessrepayment
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult Viewprocessrepayment(string id)
			{
				  id = "1";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "Viewprocessrepayment";
						string uniqueID = id.ToString();
						sql = "select sum(amount) from [dbo].[Tb_Salarycheckoff_Archive]";
						string amount = Blogic.RunStringReturnStringValue(sql);
						ViewData["amount"] = amount;

						return View(_viewToDisplayData);
				  }

				  return View(_viewToDisplayData);
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult processrepayment(string id)
			{
				  id = "1";
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						_viewToDisplayData = "processrepayment";
						string uniqueID = id.ToString();
						@ViewData["status"] = "";
						
						sql = "select sum(amount) from [dbo].[Tb_Salarycheckoff]";
						string amount = Blogic.RunStringReturnStringValue(sql);
						return View(_viewToDisplayData);
				  }

				  return View(_viewToDisplayData);
			}

			static string customerphoto = "";
			static string slip1 = "";
			static string slip2 = "";
			static string slip3 = "";


			public ActionResult customerimage()
			{
				  var arr = Convert.FromBase64String(customerphoto);
				  return this.File(arr, "image/png", "image.png");
			}

			public string getimages(byte[] byteData)
			{


				  string strData = "";

				  {


						strData = System.Text.Encoding.UTF8.GetString(byteData);





						return strData;
				  }
			}

			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult VerifyEmployee(string id)
			{
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "verifyEmployee";
						string uniqueID = id.ToString();
						string phoneno = "";
						//LOAD NOW
						// sql = " select loanid,borrowerphone phone,employername,loanamount,netamount,baseamount,amounttodisburse,approvername from loanapplications WHERE loanid= '" + uniqueID + "'";
						sql = "select * from loanapplications a, LoanUsers b WHERE a.borroweruniqueid = b.uniqueid and a.loanid = '" + uniqueID + "'";
						rd = Blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  ViewData["id"] = rd["loanid"];
										  ViewData["loanref"] = rd["loanref"];
										  ViewData["phonenumber"] = rd["borrowerphone"];
										  ViewData["netamount"] = rd["Netpay"];
										  ViewData["firstname"] = rd["firstname"];
										  ViewData["lastname"] = rd["lastname"];
										  ViewData["idno"] = rd["idno"];
										  ViewData["borrowdate"] = rd["borrowdate"];
										  ViewData["mpesaavg"] = rd["mpesascore"];
										  ViewData["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  ViewData["deliquencystatuscode"] = rd["deliquencystatuscode"];

										  if (rd["paymentscore"].ToString() == "")
										  {
												ViewData["paymentscore"] = "0";
										  }

										  else
										  {

												ViewData["paymentscore"] = rd["paymentscore"];
										  }


										  ViewData["principle"] = rd["principle"];
										  ViewData["interestamount"] = rd["interestamount"];
										  ViewData["loanamount"] = rd["loanamount"];
										  ViewData["rateapplied"] = rd["rateapplied"];
										  ViewData["repayperiod"] = rd["repayperiod"];
										  ViewData["adminfee"] = rd["adminfee"];
										  ViewData["loantype"] = rd["loantype"];
										  ViewData["devicename"] = rd["devicename"];
										  ViewData["facebook"] = rd["FaceBookLink"];
										  ViewData["paymentscore"] = rd["paymentscore"];
										  ViewData["loancode"] = rd["loancode"];

										  customerphoto = getimages((byte[])rd["customerphoto"]);
										  Session["userphonex2"] = rd["borrowerphone"].ToString();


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
			//-----------------------------------------------------------------------------------------------------------
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Indexx()
        {
            var files = GetFiles(); // Fetch files from the database
            return View(files);
        }

        // Handles file upload and re-displays the list
        [HttpPost]
        public ActionResult Indexx(HttpPostedFileBase postedFile)
        {
            if (postedFile != null && postedFile.ContentLength > 0)
            {
                byte[] bytes;
                using (BinaryReader br = new BinaryReader(postedFile.InputStream))
                {
                    bytes = br.ReadBytes(postedFile.ContentLength);
                }

                // Insert the file into the database
                string query = "INSERT INTO tblFiles (Name, ContentType, Data, employerid) VALUES (@Name, @ContentType, @Data, @EmployerId)";
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = Path.GetFileName(postedFile.FileName);
                    cmd.Parameters.Add("@ContentType", SqlDbType.NVarChar).Value = postedFile.ContentType;
                    cmd.Parameters.Add("@Data", SqlDbType.VarBinary, -1).Value = bytes;
                    cmd.Parameters.Add("@EmployerId", SqlDbType.Int).Value = Convert.ToInt32(Session["EmployerId"]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Indexx"); // Reloads the view with updated file list
        } 

        // Retrieves the files from the database
        private List<FileModel> GetFiles()
        {
            var files = new List<FileModel>();
            string query = "SELECT Id, Name FROM tblFiles WHERE employerid = @EmployerId";

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@EmployerId", SqlDbType.Int).Value = Convert.ToInt32(HttpContext.Session["EmployerId"]);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        files.Add(new FileModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return files;
        }

        // Deletes a file by ID
        [HttpPost]
        public JsonResult DeleteFile(int fileId)
        {
            try
            {
                string query = "DELETE FROM tblFiles WHERE Id = @Id";
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = fileId;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true, message = "File deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //----------------------------------------------------------------------------------------------------------------

        [AcceptVerbs(HttpVerbs.Post)]
			public ActionResult verifyEmployee(FormCollection collection, string id)
			{
				  string sql = "";
				  Dictionary<string, string> data = new Dictionary<string, string>();
				  bool flag = false;
				  DateTime getdate = DateTime.Now;
				  string dt = getdate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
				  string userid = id;
				  List<string> errors = new List<string>();
				  ViewData["amounttodisburse"] = collection["amounttodisburse"];
				  ViewData["acceptrejectflag"] = collection["acceptrejectflag"];
				  ViewData["hrcomments"] = collection["hrcomments"];
				  ViewData["loanref"] = collection["loanref"];


				  string RejectFlag = collection["acceptrejectflag"];
				  if (collection["selectedAR"].ToString().Length == 0)
				  {
						errors.Add("You must ADD the acceptrejectflag.Its Mandatory");
				  }
				  if (collection["amounttodisburse"].ToString().Length == 0)
				  {
						errors.Add("You must indicate  the amount to disburse.Its Mandatory");
				  }

				  if (collection["hrcomments"].ToString().Length == 0)
				  {
						errors.Add("You must ADD the hrcomments.Its Mandatory for notificiations.");
				  }
				  DateTime sgetdate = DateTime.Now;
				  string sdt = sgetdate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
				  string lnid = id;
				  if (errors.Count > 0)
				  {
						_successfailview = "VerifyEmployee";
						ViewData["amounttodisburse"] = collection["amounttodisburse"];
						ViewData["netamount"] = collection["netamount"];
						ViewData["acceptrejectflag"] = collection["acceptrejectflag"];
						ViewData["hrcomments"] = collection["hrcomments"];
				  }
				  else
				  {
						string messagetosend = "";
						string gquery = "select borrowerphone from loanapplications WHERE loanid= '" + userid + "'";
						string recipients = Blogic.RunStringReturnStringValue(gquery);
						//_successfailview = "ChurchRegistrationSuccess";
						//get the HRACCEPTREJECTFLAG
						if (collection["selectedAR"].ToUpper() == "REJECT")
						{
							  //,save the record and send the customer a message..Redirect to view.
							  double bts = 0;
							  messagetosend = "Your salary Advance has been Unsuccessful .Kindly keep trying while  building on your credit portfolio and Re-apply.Thanks.";
							  data["acceptrejectflag"] = "2";
							  data["hrcomments"] = collection["hrcomments"].ToString();
							  data["netamount"] = Double.Parse(collection["netamount"]).ToString();
							  data["vettingstatus"] = "VETTED";
							  data["vetted"] = "YES";
							  data["verifiedbyhr"] = "NO";
							  data["reviewedamount"] = "0";
							  data["baseamount"] = "0";
							  data["loandisbursed"] = "2";
							  data["amounttodisburse"] = "0";
							  data["loanarejectiondate"] = sdt;
							  data["approvername"] = "NONE";
							  data["verificationdate"] = sdt;
							  where["loanid"] = userid;
							  sql = Logic.DMLogic.UpdateString("loanapplications", data, where);
							  flag = Blogic.RunNonQuery(sql);
							  if (flag)
							  {
									//send sms here.
									//Checking if message was sent
									if (SendSms(messagetosend, recipients) == "Success")
									{
										  _successfailview = "SalaryAdvanceRejectedByHR";
									}
									else
									{
										  Console.WriteLine("Message was not sent.");
										  _successfailview = "ErrorPage";
									}
									//END OF MSGCHECK 
							  }
							  else
							  {
									//failure occured during insert
									_successfailview = "InsertError";
							  }

						}
						else
						{
							  //hr accepted.

							  //customer is clean.Save record,Send message and redirect to view.
							  string _employerid = HttpContext.Session["EmployerID"].ToString();
							  double baseamount = 0;
							  double netamount = 0;
							  double amountapplied = 0;
							  double amounttodisburse = 0;
							  netamount = Double.Parse(collection["netamount"]);
							  baseamount = Math.Floor((netamount / 3) * 2);
							  string mquery = "select principle from loanapplications WHERE loanid= '" + userid + "'";
							  string loanref = Blogic.RunStringReturnStringValue("select loanref from loanapplications WHERE loanid= '" + userid + "'");
							  string AmountApplied = Blogic.RunStringReturnStringValue(mquery);
							  amountapplied = Double.Parse(AmountApplied);
							  data["hrcomments"] = collection["hrcomments"].ToString();
							  data["netamount"] = collection["netamount"].ToString();
							  data["vettingstatus"] = "VETTED";
							  data["vetted"] = "YES";
							  data["verifiedbyhr"] = "YES";
							  data["verificationdate"] = sgetdate.ToString();
							  data["loanapprovaldate"] = sgetdate.ToString();
							  data["approvername"] = "ADMIN";
							  data["loanapproved"] = "1";
							 // data["loandisbursed"] = "1";
							  data["acceptrejectflag"] = "1";//accept is 1
															 //USING THE AMOUNTS CONDITION
							  if (amountapplied > baseamount)
							  {
									//message notifyinh client of excess borrowing
									//number.ToString("#,##0")
									messagetosend = "Your Loan, referenced as " + loanref + " has been reviewed  by Instapal,however the amount you requested is above the range within which we can avail,we can only provide a request that is less than ksh. " + baseamount.ToString() + ".Kindly review your request on the mobile application so that we can process your request and disburse the amount.";

									data["sentforreview"] = "0";
									data["loandisbursed"] = "2";
									data["baseamount"] = baseamount.ToString();
									data["reviewedamount"] = baseamount.ToString();
									data["amounttodisburse"] = baseamount.ToString();//the amount applied is greater than what is available
									where["loanid"] = id;
									sql = Logic.DMLogic.UpdateString("loanapplications", data, where);
									flag = Blogic.RunNonQuery(sql);
									if (flag)
									{
										  //send sms here.
										  //Checking if message was sent
										  if (SendSms(messagetosend, recipients) == "Success")
										  {
												_successfailview = "SalaryAdvanceSuccessful";
										  }
										  else
										  {
												Console.WriteLine("Message was not sent.");
												_successfailview = "ErrorPage";
										  }
										  //END OF MSGCHECK 
									}
									else
									{
										  //failure occured during insert
										  _successfailview = "InsertError";
									}
							  }
							  else if (amountapplied <= baseamount)
							  {
									messagetosend = "Your Loan  referenced as  " + loanref + "  has been reviewed and accepted .Instapal will disburse to you after you redeem from your Mobile Application.";
									data["sentforreview"] = "0";
									data["baseamount"] = baseamount.ToString();
									data["reviewedamount"] = baseamount.ToString();
									data["amounttodisburse"] = amountapplied.ToString();
									data["loanbalance"] = amountapplied.ToString();
									data["loandisbursed"] = "0";

									where["loanid"] = id;
									sql = Logic.DMLogic.UpdateString("loanapplications", data, where);
									flag = Blogic.RunNonQuery(sql);
									if (flag)
									{
										  //send sms here.
										  //Checking if message was sent
										  if (SendSms(messagetosend, recipients) == "Success")
										  {

												//weka kwa GL
												string SalvonNormalEmergency = "B10";
												string MpesaPayBill = "B035";

												vsendsms.SaveJournals(amountapplied, SalvonNormalEmergency, MpesaPayBill, DateTime.Now, "LOAN DISBURSED", "SALARY ADVANCE", loanref);
												_successfailview = "SalaryAdvanceSuccessful";
										  }
										  else
										  {
												Console.WriteLine("Message was not sent but record was updated.");
												_successfailview = "ErrorPage";
										  }
										  //END OF MSGCHECK 
									}
									else
									{
										  //failure occured during database update.
										  _successfailview = "InsertError";
									}
							  }

						}






				  }//end of acceptrejectflag not equal to reject.
				  ViewData["ModelErrors"] = errors;
				  return View(_successfailview);
			}
			[NoDirectAccessAttribute]
			[AcceptVerbs(HttpVerbs.Get)]
			public ActionResult ViewEmployeeDetails(string id)
			{
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "ViewEmployeeDetails";
						string uniqueID = id.ToString();
						//LOAD NOW
						// sql = " select loanid,borrowerphone phone,employername,loanamount,netamount,baseamount,amounttodisburse,approvername from loanapplications WHERE loanid= '" + uniqueID + "'";
						sql = "select * from loanapplications a, LoanUsers b WHERE a.borroweruniqueid = b.uniqueid and a.loanid = '" + uniqueID + "'";
						rd = Blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  ViewData["id"] = rd["loanid"];
										  ViewData["loanref"] = rd["loanref"];
										  ViewData["phonenumber"] = rd["borrowerphone"];
										  ViewData["firstname"] = rd["firstname"];
										  ViewData["borrowdate"] = rd["borrowdate"];
										  ViewData["mpesaavg"] = rd["mpesascore"];
										  ViewData["deliquencystatusdescription"] = rd["deliquencystatusdescription"];
										  ViewData["deliquencystatuscode"] = rd["deliquencystatuscode"];

										  if (rd["paymentscore"].ToString() == "")
										  {
												ViewData["paymentscore"] = "0";
										  }

										  else
										  {

												ViewData["paymentscore"] = rd["paymentscore"];
										  }
										  ViewData["principle"] = rd["principle"];
										  ViewData["interestamount"] = rd["interestamount"];
										  ViewData["loanamount"] = rd["loanamount"];
										  ViewData["rateapplied"] = rd["rateapplied"];
										  ViewData["repayperiod"] = rd["repayperiod"];
										  ViewData["adminfee"] = rd["adminfee"];
										  ViewData["loantype"] = rd["loantype"];
										  //ViewData["qualifiedamount"] = rd["qualifedamount"];
										  ViewData["devicename"] = rd["devicename"];
										  ViewData["facebook"] = rd["FaceBookLink"];
										  ViewData["paymentscore"] = rd["paymentscore"];
										  ViewData["loancode"] = rd["loancode"];
										  ViewData["photo"] = rd["customerphoto"];
										  Session["userphonex2"] = rd["borrowerphone"].ToString();
										  ViewData["netamount"] = rd["netamount"];
										  ViewData["baseamount"] = rd["baseamount"];
										  ViewData["amounttodisburse"] = rd["amounttodisburse"];
										  ViewData["approvername"] = rd["approvername"];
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



			[AcceptVerbs(HttpVerbs.Post)]
			public ActionResult ViewEmployeeDetails(FormCollection collection, string id)
			{
				  string sql = "";
				  bool flag = false;
				  string amounttodisburse = "";

				  List<string> errors = new List<string>();

				  try
				  {
						Dictionary<string, string> data = new Dictionary<string, string>();

						//data["id"] = id;
						data["loanid"] = collection["id"];
						data["borrowerphone"] = collection["phone"];
						data["employername"] = collection["employername"];
						data["loanamount"] = collection["loanamount"];
						data["netamount"] = collection["netamount"];
						data["baseamount"] = collection["baseamount"];
						data["amounttodisburse"] = collection["amounttodisburse"];
						data["approvername"] = collection["approvername"];

						// data["Approved"] = "0";
						// string Password = "ADMIN";


						//  amounttodisburse = data["amounttodisburse"];

						where["loanid"] = id;
						sql = Logic.DMLogic.UpdateString("loanapplications", data, where);
						flag = Blogic.RunNonQuery(sql);
						if (flag)
						{
							  _successfailview = "ChurchRegistrationSuccess";
							  if (amounttodisburse.Length > 0)
							  {
									sql = "";
									sql = "Insert into loanapplications(amounttodisburse)VALUES('" + amounttodisburse + "') ";
									Blogic.RunNonQuery(sql);
							  }
						}
				  }
				  catch
				  {
						_successfailview = "ErrorPage";
				  }
				  return View(_successfailview);

			}
			public ActionResult ViewDisbursedDetails(string id)
			{
				  string _viewToDisplayData = "Error";
				  if (id != null)
				  {
						//ModifyRegisteredUser
						_viewToDisplayData = "ViewDisbursedDetails";
						string uniqueID = id.ToString();
						sql = " select loanid,borrowerphone phone,employername,loanamount,netamount,baseamount,approvername from loanapplications WHERE loanid= '" + uniqueID + "'";
						rd = Blogic.RunQueryReturnDataReader(sql);
						using (rd)
						{
							  if (rd != null && rd.HasRows)
							  {
									while (rd.Read())
									{
										  ViewData["loanid"] = rd["loanid"];
										  ViewData["borrowerphone"] = rd["phone"];
										  ViewData["employername"] = rd["employername"];
										  ViewData["loanamount"] = rd["loanamount"];
										  ViewData["netamount"] = rd["netamount"];
										  ViewData["baseamount"] = rd["baseamount"];
										  ViewData["approvername"] = rd["approvername"];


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
			[NonAction]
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