using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.IO;

namespace Logic
{
    public class Clstest
    {
        public string start()
        {
            DataTable dt = new DataTable();
            string SQL = "select * from Temp_TBLeders ";
            string sConstr = ConfigurationSettings.AppSettings["ApplicationServices"];
            //string sConstr = ConfigurationManager.ConnectionStrings["ApplicationServices"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(sConstr))
            {
                using (SqlCommand comm = new SqlCommand(SQL, conn))
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(comm))
                    {
                        dt = new DataTable("tbl");
                        da.Fill(dt);
                    }
                }
            }





            



            string reportpathx = "";
            reportpathx = System.Configuration.ConfigurationSettings.AppSettings["reportpathx"];
            ReportDocument cryRpt = new ReportDocument();
            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;
            string absolutepath = reportpathx + "schedules.rpt";
            string reportPath = absolutepath;
            cryRpt.Load(reportPath);

            string ServerName = "";
            string DatabaseName = "";
            string UserID = "";
            string password = "";

            ServerName = System.Configuration.ConfigurationSettings.AppSettings["ServerName"];
            DatabaseName = System.Configuration.ConfigurationSettings.AppSettings["DatabaseName"];
            UserID = System.Configuration.ConfigurationSettings.AppSettings["UserID"];
            password = System.Configuration.ConfigurationSettings.AppSettings["password"];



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

            ExportOptions objExOpt;
            //string sourceFileName = @"c:\crystalreport\Statement66884_11511485601.pdf";
            //string destinationFileName= = @"c:\crystalreport\Statement66884_11511485601.pdf";
            string destinationFileName = @"c:\crystalreport\" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".pdf";


            string directoryPath = Path.GetDirectoryName(destinationFileName);

            // If directory doesn't exist create one
            //if (!Directory.Exists(directoryPath))
            //{
            //    DirectoryInfo di = Directory.CreateDirectory(directoryPath);
            //}

            //File.Copy(sourceFileName, destinationFileName);

            // Get the report document
            ReportDocument repDoc = cryRpt;
            repDoc.Refresh();
            repDoc.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
            repDoc.ExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
            DiskFileDestinationOptions objDiskOpt = new DiskFileDestinationOptions();
            objDiskOpt.DiskFileName = destinationFileName;
            repDoc.ExportOptions.DestinationOptions = objDiskOpt;
            repDoc.Export();

            string attachmentFilename = destinationFileName;



            SmtpClient client = new SmtpClient();
            client.Port = 587;
            client.Host = "smtp.gmail.com";
            client.EnableSsl = true;
            client.Timeout = 10000;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("rono.sinei@gmail.com", "untouched11");

            MailMessage mm = new MailMessage("donotreply@domain.com", "dan@instapalafrica.com", "Re:INSTAPAL Schedule Statement","Attached find your instapal statement");
            if (attachmentFilename != null)
                mm.Attachments.Add(new Attachment(attachmentFilename));
            mm.BodyEncoding = UTF8Encoding.UTF8;
            mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

            client.Send(mm);
            return "1";
        



            ////Application.Run(new Form1());
            
        }

    }
}