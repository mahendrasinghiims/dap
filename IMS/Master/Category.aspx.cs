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
    public partial class Category : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        private static int _itemCategoryId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    txtCategoryId.Text = new ItemCategoryProvider().GenerateCategoryCode();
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
            var result = new ItemCategoryProvider().GetItemCategoryForGrid();
            gvCat.DataSource = result;
            gvCat.DataBind();
        }
        public void PopulateRecord()
        {
            if (_itemCategoryId > 0)
            {
                var model = new ItemCategoryProvider().GetItemCategoryById(_itemCategoryId);
                txtCategoryId.Text = model.ItemCategoryCode;
                txtCategoryNm.Text = model.ItemCategoryName;
            }


        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCategoryId.Text.Trim() != "" && txtCategoryNm.Text.Trim() != "")
            {
                ItemCategoryModel model = new ItemCategoryModel();
                model.ItemCategoryId = _itemCategoryId;
                model.ItemCategoryCode = txtCategoryId.Text.Trim();
                model.ItemCategoryName = txtCategoryNm.Text.Trim();
                var msgCode = new ItemCategoryProvider().SaveUpdateItemCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindCategoryGrid();
                txtCategoryNm.Text = "";
                txtCategoryId.Text = new ItemCategoryProvider().GenerateCategoryCode();
                _itemCategoryId = 0;
            }
        }
        protected void gvCat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            Label lblCatId = (Label)gvCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCatId");
            Label lblCatNm = (Label)gvCat.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("lblCatNm");
            txtCategoryId.Text = lblCatId.Text;
            txtCategoryNm.Text = lblCatNm.Text;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_itemCategoryId > 0)
            {
                btnAdd_Click(null, null);
            }

        }

        protected void lbSelect_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField hfItemCat = (HiddenField)clickedRow.FindControl("hfItemCat");
            _itemCategoryId = Convert.ToInt32(hfItemCat.Value);
            if (_itemCategoryId > 0)
            {
                PopulateRecord();
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            if (_itemCategoryId > 0)
            {
                var msgCode = new ItemCategoryProvider().DeleteCategory(_itemCategoryId);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindCategoryGrid();
                txtCategoryNm.Text = "";
                txtCategoryId.Text = new ItemCategoryProvider().GenerateCategoryCode();
                _itemCategoryId = 0;
            }
        }
    }
}