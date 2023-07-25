
#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

#endregion

namespace IMS.Master
{
    public partial class ItemOpeningBalance : System.Web.UI.Page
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
                if (Session["EId"] != null)
                {
                    txtAsOnDate.Text = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)).ToString("dd-MMM-yyyy");
                    ItemList = new ProductItemProvider().GetAllItemsForOpening(0);
                    OnLoadEvents();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }

        #region [On Load Events]
        /// <summary>
        /// On Load Events
        /// </summary>
        private void OnLoadEvents()
        {
            BindItemCategory();
            BindItemSubCategory();
            BindItemGrid();
        }
        #endregion

        #region [Bind Item Category Dropdown]
        /// <summary>
        /// Bind Item Category Dropdown
        /// </summary>
        private void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown();
            result.Insert(0, new ItemCategoryModel
            { ItemCategoryId = 0, ItemCategoryName = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(result, "ItemCategoryId", "ItemCategoryName", ddlCategory);
        }
        #endregion

        #region [Bind Item Sub Category Dropdown]
        /// <summary>
        /// Bind Item Sub Category Dropdown
        /// </summary>
        private void BindItemSubCategory()
        {
            var subCatList = new ProductItemProvider().GetItemSubCategoryByCategoryId();
            subCatList.Insert(0, new ItemCategoryModel
            { ItemSubCategoryId = 0, ItemSubCategoryName = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(subCatList, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
        }
        #endregion

        #region [Item Category Dropdown Selection Change]
        /// <summary>
        /// Item Category Dropdown Selection Change
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlCategory.SelectedValue, out int itemCatId);
            var subCatList = new ProductItemProvider().GetItemSubCategoryByCategoryId(itemCatId);
            subCatList.Insert(0, new ItemCategoryModel
            { ItemSubCategoryId = 0, ItemSubCategoryName = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(subCatList, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
            BindItemGrid("", itemCatId);
        }
        #endregion

        #region [Bind Item Grid]
        /// <summary>
        /// Bind Item Grid
        /// </summary>
        /// <param name="itemCategoryId"></param>
        /// <param name="itemSubCategoryId"></param>
        private void BindItemGrid(string itemName = "", int itemCategoryId = 0, int itemSubCategoryId = 0)
        {
            List<ItemModel> lstItems = ItemList
                                 .Where(cc => (cc.ItemCategoryId == itemCategoryId || itemCategoryId == 0)
                                 && (cc.SubCategoryId == itemSubCategoryId || itemSubCategoryId == 0)
                                 && (cc.Item.StartsWith(itemName) || string.IsNullOrEmpty(itemName))).OrderBy(cc => cc.ItemCategoryId).ToList();
            CommonFunctions.BindGridViewGeneric(lstItems, gvItems);
        }

        #endregion

        protected void ddlSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlSubCategory.SelectedValue, out int itemSubCatId);
            BindItemGrid("", 0, itemSubCatId);
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        { BindItemGrid(txtSearch.Text, 0, 0); }


        #region [Save Button Click Event]
        /// <summary>
        /// Save Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            List<ItemModel> lstItem = new List<ItemModel>();
            string siteId = string.Empty;
            if (Session["SId"] != null) siteId = Session["SId"].ToString();
            else siteId = "1";
            DateTime openingDate = DateTime.Now;
            openingDate = Convert.ToDateTime(txtAsOnDate.Text);
            foreach (GridViewRow row in gvItems.Rows)
            {
                ItemModel items = new ItemModel();
                decimal itemQuantity = 0M;
                string itemPrimaryKey = (row.FindControl("lblItemId") as Label).Text; ;
                string uomId = (row.FindControl("lblUOMId") as Label).Text; ;
                string uomName = (row.FindControl("lblUOMName") as Label).Text; ;
                string itemStockPointId = (row.FindControl("lblStockPointId") as Label).Text; ;
                string itemCompoundQty = (row.FindControl("lblCompoundValue") as Label).Text;
                string itemQty = (row.FindControl("lblItemQuantity") as TextBox).Text; ;
                string uomValue = (row.FindControl("txtInventoryUOM") as Label).Text;

                decimal.TryParse(itemPrimaryKey, out decimal pkItemId);
                int.TryParse(itemStockPointId, out int stockPointId);
                decimal.TryParse(itemQty, out decimal quantity);
                decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);
                if (itemCompoundQuantity > 0M)
                    itemQuantity = quantity * itemCompoundQuantity;
                else
                    itemQuantity = quantity;
                int.TryParse(uomId, out int uom_Id);
                if (itemQuantity > 0)
                    lstItem.Add(new ItemModel { Pk_ItemId = pkItemId, UOMId = uom_Id, UOMValue = uomValue, StockPointId = stockPointId, ItemQuantity = itemQuantity, UOMCompoundValue = itemCompoundQuantity, OpeningDate = openingDate, ReferenceDate = openingDate });
            }
            if (lstItem.Count > 0)
            {
                int msgCode = new ProductItemProvider().SaveProductItemOpeningQuantity(lstItem, siteId);
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            else lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.FieldsCannotBeLeftBlank);
        }
        #endregion

        protected void gvItems_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                foreach (var item in ItemList)
                {
                    Label lblItemId = (e.Row.FindControl("lblItemId") as Label);
                    Label lblUOMId = (e.Row.FindControl("lblUOMId") as Label);
                    TextBox lblItemQuantity = (e.Row.FindControl("lblItemQuantity") as TextBox);
                    decimal pkItemId = 0M, itmQty = 0M;
                    decimal.TryParse(lblItemQuantity.Text, out itmQty);
                    decimal.TryParse(lblItemId.Text, out pkItemId);
                    int pkUOMId = 0;
                    int.TryParse(lblUOMId.Text, out pkUOMId);
                    if (item.Pk_ItemId == pkItemId)
                    {
                        //DropDownList ddlUOM = (e.Row.FindControl("ddlUOM") as DropDownList);
                        //List<UOMModel> uomList = new List<UOMModel>();
                        //uomList = item.UOMList;
                        //ddlUOM.DataSource = uomList;
                        //ddlUOM.DataTextField = "UOMName";
                        //ddlUOM.DataValueField = "UOMId";
                        //ddlUOM.DataBind();
                        //uomList = new List<UOMModel>();
                        //ddlUOM.DataSource = uomList;
                    }
                }
            }
        }

        //protected void SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        //Reference the DropDownList.
        //        DropDownList ddlUOM = sender as DropDownList;
        //        GridViewRow gvr = (GridViewRow)ddlUOM.Parent.Parent;
        //        int i = gvr.RowIndex;
        //        Label txtInventoryUOM = (Label)gvItems.Rows[i].Cells[5].FindControl("txtInventoryUOM");
        //        Label lblCompoundValue = (Label)gvItems.Rows[i].Cells[6].FindControl("lblCompoundValue");
        //        //Get the ID of the DropDownList.
        //        string id = ddlUOM.ID;
        //        if (ddlUOM.SelectedIndex > 0)
        //        {
        //            string compoundValue = string.Empty;
        //            decimal compoundValForOpening = 0M;
        //            int uomId = 0;
        //            int.TryParse(ddlUOM.SelectedValue, out uomId);
        //            compoundValue = new InvoiceProvider().GetCompoundValueByUOMId(uomId);
        //            compoundValForOpening = new InvoiceProvider().GetCompoundValueForOpeningByUOMId(uomId);
        //            txtInventoryUOM.Text = "1" + "(" + ddlUOM.SelectedItem.Text + ")" + "=" + compoundValue;
        //            lblCompoundValue.Text = compoundValForOpening.ToString();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
    }
}