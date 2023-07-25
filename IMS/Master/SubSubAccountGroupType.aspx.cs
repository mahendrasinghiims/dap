using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Data_Access;
using System.Data;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using IMSCommon;
using IMSDataProvider;
using IMS.Helper;

namespace IMS.Master
{
    public partial class SubSubAccountGroupType : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        static int _SubSubAccountGroupId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    BindAccountGroupTypeDropdown();
                    BindSubSubCategoryGrid();
                    txtSubSubAccountGroupId.Text = "0";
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
        public void BindSubSubCategoryGrid()
        {
            var result = new SubSubAccountGroupDataProvider().GetSubSubCategoryForGrid();
            gvSubSubCat.DataSource = result;
            gvSubSubCat.DataBind();
        }
        public void PopulateRecord()
        {
            if (_SubSubAccountGroupId > 0)
            {
                var model = new SubSubAccountGroupDataProvider().GetSubSubCategoryById(_SubSubAccountGroupId);
                if (model != null)
                {
                    txtSubSubAccountGroupId.Text = model.SubSubAccountGroupTypeID.ToString();
                    txtsubSubAccountGroupNm.Text = model.SubSubAccountGroupTypeName;
                    if (ddlSubAccountGroup.Items.FindByValue(model.SubAccountGroupTypeID.ToString()) != null)
                    {
                        ddlSubAccountGroup.SelectedValue = model.SubAccountGroupTypeID.ToString();
                    }

                    if (ddlAccountGroup.Items.FindByValue(model.AccountGroupTypeID.ToString()) != null)
                    {
                        ddlAccountGroup.SelectedValue = model.AccountGroupTypeID.ToString();
                        ddlAccountGroup_SelectedIndexChanged(null, null);
                        // ... code here
                    }
                    
                }
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtsubSubAccountGroupNm.Text.Trim() != "")
            {
                AccountGroupMasterModel model = new AccountGroupMasterModel();
                model.SubSubAccountGroupTypeID = _SubSubAccountGroupId;
                model.SubAccountGroupTypeID = Convert.ToInt32(ddlSubAccountGroup.SelectedValue);
                model.SubSubAccountGroupTypeName = txtsubSubAccountGroupNm.Text.Trim();
                model.SubSubAccountGroupTypeID = Convert.ToInt32(txtSubSubAccountGroupId.Text.Trim());
                var msgCode = new SubSubAccountGroupDataProvider().SaveUpdateSubSubCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubSubCategoryGrid();
                txtsubSubAccountGroupNm.Text = "";
                //txtSubSubCategoryId.Text = new SubSubCategoryProvider().GenerateSubSubCategoryCode();
                ddlSubAccountGroup.SelectedIndex = 0;
                ddlSubAccountGroup.SelectedIndex = 0;
                _SubSubAccountGroupId = 0;
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }

        protected void ddlAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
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
        protected void gvSubSubCat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";

        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_SubSubAccountGroupId > 0)
            {
                btnAdd_Click(null, null);
            }
        }

        protected void lbSelect_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField hfSubSubCatId = (HiddenField)clickedRow.FindControl("hfSubSubCatId");
            _SubSubAccountGroupId = Convert.ToInt32(hfSubSubCatId.Value);
            if (_SubSubAccountGroupId > 0)
            {
                PopulateRecord();
            }
        }

        protected void ddlSubAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var result = new SubSubAccountGroupDataProvider().GetItemSubSubCategoryByCategoryId(Convert.ToInt32(ddlSubAccountGroup.SelectedValue));
                gvSubSubCat.DataSource = result;
                gvSubSubCat.DataBind();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (_SubSubAccountGroupId > 0)
                {
                    var msgCode = new SubSubAccountGroupDataProvider().DeleteSubSubCategory(_SubSubAccountGroupId);
                    Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                    BindSubSubCategoryGrid();
                    txtsubSubAccountGroupNm.Text = "";
                    //txtSubSubCategoryId.Text = new SubSubCategoryProvider().GenerateSubSubCategoryCode();
                    ddlAccountGroup.SelectedIndex = 0;
                    ddlSubAccountGroup.SelectedIndex = 0;
                    _SubSubAccountGroupId = 0;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}