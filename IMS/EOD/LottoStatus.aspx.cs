using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;

namespace IMS.EOD
{
    public partial class LottoStatus : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        string siteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    BindLottoSalesGrid();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(txtEndDate.Text))
            {
                DateTime firstDayOfMonth = Convert.ToDateTime(txtStartDate.Text);
                DateTime lastDayOfMonth = Convert.ToDateTime(txtEndDate.Text);
                siteId = Session["SId"].ToString();
                List<SalesDocVoucherModel> tobaccoResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, siteId, ItemCategoryEnum.Lotto);
                gvStatus.DataSource = tobaccoResult;
                gvStatus.DataBind();
            }
        }
        private void BindLottoSalesGrid()
        {
            DateTime date = DateTime.Now.Date;
            var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            txtEndDate.Text = lastDayOfMonth.ToString("dd-MMM-yyyy");
            txtStartDate.Text = firstDayOfMonth.ToString("dd-MMM-yyyy");
            siteId = Session["SId"].ToString();
            List<SalesDocVoucherModel> tobaccoResult = new CommonProvider().GetSalesCountOnDashboard(firstDayOfMonth, lastDayOfMonth, siteId, ItemCategoryEnum.Lotto);
            gvStatus.DataSource = tobaccoResult;
            gvStatus.DataBind();
        }
    }
}