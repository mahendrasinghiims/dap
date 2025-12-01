using Data_Access;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class BankCashStatusRpt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlsite, "SELECT SiteCode,SiteName  FROM tbl_Site", "SiteName", "SiteCode");
                ddlsite.Items.Insert(0, new ListItem("---Select---", "0"));
                // Load year dropdown
                for (int y = DateTime.Now.Year; y >= 2024; y--)
                {
                    ddlYear.Items.Add(new ListItem(y.ToString(), y.ToString()));
                }
                ddlYear.Items.Insert(0, new ListItem("--Select--", "0"));
                BindBankReconsileStatus();

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering controls
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindBankReconsileStatus();
        }
        void BindBankReconsileStatus()
        {
            string siteCode = ddlsite.SelectedValue == "0" ? "NULL" : $"'{ddlsite.SelectedValue}'";
            string status = ddlStatus.SelectedValue == "0" ? "NULL" : $"'{ddlStatus.SelectedValue}'";
            string year = ddlYear.SelectedValue == "0" ? "NULL" : ddlYear.SelectedValue;
            string month = ddlMonth.SelectedValue == "0" ? "NULL" : ddlMonth.SelectedValue;

            string sql = $@"
        EXEC usp_GetBankReconsileStatusFilter 
            {siteCode}, 
            {status}, 
            {year}, 
            {month}
    ";

            DataTable dt = Query.ShowResult.FetchDataTable(sql);

            grvBankreconsile.DataSource = dt.Rows.Count > 0 ? dt : null;
            grvBankreconsile.DataBind();
        }


        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=BankCashStatusReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    // Remove controls like buttons, links, etc.
                    grvBankreconsile.AllowPaging = false;
                    // Rebind data if needed (optional, for cases with paging)
                    // BindGridData();

                    grvBankreconsile.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
    }
}