using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;

namespace IMS.Report
{
    public partial class ItemInventoryReport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                OnLoadEvents();
            }
        }


        #region [On Load Events]
        /// <summary>
        /// On Load Events
        /// </summary>
        private void OnLoadEvents()
        {
            Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
            //txtStartDate.Text = (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)).ToString("d-M-yyyy");
            //txtEndtDate.Text = DateTime.Now.ToString("d-M-yyyy");
            BindItemCategory();
            BindItemSubCategory();
            BindItems();
        }
        #endregion

        #region [Bind Items]
        /// <summary>
        /// Bind Items
        /// </summary>
        private void BindItems()
        {
            List<ItemModel> result = new ProductItemProvider().GetItemListWithInventoryManagedForDropdown(Convert.ToInt32(ddlCategory.SelectedValue),Convert.ToInt32(ddlSubCategory.SelectedValue));
            result.Insert(0, new ItemModel
            { Pk_ItemId = 0, Item = "<-Select->" });
            CommonFunctions.BindDropDownGeneric(result, "Pk_ItemId", "Item", ddlItem);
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
            BindItems();
        }
        #endregion


        #region [View Report Button Click Event]
        /// <summary>
        /// View Report Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (txtStartDate.Text != "" || txtEndtDate.Text != "")
            {
                DateTime startDate = new DateTime();
                DateTime endDate = new DateTime();
                DateTime.TryParse(txtStartDate.Text, out startDate);
                DateTime.TryParse(txtEndtDate.Text, out endDate);
                decimal.TryParse(ddlItem.SelectedValue, out decimal pkItemId);

                // Getting Report Records
                var result = new ReportsProvider().GetItemInventoryReport(startDate, endDate, pkItemId, ddlSite.SelectedValue);

                // Binding Report Records Into GridView
                CommonFunctions.BindGridViewGeneric(result, gvDetails);
            }
            else
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select start date and end date!');", true);
            }
        }
        #endregion
    }
}