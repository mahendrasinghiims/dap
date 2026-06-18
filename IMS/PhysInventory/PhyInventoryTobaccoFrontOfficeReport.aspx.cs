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
    public partial class PhyInventoryTobaccoFrontOfficeReport : System.Web.UI.Page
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
                sql = "EXEC usp_GetTobaccoFrontReport '" + siteIdToUse + "'," + CategoryId + "," + SubCategoryId + ",'" + txtDateFrom.Text + "','" + txtToDate.Text + "'";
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
                    Label lblFSoldQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFSoldQuantity");
                    Label lblFBalanceQuantity = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblFBalanceQuantity");
                    Label lblbackTReturnQty = (Label)gvFrontendTobaccoInventory.FooterRow.FindControl("lblbackTReturnQty");
                    decimal TobaccoLastDayInventory = 0M, TransferredQuantity = 0M, SoldQuantity = 0M, ReturnQuantity = 0M, Volume = 0M, TobaccoDifferenceQuantity = 0M, BalanceQuantity = 0M, BackReturnQuantity = 0M;
                    foreach (GridViewRow row in gvFrontendTobaccoInventory.Rows)
                    {
                        Label lblTobaccoLastDayInventory = (Label)row.FindControl("lblTobaccoLastDayInventory");
                        Label lblTransferredQuantity = (Label)row.FindControl("lblTransferredQuantity");
                        Label lblSoldQuantity = (Label)row.FindControl("lblSoldQuantity");
                        Label txtReturnQuantity = (Label)row.FindControl("txtReturnQuantity");
                        Label txtVolume = (Label)row.FindControl("txtVolume");
                        Label lblTobaccoDifferenceQuantity = (Label)row.FindControl("lblTobaccoDifferenceQuantity");
                        Label lblBalanceQuantity = (Label)row.FindControl("lblBalanceQuantity");
                        Label txtbackReturnQuantity = (Label)row.FindControl("txtbackReturnQuantity");
                        TransferredQuantity += Convert.ToDecimal(lblTransferredQuantity.Text);
                        SoldQuantity += Convert.ToDecimal(lblSoldQuantity.Text);
                        ReturnQuantity += Convert.ToDecimal(txtReturnQuantity.Text);
                        Volume += Convert.ToDecimal(txtVolume.Text);
                        TobaccoDifferenceQuantity += Convert.ToDecimal(lblTobaccoDifferenceQuantity.Text);
                        TobaccoLastDayInventory += Convert.ToDecimal(lblTobaccoLastDayInventory.Text);
                        BackReturnQuantity += Convert.ToDecimal(txtbackReturnQuantity.Text);
                        BalanceQuantity += Convert.ToDecimal(lblBalanceQuantity.Text);
                    }
                    lblTReturnQty.Text = ReturnQuantity.ToString();
                    lblFTobaccoDifferenceQuantity.Text = TobaccoDifferenceQuantity.ToString();
                    lblFVolume.Text = Volume.ToString();
                    lblFTobaccoLastDayInventory.Text = TobaccoLastDayInventory.ToString();
                    lblFBalanceQuantity.Text = BalanceQuantity.ToString();
                    lblFTobaccoLastDayInventory.Text = TobaccoLastDayInventory.ToString();
                    lblFTransferredQuantity.Text = TransferredQuantity.ToString();
                    lblFSoldQuantity.Text = SoldQuantity.ToString();
                    lblbackTReturnQty.Text = BackReturnQuantity.ToString();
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

        private void FillConversation(int PhysicalInventoryID)
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='ATF' AND TransactionID=" + PhysicalInventoryID;
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void gvFrontendTobaccoInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {

                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvFrontendTobaccoInventory.Rows[index];
                HiddenField hdn = (HiddenField)row.Cells[2].FindControl("hdfFrontOfficePhysicalInventoryID");
                FillConversation(Convert.ToInt32(hdn.Value));
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ModalView", "<script>$('#myModal1').modal('show');</script>", false);
            }
        }

    }
}