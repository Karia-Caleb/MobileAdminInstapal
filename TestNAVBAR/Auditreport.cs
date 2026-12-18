
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TestNAVBAR.Models
{
    public partial class Auditreport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            string reportpathx = "";
            reportpathx = System.Configuration.ConfigurationManager.AppSettings["reportpath"];

            ReportDocument cryRpt = new ReportDocument();
            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;


            string absolutepath = reportpathx + "audittrail.rpt";

            string reportPath = Server.MapPath(absolutepath);
            cryRpt.Load(reportPath);


            string ServerName = "";
            string DatabaseName = "";
            string UserID = "";
            string password = "";

            ServerName = System.Configuration.ConfigurationManager.AppSettings["ServerName"];
            DatabaseName = System.Configuration.ConfigurationManager.AppSettings["DatabaseName"];
            UserID = System.Configuration.ConfigurationManager.AppSettings["UserID"];
            password = System.Configuration.ConfigurationManager.AppSettings["password"];



            crConnectionInfo.ServerName = ServerName;
            crConnectionInfo.DatabaseName = DatabaseName;
            crConnectionInfo.UserID = UserID;
            crConnectionInfo.Password = password;

            CrTables = cryRpt.Database.Tables;
            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            {
                crtableLogoninfo = CrTable.LogOnInfo;
                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                CrTable.ApplyLogOnInfo(crtableLogoninfo);

            }


            vwaudit.DisplayToolbar = true;


            vwaudit.ReportSource = cryRpt;
            vwaudit.Zoom(75);



            vwaudit.HasRefreshButton = true;
            vwaudit.HasPageNavigationButtons = true;


            vwaudit.RefreshReport();

        }
    }
}
//using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.Shared;
//using System;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;

//namespace TestNAVBAR.Models
//{
//    public partial class Auditreport : System.Web.UI.Page
//    {C:\evans\latestSources\SALVONADMIN2907\SALVONADMIN\TestNAVBAR\Auditreport.cs
//        protected void Page_Load(object sender, EventArgs e)
//        {


//            string reportpathx = "";
//            reportpathx = System.Configuration.ConfigurationManager.AppSettings["reportpath"];

//            ReportDocument cryRpt = new ReportDocument();
//            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
//            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
//            ConnectionInfo crConnectionInfo = new ConnectionInfo();
//            Tables CrTables;


//            string absolutepath = reportpathx + "audittrail.rpt";

//            string reportPath = Server.MapPath(absolutepath);
//            cryRpt.Load(reportPath);


//            string ServerName = "";
//            string DatabaseName = "";
//            string UserID = "";
//            string password = "";

//            ServerName = System.Configuration.ConfigurationManager.AppSettings["ServerName"];
//            DatabaseName = System.Configuration.ConfigurationManager.AppSettings["DatabaseName"];
//            UserID = System.Configuration.ConfigurationManager.AppSettings["UserID"];
//            password = System.Configuration.ConfigurationManager.AppSettings["password"];



//            crConnectionInfo.ServerName = ServerName;
//            crConnectionInfo.DatabaseName = DatabaseName;
//            crConnectionInfo.UserID = UserID;
//            crConnectionInfo.Password = password;

//            CrTables = cryRpt.Database.Tables;
//            foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
//            {
//                crtableLogoninfo = CrTable.LogOnInfo;
//                crtableLogoninfo.ConnectionInfo = crConnectionInfo;
//                CrTable.ApplyLogOnInfo(crtableLogoninfo);

//            }


//            vwaudit.DisplayToolbar = true;  


//            vwaudit.ReportSource = cryRpt;
//            vwaudit.Zoom(75);



//            vwaudit.HasRefreshButton = true;
//            vwaudit.HasPageNavigationButtons = true;   


//            vwaudit.RefreshReport();  

//        }
//    }
//}