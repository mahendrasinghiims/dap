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
    public partial class Invoice : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlCompany, "SELECT PayrollCompanyId,PayrollCompanyName  FROM tbl_PayrollCompany", "PayrollCompanyName", "PayrollCompanyId");
                ddlCompany.Items.Insert(0, new ListItem("---Select---", "0"));
                txtDate.Text = System.DateTime.Now.ToString();
                txtToDate.Text = System.DateTime.Now.ToString();
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                    Query.FillDDNon(ddlVendor, "SELECT distinct tbl_vendor.VendorID,VendorName FROM tbl_Invoice INNER JOIN tbl_vendor ON tbl_Invoice.VendorId=tbl_vendor.VendorID WHERE tbl_Invoice.Siteid='" + ddlSite.SelectedValue + "' ORDER BY tbl_vendor.[VendorName]", "VendorName", "VendorId");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else
                {
                    Query.FillDDNon(ddlVendor, "SELECT distinct tbl_vendor.VendorID,VendorName FROM tbl_Invoice INNER JOIN tbl_vendor ON tbl_Invoice.VendorId=tbl_vendor.VendorID ORDER BY [VendorName]", "VendorName", "VendorId");
                    ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                if (Session["mRoleID"] != null && Session["mRoleID"].ToString() == "2")
                {
                    company.Visible = false;
                    bindSite(Session["SId"].ToString());
                }
                else
                {
                    company.Visible = true;
                }
            }
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for rendering controls
        }
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedValue != null && txtDate.Text.Trim() != "" && txtToDate.Text.Trim() != "")
            {
                lblSite.Text = ddlSite.SelectedItem.Text + "(" + txtDate.Text + " to " + txtToDate.Text + ")";
                DataTable dt = new DataTable();
                string CS = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {
                    //SqlCommand cmd = new SqlCommand("spGetAllEmployee", con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    StringBuilder strBuilder = new StringBuilder();
                    //string gstStatusCol = ", CASE WHEN EXISTS (SELECT 1 FROM dbo.tbl_GSTCollectedPaidInvoice g WHERE g.InvoiceID = t1.InvoiceID) THEN 'GST Paid' ELSE 'Pending' END AS GstPaidStatus";
                    //if (ddlVendor.SelectedIndex > 0)
                    //{
                    //    strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate],convert(varchar(15),[ReceiptDate], 106) AS[ReceiptDate],[ReceiptNo],[dbo].[udf_VendorById](t1.[VendorID]) AS[VendorID],[InvoiceAmount],[InvoiceGSTAmount],InvoicePSTAmount,[InvoiceTotalAmount],[InvoiceID],t2.MOPID,t3.ModeOfPaymentName, t1.InvoiceFileName, e.SaleLink" + gstStatusCol + " FROM[tbl_Invoice] t1 Join tbl_Vendor t2 on t2.VendorID = t1.VendorID JOIN ModeOfPayment t3 on t3.ModeOfPaymentID = t2.MOPID INNER JOIN tbl_EODFile e on e.PhysicalName=t1.InvoiceFileName and e.siteid=t1.siteid and e.InitDate=t1.InvoiceDate WHERE SaleType='Purchase/Invoice' AND [InvoiceDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND t1.[VendorID]='" + ddlVendor.SelectedValue + "' AND t1.SiteId='" + ddlSite.SelectedValue + "' ORDER BY [InvoiceDate],[InvoiceNo]");
                    //}
                    //else
                    //{
                    //    strBuilder.Append("SELECT [InvoiceNo],convert(varchar(15),[InvoiceDate],106) AS [InvoiceDate],convert(varchar(15),[ReceiptDate], 106) AS[ReceiptDate],[ReceiptNo],[dbo].[udf_VendorById](t1.[VendorID]) AS[VendorID],[InvoiceAmount],[InvoiceGSTAmount],InvoicePSTAmount,[InvoiceTotalAmount],[InvoiceID],t2.MOPID,t3.ModeOfPaymentName, t1.InvoiceFileName, e.SaleLink" + gstStatusCol + " FROM[tbl_Invoice] t1 Join tbl_Vendor t2 on t2.VendorID = t1.VendorID JOIN ModeOfPayment t3 on t3.ModeOfPaymentID = t2.MOPID INNER JOIN tbl_EODFile e on e.PhysicalName=t1.InvoiceFileName and e.siteid=t1.siteid and e.InitDate=t1.InvoiceDate WHERE SaleType='Purchase/Invoice' AND [InvoiceDate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND t1.SiteId='" + ddlSite.SelectedValue + "' ORDER BY [InvoiceDate],[InvoiceNo]");
                    //}
                    string InvoiceType = "";
                    if (chkinvoice.Items.Cast<ListItem>().All(item => item.Selected))
                    {
                        InvoiceType = "All";
                    }
                    else
                    {
                        InvoiceType = chkinvoice.SelectedValue;
                    }
                    strBuilder.Append("EXEC usp_GetInvoiceReport '" + Convert.ToDateTime(txtDate.Text) + "','" + Convert.ToDateTime(txtToDate.Text) + "','" + ddlSite.SelectedValue + "','" + ddlVendor.SelectedValue + "','" + Convert.ToInt32(chkCash.Checked) + "','" + InvoiceType + "'");
                    //strBuilder.Append("SELECT convert(varchar(15),[SaleDocDate],106) AS [SaleDocDate],[Bank],[Particular],[ActualBankDropAmount],[BankDropID] FROM [tbl_EODBankDrop] WHERE [SaleDocDate] BETWEEN '" + _employeeId[1].ToString() + "' AND '" + _employeeId[2].ToString() + "'");
                    string sqlQuery = strBuilder.ToString();
                    using (SqlCommand command = new SqlCommand(sqlQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(dt);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                            Label lblgvInvAmtF = (Label)GridView1.FooterRow.FindControl("lblgvInvAmtF");
                            Label lblgvGSTAmtF = (Label)GridView1.FooterRow.FindControl("lblgvGSTAmtF");
                            Label lblgvTotAmtF = (Label)GridView1.FooterRow.FindControl("lblgvTotAmtF");
                            Label lblgvPSTAmtF = (Label)GridView1.FooterRow.FindControl("lblgvPSTAmtF");
                            Label lblTotcashAmt = (Label)GridView1.FooterRow.FindControl("lblTotcashAmt");
                            double invAmt = 0.00, invGST = 0.00, invTot = 0.00, invPST = 0.00, invcashamt = 0.00;
                            bool bothInvoiceTypes = string.Equals(InvoiceType, "All", StringComparison.OrdinalIgnoreCase);
                            foreach (GridViewRow rw in GridView1.Rows)
                            {
                                if (rw.RowType != DataControlRowType.DataRow)
                                    continue;

                                Label lblgvInvAmt = (Label)rw.FindControl("lblgvInvAmt");
                                Label lblgvGSTAmt = (Label)rw.FindControl("lblgvGSTAmt");
                                Label lblgvPSTAmt = (Label)rw.FindControl("lblgvPSTAmt");
                                Label lblgvTotAmt = (Label)rw.FindControl("lblgvTotAmt");
                                Label lblcashAmt = (Label)rw.FindControl("lblcashAmt");

                                lblgvInvAmt.Text = string.IsNullOrWhiteSpace(lblgvInvAmt.Text) ? "0.00" : lblgvInvAmt.Text.Trim();
                                lblgvGSTAmt.Text = string.IsNullOrWhiteSpace(lblgvGSTAmt.Text) ? "0.00" : lblgvGSTAmt.Text.Trim();
                                lblgvTotAmt.Text = string.IsNullOrWhiteSpace(lblgvTotAmt.Text) ? "0.00" : lblgvTotAmt.Text.Trim();
                                lblgvPSTAmt.Text = string.IsNullOrWhiteSpace(lblgvPSTAmt.Text) ? "0.00" : lblgvPSTAmt.Text.Trim();
                                lblcashAmt.Text = string.IsNullOrWhiteSpace(lblcashAmt.Text) ? "0.00" : lblcashAmt.Text.Trim();

                                string invType = rw.Cells.Count > 15 ? HttpUtility.HtmlDecode(rw.Cells[15].Text).Trim() : "";
                                bool isCredit = string.Equals(invType, "Credit", StringComparison.OrdinalIgnoreCase);
                                if (isCredit)
                                {
                                    rw.CssClass = "credit-invoice-row";
                                    rw.BackColor = System.Drawing.ColorTranslator.FromHtml("#ff9999");
                                    foreach (TableCell cell in rw.Cells)
                                        cell.BackColor = System.Drawing.ColorTranslator.FromHtml("#ff9999");
                                }

                                if (isCredit && bothInvoiceTypes)
                                    continue;

                                invAmt += Convert.ToDouble(lblgvInvAmt.Text);
                                invGST += Convert.ToDouble(lblgvGSTAmt.Text);
                                invTot += Convert.ToDouble(lblgvTotAmt.Text);
                                invPST += Convert.ToDouble(lblgvPSTAmt.Text);
                                invcashamt += Convert.ToDouble(lblcashAmt.Text);
                            }
                            lblgvInvAmtF.Text = invAmt.ToString("0.00");
                            lblgvGSTAmtF.Text = invGST.ToString("0.00");
                            lblgvPSTAmtF.Text = invPST.ToString("0.00");
                            lblgvTotAmtF.Text = invTot.ToString("0.00");
                            lblTotcashAmt.Text = invcashamt.ToString("0.00");
                        }
                        else
                        {
                            GridView1.DataSource = GridView1.EmptyDataText;
                            GridView1.DataBind();
                        }
                    }

                    sqlQuery = "SELECT convert(varchar(15),[initdate],106) initdate,PhysicalName,SaleLink FROM tbl_EODFile E WHERE E.Saletype = 'Purchase/Invoice' AND NOT EXISTS (SELECT 1 FROM tbl_Invoice I WHERE CONVERT(VARCHAR(100), E.EODFileID) = I.EODFileID) and [initdate] BETWEEN '" + txtDate.Text + "' AND '" + txtToDate.Text + "' AND SiteId='" + ddlSite.SelectedValue + "' ORDER BY [initdate]";
                    using (SqlCommand command = new SqlCommand(sqlQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        DataTable dtp = new DataTable();
                        da.Fill(dtp);
                        if (dtp != null && dtp.Rows.Count > 0)
                        {
                            gvpendingInvoiceList.DataSource = dtp;
                            gvpendingInvoiceList.DataBind();

                        }
                        else
                        {
                            gvpendingInvoiceList.DataSource = gvpendingInvoiceList.EmptyDataText;
                            gvpendingInvoiceList.DataBind();
                        }
                    }
                }
            }
            else
            {
                GridView1.DataSource = GridView1.EmptyDataText;
                GridView1.DataBind();
            }
        }

        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedVal = ddlCompany.SelectedValue;
            Query.FillDDNon(ddlSite, "EXEC usp_GetSiteByCompanyID '" + selectedVal + "'", "SiteName", "SiteCode");

        }
        private void bindSite(string selectedVal)
        {
            Query.FillDDNon(ddlSite, "EXEC usp_GetSiteBySiteID '" + selectedVal + "'", "SiteName", "SiteCode");
        }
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
                    GridView1.AllowPaging = false;
                    // Rebind data if needed (optional, for cases with paging)
                    // BindGridData();

                    GridView1.RenderControl(hw);
                    Response.Output.Write(sw.ToString());
                    Response.Flush();
                    Response.End();
                }
            }
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["SId"] != null)
            {
                Query.FillDDNon(ddlVendor, "SELECT distinct tbl_vendor.VendorID,VendorName FROM tbl_Invoice INNER JOIN tbl_vendor ON tbl_Invoice.VendorId=tbl_vendor.VendorID WHERE tbl_Invoice.Siteid='" + ddlSite.SelectedValue + "' ORDER BY tbl_vendor.[VendorName]", "VendorName", "VendorId");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            else
            {
                Query.FillDDNon(ddlVendor, "SELECT distinct tbl_vendor.VendorID,VendorName FROM tbl_Invoice INNER JOIN tbl_vendor ON tbl_Invoice.VendorId=tbl_vendor.VendorID ORDER BY [VendorName]", "VendorName", "VendorId");
                ddlVendor.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }
    }
}