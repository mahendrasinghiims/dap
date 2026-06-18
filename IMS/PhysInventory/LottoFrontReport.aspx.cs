using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Data_Access;

namespace IMS.PhysInventory
{
    public partial class LottoFrontReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                if (Session["SId"] != null)
                {
                    ddlSite.SelectedValue = Session["SId"].ToString();
                }
                var fromQs = Request.QueryString["FromDate"] ?? Request.QueryString["fromDate"] ?? Request.QueryString["EODDt"];
                var toQs = Request.QueryString["ToDate"] ?? Request.QueryString["toDate"] ?? fromQs;
                if (!string.IsNullOrWhiteSpace(fromQs))
                {
                    txtFromDate.Text = fromQs;
                    txtToDate.Text = string.IsNullOrWhiteSpace(toQs) ? fromQs : toQs;
                    BindMilkGrid2();
                }
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            BindMilkGrid2();
        }
        //private void BindLottoGrid()
        //{
        //    try
        //    {
        //        dt = dt.Date;
        //        var voucherRecord = new LottoryProvider().GetLottoPhysicalInventoryVoucher(Convert.ToDateTime(txtFromDate.Text), _CategoryId, Session["SId"].ToString());
        //        gvFuel.DataSource = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
        //                                              && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
        //        gvFuel.DataBind();
        //        DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
        //        if (voucherRecord.PhysicalInventoryVoucherItemList.Count > 0)
        //        {
        //            TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
        //            TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
        //            TextBox txtSoldQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTSoldQuantity");
        //            TextBox lblTLastDayInventory = (TextBox)gvFuel.FooterRow.FindControl("lblTLastDayInventory");
        //            TextBox lblTTransferredQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTTransferredQuantity");
        //            if (dtCon.Rows[0][0].ToString() != "0")
        //            {
        //                if (Session["mRoleID"].ToString() != "8")
        //                {
        //                    foreach (GridViewRow rw in gvFuel.Rows)
        //                    {
        //                        ((TextBox)rw.FindControl("txtVolume")).Enabled = false;
        //                        ((TextBox)rw.FindControl("txtReturnQuantity")).Enabled = false;
        //                        Label lblIdSoldQuantity = ((Label)rw.FindControl("lblIdSoldQuantity"));
        //                    }
        //                }
        //            }
        //            txtFVolume.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
        //            txtSoldQuantity.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.SoldQuantity).ToString();
        //            lblTLastDayInventory.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemPhysicalQuantityForDayBefore).ToString();
        //            lblTTransferredQuantity.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.TransferredQuantity).ToString();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
        private void BindMilkGrid2()
        {
            try
            {
                int _CategoryId = (int)ItemCategoryEnum.Lotto;
                DateTime fromDate, toDate;

                if (!DateTime.TryParse(txtFromDate.Text, out fromDate) || !DateTime.TryParse(txtToDate.Text, out toDate))
                {
                    // Handle invalid date input
                    return;
                }

                var allItems = new List<ItemModel>();
                var qsSiteId = Request.QueryString["SiteId"] ?? Request.QueryString["SId"] ?? Request.QueryString["siteId"];
                var siteIdToUse = !string.IsNullOrWhiteSpace(qsSiteId) ? qsSiteId : (Session["SId"]?.ToString() ?? "");
                if (ddlSite.SelectedIndex != 0)
                    siteIdToUse = ddlSite.SelectedValue;
                // Iterate over the date range and fetch data for each date
                for (DateTime currentDate = fromDate; currentDate <= toDate; currentDate = currentDate.AddDays(1))
                {
                    var voucherRecord = new LottoryProvider().GetLottoPhysicalInventoryVoucher(
                        currentDate, _CategoryId, siteIdToUse);

                    if (voucherRecord != null && voucherRecord.PhysicalInventoryVoucherItemList != null)
                    {
                        allItems.AddRange(voucherRecord.PhysicalInventoryVoucherItemList);
                    }
                }

                // Bind the final merged list to GridView
                gvFuel.DataSource = allItems;
                gvFuel.DataBind();

                if (allItems.Count > 0 && gvFuel.FooterRow != null)
                {
                    TextBox lblTLastDayInventory = (TextBox)gvFuel.FooterRow.FindControl("lblTLastDayInventory");
                    TextBox lblTTransferredQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTTransferredQuantity");
                    TextBox txtSoldQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTSoldQuantity");
                    TextBox lblTReturnQty = (TextBox)gvFuel.FooterRow.FindControl("lblTReturnQty");
                    TextBox lblTBalanceQuantity = (TextBox)gvFuel.FooterRow.FindControl("lblTBalanceQuantity");
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox lblFVolumeDiff = (TextBox)gvFuel.FooterRow.FindControl("lblFVolumeDiff");

                    lblTLastDayInventory.Text = allItems.Sum(cc => cc.ItemPhysicalQuantityForDayBefore).ToString();
                    lblTTransferredQuantity.Text = allItems.Sum(cc => cc.TransferredQuantity).ToString();
                    txtSoldQuantity.Text = allItems.Sum(cc => cc.SoldQuantity).ToString();
                    lblTReturnQty.Text = allItems.Sum(cc => cc.ReturnQuantity).ToString();
                    lblTBalanceQuantity.Text = allItems.Sum(cc => cc.BalanceQuantity).ToString();
                    txtFVolume.Text = allItems.Sum(cc => cc.VoucherQuantity).ToString();
                    lblFVolumeDiff.Text = allItems.Sum(cc => cc.ItemDifferenceQuantityForDayBefore).ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in Lotto Grid: " + ex.Message);
            }
        }
    }
}