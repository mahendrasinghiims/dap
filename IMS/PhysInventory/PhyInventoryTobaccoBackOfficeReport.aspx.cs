using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;
using System.Collections.Generic;

namespace IMS.PhysInventory
{
    public partial class PhyInventoryTobaccoBackOfficeReport : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static decimal PhysicalInventoryID = 0M;
        static private int _CategoryId = 0;
        private string companyId, siteId, _EmployeeId = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                }
                if (Session["mRoleID"] != null)
                {
                    // Support deep-linking from VarianceSummaryReport with date in query string
                    var fromQs = Request.QueryString["FromDate"] ?? Request.QueryString["fromDate"] ?? Request.QueryString["EODDt"];
                    var toQs = Request.QueryString["ToDate"] ?? Request.QueryString["toDate"] ?? fromQs;
                    if (!string.IsNullOrWhiteSpace(fromQs))
                    {
                        txtDateFrom.Text = fromQs;
                        txtToDate.Text = string.IsNullOrWhiteSpace(toQs) ? fromQs : toQs;
                    }

                    int Categoryid = Convert.ToInt32(Request.QueryString["CategoryId"]);
                    int SubCategoryid = Convert.ToInt32(Request.QueryString["SubCategortId"]);
                    FillGrid(Categoryid, SubCategoryid);
                    if (SubCategoryid == 23)
                        lblItemname.Text = "Cigarette";
                    else if (SubCategoryid == 26)
                        lblItemname.Text = "Chewing Tobacco";
                    else if (SubCategoryid == 27)
                        lblItemname.Text = "Cigars";
                    else if (SubCategoryid == 28)
                        lblItemname.Text = "Singles";
                    else if (SubCategoryid == 0)
                        lblItemname.Text = "E-Cigarette";
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void FillGrid(int CategoryId, int SubCategoryId)
        {
            try
            {
                var qsSiteId = Request.QueryString["SiteId"] ?? Request.QueryString["SId"] ?? Request.QueryString["siteId"];
                var siteIdToUse = !string.IsNullOrWhiteSpace(qsSiteId) ? qsSiteId : (Session["SId"]?.ToString() ?? "");
                if (ddlSite.SelectedIndex != 0)
                    siteIdToUse = ddlSite.SelectedValue;
                sql = "";
                sql = "EXEC usp_GetTobaccoBackReport '" + siteIdToUse + "'," + CategoryId + "," + SubCategoryId + ",'" + txtDateFrom.Text + "','" + txtToDate.Text + "'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvFrontendTobaccoInventory.DataSource = dt;
                    gvFrontendTobaccoInventory.DataBind();
                    //lblItem.Text = dt.Rows[0][""].ToString();
                }
                if (gvFrontendTobaccoInventory.Rows.Count > 0)
                {
                    Label lblTReturnQty = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTReturnQty");
                    Label lblFVolume = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFVolume");
                    Label lblFTobaccoDifferenceQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoDifferenceQuantity");
                    Label lblFTobaccoLastDayInventory = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoLastDayInventory");
                    Label lblFTransferredQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTransferredQuantity");
                    Label lblFSoldQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFTobaccoDifferenceQuantity");
                    Label lblFBalanceQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFBalanceQuantity");
                    Label lblTPurchasedQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTPurchasedQuantity");
                    Label lblTSoldQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTSoldQuantity");
                    Label lblTExternalStockTransfer = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTExternalStockTransfer");
                    Label lblTExternalstockReceived = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblTExternalstockReceived");
                    decimal TobaccoLastDayInventory = 0M, TransferredQuantity = 0M, SoldQuantity = 0M, ReturnQuantity = 0M, Volume = 0M, TobaccoDifferenceQuantity = 0M, BalanceQuantity = 0M, PurchasedQuantity = 0M, ExternalStockTransfer = 0M, ExternalstockReceived = 0M;
                    foreach (GridViewRow row in gvFrontendTobaccoInventory.Rows)
                    {
                        Label lblTobaccoLastDayInventory = (Label)row.FindControl("lblTobaccoLastDayInventory");
                        Label lblTransferredQuantity = (Label)row.FindControl("lblTransferredQuantity");
                        Label lblSoldQuantity = (Label)row.FindControl("lblSoldQuantity");
                        Label txtReturnQuantity = (Label)row.FindControl("txtReturnQuantity");
                        Label txtVolume = (Label)row.FindControl("txtVolume");
                        Label lblTobaccoDifferenceQuantity = (Label)row.FindControl("lblTobaccoDifferenceQuantity");
                        Label lblBalanceQuantity = (Label)row.FindControl("lblBalanceQuantity");
                        Label lblPurchasedQuantity = (Label)row.FindControl("lblPurchasedQuantity");
                        Label lblExternalStockTransfer = (Label)row.FindControl("lblExternalStockTransfer");
                        Label lblExternalstockReceived = (Label)row.FindControl("lblExternalstockReceived");
                        //TransferredQuantity = Convert.ToDecimal(lblTransferredQuantity.Text);
                        SoldQuantity += Convert.ToDecimal(lblSoldQuantity.Text);
                        //ReturnQuantity += Convert.ToDecimal(txtReturnQuantity.Text);
                        //Volume += Convert.ToDecimal(txtVolume.Text);
                        TobaccoDifferenceQuantity += Convert.ToDecimal(lblTobaccoDifferenceQuantity.Text);
                        TobaccoLastDayInventory += Convert.ToDecimal(lblTobaccoLastDayInventory.Text);
                        PurchasedQuantity += Convert.ToDecimal(lblPurchasedQuantity.Text);
                        ExternalStockTransfer += Convert.ToDecimal(lblExternalStockTransfer.Text);
                        ExternalstockReceived += Convert.ToDecimal(lblExternalstockReceived.Text);
                        BalanceQuantity += Convert.ToDecimal(lblBalanceQuantity.Text);
                    }
                    //lblTReturnQty.Text = ReturnQuantity.ToString();
                    lblFTobaccoDifferenceQuantity.Text = TobaccoDifferenceQuantity.ToString();
                    //lblFVolume.Text = Volume.ToString();
                    lblTSoldQuantity.Text = SoldQuantity.ToString();
                    lblFTobaccoLastDayInventory.Text = TobaccoLastDayInventory.ToString();
                    lblTPurchasedQuantity.Text = PurchasedQuantity.ToString();
                    lblTExternalStockTransfer.Text = ExternalStockTransfer.ToString();
                    lblTExternalstockReceived.Text = ExternalstockReceived.ToString();
                    lblFBalanceQuantity.Text = BalanceQuantity.ToString();
                    //lblFTobaccoLastDayInventory.Text = TobaccoLastDayInventory.ToString();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            int Categoryid = Convert.ToInt32(Request.QueryString["CategoryId"]);
            int SubCategoryid = Convert.ToInt32(Request.QueryString["SubCategortId"]);
            FillGrid(Categoryid, SubCategoryid);
        }
        protected void gvFrontendTobaccoInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {

                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvFrontendTobaccoInventory.Rows[index];
                HiddenField hdn = (HiddenField)row.Cells[2].FindControl("hdfFrontOfficePhysicalInventoryID");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ModalView", "<script>$('#myModal1').modal('show');</script>", false);
            }
            else if (e.CommandName == "Invoice")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvFrontendTobaccoInventory.Rows[index];
                Label lblPurchasedQuantity = (Label)row.Cells[2].FindControl("lblPurchasedQuantity");
                string date = row.Cells[1].Text;
                //Response.Redirect("../EOD/Invoice.aspx?date="+ date+"targe=_blank");
                if (Convert.ToDecimal(lblPurchasedQuantity.Text) > 0)
                {
                    Session["EODDt"] = date;
                    string url = $"../EOD/Invoice.aspx?d={Server.UrlEncode(date)}";
                    string script = $"window.open('{url}', '_blank');";
                    ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTab", script, true);
                }
            }
        }
    }
}