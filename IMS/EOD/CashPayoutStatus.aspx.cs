using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using IMSCommon;
using IMSDataProvider;

namespace IMS.EOD
{
    public partial class CashPayoutStatus : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        private static string _siteId = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                //sql = "SELECT [TransactionDocId],Convert(varchar,[TransactionDocDate],106) AS [TransactionDocDate],[SaleType],[InitiateBy],CASE WHEN [Status]='0' THEN 'Pending At DEO' WHEN [Status]='2' THEN 'Pending At Audit' WHEN [Status]='3' THEN 'Pending At Management' ELSE '--' END AS [Status],[dbo].[udf_Site]([SiteId]) AS [SiteNm] FROM [tbl_EODCashOut] WHERE [Status]<>'7' ";
                //if (sql != "")
                //{
                //    DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                //    if (ds.Tables[0].Rows.Count > 0)
                //    {
                //        gvStatus.DataSource = ds.Tables[0];
                //        gvStatus.DataBind();
                //    }
                //    ds.Dispose();
                //}
                if (Session["mRoleID"] != null)
                { BindCashPayoutGrid(); }
                else { Response.Redirect("../default.aspx"); }
            }
        }

        public void BindCashPayoutGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            _siteId = Session["SId"].ToString();
            List<CashPayoutModel> result = new CashPayOutProvider().GetCashPayoutDetailsForCashpayoutStatus(firstDayOfMonth, lastDayOfMonth, _siteId);
            gvStatus.DataSource = result;
            gvStatus.DataBind();
        }
    }
}