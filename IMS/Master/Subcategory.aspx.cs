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
    public partial class Subcategory : System.Web.UI.Page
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
                    BindItemCategory();
                    BindSubCategoryGrid();
                    txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                    // gvbind();
                }
                else
                {
                    Response.Redirect("../default.aspx");
                }
            }

        }
        public void BindItemCategory()
        {
            List<ItemCategoryModel> result = ProductItemProvider.GetItemCategoryForDropdown();
            result.Insert(0, new ItemCategoryModel
            {
                ItemCategoryId = 0,
                ItemCategoryName = "<-Select->"
            });

            //item category binding for Inventory Items
            ddlCategoryId.DataSource = result;
            ddlCategoryId.DataTextField = "ItemCategoryName";
            ddlCategoryId.DataValueField = "ItemCategoryId";
            ddlCategoryId.SelectedIndex = 0;
            ddlCategoryId.DataBind();
        }
        void gvbind()
        {

            var list = new ProductItemProvider().GetItemSubCategoryList(categoryName);
            gvSubCat.DataSource = list;
            gvSubCat.DataBind();
            txtSubCategoryNm.Text = ""; //ddlCategoryId.SelectedIndex = 0;
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlCategoryId.SelectedIndex > 0 && txtSubCategoryId.Text.Trim() != "" && txtSubCategoryNm.Text.Trim() != "")
            {
                ItemCategoryModel model = new ItemCategoryModel();
                model.ItemSubCategoryId = subCategoryId;
                model.ItemCategoryId = Convert.ToInt32(ddlCategoryId.SelectedValue);
                model.ItemSubCategoryCode = txtSubCategoryId.Text.Trim();
                model.ItemSubCategoryName = txtSubCategoryNm.Text.Trim();
                var msgCode = new SubCategoryProvider().SaveUpdateSubCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubCategoryGrid();
                subCategoryId = 0;
                txtSubCategoryNm.Text = "";
                txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                ddlCategoryId.SelectedIndex = 0;
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }
        public void BindSubCategoryGrid()
        {
            var result = new SubCategoryProvider().GetSubCategoryForGrid();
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
            ddlCategoryId.SelectedValue = hfCatId.Value;
            txtSubCategoryId.Text = lblSubCatId.Text;
            txtSubCategoryNm.Text = lblSubCatNm.Text;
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
                var msgCode = new SubCategoryProvider().DeleteSubCategory(subCategoryId);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubCategoryGrid();
                subCategoryId = 0;
                txtSubCategoryNm.Text = "";
                txtSubCategoryId.Text = new SubCategoryProvider().GenerateSubCategoryCode();
                ddlCategoryId.SelectedIndex = 0;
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
                var model = new SubCategoryProvider().GetSubCategoryById(subCategoryId);
                txtSubCategoryId.Text = model.ItemSubCategoryCode;
                txtSubCategoryNm.Text = model.ItemSubCategoryName;
                ddlCategoryId.SelectedValue = model.ItemCategoryId.ToString();
            }
        }
        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategoryId.SelectedIndex > 0)
            {
                categoryName = ddlCategoryId.SelectedItem.Text;
                //gvbind();
            }

        }
    }
}