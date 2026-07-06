using Data_Access;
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
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class StockTransferBack_Front : System.Web.UI.Page
    {
        public List<ItemModel> ItemList
        {
            get
            { if (ViewState["AllItems"] != null) return ViewState["AllItems"] as List<ItemModel>; else return new List<ItemModel>(); }
            set { ViewState["AllItems"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["EODDt"].ToString() != "")
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    BindItemCategory();
                    GenerateVoucherNumber();
                    BindStockPoint();
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        void GenerateVoucherNumber()
        {
            string str = "StockVoucher" + DateTime.Now.ToString("yyMMdd") + "/";
            txtStockVoucherNo.Text = new StockTransferProvider().GenerateVoucherNo(str);
            txtStockVoucherNo.Enabled = true;
        }
        private void BindStockPoint()
        {
            if (ddlCategory.SelectedValue == "2")
            {
                List<StockTransferModel> result = new StockTransferProvider().StockPointList();
                ddlFrom.DataSource = result;
                ddlFrom.DataTextField = "StockPointName";
                ddlFrom.DataValueField = "StockPointId";
                ddlFrom.DataBind();
                ddlTo.DataSource = result;
                ddlTo.DataTextField = "StockPointName";
                ddlTo.DataValueField = "StockPointId";
                ddlTo.DataBind();
            }
            else
            {
                List<StockTransferModel> result = new StockTransferProvider().StockPointList();
                ddlFrom.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.Store);
                ddlFrom.DataTextField = "StockPointName";
                ddlFrom.DataValueField = "StockPointId";
                ddlFrom.DataBind();
                ddlTo.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.FrontOffice);
                ddlTo.DataTextField = "StockPointName";
                ddlTo.DataValueField = "StockPointId";
                ddlTo.DataBind();
            }
        }
        private void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown()
                .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Tobacco ||
                cc.ItemCategoryId == (int)ItemCategoryEnum.Lotto || cc.ItemCategoryId == (int)ItemCategoryEnum.ECigarette).ToList();
            result.Insert(0, new ItemCategoryModel
            {
                ItemCategoryId = 0,
                ItemCategoryName = "<-Select->"
            });
            ddlCategory.DataSource = result;
            ddlCategory.DataTextField = "ItemCategoryName";
            ddlCategory.DataValueField = "ItemCategoryId";
            ddlCategory.SelectedIndex = 0;
            ddlCategory.DataBind();
        }
        private void BindItemsInGrid(int itemCategoryId = 0, int itemSubCategoryId = 0)
        {
            if (ddlCategory.SelectedValue == "2" && ddlFrom.SelectedValue == "2" && ddlTo.SelectedValue == "1")
            {
                var voucherRecord = new StockTransferProvider().GetLottoPhysicalInventoryVoucher(Convert.ToDateTime(txtDate.Text), itemCategoryId, Session["SId"].ToString());
                var result = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => LottoPhysicalInventoryMerge.ShouldDisplayItem(cc.Pk_ItemId)
                    && (cc.SubCategoryId == itemSubCategoryId || itemSubCategoryId == 0) && (cc.SubSubCategoryId == itemSubCategoryId || itemSubCategoryId == 0)).OrderBy(cc => cc.ItemCategoryId).ToList();
                CommonFunctions.BindGridViewGeneric(result, gvItems);
                TextBox txtStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtStockInHand");
                TextBox txtConvertedStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtConvertedStockInHand");
                TextBox txtVoucherQuantity = (TextBox)gvItems.FooterRow.FindControl("txtVoucherQuantity");
                TextBox lblFVolume = (TextBox)gvItems.FooterRow.FindControl("lblFVolume");

                txtStockInHand.Text = result.Sum(cc => cc.ItemQuantity).ToString();
                txtConvertedStockInHand.Text = result.Sum(cc => Convert.ToDecimal(cc.StrStockInHand)).ToString();
                txtVoucherQuantity.Text = result.Sum(cc => cc.VoucherQuantity).ToString();
                lblFVolume.Text = result.Sum(cc => cc.TransferredQuantity).ToString();
            }
            else
            {
                ItemList = new StockTransferProvider().GetAllItemsForStockTransfer(itemCategoryId, itemSubCategoryId, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
                List<ItemModel> lstItems = ItemList
                                .Where(cc => LottoPhysicalInventoryMerge.ShouldDisplayItem(cc.Pk_ItemId)
                                && (cc.ItemCategoryId == itemCategoryId || itemCategoryId == 0)
                                && (cc.SubCategoryId == itemSubCategoryId || itemSubCategoryId == 0) && cc.ParentItem == 0).OrderBy(cc => cc.ItemCategoryId).ToList();
                CommonFunctions.BindGridViewGeneric(lstItems, gvItems);
                TextBox txtStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtStockInHand");
                TextBox txtConvertedStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtConvertedStockInHand");
                TextBox txtVoucherQuantity = (TextBox)gvItems.FooterRow.FindControl("txtVoucherQuantity");
                TextBox lblFVolume = (TextBox)gvItems.FooterRow.FindControl("lblFVolume");

                txtStockInHand.Text = lstItems.Sum(cc => cc.ItemQuantity).ToString();
                txtConvertedStockInHand.Text = lstItems.Sum(cc => Convert.ToDecimal(cc.StrStockInHand)).ToString();
                txtVoucherQuantity.Text = lstItems.Sum(cc => cc.VoucherQuantity).ToString();
                lblFVolume.Text = lstItems.Sum(cc => cc.TransferredQuantity).ToString();
            }

        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindStockPoint();
            int.TryParse(ddlCategory.SelectedValue, out int itemCatId);
            var subCatList = new ProductItemProvider().GetItemSubCategoryByCategoryId(itemCatId);
            subCatList.Insert(0, new ItemCategoryModel
            { ItemSubCategoryId = 0, ItemSubCategoryName = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(subCatList, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
            BindItemsInGrid(itemCatId);
        }

        protected void ddlSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlSubCategory.SelectedValue, out int itemSubCatId);
            int.TryParse(ddlCategory.SelectedValue, out int itemCategoryId);
            BindItemsInGrid(itemCategoryId, itemSubCatId);
        }
        protected void ddlFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlSubCategory.SelectedValue, out int itemSubCatId);
            int.TryParse(ddlCategory.SelectedValue, out int itemCategoryId);
            BindItemsInGrid(itemCategoryId, itemSubCatId);
        }

        protected void ddlTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlSubCategory.SelectedValue, out int itemSubCatId);
            int.TryParse(ddlCategory.SelectedValue, out int itemCategoryId);
            BindItemsInGrid(itemCategoryId, itemSubCatId);
        }



        protected void btnShift_Click(object sender, EventArgs e)
        {
            if (ddlFrom.SelectedValue == ddlTo.SelectedValue)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Invalid Stock Transfer From and Stock Transfer To..');", true);
                return;
            }
            btnShift.Enabled = false;
            List<StockTransferDetailModel> lstItem = new List<StockTransferDetailModel>();
            StockTransferModel model = new StockTransferModel();
            string siteId = string.Empty;
            if (Session["SId"] != null) siteId = Session["SId"].ToString();
            else siteId = "1";
            int fromStockPointId = 0, toStockPointId = 0, itemCategoryId = 0;
            int.TryParse(ddlCategory.SelectedValue, out itemCategoryId);
            int.TryParse(ddlFrom.SelectedValue, out fromStockPointId);
            int.TryParse(ddlTo.SelectedValue, out toStockPointId);
            model.FromStockPointId = fromStockPointId;
            model.ToStockPointId = toStockPointId;
            model.SiteId = Session["SId"].ToString();
            model.EmployeeId = Session["EId"].ToString();
            model.CreatedBy = Session["EId"].ToString();
            model.StockTransferVoucherNumber = txtStockVoucherNo.Text.Trim();
            model.StockTransferVoucherDate = Convert.ToDateTime(txtDate.Text);
            model.SessionEntryDate = txtDate.Text.Trim();
            model.ItemCategoryId = itemCategoryId;
            foreach (GridViewRow row in gvItems.Rows)
            {
                StockTransferDetailModel items = new StockTransferDetailModel();
                decimal itemQuantity = 0M;
                string itemPrimaryKey = (row.FindControl("lblItemId") as Label).Text;
                string uomId = (row.FindControl("lblUOMId") as Label).Text;
                string uomName = (row.FindControl("lblUOMName") as Label).Text;
                string itemCompoundQty = (row.FindControl("lblCompoundValue") as Label).Text;
                string itemQty = (row.FindControl("txtVolume") as TextBox).Text;
                string uomValue = (row.FindControl("txtInventoryUOM") as Label).Text;

                decimal.TryParse(itemPrimaryKey, out decimal pkItemId);
                decimal.TryParse(itemQty, out decimal quantity);
                decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);

                if ((int)ItemCategoryEnum.Tobacco == itemCategoryId || (int)ItemCategoryEnum.ECigarette == itemCategoryId)
                {
                    if (quantity != 0M)
                    {
                        if (itemCompoundQuantity > 0M)
                            itemQuantity = quantity * itemCompoundQuantity;
                        else
                            itemQuantity = quantity;
                    }
                }
                else
                {
                    itemQuantity = quantity;
                }
                int.TryParse(uomId, out int uom_Id);
                if (itemQuantity != 0)
                    model.StockTransferVoucherDetailModelList.Add(new StockTransferDetailModel { Pk_ItemId = pkItemId, ItemQuantity = itemQuantity });

            }
            if (model.StockTransferVoucherDetailModelList.Count > 0)
            {
                bool isLottoFront = false;
                if (ddlCategory.SelectedValue == "2" && ddlFrom.SelectedValue == "2" && ddlTo.SelectedValue == "1")
                {
                    isLottoFront = true;
                }
                int msgCode = new StockTransferProvider().SaveStockTransferredQuantity(model, isLottoFront);
                //lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                int.TryParse(ddlCategory.SelectedValue, out int itemCatId);
                BindItemsInGrid(itemCatId);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Stock Transfred Successful..');", true);
            }
            else lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.FieldsCannotBeLeftBlank);
        }
    }
}