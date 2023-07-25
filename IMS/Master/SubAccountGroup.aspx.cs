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
    public partial class SubAccountGroup : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        string categoryName = string.Empty;
        static int subCategoryId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    //Query.FillDDNon(ddlCategoryId, "SELECT [CategoryId],[CategoryName] FROM [tbl_Category] ORDER BY [CategoryName]", "CategoryName", "CategoryId");
                    //ddlCategoryId.Items.Insert(0, new ListItem("---Select---", "0"));
                    BindAccountGroupTypeDropdown();
                    BindSubCategoryGrid();
                    //txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                    // gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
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
        void gvbind()
        {

            var list = new ProductItemProvider().GetItemSubCategoryList(categoryName);
            gvSubCat.DataSource = list;
            gvSubCat.DataBind();
            //txtSubCategoryNm.Text = ""; //ddlCategoryId.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSubAccountGroupNm.Text.Trim() != "")
            {
                AccountGroupMasterModel model = new AccountGroupMasterModel();
                model.SubAccountGroupTypeID = subCategoryId;
                model.AccountGroupTypeID = Convert.ToInt32(ddlAccountGroup.SelectedValue);
                model.SubAccountGroupTypeName = txtSubAccountGroupNm.Text.Trim();
                var msgCode = new SubAccountGroupDataProvider().SaveUpdateSubCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubCategoryGrid();
                subCategoryId = 0;
                txtSubAccountGroupNm.Text = "";
                //txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                ddlAccountGroup.SelectedIndex = 0;
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }
        public void BindSubCategoryGrid()
        {
            int GroupId = Convert.ToInt32(ddlAccountGroup.SelectedValue);
            var result = new SubAccountGroupDataProvider().GetSubCategoryForGrid(GroupId);
            gvSubCat.DataSource = result;
            gvSubCat.DataBind();
        }
        protected void gvSubCat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField hfCatId = (HiddenField)gvSubCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("hfCatId");
            Label lblSubCatId = (Label)gvSubCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSubCatId");
            Label lblSubCatNm = (Label)gvSubCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblSubCatNm");
            ddlAccountGroup.SelectedValue = hfCatId.Value;
            //txtSubCategoryId.Text = lblSubCatId.Text;
            txtSubAccountGroupNm.Text = lblSubCatNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (subCategoryId > 0)
                btnAdd_Click(null, null);
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (subCategoryId > 0)
            {
                var msgCode = new SubAccountGroupDataProvider().DeleteSubCategory(subCategoryId);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubCategoryGrid();
                subCategoryId = 0;
                txtSubAccountGroupNm.Text = "";
                //txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                ddlAccountGroup.SelectedIndex = 0;
            }
        }

        protected void lbSelect_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField hfSubCatId = (HiddenField)clickedRow.FindControl("hfSubCatId");
            subCategoryId = Convert.ToInt32(hfSubCatId.Value);
            if (subCategoryId > 0)
            {
                PopulateRecord();
            }
        }
        public void PopulateRecord()
        {
            if (subCategoryId > 0)
            {
                var model = new SubAccountGroupDataProvider().GetSubCategoryById(subCategoryId);
                //txtSubCategoryId.Text = model.ItemSubCategoryCode;
                txtSubAccountGroupNm.Text = model.SubAccountGroupTypeName;
                ddlAccountGroup.SelectedValue = model.AccountGroupTypeID.ToString();
            }
        }
        protected void ddlAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlAccountGroup.SelectedIndex > 0)
            {
                categoryName = ddlAccountGroup.SelectedItem.Text;
                BindSubCategoryGrid();
            }

        }
    }
}