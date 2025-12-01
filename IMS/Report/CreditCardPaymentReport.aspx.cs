using IMSCommon;
using IMSCommon.Interfaces;
using IMSDataProvider;
using System;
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
    public partial class CreditCardPaymentReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                //ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCreditCardAccount, "SELECT [BankId],[BankName] FROM [tbl_creditcardbank] ORDER BY [BankName]", "BankName", "BankId");
                ddlCreditCardAccount.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlCreditCard, "SELECT Particular,CrCardNo FROM [CreditCardMaster] ", "Particular", "CrCardNo");
                ddlCreditCard.Items.Insert(0, new ListItem("---Select---", "0"));

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering controls
        }
        private void BindGridview()
        {
            DataTable dtPayment = new DataTable();
            dtPayment = Query.ShowResult.FetchDataTable("EXEC usp_getcreditcardPaymentlist'" + ddlCreditCard.SelectedValue + "','"+ddlCreditCardAccount.SelectedValue+"'");
            if (dtPayment.Rows.Count > 0)
            {
                gvcreditcard.DataSource = dtPayment;
                gvcreditcard.DataBind();
            }
            else
            {
                gvcreditcard.DataSource = null;
                gvcreditcard.DataBind();
            }
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindGridview();
        }
        //private void bindSite(string selectedVal)
        //{
        //    Query.FillDDNon(ddlSite, "EXEC usp_GetSiteBySiteID '" + selectedVal + "'", "SiteName", "SiteCode");
        //}
        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    // Remove controls like buttons, links, etc.
                    gvcreditcard.AllowPaging = false;

                    gvcreditcard.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
    }
}