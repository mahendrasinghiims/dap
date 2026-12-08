using Data_Access;
using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class CreditCardVoucherReport : System.Web.UI.Page
    {
        private decimal totalAmount;
        private decimal totalGst;
        private decimal totalPst;
        private decimal totalTips;
        private decimal totalNet;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null && Session["EId"] == null)
            {
                Response.Redirect("../default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                //Query.FillDDNon(ddlCreditCard, "SELECT Particular, CrCardNo FROM [CreditCardMaster] ORDER BY Particular", "Particular", "CrCardNo");
                if (Session["mobileuser"] != null)
                {
                    Query.FillDDNon(ddlCreditCard, "SELECT Particular,CM.CrCardNo FROM [CreditCardMaster] CM INNER JOIN tbl_UserCreditCardMappin SRM ON CM.CrCardNo=SRM.CrCardNo WHERE SRM.UserId = '" + Session["UserId"] + "' ", "Particular", "CrCardNo");
                }
                else { Query.FillDDNon(ddlCreditCard, "SELECT Particular, CrCardNo FROM [CreditCardMaster] ORDER BY Particular", "Particular", "CrCardNo"); }
                ddlCreditCard.Items.Insert(0, new ListItem("---All---", "0"));
                string card = Request.QueryString["card"];
                if (!string.IsNullOrEmpty(card) && ddlCreditCard.Items.FindByValue(card) != null)
                    ddlCreditCard.SelectedValue = card;
                BindGridview();
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
        }

        private static string SqlText(string value)
        {
            return (value ?? "").Replace("'", "''");
        }

        private void BindGridview()
        {
            totalAmount = 0;
            totalGst = 0;
            totalPst = 0;
            totalTips = 0;
            totalNet = 0;

            string query = @"SELECT CE.[SNo], CE.[VoucherNo], CONVERT(VARCHAR(20), CE.[VoucherDate], 23) AS [VoucherDate],
                [dbo].[udf_Site](CE.[SiteId]) AS [SiteId],
                CONVERT(VARCHAR(20), CE.[TransDate], 23) AS [TransDate],
                CM.Particular AS [CrCardNm], CE.[CrCardNo],
                [dbo].[udf_LocalVendor](CE.[Vendor]) AS [Vendor], CE.[VendorDocNo],
                CE.[TransAmt], CE.[GST], CE.[PST], CE.[Tips], CE.[NetAmt], CE.[Particular]
                FROM CreditCardExp CE
                INNER JOIN CreditCardMaster CM ON CE.CrCardNo = CM.CrCardNo
                WHERE 1 = 1";

            if (ddlCreditCard.SelectedIndex > 0)
                query += " AND CE.CrCardNo = '" + SqlText(ddlCreditCard.SelectedValue) + "'";
            if (!string.IsNullOrEmpty(txtFromDate.Text))
                query += " AND CONVERT(DATE, CE.[TransDate]) >= '" + SqlText(txtFromDate.Text) + "'";
            if (!string.IsNullOrEmpty(txtToDate.Text))
                query += " AND CONVERT(DATE, CE.[TransDate]) <= '" + SqlText(txtToDate.Text) + "'";
            if (!string.IsNullOrEmpty(txtFilterAmount.Text))
                query += " AND CONVERT(VARCHAR, CE.[TransAmt]) LIKE '%" + SqlText(txtFilterAmount.Text) + "%'";
            if (!string.IsNullOrEmpty(txtFilterTotalAmount.Text))
                query += " AND CONVERT(VARCHAR, CE.[NetAmt]) LIKE '%" + SqlText(txtFilterTotalAmount.Text) + "%'";

            query += " ORDER BY CE.TransDate DESC";

            DataTable dtCard = Query.ShowResult.FetchDataTable(query);
            if (dtCard == null)
                dtCard = new DataTable();
            totalAmount = SumColumn(dtCard, "TransAmt");
            totalGst = SumColumn(dtCard, "GST");
            totalPst = SumColumn(dtCard, "PST");
            totalTips = SumColumn(dtCard, "Tips");
            totalNet = SumColumn(dtCard, "NetAmt");
            gvCrCard.DataSource = dtCard;
            gvCrCard.DataBind();
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            gvCrCard.PageIndex = 0;
            BindGridview();
        }

        protected void gvCrCard_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCrCard.PageIndex = e.NewPageIndex;
            BindGridview();
        }

        protected void gvCrCard_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                SetFooter(e.Row, "lblTotalAmt", totalAmount);
                SetFooter(e.Row, "lblTotalGst", totalGst);
                SetFooter(e.Row, "lblTotalPst", totalPst);
                SetFooter(e.Row, "lblTotalTip", totalTips);
                SetFooter(e.Row, "lblTotalNet", totalNet);
            }
        }

        private static decimal SumColumn(DataTable table, string columnName)
        {
            decimal sum = 0;
            if (table == null || !table.Columns.Contains(columnName))
                return sum;
            foreach (DataRow row in table.Rows)
            {
                decimal amount;
                if (decimal.TryParse(Convert.ToString(row[columnName]), out amount))
                    sum += amount;
            }
            return sum;
        }

        private static void SetFooter(GridViewRow row, string labelId, decimal amount)
        {
            Label label = row.FindControl(labelId) as Label;
            if (label != null)
                label.Text = amount.ToString("0.00");
        }

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            gvCrCard.AllowPaging = false;
            gvCrCard.PageIndex = 0;
            BindGridview();
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=CreditCardVoucherReport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                {
                    gvCrCard.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }
    }
}
