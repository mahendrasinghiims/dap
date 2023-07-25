
#region [ Namespaces ]

using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.UI.WebControls;

#endregion

namespace IMS.Master
{
    public partial class AccountGroup : System.Web.UI.Page
    {

        #region [Account GroupId Primary Key]
        /// <summary>
        /// Account GroupId Primary Key
        /// </summary>
        public int Pk_AccountGroupId
        {
            get { int id = 0; int.TryParse(hdfPk_AccountGroupId.Value, out id); return id; }
            set { hdfPk_AccountGroupId.Value = value.ToString(); }
        }
        #endregion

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
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    BindAccountGroupTypeDropdown();
                    BindParentAccountGroupDropdown();
                    BindLedgerGridView();
                    btnDel.Visible = false; 
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        #endregion

        #region [Bind Ledger Grid View]
        /// <summary>
        /// Bind Ledger Grid View
        /// </summary>
        private void BindLedgerGridView(string searchKeywork = "")
        {
            List<AccountGroupModel> result = new AccountGroupProvider().GetAllAccountGroup(searchKeywork).Where(cc => cc.ParentGroupId > 0).ToList(); ;
            CommonFunctions.BindGridViewGeneric(result, gvAccountGroup);
        }
        #endregion

        #region [Bind Account Group Dropdown]
        /// <summary>
        /// Bind Account Group Dropdown
        /// </summary>
        private void BindAccountGroupTypeDropdown()
        {
            List<AccountGroupTypeModel> result = new AccountGroupProvider().GetAllAccountGroupTypes();
            CommonFunctions.BindDropDownGeneric(result, "AccountGroupTypeId", "AccountGroupTypeName", ddlAccountGroupType);
        }
        #endregion

        #region [Bind Parent Account Group Dropdown]
        /// <summary>
        /// Bind Parent Account Group Dropdown
        /// </summary>
        private void BindParentAccountGroupDropdown()
        {
            CommonFunctions.BindDropDownGeneric(new AccountGroupProvider().GetAllAccountGroup(""),
                                          "AccountGroupId", "AccountGroupName", ddlParentAccountGroup);
            ddlParentAccountGroup.SelectedValue = "1";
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
                int accountGroupTypeId = 0, parentAccountGroupId = 0, msgCode = 0;
                int.TryParse(ddlAccountGroupType.SelectedValue, out accountGroupTypeId);
                int.TryParse(ddlParentAccountGroup.SelectedValue, out parentAccountGroupId);
                if (accountGroupTypeId > 0 && !string.IsNullOrWhiteSpace(txtAccountGroupName.Text))
                {
                    AccountGroupModel accountGroupModel = new AccountGroupModel();
                    accountGroupModel.AccountGroupId = Pk_AccountGroupId;
                    accountGroupModel.AccountGroupTypeId = accountGroupTypeId;
                    accountGroupModel.ParentGroupId = parentAccountGroupId;
                    accountGroupModel.AccountGroupName = txtAccountGroupName.Text.Trim();
                    msgCode = new AccountGroupProvider().SaveUpdateAccountGroup(accountGroupModel);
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

        #region [Grid View Row Command Event]
        /// <summary>
        /// Grid View Row Command Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void gvAccountGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                // Account Group Type ID Name
                Label lblAccountGroupTypeId = (Label)gvAccountGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAccountGroupTypeId");

                // Account Group Name
                Label lblAccountGroupName = (Label)gvAccountGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAccountGroupName");

                // Account Group Primary Key ID 
                Label lbllblAccountGroupId = (Label)gvAccountGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAccountGroupId");

                // Account Group ID Name
                Label lblAccountGroupId = (Label)gvAccountGroup.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblAccountGroupId");

                ddlAccountGroupType.SelectedValue = lblAccountGroupTypeId.Text;
                ddlParentAccountGroup.SelectedValue = lblAccountGroupId.Text;

                int pk_AccountGroupId = 0;
                int.TryParse(lbllblAccountGroupId.Text, out pk_AccountGroupId);
                Pk_AccountGroupId = pk_AccountGroupId;
                txtAccountGroupName.Text = lblAccountGroupName.Text;
                btnDel.Visible = true;
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }
        }
        #endregion

        #region [Clear Screen]
        /// <summary>
        /// Clear Screen
        /// </summary>
        private void ClearScreen()
        {
            btnDel.Visible = false;
            BindLedgerGridView();
            BindAccountGroupTypeDropdown();
            //BindParentAccountGroupDropdown();
            Pk_AccountGroupId = 0;
            txtAccountGroupName.Text = string.Empty;
        }
        #endregion

        #region [Search Textbox Event]
        /// <summary>
        /// Search Textbox Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchKeyword = string.Empty;
            if (sender != null)
                searchKeyword = ((TextBox)sender).Text;
            BindLedgerGridView(searchKeyword);
        }
        #endregion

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
                int msgCode = new AccountGroupProvider().DeleteAccountGroup(Pk_AccountGroupId, 1);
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

    }
}