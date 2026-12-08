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
using PayrollDataAccess;
using Data_Access;

namespace IMS.EOD
{
    public partial class InternalStockTransfer : System.Web.UI.Page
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
                Query.FillDDNon(ddlSitefrom, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSitefrom.Items.Insert(0, new ListItem("---Select---", "0"));

                Query.FillDDNon(ddlSiteTo, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND SiteCode!='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSiteTo.Items.Insert(0, new ListItem("---Select---", "0"));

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
                    ddlSitefrom.SelectedValue = Session["SId"].ToString();
                    //ddlSitefrom.Enabled = false;
                    //BindStockPoint();
                    DisableEnable();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0" && dtCon!=null)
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
        //private void BindStockPoint()
        //{
        //    List<StockTransferModel> result = new StockTransferProvider().StockPointList();
        //    ddlFrom.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.Store);
        //    ddlFrom.DataTextField = "StockPointName";
        //    ddlFrom.DataValueField = "StockPointId";
        //    ddlFrom.DataBind();
        //    ddlTo.DataSource = result.Where(cc => cc.StockPointId == (int)StockPointEnum.FrontOffice);
        //    ddlTo.DataTextField = "StockPointName";
        //    ddlTo.DataValueField = "StockPointId";
        //    ddlTo.DataBind();
        //}
        private void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown()
                .Where(cc => cc.ItemCategoryId == (int)ItemCategoryEnum.Tobacco ||
                cc.ItemCategoryId == (int)ItemCategoryEnum.Milk || cc.ItemCategoryId == (int)ItemCategoryEnum.ECigarette || cc.ItemCategoryId == (int)ItemCategoryEnum.Other).ToList();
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
            if(ddlCategory.SelectedValue=="3"|| ddlCategory.SelectedValue == "6")
            { ItemList = new StockTransferProvider().GetMilkItemsInternalStockTransfer(itemCategoryId, itemSubCategoryId, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString()); }
            else
            { ItemList = new StockTransferProvider().GetAllItemsInternalStockTransfer(itemCategoryId, itemSubCategoryId, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString()); }
            
            List<ItemModel> lstItems = ItemList
                                .Where(cc => (cc.ItemCategoryId == itemCategoryId || itemCategoryId == 0)
                                && (cc.SubCategoryId == itemSubCategoryId || itemSubCategoryId == 0)).OrderBy(cc => cc.ItemCategoryId).ToList();
            CommonFunctions.BindGridViewGeneric(lstItems, gvItems);
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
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

        protected void btnShift_Click(object sender, EventArgs e)
        {
            if (ddlSiteTo.SelectedIndex > 0 && ddlCategory.SelectedIndex > 0)
            {
                btnShift.Enabled = false;
                List<InternalStockTransferDetailModel> lstItem = new List<InternalStockTransferDetailModel>();
                InternalStockTransferModel model = new InternalStockTransferModel();
                string siteId = string.Empty;
                if (Session["SId"] != null) siteId = Session["SId"].ToString();
                else siteId = "1";
                int fromStockPointId = 0, toStockPointId = 0, itemCategoryId = 0;
                int.TryParse(ddlCategory.SelectedValue, out itemCategoryId);
                //int.TryParse(ddlSitefrom.SelectedValue, out fromStockPointId);
                //int.TryParse(ddlSiteTo.SelectedValue, out toStockPointId);
                //model.FromStockPointId = fromStockPointId;
                //model.ToStockPointId = toStockPointId;
                model.SiteIdFrom = ddlSitefrom.SelectedValue;
                model.SiteIdTo = ddlSiteTo.SelectedValue;
                model.EmployeeId = Session["EId"].ToString();
                model.CreatedBy = Session["EId"].ToString();
                //model.StockTransferVoucherNumber = txtStockVoucherNo.Text.Trim();
                model.StockTransferVoucherDate = Convert.ToDateTime(txtDate.Text);
                model.SessionEntryDate = txtDate.Text.Trim();
                model.ItemCategoryId = itemCategoryId;
                foreach (GridViewRow row in gvItems.Rows)
                {
                    StockTransferDetailModel items = new StockTransferDetailModel();
                    decimal itemQuantity = 0M;
                    string itemPrimaryKey = (row.FindControl("lblItemId") as Label).Text; ;
                    string uomId = (row.FindControl("lblUOMId") as Label).Text; ;
                    string uomName = (row.FindControl("lblUOMName") as Label).Text; ;
                    string itemCompoundQty = (row.FindControl("lblCompoundValue") as Label).Text;
                    string itemQty = (row.FindControl("lblTransferredQuantity") as TextBox).Text;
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
                        model.InternalStockTransferDetailModelList.Add(new InternalStockTransferDetailModel { Pk_ItemId = pkItemId, ItemQuantity = itemQuantity });
                }
                if (model.InternalStockTransferDetailModelList.Count > 0)
                {
                    int msgCode = new StockTransferProvider().SaveInternalStockTransferVoucher(model);
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Stock Transfred Successful..');", true);
                    ddlCategory_SelectedIndexChanged(null, null);
                }
                else lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.FieldsCannotBeLeftBlank);
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Select Site and Category..');", true);
            }
        }
    }
}