using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TestNAVBAR.Models
{
    public partial class AppliedSalaryAdvanceInfo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string SQL = "select * from LoanApplications a,Employers b WHERE a.LoanApproved='0' and a.LoanDisbursed='0' and a.acceptrejectflag='0' and a.loancode='L0003' and a.sentforreview='0' and a.Employerid=b.id";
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

            ReportDocument AppliedSalaryAdvance = new ReportDocument();
            string reportPath = Server.MapPath("~/aspnet_client/AppliedSalaryAdvanceData.rpt");
            AppliedSalaryAdvance.Load(reportPath);
            AppliedSalaryAdvance.SetDataSource(dt);
            AppliedSalaryAdvanceViewer.ReportSource = AppliedSalaryAdvance;
            AppliedSalaryAdvanceViewer.HasToggleGroupTreeButton = false;
            AppliedSalaryAdvanceViewer.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

        }
    }
}