
#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;

#endregion

namespace IMS.Master
{
    public partial class CategoryLedgerMap : System.Web.UI.Page
    {

        #region [Page Load Event]
        /// <summary>
        /// Page Load Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    BindItemCategoryDropdown();
                    BindInventorySalesLedgerDropdown();
                    BindItemCategoryGrid();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        #endregion

        #region [Bind Item Category Dropdown]
        /// <summary>
        /// Bind Item Category Dropdown
        /// </summary>
        private void BindItemCategoryDropdown()
        {
            var records = new ItemCategoryProvider().GetItemCategoryForGrid();
            CommonFunctions.BindDropDownGeneric(records, "ItemCategoryId", "ItemCategoryName", ddlItemCategory);
        }
        #endregion

        #region [Bind Inventory Sales Ledger Dropdown]
        /// <summary>
        /// Bind Inventory Sales Ledger Dropdown
        /// </summary>
        private void BindInventorySalesLedgerDropdown()
        {
            var records = new LedgerProvider().GetAllLedgers();
            CommonFunctions.BindDropDownGeneric(records, "LedgerId", "LedgerAccountName", ddlInventoryLedger);
            CommonFunctions.BindDropDownGeneric(records, "LedgerId", "LedgerAccountName", ddlSalesLedger);
        }
        #endregion

        #region [Bind Item Category Grid]
        /// <summary>
        /// Bind Item Category Grid
        /// </summary>
        private void BindItemCategoryGrid()
        {
            var records = new ItemCategoryProvider().GetItemCategoriesForLedgerMapping();
            CommonFunctions.BindGridViewGeneric(records, gvInventory);
        }
        #endregion

        #region [Submit Button Click Event]
        /// <summary>
        /// Submit Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                int salesLedgerId = 0, inventoryLedgerId = 0, itemCategoryId = 0;
                int.TryParse(ddlSalesLedger.SelectedValue, out salesLedgerId);
                int.TryParse(ddlInventoryLedger.SelectedValue, out inventoryLedgerId);
                int.TryParse(ddlItemCategory.SelectedValue, out itemCategoryId);
                int msgCode = new ItemCategoryProvider().ItemCategoryLedgerMapping(itemCategoryId, inventoryLedgerId, salesLedgerId);
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                BindItemCategoryGrid();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

    }
}