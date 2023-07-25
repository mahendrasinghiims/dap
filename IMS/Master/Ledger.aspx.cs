
#region [ Namespaces ]

using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

#endregion

namespace IMS.Master
{
    public partial class Ledger : System.Web.UI.Page
    {

        #region [Ledger Primary Key]
        /// <summary>
        /// Ledger Primary Key
        /// </summary>
        public int Pk_LedgerId
        {
            get { int id = 0; int.TryParse(hdfPk_LedgerId.Value, out id); return id; }
            set { hdfPk_LedgerId.Value = value.ToString(); }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EId"] != null)
                {
                    BindAccountGroupTypeDropdown();
                    BindLedgerGridView();
                    btnDel.Visible = false;
                    Query.FillDDNon(ddlLedger, "EXEC usp_GetLedgerMaster", "AccountName", "AccountNo");
                    ddlLedger.Items.Insert(0, new ListItem("---Select---", "0"));
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }

        #region [Bind Account Group Dropdown]
        /// <summary>
        /// Bind Account Group Dropdown
        /// </summary>
        private void BindLedgerGridView(string searchKeywork = "")
        {
            List<LedgerModel> result = new LedgerProvider().GetAllLedgers(searchKeywork);
            gvLedger.DataSource = result;
            gvLedger.DataBind();
        }
        private void BindFilterLedgerGridView()
        {
            int AccountID = 0, SubAccountID = 0, SubSubAccountID = 0;
            if (ddlAccountGroup.SelectedIndex > 0)
            {
                AccountID = Convert.ToInt32(ddlAccountGroup.SelectedValue);
            }
            if (ddlSubAccountGroup.SelectedIndex > 0)
            {
                SubAccountID = Convert.ToInt32(ddlSubAccountGroup.SelectedValue);
            }
            if (ddlSubSubAccountGroup.SelectedIndex > 0)
            {
                SubSubAccountID = Convert.ToInt32(ddlSubSubAccountGroup.SelectedValue);
            }
            List<LedgerModel> result = new LedgerProvider().GetFilterLedgers(AccountID, SubAccountID, SubSubAccountID);
            gvLedger.DataSource = result;
            gvLedger.DataBind();
        }
        #endregion

        #region [Bind Account Group Dropdown]
        /// <summary>
        /// Bind Account Group Dropdown
        /// </summary>
        //private void BindAccountGroupDropdown()
        //{
        //    List<AccountGroupModel> result = new LedgerProvider().GetAllAccountGroups();
        //    result.Insert(0, new AccountGroupModel { AccountGroupId = 0, AccountGroupName = "<-Select->" });
        //    ddlAccountGroup.DataSource = result;
        //    ddlAccountGroup.DataBind();
        //    ddlAccountGroup.DataTextField = "AccountGroupName";
        //    ddlAccountGroup.DataValueField = "AccountGroupId";
        //    ddlAccountGroup.DataBind();
        //}
        private void BindAccountGroupTypeDropdown()
        {
            List<AccountGroupTypeModel> result = new AccountGroupProvider().GetAllAccountGroupTypes();
            result.Insert(0, new AccountGroupTypeModel
            {
                AccountGroupTypeId = 0,
                AccountGroupTypeName = "<-Select->"
            });
            CommonFunctions.BindDropDownGeneric(result, "AccountGroupTypeId", "AccountGroupTypeName", ddlAccountGroup);

        }
        private void BindSubAccountGroupDropdown()
        {
            int categoryId = Convert.ToInt32(ddlAccountGroup.SelectedValue);
            List<AccountGroupMasterModel> result = new SubSubAccountGroupDataProvider().GetItemSubCategoryByCategoryId(categoryId);
            result.Insert(0, new AccountGroupMasterModel
            {
                SubAccountGroupTypeID = 0,
                SubAccountGroupTypeName = "<-Select->"
            });
            //item category binding for Inventory Items
            ddlSubAccountGroup.DataSource = result;
            ddlSubAccountGroup.DataTextField = "SubAccountGroupTypeName";
            ddlSubAccountGroup.DataValueField = "SubAccountGroupTypeID";
            //ddlSubAccountGroup.SelectedIndex = 0;
            ddlSubAccountGroup.DataBind();
        }
        private void BindSubSubAccountGroupDropdown()
        {
            int categoryId = Convert.ToInt32(ddlSubAccountGroup.SelectedValue);
            List<AccountGroupMasterModel> result = new SubSubAccountGroupDataProvider().GetItemSubSubCategoryByCategoryId(categoryId);
            result.Insert(0, new AccountGroupMasterModel
            {
                SubSubAccountGroupTypeID = 0,
                SubSubAccountGroupTypeName = "<-Select->"
            });
            //item category binding for Inventory Items
            ddlSubSubAccountGroup.DataSource = result;
            ddlSubSubAccountGroup.DataTextField = "SubSubAccountGroupTypeName";
            ddlSubSubAccountGroup.DataValueField = "SubSubAccountGroupTypeID";
            //ddlSubSubAccountGroup.SelectedIndex = 0;
            ddlSubSubAccountGroup.DataBind();
        }
        #endregion

        #region [Add Click Event]
        /// <summary>
        /// Add Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                decimal ledgerOpeningAmount = 0M;
                int accountGroupId = 0, ledgerAccountNo = 0, msgCode = 0;
                int.TryParse(ddlAccountGroup.SelectedValue, out accountGroupId);
                int.TryParse(ddlLedger.SelectedValue, out ledgerAccountNo);
                decimal.TryParse(txtLedgerOpeningAmount.Text, out ledgerOpeningAmount);


                if (accountGroupId > 0 && ledgerAccountNo > 0 && !string.IsNullOrWhiteSpace(ddlLedger.SelectedItem.Text) && ddlSubSubAccountGroup.SelectedIndex > 0)
                {
                    LedgerModel ledgerModel = new LedgerModel();
                    ledgerModel.IsDebit = rdbDebit.Checked;
                    ledgerModel.LedgerId = Pk_LedgerId;
                    ledgerModel.AccountGroupId = accountGroupId;
                    ledgerModel.LedgerAccount = ledgerAccountNo;
                    ledgerModel.LedgerOpeningAmount = ledgerOpeningAmount;
                    ledgerModel.LedgerAccountName = ddlLedger.SelectedItem.Text.Trim();
                    ledgerModel.SubAccountGroupId = Convert.ToInt32(ddlSubAccountGroup.SelectedValue);
                    ledgerModel.SubSubAccountGroupId = Convert.ToInt32(ddlSubSubAccountGroup.SelectedValue);
                    msgCode = new LedgerProvider().SaveUpdateLedger(ledgerModel);
                    ClearScreen();
                }
                else msgCode = (int)ScreenMessageEnum.FieldsCannotBeLeftBlank;
                lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        protected void gvLedger_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            Label lblLedgerAccountNo = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLedgerAccountNo");
            Label lblLedgerAccountName = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLedgerAccountName");
            Label lblLedgerId = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLedgerId");
            Label hdfAccountGroupId = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdfAccountGroupId");
            Label hdnSubAccountId = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnSubAccountId");
            Label hdnSubSubAccountId = (Label)gvLedger.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hdnSubSubAccountId");
            ddlAccountGroup.SelectedValue = hdfAccountGroupId.Text;
            int pk_LedgerId = 0;
            int.TryParse(lblLedgerId.Text, out pk_LedgerId);
            Pk_LedgerId = pk_LedgerId;
            ddlLedger.SelectedItem.Text = lblLedgerAccountName.Text;
            ddlLedger.SelectedValue = lblLedgerAccountNo.Text;
            btnDel.Visible = true;
            ddlAccountGroup_SelectedIndexChanged(null, null);
            ddlSubAccountGroup.SelectedValue = hdnSubAccountId.Text;
            ddlSubAccountGroup_SelectedIndexChanged(null, null);
            ddlSubSubAccountGroup.SelectedValue = hdnSubSubAccountId.Text;
            txtLedgerAccountNo.Text= lblLedgerAccountNo.Text;

        }

        #region [Clear Screen]
        /// <summary>
        /// Clear Screen
        /// </summary>
        private void ClearScreen()
        {
            btnDel.Visible = false;
            BindLedgerGridView();
            BindAccountGroupTypeDropdown();
            Pk_LedgerId = 0;
            ddlLedger.SelectedIndex = 0;
            //txtLedgerAccountName.Text = txtLedgerAccountNo.Text = string.Empty;
        }
        #endregion

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchKeyword = string.Empty;
            if (sender != null)
                searchKeyword = ((TextBox)sender).Text;
            BindLedgerGridView(searchKeyword);
        }

        #region [Delete Button Click Event]
        /// <summary>
        /// Delete Button Click Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                int msgCode = new LedgerProvider().DeleteLedger(Pk_LedgerId, 1);
                if (msgCode == (int)ScreenMessageEnum.RecordDeletedSuccessfully)
                { lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode); ClearScreen(); }
                else lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        protected void ddlAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSubAccountGroupDropdown();
            BindFilterLedgerGridView();
        }
        protected void ddlSubAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSubSubAccountGroupDropdown();
            BindFilterLedgerGridView();
        }

        protected void ddlSubSubAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindFilterLedgerGridView();
        }

        protected void ddlLedger_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtLedgerAccountNo.Text = ddlLedger.SelectedValue.ToString();
        }
    }
}