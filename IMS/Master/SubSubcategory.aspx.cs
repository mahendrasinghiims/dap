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
    public partial class SubSubcategory : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        static int _SubSubCategoryId = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    BindItemCategory();
                    BindSubSubCategoryGrid();
                    txtSubSubCategoryId.Text = new SubSubCategoryProvider().GenerateSubSubCategoryCode(); 
                }
                else { Response.Redirect("../default.aspx"); }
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
        public void BindSubSubCategoryGrid()
        {
            var result = new SubSubCategoryProvider().GetSubSubCategoryForGrid();
            gvSubSubCat.DataSource = result;
            gvSubSubCat.DataBind();
        }
        public void PopulateRecord()
        {
            if (_SubSubCategoryId > 0)
            {
                var model = new SubSubCategoryProvider().GetSubSubCategoryById(_SubSubCategoryId);
                txtSubSubCategoryId.Text = model.SubSubCategoryCode;
                txtsubSubCategoryNm.Text = model.SubSubCategoryName;
                ddlCategoryId.SelectedValue = model.ItemCategoryId.ToString();
                ddlCategoryId_SelectedIndexChanged(null, null);
                ddlSuCategoryId.SelectedValue = model.ItemSubCategoryId.ToString();
            }
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtSubSubCategoryId.Text.Trim() != "" && txtsubSubCategoryNm.Text.Trim() != "")
            {
                ItemCategoryModel model = new ItemCategoryModel();
                model.SubSubCategoryId = _SubSubCategoryId;
                model.ItemSubCategoryId = Convert.ToInt32(ddlSuCategoryId.SelectedValue);
                model.SubSubCategoryName = txtsubSubCategoryNm.Text.Trim();
                model.SubSubCategoryCode = txtSubSubCategoryId.Text.Trim();
                var msgCode = new SubSubCategoryProvider().SaveUpdateSubSubCategory(model);
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindSubSubCategoryGrid();
                txtsubSubCategoryNm.Text = "";
                txtSubSubCategoryId.Text = new SubSubCategoryProvider().GenerateSubSubCategoryCode();
                ddlCategoryId.SelectedIndex = 0;
                ddlSuCategoryId.SelectedIndex = 0;
                _SubSubCategoryId = 0;
            }
            else
            {
                lblMsg.Text = "Enter Mandatory Fields...!";
            }

        }

        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategoryId.SelectedIndex > 0)
            {
                int categoryId = Convert.ToInt32(ddlCategoryId.SelectedValue);
                List<ItemCategoryModel> result = new SubSubCategoryProvider().GetItemSubCategoryByCategoryId(categoryId);
                result.Insert(0, new ItemCategoryModel
                {
                    ItemSubCategoryId = 0,
                    ItemSubCategoryName = "<-Select->"
                });
                //item category binding for Inventory Items
                ddlSuCategoryId.DataSource = result;
                ddlSuCategoryId.DataTextField = "ItemSubCategoryName";
                ddlSuCategoryId.DataValueField = "ItemSubCategoryId";
                ddlSuCategoryId.SelectedIndex = 0;
                ddlSuCategoryId.DataBind();
            }
            else
            {
                ddlSuCategoryId.Items.Clear();
                ddlSuCategoryId.Items.Insert(0, new ListItem("---Select---", "0"));
            }
        }

        protected void gvSubSubCat_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
           
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_SubSubCategoryId > 0)
            {
                btnAdd_Click(null, null);
            }
        }

        protected void lbSelect_Click(object sender, EventArgs e)
        {
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField hfSubSubCatId = (HiddenField)clickedRow.FindControl("hfSubSubCatId");
            _SubSubCategoryId = Convert.ToInt32(hfSubSubCatId.Value);
            if (_SubSubCategoryId > 0)
            {
                PopulateRecord();
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (_SubSubCategoryId > 0)
                {
                    var msgCode = new SubSubCategoryProvider().DeleteSubSubCategory(_SubSubCategoryId);
                    Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                    BindSubSubCategoryGrid();
                    txtsubSubCategoryNm.Text = "";
                    txtSubSubCategoryId.Text = new SubSubCategoryProvider().GenerateSubSubCategoryCode();
                    ddlCategoryId.SelectedIndex = 0;
                    ddlSuCategoryId.SelectedIndex = 0;
                    _SubSubCategoryId = 0;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}