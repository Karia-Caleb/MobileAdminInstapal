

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
using System.Web.Security;

namespace TestNAVBAR.Controllers
{


    public class HomeController : Controller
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

        public ActionResult Index(string selectedid)
        {
        //    BillPayData bp = new BillPayData();
        //    string test = (string)HttpContext.Session["SelectedUtility"];
        //    ViewBag.Message = "Modify this template to jump-start your ASP.NET MVC application.";
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";
            return View();
        }

    
        public ActionResult Stats()
        {
            return View();
        }




        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult Details()
        {
            //ViewBag.Message = "Modify this template to jump-start your ASP.NET MVC application.";
            var empoyees = Employee.GetList();
            return View(empoyees);
            //The above caters for employee List in the main view

        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult CustomerDetails()
        {
            PersonalData svc = new PersonalData();
            PersonalB personnelinfo = new PersonalB();
            personnelinfo = svc.AccountList();
            personnelinfo.CustDetails = svc.ProfileDetails();
            return View(personnelinfo);
        }
        [HttpGet]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        //[NoDirectAccessAttribute]
        public ActionResult QuickInfo()
        {
            //ViewBag.Message = "Your app description page.";
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ForexExchange()
        {
            //var fx = ForexDetails.GetForexRates();
            //return View(fx);
            string T24Response = "";
            string _viewtodisplay = "ForexExchange";
            try
            {
               Dictionary<string, string> data = new Dictionary<string, string>();              
                //BRIDGE CONNECTION/RAW OFS
               string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
               string InOFS = "ENQUIRY.SELECT,,QASAURIA1/123456,%FOREX";
                T24Response = "";
                T24Response = tcplogic.inFTTransaction("OWNFT", InOFS, _MsgID);

                if (T24Response.Length != 0)
                {
                    //Format the message before displaying.For now display the OFS as it is.
                    //string sql = "UPDATE tbFundsTransfer SET authorised=1,postedtocbs=1,postflag='" + FTFlag + "',responsefromcbs='" + T24Message.ToString() + "',referencefromcbs='" + FTReference + "' WHERE ID=" + UniqueID + "";
                    //Blogic.RunNonQuery(sql);
                    ViewData["t24response"] = "";
                    ViewData["t24response"] = T24Response.ToString();
                    _viewtodisplay = "ForexExchange";
                }
                //BRIDGE CONNECTION/ISO MSG
                //DIRECT CONNECTION TO TCP/JBOSS
                //having all the data elements create the OFS for FT
                //get the response from T24 and update database
                //display the success reponse with all the above details either as data or ViewData
                //send SMS or EMail alerts at this point as well for either success or Failure

            }
            catch
            {
            }

            return View(_viewtodisplay);

        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        [HttpGet]
        public  ActionResult LoanScheduleDetails()
        {

            LoanScheduleData Lnst = new LoanScheduleData();
            LoanScheduleEnquiryB Loandata = new LoanScheduleEnquiryB();
            Loandata = Lnst.LoanEnquiryData();
            Loandata.LnDetails = Lnst.LoanEnquiryCriteria();
            return View(Loandata);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult Create()
        {
            List<CheckBoxes> lstchk = new List<CheckBoxes>()
            {
                new CheckBoxes {Text="coduit", Value="coduit" },
                new CheckBoxes {Text="safety", Value="safety" },
                new CheckBoxes {Text="power", Value="power" },
                new CheckBoxes {Text="access", Value="access" }
            };

            var model = new Gate
            {
                lstPreprationRequired = lstchk
            };

            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                //Gate gate = new Gate();
                //TryUpdateModel(gate);
                if (ModelState.IsValid)
                {
                  string PreprationRequired = Request.Form["CategoryIds"];// here you'll get a string containing a list of checked values of the checkbox list separated by commas
                        //                if (string.IsNullOrEmpty(gate.PreprationRequired))//this is used when no checkbox is checked
                        //gate.PreprationRequired = "None,None";
                    //Save();//Save to database
                    return RedirectToAction("Index");
                }
                else
                {
                    return View();
                }

            }
            catch
            {
                return View();
            }
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ListTellers()
        {
            return View();
        }


           [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ListTellers(FormCollection collection)
           {
               string selectedcheckboxes = collection["authoriserecords"];
               string[] selectedList = Request.Form.GetValues("authoriserecords");
               return View();
           }

           [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult TransBookSuccess()
           {
               return View();
           }
          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult UnauthorisationFT()
        {
            return View();
        }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult UnauthorisationFT(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }


          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisationFT()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult FailedAuthorisationFT(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult FailedAuthorisationFT()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisationFT(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult UnauthorisationBills()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult UnauthorisationBills(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult FailedAuthorisationBills()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult FailedAuthorisationBills(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisationBills()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Post)]
          [NoDirectAccessAttribute]
          public ActionResult AuthorisationBills(FormCollection collection)
          {
              string selectedcheckboxes = collection["authoriserecords"];
              string[] selectedList = Request.Form.GetValues("authoriserecords");
              return View();
          }


        [HttpPost]       
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult LoanScheduleDetails(FormCollection collection)
        {
            LoanScheduleData Lnst = new LoanScheduleData();
            LoanScheduleEnquiryB Loandata = new LoanScheduleEnquiryB();
            Loandata = Lnst.LoanEnquiryData();
            Loandata.LnDetails = Lnst.LoanEnquiryCriteria();
            Loandata.LnDetails.LoanFlag = "";
            return View(Loandata);
        }

        [HttpGet]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult fStatementDetails(string enquiryaccount)
        {

            string _viewtodisplay = "fStatementA";
            string UniqueRecord = "";
            try
            {

                if (enquiryaccount != null)
                {
                    string[] Record = enquiryaccount.Split(new Char[] { '-', '\t' });
                    UniqueRecord = Record[1];
                    _viewtodisplay = "statementaccount";
                    @ViewData["statementaccountnumber"] = Record[0];
                    @ViewData["recordid"] = UniqueRecord;
                }
            }
            catch
            {
            }

            return View(_viewtodisplay);
        }

       
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult fStatementDetails(FormCollection collection)
        {

            //FullStatementData fst = new FullStatementData();
            //fStatementB fstdata = new fStatementB();
            //fstdata = fst.ProcessfstListItem();
            //fstdata.fstDetails = fst.ProcessfstQueryItem();
            //fstdata.fstDetails = fst.ProcessfstQueryItem();
            //fstdata.fstDetails.FstmtFlag="";
            //return View(fstdata);

            string T24Response = "";
            string _viewtodisplay = "fStatementA";
            try
            {
                //Date dst=new Date();
                string UniqueID = collection["recordid"];
                string _startdate = collection["bp.StartDate"];
                string _Enddate = collection["bp.EndDate"];
                Dictionary<string, string> data = new Dictionary<string, string>();

                string StartDate = _startdate.Replace("-", "");
                string Endate = _Enddate.Replace("-", "");

                data["id"] = collection["recordid"];
                data["statementaccountnumber"] = collection["statementaccountnumber"].ToString();
                //string id = Now.ToString("yyyyMMddHHmmssfffffff");
                string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
                //BRIDGE CONNECTION/RAW OFS
                string InOFS = "ENQUIRY.SELECT,,QASAURIA1/123456/GB0010001,STMT.ENT.BOOK,BOOKING.DATE:RG=20130101 20130302,ACCT.ID:EQ=28185";
                T24Response = "";
                T24Response = tcplogic.inFTTransaction("STMT", InOFS,_MsgID);

                if (T24Response.Length != 0)
                {
                    //Format the message before displaying.For now display the OFS as it is.

                    //string sql = "UPDATE tbFundsTransfer SET authorised=1,postedtocbs=1,postflag='" + FTFlag + "',responsefromcbs='" + T24Message.ToString() + "',referencefromcbs='" + FTReference + "' WHERE ID=" + UniqueID + "";
                    //Blogic.RunNonQuery(sql);
                    ViewData["t24response"] = "";
                    ViewData["t24response"] = T24Response.ToString();
                    _viewtodisplay = "T24Response";
                }
                //BRIDGE CONNECTION/ISO MSG
                //DIRECT CONNECTION TO TCP/JBOSS
                //having all the data elements create the OFS for FT
                //get the response from T24 and update database
                //display the success reponse with all the above details either as data or ViewData
                //send SMS or EMail alerts at this point as well for either success or Failure

            }
            catch
            {
            }

            return View(_viewtodisplay);

        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult MiniDetails(string enquiryaccount)
        {
            string _viewtodisplay = "vwMiniEnquriyA";
            string UniqueRecord="";
            try
            {
                ////MinistatementData mini = new MinistatementData();
                ////mMiniEnquiryB minidata = new mMiniEnquiryB();
                ////minidata = mini.ProcessListItem();
                ////minidata.EnqDetails = mini.ProcessEnqItem();
                if (enquiryaccount!=null )
                {
                    string[] Record = enquiryaccount.Split(new Char[] { '-', '\t' });
                    UniqueRecord=Record[1];
                    _viewtodisplay = "Miniccount";
                    @ViewData["miniaccountnumber"] =  Record[0];
                    @ViewData["recordid"] = UniqueRecord;
                }
            }
            catch
            {
            }
 
            return View(_viewtodisplay);
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult MiniDetails(FormCollection collection)
        {
            string T24Response = "";
            string _viewtodisplay = "vwMiniEnquriyA";
            try
            {
                string UniqueID = collection["recordid"];
                Dictionary<string, string> data = new Dictionary<string, string>();

                data["id"] = collection["recordid"];
                data["miniaccountnumber"] = collection["miniaccountnumber"].ToString();
                //BRIDGE CONNECTION/RAW OFS
                string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
                string InOFS = "ENQUIRY.SELECT,,QASAURIA1/123456/GB0010001,ISO.MINI,MSG.ID:EQ=" + _MsgID  + ",TXN.COUNT:EQ=10,ACCOUNT.NUMBER:EQ=" + data["miniaccountnumber"].Trim() + "";
                T24Response = "";
                //T24Response = tcplogic.inFTTransaction("MINI",InOFS, _MsgID);

                if (T24Response.Length != 0)
                {
                    //Format the message before displaying.For now display the OFS as it is.
                    ViewData["t24response"] = "";
                    ViewData["t24response"] = T24Response.ToString();
                    _viewtodisplay = "T24Response";
                }
                //BRIDGE CONNECTION/ISO MSG
                //DIRECT CONNECTION TO TCP/JBOSS
                //having all the data elements create the OFS for FT
                //get the response from T24 and update database
                //display the success reponse with all the above details either as data or ViewData
                //send SMS or EMail alerts at this point as well for either success or Failure

            }
            catch
            {
            }

            return View(_viewtodisplay);



        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult InternalFTDetails(string id)
        {

            string _viewtodisplay = "InternalFTA";

            if (id != null)
            {
                _viewtodisplay = "InternalFTB";
                ViewData["fromintaccount"] = id;
                ViewData["description"] = "";
                ViewData["intamount"] = "";
                ViewData["tointaccount"] = "";
            }
            return View(_viewtodisplay);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult InternalFTDetails(FormCollection collection)
        {

            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();

            try
            {
                Dictionary<string, string> data = new Dictionary<string, string>();
                data["transamount"] = collection["intamount"];
                data["draccount"] = collection["fromintaccount"].ToString();
                data["craccount"] = collection["tointaccount"].ToString();
                data["narration"] = collection["description"].ToString();
                data["drcurrency"] = "KES";
                data["crcurrency"] = "USD";
                data["fttype"] = "INTFT";
                data["customertype"] = "I";
                data["customercode"] = "600349";
                data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                data["authorised"] = "0";
                data["postedtocbs"] = "0";
                data["postflag"] = "0";
                sql = Logic.DMLogic.InsertString("tbFundsTransfer", data);
                flag = Blogic.RunNonQuery(sql); 
                
                if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult OwnFTDetails(string id)
          {

              string _viewtodisplay = "ownFTA";
              if (id != null)
              {
                  ViewData["fromaccount"] = id;
                  HttpContext.Session["ownFromAccount"] = id;
                  ViewData["description"] = "";
                  ViewData["ownamount"] = "";
                  _viewtodisplay = "ownFTB";
              }
              return View(_viewtodisplay);
          }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult OwnFTDetails(FormCollection collection)
          {
         

              string sql = "";
             
                    bool flag = false;
              List<string> errors = new List<string>();
              
             try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["ownAmount"];
                  data["draccount"] = collection["ownFromAccount"].ToString();
                  data["craccount"] = collection["ownToAccount"].ToString();
                  data["narration"] = collection["ownDescription"].ToString();
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "USD";
                  data["fttype"] = "OWNFT";
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbFundsTransfer", data);
                  flag = Blogic.RunNonQuery(sql);

                  if (flag)
                  {
                      _successfailview = "TransBookSuccess";

                  }
                }
              catch 
              {
                  _successfailview = "ErrorPage";
              }
             return View(_successfailview);
          }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult MPESA(string id)
         {

             string _viewtodisplay = "mpesaA";

             if (id != null)
             {
                 _viewtodisplay = "mpesaB";
                 ViewData["fromextaccount"] = id;
                 HttpContext.Session["mpesadebitaccount"] = id;
                 ViewData["description"] = "";
                 ViewData["extintamount"] = "";
                 ViewData["toextaccount"] = "";
             }
             return View(_viewtodisplay);
         }

         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BulkProcess()
         { 
         return View();
         }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult UnauthorisedBulkFT()
         { 
         return View();
         }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult failedBulkData()
          {
              return View();
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult successfulBulkData()
          {
              return View();
          }

        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult Importexcel(HttpPostedFileBase file, HttpPostedFileBase File2Load)
         {
          Boolean _savedData = false;
          string _viewToDisplay = "BulkProcess";
          string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
          string _fttype = "";
          HttpContext.Session["bulkmessageid"] = _MsgID.ToString();
          DataSet ds = new DataSet();
          if (Request.Files["File2Load"].ContentLength > 0)
          {
              string fileExtension =
                                   System.IO.Path.GetExtension(Request.Files["File2Load"].FileName);

              if (fileExtension == ".xls" || fileExtension == ".xlsx")
              {
                  string fileLocation = Server.MapPath("~/Content/") + Request.Files["File2Load"].FileName;
                  if (System.IO.File.Exists(fileLocation))
                  {

                      System.IO.File.Delete(fileLocation);
                  }
                  Request.Files["File2Load"].SaveAs(fileLocation);
                  string excelConnectionString = string.Empty;
                  excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                  fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                  //connection String for xls file format.
                  if (fileExtension == ".xls")
                  {
                      excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                      fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                  }
                  //connection String for xlsx file format.
                  else if (fileExtension == ".xlsx")
                  {
                      excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                      fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                  }
                  //Create Connection to Excel work book and add oledb namespace
                  OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                  excelConnection.Open();
                  DataTable dt = new DataTable();

                  dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                  if (dt == null)
                  {
                      return null;
                  }

                  String[] excelSheets = new String[dt.Rows.Count];
                  int t = 0;
                  //excel data saves in temp file here.
                  foreach (DataRow row in dt.Rows)
                  {
                      excelSheets[t] = row["TABLE_NAME"].ToString();
                      t++;
                  }
                  OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);


                  string query = string.Format("Select * from [{0}]", excelSheets[0]);
                  using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                  {
                      dataAdapter.Fill(ds);
                  }
              }
              if (fileExtension.ToString().ToLower().Equals(".xml"))
              {
                  string fileLocation = Server.MapPath("~/Content/") + Request.Files["FileUpload"].FileName;
                  if (System.IO.File.Exists(fileLocation))
                  {
                      System.IO.File.Delete(fileLocation);
                  }

                  Request.Files["FileUpload"].SaveAs(fileLocation);
                  XmlTextReader xmlreader = new XmlTextReader(fileLocation);
                  // DataSet ds = new DataSet();
                  ds.ReadXml(xmlreader);
                  xmlreader.Close();
              }

              for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
              {

                  if (ds.Tables[0].Rows[i][5].ToString() != "AFRICAKENX")
                  {
                      _fttype = "Internal";
                  }
                  else
                  {
                      _fttype = "External";
                  }

                  string query = "Insert into BulkUploadData(Name,Email,Mobile,ProcessBulkCode,customercode,Amount,ToAccount,BankCode,FTType,authorised,Failed) Values('" +
                  ds.Tables[0].Rows[i][0].ToString() + "','" + ds.Tables[0].Rows[i][1].ToString() +
                  "','" + ds.Tables[0].Rows[i][2].ToString() + "','" + _MsgID + "','100200'," + Convert.ToDouble(ds.Tables[0].Rows[i][3]) + ",'" + ds.Tables[0].Rows[i][4].ToString() + "','" + ds.Tables[0].Rows[i][5].ToString() + "','" + _fttype + "','0','0')";
                  _savedData=Blogic.RunNonQuery(query);
                  ///any actions here will be fine. 
                  if (_savedData)
                  {
                      _viewToDisplay = "BulkData";
                  }
       
              }
          }
          return View(_viewToDisplay);
      }
     
         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult MPESALINE(string id)
         {

             string _viewtodisplay = "mpesaA";

             if (id != null)
             {
                 _viewtodisplay = "mpesaB";

                 ViewData["fromextaccount"] = HttpContext.Session["mpesadebitaccount"].ToString();
                 ViewData["mobileoption"] =id.ToString();
                 if (id.ToUpper()=="OWN")
                 {
                     ViewData["toextaccount"] = "32794724971947";
                 }
                 else
                 {
                     ViewData["toextaccount"] = "";
                 }
                
             }
             return View(_viewtodisplay);
         }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult MPESALINE(FormCollection collection)
         {

             string sql = "";
             string bankname = "";
             string swiftcode = "";
             //string[] inRecord = collection["bankswiftcode"].Split(new Char[] { '-', '\t' });
             bool flag = false;
             List<string> errors = new List<string>();

             try
             {
                 Dictionary<string, string> data = new Dictionary<string, string>();
                 //bankname = inRecord[0].ToString();
                 //swiftcode = inRecord[1].ToString();
                 data["transamount"] = collection["extAmount"];
                 data["draccount"] = collection["extFromAccount"].ToString();
                 data["craccount"] = collection["extToAccount"].ToString();
                 data["narration"] = collection["extDescription"].ToString();
                 data["drcurrency"] = "KES";
                 data["crcurrency"] = "KES";
                 data["fttype"] = "MPESA";
                 data["customertype"] = "I";
                 data["customercode"] = "600349";
                 data["swiftcode"] = collection["mobileoption"].ToString();
                 data["bankname"] = collection["extToAccount"].ToString(); //mobile number being set
                 data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                 data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                 data["authorised"] = "0";
                 data["postedtocbs"] = "0";
                 data["postflag"] = "0";
                 sql = Logic.DMLogic.InsertString("tbFundsTransfer", data);
                 flag = Blogic.RunNonQuery(sql);
             }
             catch
             {
             }
             errors.Add("Transaction Saved Successfully");
             ViewData["ModelErrors"] = errors;
             return View("T24Response");
         }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult extFTDetails(string id)
          {

              string _viewtodisplay = "extFTA";

              if (id != null)
              {
                  _viewtodisplay = "extFTB";
                  ViewData["fromextaccount"] = id;
                  ViewData["description"] = "";
                  ViewData["extintamount"] = "";
                  ViewData["toextaccount"] = "";
              }
              return View(_viewtodisplay);
          }


        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult extFTDetails(FormCollection collection)
          {

              string sql = "";
              string bankname="";
              string swiftcode="";
              string[] inRecord = collection["bankswiftcode"].Split(new Char[] { '-', '\t' });
              bool flag = false;
              List<string> errors = new List<string>();

              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                   bankname = inRecord[0].ToString();
                   swiftcode = inRecord[1].ToString();
                  data["transamount"] = collection["extAmount"];
                  data["draccount"] = collection["extFromAccount"].ToString();
                  data["craccount"] = collection["extToAccount"].ToString();
                  data["narration"] = collection["extDescription"].ToString();
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "USD";
                  data["fttype"] = "EXTFT";
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["swiftcode"] = swiftcode.Trim();
                  data["bankname"] = bankname.Trim();
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbFundsTransfer", data);
                  flag = Blogic.RunNonQuery(sql);
                  if (flag)
                  {
                      _successfailview = "TransBookSuccess";
                  }
              }
              catch
              {
                  _successfailview = "ErrorPage";
              }
              return View(_successfailview);
          }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayDetails(string selectedaccount)
          {
              string _viewtodisplay = "BillPayA";
              if (selectedaccount != null)
              {
                  _viewtodisplay = "BillPayB";
                  HttpContext.Session["SelectedAccount"] = null;
                  HttpContext.Session["SelectedAccount"] = selectedaccount;
                  @ViewData["dstvdebitaccount"] = selectedaccount; ;
              }
              return View(_viewtodisplay);
          }


        [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayCriteria(string id, FormCollection collection)
          {
              string A = HttpContext.Session["SelectedAccount"].ToString();
              ViewData["DebitAccount"] = A;
              ViewData["CreditAccount"] = "";

              switch (id)
              {
                  case "DSTV":
                      string CreditAccount = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                      BillPayDSTV billDstvbill = new BillPayDSTV();
                       billDstvbill.bpDebitDTSV = A;
                       ViewData["CreditAccount"] = CreditAccount;
                      return View("BillPayDSTV");
                  case "KPLC":
                     string CreditAccountKPLC = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPayKPLC billkplc = new BillPayKPLC();
                     ViewData["DebitAccountkplc"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountkplc"] = CreditAccountKPLC;
                     return View("BillPayKPLC");
                  case "NAIROBI WATER":
                     string CreditAccountnrbwater = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPayNRBWATER billnrbwater = new BillPayNRBWATER();
                     ViewData["DebitAccountnrbwater"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountnrbwater"] = CreditAccountnrbwater;
                     return View("BillPayNRBWATER");

                  case "NCC PARKING":
                     string CreditAccountncc = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPayNCC billncc = new BillPayNCC();
                     ViewData["DebitAccountncc"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountncc"] = CreditAccountncc;
                     return View("BillPayNCC");

                  case "KRA VAT TAX":
                     string CreditAccountvat = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPayVAT billvat = new BillPayVAT();
                     ViewData["DebitAccountvat"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountvat"] = CreditAccountvat;
                     return View("BillPayVAT");

                  case "SAFARICOM-POSTPAID":
                     string CreditAccountsaf = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPaySAF billsaf = new BillPaySAF();
                     ViewData["DebitAccountsaf"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountsaf"] = CreditAccountsaf;
                     return View("BillPaySAF");

                  case "AIRTEL-POSTPAID":
                     string CreditAccountair = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                     BillPayAIR billair = new BillPayAIR();
                     ViewData["DebitAccountair"] = HttpContext.Session["SelectedAccount"].ToString();
                     ViewData["CreditAccountair"] = CreditAccountair;
                     return View("BillPayAIR");
                      default:
                      break;
              }             
             return View("BillPayDetails");
          }


        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayCriteria(string id,FormCollection collection,string accountnumber)
        {
                string sql = "";
                bool flag = false;
                List<string> errors = new List<string>();
                string A = HttpContext.Session["SelectedAccount"].ToString();
                ViewData["DebitAccount"] = A;
                ViewData["CreditAccount"] = "";

            switch (id)
            {
                case "DSTV":
                    string CreditAccount = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = '" + id + "'");
                    BillPayDSTV billDstvbill = new BillPayDSTV();
                    billDstvbill.bpDebitDTSV = A;
                    ViewData["CreditAccount"] = CreditAccount;
                    return View("BillPayDSTV");
                case "KPLC":
                //book KPLC entries Wilson   
              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["kplctransamount"];
                  data["draccount"] = collection["kplcdebitaccount"].ToString();
                  data["craccount"] = collection["kplccreditaccount"].ToString();
                  data["narration"] = "KPLC BILL PAYMENT";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "KPLC";
                  data["packagename"] = collection["kplcmetreno"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);

               if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);
       
                case "NAIROBI WATER":
              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["nrbwatertransamount"];
                  data["draccount"] = collection["nrbwaterdebitaccount"].ToString();
                  data["craccount"] = collection["nrbwatercreditaccount"].ToString();
                  data["narration"] = "NAIROBI WATER BILL";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "NRBWATER";
                  data["packagename"] = collection["nrbwatermetreno"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
               if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);


                case "NCC PARKING":
              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["ncctransamount"];
                  data["draccount"] = collection["nccdebitaccount"].ToString();
                  data["craccount"] = collection["ncccreditaccount"].ToString();
                  data["narration"] = "NCC PARKING BILL";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "NCC";
                  data["packagename"] = collection["ncccarregnumber"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
                  if (flag)
                  {
                      _successfailview = "TransBookSuccess";
                  }
              }
              catch
              {
                  _successfailview = "ErrorPage";
              }
              return View(_successfailview);
                
                case "KRA VAT TAX":
              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["kratransamount"];
                  data["draccount"] = collection["kradebitaccount"].ToString();
                  data["craccount"] = collection["kracreditaccount"].ToString();
                  data["narration"] = "KRA TAX PAYMENT";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "KRA";
                  data["packagename"] = collection["kravatno"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
               if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);
                case "SAFARICOM-POSTPAID":
         try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["saftransamount"];
                  data["draccount"] = collection["safdebitaccount"].ToString();
                  data["craccount"] = collection["safcreditaccount"].ToString();
                  data["narration"] = "SAF POSTPAID BILL";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "SAF-POSTPAID";
                  data["packagename"] = collection["safpostpaidaccountno"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);               
            if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);
                case "AIRTEL-POSTPAID":
         try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["airtransamount"];
                  data["draccount"] = collection["airdebitaccount"].ToString();
                  data["craccount"] = collection["aircreditaccount"].ToString();
                  data["narration"] = "AIRTEL POSTPAID BILL";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "AIRTEL-POSTPAID";
                  data["packagename"] = collection["airpostpaidaccountno"].ToString();
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
            if (flag)
                {
                    _successfailview = "TransBookSuccess";
                }
            }
            catch
            {
                _successfailview = "ErrorPage";
            }
            return View(_successfailview);
            }
            return View("BillPayDetails");
        }
        [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayAirtimePurchase(string id, FormCollection collection)
          {
              string A = HttpContext.Session["SelectedAccount"].ToString();
              ViewData["DebitAccount"] = A;
              ViewData["CreditAccount"] = "";
                            switch (id)
              {
                  case "SAFARICOM":
                      HttpContext.Session["mno"] = "SAFARICOM";
                      string CreditAccountsafcom = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [AirtimeVendors] WHERE MNO = '" + id + "'");
                      BILLPaySAFTOPUP billsaftopupbill = new BILLPaySAFTOPUP();
                      billsaftopupbill.bpDebitsaftopup = A;
                      ViewData["DebitAccountsafcom"] = A;
                      ViewData["CreditAccountsafcom"] = CreditAccountsafcom;
                      return View("BillPaySAFTOPUP");
                  case "AIRTEL":
                      HttpContext.Session["mno"] = "AIRTEL";
                      string CreditAccountair = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [AirtimeVendors] WHERE MNO = '" + id + "'");
                      BILLPayAIRTOPUP billairtopup = new BILLPayAIRTOPUP();
                      ViewData["DebitAccountairtel"] = HttpContext.Session["SelectedAccount"].ToString();
                      ViewData["CreditAccountairtel"] = CreditAccountair;
                      return View("BillPayAIRTOPUP");
                  default:
                      break;
              }
              return View("BillPayDetails");
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult DSTVPackages(string id)
          {
              string CreditAccount = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [BillCompany] WHERE Utility = 'DSTV'");
              string PayAmount = Blogic.RunStringReturnStringValue("SELECT Amount FROM [DSTVPackages] WHERE Package = '" + id + "'");
              ViewData["DebitAccount"] = HttpContext.Session["SelectedAccount"].ToString(); ;
              ViewData["CreditAccount"] = CreditAccount;
              ViewData["TransAmount"] = PayAmount;
              ViewData["dstvpack"] = id;
              BillPayDSTV billDstvbill = new BillPayDSTV();
              return View("BillPayDSTV");
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult DSTVPackages(FormCollection collection)
          {

              string sql = "";
              bool flag = false;
              List<string> errors = new List<string>();
              try
              {
                  //string a = collection["dstvdebitaccount"];
                  //string b = collection["bpdebitdstv"];
                  //string c = collection["TransAmount"];
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["dstvtransamount"];
                  data["draccount"] = collection["dstvdebitaccount"].ToString();
                  data["craccount"] = collection["dstvcreditaccount"].ToString();
                  data["narration"] = "DSTV BILL PAYMENT";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "DSTV";
                  data["packagename"] = collection["dstvpack"];
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
               if (flag)
                  {
                      _successfailview = "TransBookSuccess";
                  }
              }
              catch
              {
                  _successfailview = "ErrorPage";
              }
              return View(_successfailview);
           }

           [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult selectedoptionsafcom(string selecteditemstr)
          {
              string isownother = selecteditemstr.ToString();
              string id = HttpContext.Session["mno"].ToString();
              ViewData["DebitAccountsafcom"] = HttpContext.Session["SelectedAccount"].ToString(); ;
              ViewData["CreditAccountsafcom"] = "";
              string CreditAccountsafcom = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [AirtimeVendors] WHERE MNO = '" + id + "'");
              BILLPaySAFTOPUP billsaftopupbill = new BILLPaySAFTOPUP();
              ViewData["CreditAccountsafcom"] = CreditAccountsafcom;
              if (isownother=="own"){
                  ViewData["phoneNosaftopup"] = "0714923162";
              }
              else
              {
                  ViewData["phoneNosaftopup"] = "";
              }
              return View("BillPaySAFTOPUP");
           }

           [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult selectedoptionsafcom(FormCollection collection)
           {

              string sql = "";
              bool flag = false;
              List<string> errors = new List<string>();
              try
              {
                  //string a = collection["dstvdebitaccount"];
                  //string b = collection["bpdebitdstv"];
                  //string c = collection["TransAmount"];
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["saftopuptransamount"];
                  data["draccount"] = collection["saftopupdebitaccount"].ToString();
                  data["craccount"] = collection["saftopupcreditaccount"].ToString();
                  data["narration"] = "AIRTIME PURCHASE";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "SAF-PRE";
                  data["packagename"] = collection["saftopupphonenumber"];
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
                  if (flag)
                  {
                      _successfailview = "TransBookSuccess";
                  }
              }
              catch
              {
                  _successfailview = "ErrorPage";
              }
              return View(_successfailview);
           }
           

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult selectedoptionairtel(string selecteditemstr)
          {
              string isownother = selecteditemstr.ToString();
              string id = HttpContext.Session["mno"].ToString();
              ViewData["DebitAccountairtel"] = HttpContext.Session["SelectedAccount"].ToString(); ;
              ViewData["CreditAccountairtel"] = "";
              string CreditAccountairtel = Blogic.RunStringReturnStringValue("SELECT AccountNo FROM [AirtimeVendors] WHERE MNO = '" + id + "'");
              BILLPayAIRTOPUP billsaftopupbill = new BILLPayAIRTOPUP();
              ViewData["CreditAccountairtel"] = CreditAccountairtel;
              if (isownother == "own")
              {
                  ViewData["phoneNoairtopup"] = "0731923162";
              }
              else
              {
                  ViewData["phoneNoairtopup"] = "";
              }
              return View("BillPayAIRTOPUP");
          }

          [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult selectedoptionairtel(FormCollection collection)
          {
              string sql = "";
              bool flag = false;
              List<string> errors = new List<string>();
              try
              {
                  Dictionary<string, string> data = new Dictionary<string, string>();
                  data["transamount"] = collection["airtopuptransamount"];
                  data["draccount"] = collection["airtopupdebitaccount"].ToString();
                  data["craccount"] = collection["airtopupcreditaccount"].ToString();
                  data["narration"] = "AIRTIME PURCHASE";
                  data["drcurrency"] = "KES";
                  data["crcurrency"] = "KES";
                  data["billtype"] = "AIRTEL-PRE";
                  data["packagename"] = collection["airtopupphonenumber"];
                  data["customertype"] = "I";
                  data["customercode"] = "600349";
                  data["transdate"] = DateTime.Now.ToString("dd-MMM-yyyy");
                  data["transtime"] = DateTime.Now.ToString("HH:mm:ss");
                  data["authorised"] = "0";
                  data["postedtocbs"] = "0";
                  data["postflag"] = "0";
                  sql = Logic.DMLogic.InsertString("tbBillPayments", data);
                  flag = Blogic.RunNonQuery(sql);
                  if (flag)
                  {
                      _successfailview = "TransBookSuccess";
                  }
              }
              catch
              {
                  _successfailview = "ErrorPage";
              }
              return View(_successfailview);
          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult StopChequeDetails(string selectedaccount)
          {
              StopChequeData bpchequedata = new StopChequeData();
              StopChequeRequestB fstbpdata = new StopChequeRequestB();
              fstbpdata = bpchequedata.ProcessSelectUtility();
              fstbpdata.stopchqDetails = bpchequedata.ProcessbpQueryItem();
              if (selectedaccount != null)
              {
                  HttpContext.Session["Selectedchequeaccount"] = selectedaccount;
                  fstbpdata.stopchqDetails.bpFtFlag = "";
                  ViewData["chequeaccount"] = selectedaccount;
                  fstbpdata.stopchqDetails.bpSelectedAccount = selectedaccount;
              }
              return View(fstbpdata);

          }

          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult StopChequeReason(string id)
          {

              if (id != null)
              {
                  ViewData["cardaccount"] = HttpContext.Session["Selectedchequeaccount"];
                  ViewData["stopcardreason"] = id.ToString();
              }
              return View("StopCardDetail");
          }
 

         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ChequeBookDetails(string selectedaccount)
          {

              string _viewtodisplay = "ChequeBookRequestA";

              if (selectedaccount != null)
              {
                  _viewtodisplay = "ChequeBookRequestB";
                  ViewData["fromextaccount"] = selectedaccount;
                  HttpContext.Session["SelectedchqAccount"] = selectedaccount;
                  ViewData["chqaccount"] = selectedaccount;
              }
              return View(_viewtodisplay);
              //ChequeBookData bpchequedata = new ChequeBookData();
              //ChequeBookRequestB fstbpdata = new ChequeBookRequestB();
              //fstbpdata = bpchequedata.ProcessSelectUtility();
              //fstbpdata.chequeDetails = bpchequedata.ProcessbpQueryItem();
              //if (selectedaccount != null)
              //{
              //    HttpContext.Session["SelectedAccount"] = selectedaccount;
              //    fstbpdata.chequeDetails.bpFtFlag = "";
              //    fstbpdata.chequeDetails.bpSelectedAccount = selectedaccount;
              //}             
              //return View(fstbpdata);
            
          }


         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ATMDetails(string selectedaccount)
         {

             string _viewtodisplay = "ATMRequestA";

             if (selectedaccount != null)          
             {
                  _viewtodisplay = "ATMRequestB";
                  ViewData["atmaccount"] = selectedaccount;
                  HttpContext.Session["Selectedatmaccount"] = selectedaccount;
                  ViewData["atmaccount"] = selectedaccount;
             }
             return View(_viewtodisplay);

         }

         [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ATMDetails(FormCollection collection)
         {

             string Account = collection["requestaccount"];
             string atmRemarks=collection["remarks"];
             ATMRequestData bpchequedata = new ATMRequestData();
             //act on the data now....take whatever action you need and redirect the page to the dispaly page.
             ATMRequestB fstbpdata = new ATMRequestB();
             fstbpdata = bpchequedata.ProcessSelectUtility();
             fstbpdata.AtmDetails = bpchequedata.ProcessbpQueryItem();
             if (collection != null)
             {
                 //HttpContext.Session["SelectedAccount"] = collection;
                 //fstbpdata.AtmDetails.bpFtFlag = "";
                 //ViewData["atmaccount"] = collection;
                 //fstbpdata.AtmDetails.bpSelectedAccount = "";
             }
             return View(fstbpdata);

         }

         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult CardDetails(string selectedaccount)
         {
             CardRequestData bpchequedata = new CardRequestData();
             CardRequestB fstbpdata = new CardRequestB();
             fstbpdata = bpchequedata.ProcessSelectUtility();
             fstbpdata.cardDetails = bpchequedata.ProcessbpQueryItem();
             if (selectedaccount != null)
             {
                 HttpContext.Session["selectedcardaccount"] = selectedaccount;
                 fstbpdata.cardDetails.bpFtFlag = "";
                 ViewData["cardaccount"] = selectedaccount;
                 fstbpdata.cardDetails.bpSelectedAccount = selectedaccount;
             }
             return View(fstbpdata);
         }


         [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult CardDetailReason(string id)
         {

             if (id != null)
             {
                 ViewData["cardaccount"] = HttpContext.Session["selectedcardaccount"];
                 ViewData["stopcardreason"] = id.ToString();
             }
             return View("StopCardDetail");
         }

         [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult CardDetailReason(FormCollection collection)
         {
             string cardaccount = collection["cardaccount"];
             string stopcardreason=collection["stopcardreason"];
             return View("StopCardDetail");
         }

         [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ChequeBookDetailsPages(FormCollection collection)
         {

             string T24Response = "";
             string _viewtodisplay = "ForexExchange";
             try
             {
                 Dictionary<string, string> data = new Dictionary<string, string>();
                 //BRIDGE CONNECTION/RAW OFS
                 string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
                 string InOFS = "CHEQUE.ISSUE,/I/PROCESS,QASAURIA1/123456/GB0010001,PERS.5502055269,CHEQUE.STATUS:1:1=70";
                 T24Response = "";
                 T24Response = tcplogic.inFTTransaction("OWNFT", InOFS, _MsgID);

                 if (T24Response.Length != 0)
                 {
                     //Format the message before displaying.For now display the OFS as it is.
                     //string sql = "UPDATE tbFundsTransfer SET authorised=1,postedtocbs=1,postflag='" + FTFlag + "',responsefromcbs='" + T24Message.ToString() + "',referencefromcbs='" + FTReference + "' WHERE ID=" + UniqueID + "";
                     //Blogic.RunNonQuery(sql);
                     ViewData["t24response"] = "";
                     ViewData["t24response"] = T24Response.ToString();
                     _viewtodisplay = "ForexExchange";
                 }


             }
             catch 
             {
             }

             return View(_viewtodisplay);
         }
        

          [HttpGet]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult ChequeBookDetailsPages(string id)
          {
              //ChequeBookData bpchequedata = new ChequeBookData();
              //ChequeBookRequestB fstbpdata = new ChequeBookRequestB();
              //fstbpdata = bpchequedata.ProcessSelectUtility();
              //fstbpdata.chequeDetails = bpchequedata.ProcessbpQueryItem();
              if (id != null)
              {
                  ViewData["chqaccount"] = HttpContext.Session["SelectedchqAccount"].ToString();
                  ViewData["Pages"] = id;
               }
              return View("ChequeRequest");
         }


          [HttpGet]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayAirTime(string selectedaccount)
          {
              //BillPayDataAirtime bpdata = new BillPayDataAirtime();
              //BillPayAirTimeB fstairtimedata = new BillPayAirTimeB();
              //fstairtimedata = bpdata.ProcessSelectUtility();
              //fstairtimedata.bpairtimeDetails = bpdata.ProcessbpQueryItem();
              //if (selectedaccount != null)
              //{
              //    HttpContext.Session["SelectedAccount"] = selectedaccount;
              //    fstairtimedata.bpairtimeDetails.bpFtFlag = "";
              //    fstairtimedata.bpairtimeDetails.bpSelectedAccount = selectedaccount;
              //}
              //return View(fstairtimedata);
                         
              //BillPayData bpdata = new BillPayData();
              //BillPayB fstbpdata = new BillPayB();
              //fstbpdata = bpdata.ProcessSelectUtility();
              //fstbpdata.bpfsDetails = bpdata.ProcessbpQueryItem();
              string _viewtodisplay = "BillPayAirTimeA";
              if (selectedaccount != null)
              {
                  _viewtodisplay = "BillPayAirTimeB";
                  HttpContext.Session["SelectedAccount"] = null;
                  HttpContext.Session["SelectedAccount"] = selectedaccount;
                  @ViewData["airtimedebitaccount"] = selectedaccount; ;
              }
              return View(_viewtodisplay);
          }
         


        [HttpPost]
        [HttpGet]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult BillPayDSTVPackages(FormCollection collection)
          {
              List<string> errors = new List<string>();
              BillPayDSTV billDstv = new BillPayDSTV();
              //fstbpdata = bpdata.ProcessSelectUtility();
              //fstbpdata. = bpdata.ProcessbpQueryItem();
              errors.Add("Transaction Saved Successfully");
              ViewData["ModelErrors"] = errors;
              return View(billDstv);
          }
          [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisedRecordFT(string indata)
          {
              string _viewToDisplayData = "UnauthorisationFT";
              if (indata != null)
              {
                  int _Numericstring;
                  _viewToDisplayData = "AuthorisedRecordFT";
                  string[] inRecord = indata.Split(new Char[] { '-', '\t' });
                  string  uniqueID = inRecord[0];
                  bool _isNmeric = int.TryParse(uniqueID, out _Numericstring);
                  sql = "SELECT ID,draccount,craccount,drcurrency,transamount,narration,fttype FROM tbFundsTransfer WHERE id= '" + uniqueID + "'";                  
                  rd = Blogic.RunQueryReturnDataReader(sql);
                  using (rd)
                  {
                      if (rd != null && rd.HasRows)
                      { 
                          while (rd.Read())
                          {   //debit AC/Credit AC/Currency/Amount/Narration/fttype
                              ViewData["recordid"] = uniqueID;
                              ViewData["debitaccount"] = rd["draccount"];
                              ViewData["creditaccount"] = rd["craccount"];
                              ViewData["drcurrency"] = rd["drcurrency"];
                              ViewData["amount"] = rd["transamount"];
                              ViewData["narration"] = rd["narration"];
                              ViewData["fttype"] = rd["fttype"];
                              
                           }
                      }
                  }
              }
              else
              { 
                  //report the record selection criteria was not right.
              }

              return View(_viewToDisplayData);
          }

        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisedRecordFT(FormCollection collection)
          {
            //*all comments are by Wilson @Copyright Finsol
              string T24Response = "";
              string FTReference = "";
              string FTFlag = "";
              string MsgID = "";
              string T24Message = "";
              string _viewtodisplay = "AuthorisedRecordFT";
              try
              {
                  string UniqueID = collection["recordid"];
                  Dictionary<string, string> data = new Dictionary<string, string>();
  
                  data["id"] = collection["recordid"];
                  data["draccount"] = collection["authftdebitaccount"].ToString();
                  data["craccount"] = collection["authftcreditaccount"].ToString();
                  data["drcurrency"] = collection["authftdebitcurrency"].ToString();
                  data["transamount"] = collection["authfttransamount"];
                  data["narration"] = collection["authftnarration"];
                  data["ftcode"] = collection["authftftcode"];
                  //BRIDGE CONNECTION/RAW OFS
                  string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
                 string InOFS="FUNDS.TRANSFER,ISO.FT/I/PROCESS,QASAURIA1/123456/GB0010001,/,TRANSACTION.TYPE::=AC,DEBIT.ACCT.NO::=" + data["draccount"] + ",CREDIT.ACCT.NO::=" + data["craccount"] + ",DEBIT.AMOUNT::=" + data["transamount"] + ",DEBIT.CURRENCY::=" + data["drcurrency"] + ",PAYMENT.DETAILS:1:1=" + data["narration"].ToString();
                 T24Response = tcplogic.inFTTransaction(data["ftcode"].ToString(), InOFS, _MsgID);
                  string ErrorFlag=T24Response.Substring(0,5);
                  if (ErrorFlag != "90001")
                  {
                      //Format the message before displaying.For now display the OFS as it is.
                      string[] T24Record = T24Response.Split(new Char[] { '/', '\t' });
                      FTReference = T24Record[0].Replace("<1>", "").Replace("[", "").Replace("]", "");
                      MsgID = T24Record[1];
                      FTFlag = T24Record[2];
                      if (FTFlag == "-1")
                      {
                          //Failed
                          FTFlag = "0";
                      }
                      if (FTFlag == "-2")
                      {
                          //overrides
                          FTFlag = "2";
                      }

                      T24Message = T24Record[3].Replace("<1>", "").Replace("[", "").Replace("]", "");
                      if (MsgID == null)
                      {
                          MsgID = "NA";
                      }
                      string sql = "UPDATE tbFundsTransfer SET authorised=1,postedtocbs=1,postflag='" + FTFlag + "',responsefromcbs='" + T24Message.ToString() + "',referencefromcbs='" + FTReference + "' WHERE ID=" + UniqueID + "";
                      Blogic.RunNonQuery(sql);
                      ViewData["t24response"] = T24Response.ToString();
                      _viewtodisplay = "T24Response";
                  }
                  else
                  {
                      _viewtodisplay = "ErrorPageAuthorisation";
                  }
                  //BRIDGE CONNECTION/ISO MSG
                  //DIRECT CONNECTION TO TCP/JBOSS
                   //having all the data elements create the OFS for FT
                  //get the response from T24 and update database
                  //display the success reponse with all the above details either as data or ViewData
                  //send SMS or EMail alerts at this point as well for either success or Failure

              }
              catch
              {
                  _viewtodisplay = "ErrorPageAuthorisation";
              }
              return View(_viewtodisplay);
          }

        [AcceptVerbs(HttpVerbs.Get)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisedRecordBill(string indata)
        {
            string _viewToDisplayData = "UnauthorisationBills";
            if (indata != null)
            {
                int _Numericstring;
                _viewToDisplayData = "AuthorisedRecordBill";
                string[] inRecord = indata.Split(new Char[] { '-', '\t' });
                string uniqueID = inRecord[0];
                bool _isNmeric = int.TryParse(uniqueID, out _Numericstring);
                sql = "SELECT ID,draccount,craccount,drcurrency,transamount,narration,billtype FROM tbBillPayments WHERE id= '" + uniqueID + "'";
                rd = Blogic.RunQueryReturnDataReader(sql);
                using (rd)
                {
                    if (rd != null && rd.HasRows)
                    {
                        while (rd.Read())
                        {   //debit AC/Credit AC/Currency/Amount/Narration/fttype
                            ViewData["recordid"] = uniqueID;
                            ViewData["debitaccount"] = rd["draccount"];
                            ViewData["creditaccount"] = rd["craccount"];
                            ViewData["drcurrency"] = rd["drcurrency"];
                            ViewData["amount"] = rd["transamount"];
                            ViewData["narration"] = rd["narration"];
                            ViewData["billtype"] = rd["billtype"];

                        }
                    }
                }
            }
            else
            {
                //report the record selection criteria was not right.
            }

            return View(_viewToDisplayData);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [NoDirectAccessAttribute]
        public ActionResult AuthorisedRecordBill(FormCollection collection)
        {
            //*all comments are by Wilson @Copyright
            string T24Response = "";
            string FTReference = "";
            string FTFlag = "";
            string MsgID = "";
            string T24Message = "";
            string _viewtodisplay = "AuthorisedRecordBill";
            try
            {
                string UniqueID = collection["recordid"];
                Dictionary<string, string> data = new Dictionary<string, string>();

                data["id"] = collection["recordid"];
                data["draccount"] = collection["authbilldebitaccount"].ToString();
                data["craccount"] = collection["authbillcreditaccount"].ToString();
                data["drcurrency"] = collection["authbilldebitcurrency"].ToString();
                data["transamount"] = collection["authbilltransamount"];
                data["narration"] = collection["authbillnarration"];
                data["ftcode"] = collection["authbillcode"];
                //BRIDGE CONNECTION/RAW OFS
                string _MsgID = DateTime.Now.ToString("yyyyMMddHHmmssffffff");
                string InOFS = "FUNDS.TRANSFER,ISO.FT/I/PROCESS,QASAURIA1/123456/GB0010001,/,TRANSACTION.TYPE::=AC,DEBIT.ACCT.NO::=" + data["draccount"] + ",CREDIT.ACCT.NO::=" + data["craccount"] + ",DEBIT.AMOUNT::=" + data["transamount"] + ",DEBIT.CURRENCY::=" + data["drcurrency"] + ",PAYMENT.DETAILS:1:1=" + data["narration"].ToString();
                T24Response = tcplogic.inFTTransaction(data["ftcode"].ToString(), _MsgID + "" + InOFS, _MsgID);
                string ErrorFlag = T24Response.Substring(0, 5);
                if (ErrorFlag != "90001")
                {
                    string[] T24Record = T24Response.Split(new Char[] { '/', '\t' });
                    FTReference = T24Record[0].Replace("<1>", "").Replace("[", "").Replace("]", "");
                    MsgID = T24Record[1];
                    FTFlag = T24Record[2];
                    if (FTFlag == "-1")
                    {
                        //Failed
                        FTFlag = "0";
                    }
                    if (FTFlag == "-2")
                    {
                        //overrides
                        FTFlag = "2";
                    }

                    T24Message = T24Record[3].Replace("<1>", "").Replace("[", "").Replace("]", "");
                    if (MsgID == null)
                    {
                        MsgID = "NA";
                    }
                    string sql = "UPDATE tbBillPayments SET authorised=1,postedtocbs=1,postflag='" + FTFlag + "',responsefromcbs='" + T24Message.ToString() + "',referencefromcbs='" + FTReference + "' WHERE ID=" + UniqueID + "";
                    Blogic.RunNonQuery(sql);

                    //Format the message before displaying.For now display the OFS as it is.
                    ViewData["t24response"] = T24Response.ToString();
                    _viewtodisplay = "T24Response";
                }
                else
                {
                    _viewtodisplay = "ErrorPageAuthorisation";
                }
                //BRIDGE CONNECTION/ISO MSG
                //DIRECT CONNECTION TO TCP/JBOSS
                //having all the data elements create the OFS for FT
                //get the response from T24 and update database
                //display the success reponse with all the above details either as data or ViewData
                //send SMS or EMail alerts at this point as well for either success or Failure
            }
            catch
            {
                _viewtodisplay = "ErrorPageAuthorisation";
            }
            return View(_viewtodisplay);
        }
             

    }
}
