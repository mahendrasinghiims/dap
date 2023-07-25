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
using IMSDataProvider;
using IMSCommon;
using IMS.Helper;

namespace IMS.Master
{
    public partial class AccountGroupMaster : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        private static int _AccountGroupId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    //txtCategoryId.Text = new AccountGroupDataProvider().GenerateCategoryCode();
                    //gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
                BindCategoryGrid();
            }
        }
        public void BindCategoryGrid()
        {
            var result = new AccountGroupDataProvider().GetItemCategoryForGrid();
            gvCat.DataSource = result;
            gvCat.DataBind();
        }
        public void PopulateRecord()
        {
            if (_AccountGroupId > 0)
            {
                var model = new AccountGroupDataProvider().GetItemCategoryById(_AccountGroupId);
                txtAccountGroupName.Text = model.AccountGroupTypeName;
                txtAccountTypeId.Text = model.AccountGroupTypeID.ToString();
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtAccountGroupName.Text.Trim() != "")
            {
                AccountGroupMasterModel model = new AccountGroupMasterModel();
                model.AccountGroupTypeName = txtAccountGroupName.Text.Trim();
                if (txtAccountTypeId.Text != "")
                    model.AccountGroupTypeID = Convert.ToInt32(txtAccountTypeId.Text);
                var msgCode = new AccountGroupDataProvider().SaveUpdateItemCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindCategoryGrid();
                txtAccountGroupName.Text = "";
                _AccountGroupId = 0;
            }
        }
        protected void gvCat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblCatId = (Label)gvCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCatId");
            Label lblCatNm = (Label)gvCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCatNm");
            txtAccountGroupName.Text = lblCatNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_AccountGroupId > 0)
            {
                btnAdd_Click(null, null);
            }
        }

        protected void lbSelect_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField hfItemCat = (HiddenField)clickedRow.FindControl("hfItemCat");
            _AccountGroupId = Convert.ToInt32(hfItemCat.Value);
            if (_AccountGroupId > 0)
            {
                PopulateRecord();
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (_AccountGroupId > 0)
            {
                var msgCode = new AccountGroupDataProvider().DeleteCategory(_AccountGroupId);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindCategoryGrid();
                txtAccountGroupName.Text = "";
                _AccountGroupId = 0;
            }
        }
    }
}