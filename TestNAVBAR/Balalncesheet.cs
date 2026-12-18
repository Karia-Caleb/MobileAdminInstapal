using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TestNAVBAR.Models
{
    public partial class Balalncesheet : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string SQL =  "exec spTB";
            string sConstr = ConfigurationSettings.AppSettings["ApplicationServices"];
            // string sConstr = ConfigurationManager.ConnectionStrings["ApplicationServices"].ConnectionString;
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

            ReportDocument BSviewexr = new ReportDocument();
            string reportPath = Server.MapPath("~/aspnet_client/BalanceSheet.rpt");
            BSviewexr.Load(reportPath);
            // TBviewerx.SetDataSource(dt);
            BSviewer.ReportSource = BSviewexr;
            BSviewer.HasToggleGroupTreeButton = false;
            BSviewer.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

        }
    }
}