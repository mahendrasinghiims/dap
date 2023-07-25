#region [ Namespaces ]

using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using IMSCommon;
using IMSDataProvider;
using IMS.Helper;

#endregion

namespace IMS.Master
{
    public partial class LedgerMaping : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    BindAccountGroupTypeDropdown();
                    BindAccountGroupTypeDropdownCredit();
                    Query.FillDDNon(ddlFormName, "EXEC usp_GetFormList", "FormName", "FormID");
                    ddlFormName.Items.Insert(0, new ListItem("---Select---", "0"));

                    Query.FillDDNon(ddlCreditAccount, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                    ddlCreditAccount.Items.Insert(0, new ListItem("---Select---", "0"));

                    Query.FillDDNon(ddlDebitAccount, "EXEC usp_GetLedgerList 0", "LedgerAccountName", "LedgerID");
                    ddlDebitAccount.Items.Insert(0, new ListItem("---Select---", "0"));


                    //Query.FillDDNon(ddlDebitAccount, "EXEC usp_GetLedgerList ", "LedgerAccountName", "LedgerID");
                    //ddlDebitAccount.Items.Insert(0, new ListItem("---Select---", "0"));


                    //Query.FillDDNon(ddlCreditAccount, "EXEC usp_GetLedgerList ", "LedgerAccountName", "LedgerID");
                    //ddlCreditAccount.Items.Insert(0, new ListItem("---Select---", "0"));

                    btnDel.Visible = false;
                    btnUpdate.Visible = false;
                    gvbind("");
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }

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
        private void BindAccountGroupTypeDropdownCredit()
        {
            List<AccountGroupTypeModel> result = new AccountGroupProvider().GetAllAccountGroupTypes();
            result.Insert(0, new AccountGroupTypeModel
            {
                AccountGroupTypeId = 0,
                AccountGroupTypeName = "<-Select->"
            });
            CommonFunctions.BindDropDownGeneric(result, "AccountGroupTypeId", "AccountGroupTypeName", ddlCredit);
        }
        private void gvbind(string LedgerName)
        {
            try
            {
                sql = "";
                db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                sql = " EXEC usp_GetLedgerMapingList '" + LedgerName + "'";
                DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvLedgerMapingList.DataSource = ds.Tables[0];
                    gvLedgerMapingList.DataBind();
                    //gvbind("");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Record Not Found ...!');", true);
                    return;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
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
                sql = "";
                sql = " EXEC usp_InsertLedgerMaping 0," + ddlFormName.SelectedValue + "," + ddlDebitAccount.SelectedValue + "," + ddlCreditAccount.SelectedValue + ",1," + ddlAccountGroup.SelectedValue + "," + ddlCredit.SelectedValue + "";
                if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                {
                    gvbind("");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                return;
            }
        }
        #endregion

        #region [Grid View Row Command Event]
        /// <summary>
        /// Grid View Row Command Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void gvLedgerMapingList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                Label lblLedgerMapingID = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblLedgerMapingID");
                ViewState["LedgerMapingID"] = lblLedgerMapingID.Text;
                Label lblCrLedgerID = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCrLedgerID");

                Label lblDrLedgerID = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDrLedgerID");

                Label lblFormID = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblFormID");

                Label lblCrGroupId = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCrGroupId");

                Label lblDrGroupId = (Label)gvLedgerMapingList.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblDrGroupId");

                ddlFormName.SelectedValue = lblFormID.Text;
                ddlCreditAccount.SelectedValue = lblCrLedgerID.Text;
                ddlDebitAccount.SelectedValue = lblDrLedgerID.Text;
                ddlCredit.SelectedValue = lblCrGroupId.Text;
                ddlAccountGroup.SelectedValue = lblDrGroupId.Text;
                btnDel.Visible = true;
                btnUpdate.Visible = true;
                btnAdd.Visible = false;
            }
            catch (Exception ex)
            {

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
            btnUpdate.Visible = false;
            //txtAccountGroupName.Text = string.Empty;
        }
        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchKeyword = string.Empty;
            if (sender != null)
                searchKeyword = ((TextBox)sender).Text;
            gvbind(searchKeyword);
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
                if (ViewState["LedgerMapingID"] != null)
                {
                    sql = "";
                    sql = " EXEC usp_InsertLedgerMaping '" + Convert.ToInt32(ViewState["LedgerMapingID"]) + "'," + ddlFormName.SelectedValue + "," + ddlDebitAccount.SelectedValue + "," + ddlCreditAccount.SelectedValue + ",0";
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        gvbind("");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Delete Successfully.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                return;
            }

        }
        #endregion

        protected void ddlAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Query.FillDDNon(ddlCreditAccount, "EXEC usp_GetLedgerList " + ddlAccountGroup.SelectedValue + "", "LedgerAccountName", "LedgerID");
            //ddlCreditAccount.Items.Insert(0, new ListItem("---Select---", "0"));

            Query.FillDDNon(ddlDebitAccount, "EXEC usp_GetLedgerList " + ddlAccountGroup.SelectedValue + "", "LedgerAccountName", "LedgerID");
            ddlDebitAccount.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        protected void ddlCredit_SelectedIndexChanged(object sender, EventArgs e)
        {
            Query.FillDDNon(ddlCreditAccount, "EXEC usp_GetLedgerList " + ddlCredit.SelectedValue + "", "LedgerAccountName", "LedgerID");
            ddlCreditAccount.Items.Insert(0, new ListItem("---Select---", "0"));

            //Query.FillDDNon(ddlDebitAccount, "EXEC usp_GetLedgerList " + ddlAccountGroup.SelectedValue + "", "LedgerAccountName", "LedgerID");
            //ddlDebitAccount.Items.Insert(0, new ListItem("---Select---", "0"));
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ViewState["LedgerMapingID"] != null)
            {
                try
                {
                    sql = "";
                    sql = " EXEC usp_InsertLedgerMaping " + Convert.ToInt32(ViewState["LedgerMapingID"]) + "," + ddlFormName.SelectedValue + "," + ddlDebitAccount.SelectedValue + "," + ddlCreditAccount.SelectedValue + ",1," + ddlAccountGroup.SelectedValue + "," + ddlCredit.SelectedValue + "";
                    if (db.ExecuteNonQuery(CommandType.Text, sql) == 1)
                    {
                        gvbind("");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error In Saving...!');", true);
                    return;
                }
            }
        }
    }
}