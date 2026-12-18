using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TestNAVBAR.Controllers
{
    public class MembershipController : Controller
    {
        //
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
        public ActionResult RegisterMember()
        {    

            return View();
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RegisterMember(FormCollection collection)
        {
            string sql = "";
            bool flag = false;
            List<string> errors = new List<string>();
            ViewData["firstname"] = collection["firstname"];

            string SaccoCode = "UTM";
            Random generator = new Random();
            String RandomPassword = generator.Next(0, 1000000).ToString("D6");
            string ClientUniqueNo = SaccoCode + "" + RandomPassword;
            //ViewData["clientuniqueno"] = collection["clientuniqueno"];
            ViewData["clientuniqueno"] = ClientUniqueNo.ToString().Trim();
           ViewData["middlename"] = collection["middlename"];
            ViewData["entrydate"] = collection["entrydate"];
            ViewData["lastname"] = collection["lastname"];
            ViewData["saccono"] = collection["saccono"];
            ViewData["idno"] = collection["idno"];
            ViewData["sex"] = collection["sex"];
            ViewData["address"] = collection["address"];
            ViewData["region"] = collection["region"];
            ViewData["city"] = collection["city"];
            ViewData["sector"] = collection["sector"];
            ViewData["telephone"] = collection["telephone"];
            ViewData["remaks"] = collection["remaks"];
            ViewData["physicallocation"] = collection["physicallocation"];
            ViewData["membershiptype"] = collection["membershiptype"];
            ViewData["employers"] = collection["employers"];
            ViewData["recruitingofficerstaff"] = collection["recruitingofficerstaff"];
            ViewData["dateofbirth"] = collection["dateofbirth"];
            ViewData["recruitingofficerother"] = collection["recruitingofficerother"];
            ViewData["occupation"] = collection["occupation"];
          

            if (collection["firstname"].ToString().Length == 0)
            {
                errors.Add("You must ADD the firstname.Its Mandatory");
            }
            if (collection["clientuniqueno"].ToString().Length == 0)
            {
                errors.Add("You must ADD the clientuniqueno.Its Mandatory");
            }
            if (collection["middlename"].ToString().Length == 0)
            {
                errors.Add("You must ADD the middlename.Its Mandatory");
            }
            if (collection["lastname"].ToString().Length == 0)
            {
                errors.Add("You must ADD the lastname.Its Mandatory");
            }
            string codeExists = Blogic.RunStringReturnStringValue("select * from Membership WHERE firstname = '" + collection["firstname"].ToString().Trim() + "'AND idno = '" + collection["idno"].ToString().Trim() + "'");

            if (codeExists != "" && codeExists != "0")
            {
                errors.Add("Please MAKE SURE the idno are unique for each member.This user member already exists.");
            }
            if (collection["saccono"].ToString().Length == 0)
            {
                errors.Add("You must ADD the saccono.Its Mandatory");
            }
            if (collection["idno"].ToString().Length == 0)
            {
                errors.Add("You must ADD the idno.Its Mandatory");
            }
            if (collection["address"].ToString().Length == 0)
            {
                errors.Add("You must ADD the address.Its Mandatory");
            }
            if (collection["region"].ToString().Length == 0)
            {
                errors.Add("You must ADD the region.Its Mandatory");
            }
            if (collection["sector"].ToString().Length == 0)
            {
                errors.Add("You must ADD the sector.Its Mandatory");
            }
            
            //Stationcode
            string stationCode = Blogic.RunStringReturnStringValue("select stationcode from Membership WHERE username = 'admin'"); ;

            if (errors.Count > 0)
            {
                _successfailview = "RegisterMember";
                ViewData["firstname"] = collection["firstname"];
                ViewData["clientuniqueno"] = collection["clientuniqueno"];
                ViewData["middlename"] = collection["middlename"];
                ViewData["entrydate"] = collection["entrydate"];
                ViewData["lastname"] = collection["lastname"];
                ViewData["saccono"] = collection["saccono"];
                ViewData["idno"] = collection["idno"];
                ViewData["address"] = collection["address"];
                ViewData["region"] = collection["region"];
                ViewData["sector"] = collection["sector"];
               
            }
            else
            {
                try
                {
                    DateTime getdate = DateTime.Now;
                    string dt = getdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    Dictionary<string, string> data = new Dictionary<string, string>();
                    string SelectedChurch = (string)HttpContext.Session["selectedChurch"];
                    data["firstname"] = collection["firstname"];
                    data["clientuniqueno"] = collection["clientuniqueno"];
                    data["middlename"] = collection["middlename"];
                    data["entrydate"] = collection["entrydate"];
                    data["lastname"] = collection["lastname"];
                    data["saccono"] = collection["saccono"];
                    data["idno"] = collection["idno"];
                    data["sex"] = collection["sex"];
                    data["address"] = collection["address"];
                    data["region"] = collection["region"];
                    data["city"] = collection["city"];
                    data["sector"] = collection["sector"];
                    data["telephone"] = collection["telephone"];
                    data["remaks"] = collection["remaks"];
                    data["physicallocation"] = collection["physicallocation"];
                    data["membershiptype"] = collection["membershiptype"];
                    data["employers"] = collection["employers"];
                    data["recruitingofficerstaff"] = collection["recruitingofficerstaff"];
                    data["dateofbirth"] = collection["dateofbirth"];
                    data["recruitingofficerother"] = collection["recruitingofficerother"];
                    data["occupation"] = collection["occupation"];
                    
                    //-----------------------------------------------------------
                    data["CreateBy"] = "ADMIN";
                    data["CreateDate"] = dt.ToString();
                    sql = Logic.DMLogic.InsertString("Membership", data);
                    flag = Blogic.RunNonQuery(sql);
                    if (flag)
                    {
                        _successfailview = "ChurchRegistrationSuccess";
                    }
                }
                catch
                {
                    _successfailview = "ErrorPage";
                }
            }
            ViewData["ModelErrors"] = errors;
            return View(_successfailview);
        }

    }
}