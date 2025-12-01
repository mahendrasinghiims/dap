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
    public partial class CreditCardStatusRpt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlCreditCard, "SELECT CrCardNo,Particular  FROM CreditCardMaster", "Particular", "CrCardNo");
                ddlCreditCard.Items.Insert(0, new ListItem("---Select---", "0"));

                for (int y = DateTime.Now.Year; y >= 2024; y--)
                {
                    ddlYear.Items.Add(new ListItem(y.ToString(), y.ToString()));
                }
                BindCreditCardStatus();

            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering controls
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            BindCreditCardStatus();
        }
        void BindCreditCardStatus()
        {
            string particular = ddlCreditCard.SelectedValue == "0" ? "NULL" : $"'{ddlCreditCard.SelectedValue}'";
            string year = ddlYear.SelectedValue == "0" ? "NULL" : ddlYear.SelectedValue;
            string month = ddlMonth.SelectedValue == "0" ? "NULL" : ddlMonth.SelectedValue;
            string status = ddlStatus.SelectedValue == "0" ? "NULL" : $"'{ddlStatus.SelectedValue}'";

            string sql = $@"
        EXEC usp_GetCreditCardReconcileStatusFilter 
            {particular},
            {year},
            {month},
            {status}
    ";

            DataTable dt = Query.ShowResult.FetchDataTable(sql);

            gvCreditCardStatus.DataSource = dt.Rows.Count > 0 ? dt : null;
            gvCreditCardStatus.DataBind();
        }

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=CreditCardStatusReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    // Remove controls like buttons, links, etc.
                    gvCreditCardStatus.AllowPaging = false;
                    // Rebind data if needed (optional, for cases with paging)
                    // BindGridData();

                    gvCreditCardStatus.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
    }
}