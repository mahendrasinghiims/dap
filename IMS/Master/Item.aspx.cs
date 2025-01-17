using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Master
{
    public partial class Item : System.Web.UI.Page
    {
        public static decimal pk_ItmeId = 0;
        public static int priceMasterId = 0;
        int categoyId = 0;
        DataTable dtItem = null;
        SqlConnection contran; SqlCommand cmd;
        String sql; IDataReader DataReader = null; SqlDatabase db;
        public ItemModel SearchParameter = new ItemModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["EId"] != null)
                {
                    BindUOM();
                    BindItemCategory();
                    BidParent();
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void BidParent()
        {
            sql = "";
            sql = "SELECT Pk_ItemId,Item FROM tbl_Item WHERE Pk_ItemId IN(1,2)";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                ddlParent.Items.Clear();
                ddlParent.DataSource = dt;
                ddlParent.DataTextField = "Item";
                ddlParent.DataValueField = "Pk_ItemId";
                ddlParent.DataBind();
                ddlParent.Items.Insert(0, new ListItem("<-Select->", "0"));
                ddlParent.SelectedIndex = 0;

            }
        }
        private void BindUOM()
        {
            UOMModel model = new UOMModel();
            int recordCount;
            List<UOMModel> lstGetUOM = new UOMProvider().GetUOM(model, out recordCount)
                .Where(cc => cc.IsActive).OrderBy(cc => cc.UOMCompoundId).ToList();
            lstGetUOM.Insert(0, new UOMModel
            {
                UOMId = 0,
                UOMName = "<-Select->"
            });
            CommonFunctions.BindDropDownGeneric(lstGetUOM, "UOMId", "UOMName", ddlUOM);
        }
        private void BindSubCategory()
        {
            int categoryId = 0;
            int.TryParse(ddlCategoryId.SelectedValue, out categoryId);
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == categoryId).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCategory);
        }
        private void BindSubSubCategory()
        {
            int subCategoryId = 0;
            int.TryParse(ddlSubCategory.SelectedValue, out subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCategory);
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
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            PhoneCardModel objPhoneCardModel = new PhoneCardModel();
            ItemModel model = new ItemModel();
            int.TryParse(ddlCategoryId.SelectedValue, out categoyId);
            decimal.TryParse(txtItemQuantity.Text, out decimal itemQty);
            decimal.TryParse(txtCommission.Text, out decimal commission);
            string siteId = string.Empty;
            model.ItemQuantity = itemQty;
            model.Pk_ItemId = pk_ItmeId;
            model.PriceMasterId = priceMasterId;
            model.Brand = txtBrand.Text;
            if (ddlCategoryId.SelectedValue != null)
            {
                model.Category = ddlCategoryId.SelectedValue;
                boldCat.Visible = false;
            }
            else
            {
                boldCat.Visible = true;
            }
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
                model.Discount = Convert.ToDecimal(txtDiscount.Text.Trim());
            if (!string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                model.Item = txtItemName.Text.Trim();
                boldItem.Visible = false;
            }
            else
            {
                boldItem.Visible = true;
            }
            int subCategoryId = 0, subSubCategoryId = 0;
            int.TryParse(ddlSubCategory.SelectedValue, out subCategoryId);
            int.TryParse(ddlSubSubCategory.SelectedValue, out subSubCategoryId);
            if (categoyId == (int)ItemCategoryEnum.Lotto)
                model.StockPointId = (int)StockPointEnum.Store;
            else if (categoyId == (int)ItemCategoryEnum.Tobacco)
                model.StockPointId = (int)StockPointEnum.Store;
            else if (categoyId == (int)ItemCategoryEnum.ECigarette)
                model.StockPointId = (int)StockPointEnum.Store;
            else
                model.StockPointId = (int)StockPointEnum.FrontOffice;
            model.ItemDescript = txtItemDesc.Text.Trim();
            model.ItemId = txtItemId.Text.Trim();
            model.PackSize = txtPackSize.Text.Trim();
            if (!string.IsNullOrWhiteSpace(txtPurchasePricePerPackSize.Text))
                model.PurchasePricePerPack = Convert.ToDecimal(txtPurchasePricePerPackSize.Text.Trim());
            if (!string.IsNullOrWhiteSpace(txtPurchasePriceUOM.Text))
                model.PurchasePricePerUOM = Convert.ToDecimal(txtPurchasePriceUOM.Text.Trim());
            model.SalePrice = 0;
            if (!string.IsNullOrWhiteSpace(txtSalePriceUOM.Text))
                model.SalePricePerUOM = Convert.ToDecimal(txtSalePriceUOM.Text.Trim());
            if (Session["SId"].ToString() != "")
                siteId = Session["SId"].ToString();
            model.SiteId = siteId;
            model.SubCategoryId = subCategoryId;
            model.SubSubCategoryId = subSubCategoryId;
            model.SubCategory = ddlSubCategory.SelectedValue;
            model.SubSubCategory = ddlSubSubCategory.SelectedValue;
            model.UOM = ddlUOM.SelectedValue;
            model.CommissionRate = commission;
            model.UOMId = Convert.ToInt32(ddlUOM.SelectedValue);
            model.VendorId = ddlVendorId.SelectedValue;            
            if (rbactive.SelectedValue == "0")
            {
                model.IsDeleted = false;
            }
            else
            { model.IsDeleted = true; model.DeletedDate = System.DateTime.Now; }
            if (txtGST.Text != "")
                model.GST = Convert.ToDecimal(txtGST.Text);
            else
                model.GST = 0;
            if (txtActivationFee.Text != "")
                model.ActivationFee = Convert.ToDecimal(txtActivationFee.Text);
            else
                model.ActivationFee = 0;
            if (cbInventoryManaged.Checked)
                model.IsManagdInInventory = true;
            else
                model.IsManagdInInventory = false;
            model.CreatedDate = DateTime.Now;
            if (categoyId == 8)
            {
                if (ViewState["PK_PhoneCardId"] != null)
                    objPhoneCardModel.PK_PhoneCardId = Convert.ToInt64(ViewState["PK_PhoneCardId"]);
                if (!string.IsNullOrEmpty(txtItemName.Text))
                    objPhoneCardModel.PhoneCard = txtItemName.Text.Trim();
                if (!string.IsNullOrEmpty(txtActivationFee.Text))
                {
                    objPhoneCardModel.ActivationFee = Convert.ToDecimal(txtActivationFee.Text);
                }
                if (!string.IsNullOrEmpty(txtGST.Text))
                {
                    objPhoneCardModel.GST = Convert.ToDecimal(txtGST.Text);
                }
                objPhoneCardModel.Price = Convert.ToDecimal(txtPurchasePriceUOM.Text);
                objPhoneCardModel.CreatedBy = Session["EId"].ToString();
                objPhoneCardModel.StrCreatedDate = DateTime.Now.ToString("dd-MMM-yyyy");

            }
            if (ddlCategoryId.SelectedValue != null && !string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                model.CategoryId = categoyId;
                model.ParentItem = Convert.ToInt32(ddlParent.SelectedValue);
                var msgCode = ProductItemProvider.SaveUpdateProductItem(model);
                if (categoyId == 8)
                {
                    var messageCode = new PhoneCardProvider().SaveUpdatePhoneCard(objPhoneCardModel);
                }
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
                BindItemGridList(ddlCategoryId.SelectedValue, ddlSubCategory.SelectedValue, ddlSubSubCategory.SelectedValue);
                //BindItemGrid(model);
                Reset();
                pk_ItmeId = 0;
            }
            else
            {
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(2) + "')</script>");
            }
        }
        private void fillPhoneDetails(string PhoneCard)
        {

            decimal pK_phoneCardId = Convert.ToDecimal(ViewState["PK_PhoneCardId"]);
            PhoneCardModel model = new PhoneCardProvider().GetItemByItemId(PhoneCard);
            if (model != null)
            {
                ViewState["PK_PhoneCardId"] = Convert.ToDecimal(model.PK_PhoneCardId);
                txtActivationFee.Text = model.ActivationFee.ToString("#.##");
                txtGST.Text = model.GST.ToString("#.##");
                txtItemName.Text = model.PhoneCard;
            }
        }
        private void deletePhone()
        {
            decimal pK_phoneCardId = Convert.ToDecimal(ViewState["PK_PhoneCardId"]);
            var msgCode = PhoneCardProvider.DeleteItem(pK_phoneCardId);
        }
        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategoryId.SelectedIndex > 0)
            {
                int categoryId = Convert.ToInt32(ddlCategoryId.SelectedValue);
                if (categoryId == (int)ItemCategoryEnum.Fuel)
                {
                    dvCommission.Visible = true;
                }
                else
                {
                    dvCommission.Visible = false;
                }
                if (categoryId == 8 || categoryId == 9)
                {
                    phonecard.Visible = true;
                }
                else
                {
                    phonecard.Visible = false;
                }
                SearchParameter.ItemCategoryName = ddlCategoryId.SelectedItem.Text;
                BindSubCategory();
            }
            else
            {
                dvCommission.Visible = false;
                ddlSubCategory.Items.Clear();
                ddlSubCategory.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            //BindItemGrid(SearchParameter);
            BindItemGridList(ddlCategoryId.SelectedValue, "0", "0");
            ddlSubSubCategory.Items.Clear();
            ddlSubSubCategory.Items.Insert(0, new ListItem("---Select---", "0"));
        }
        protected void ddlSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSubCategory.SelectedIndex > 0)
            {
                SearchParameter.SubCategory = ddlSubCategory.SelectedItem.Text;
                SearchParameter.SubCategoryId = Convert.ToInt32(ddlSubCategory.SelectedValue);
                BindSubSubCategory();
            }
            else
            {
                ddlSubSubCategory.Items.Clear();
                ddlSubSubCategory.Items.Insert(0, new ListItem("---Select---", "0"));
            }
            //BindItemGrid(SearchParameter);
            BindItemGridList(ddlCategoryId.SelectedValue, ddlSubCategory.SelectedValue, "0");
        }
        protected void ddlSubSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchParameter.SubSubCategory = ddlSubSubCategory.SelectedItem.Text;
            SearchParameter.ItemCategoryName = ddlCategoryId.SelectedItem.Text;
            SearchParameter.SubCategory = ddlSubCategory.SelectedItem.Text;
            //BindItemGrid(SearchParameter);
            BindItemGridList(ddlCategoryId.SelectedValue, ddlSubCategory.SelectedValue, ddlSubSubCategory.SelectedValue);
        }
        protected void gvItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnAdd.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField pkItemId = (HiddenField)gvItem.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("pkItemId");
            pk_ItmeId = Convert.ToDecimal(pkItemId.Value);
            ItemModel model = new ProductItemProvider().GetItemByItemId(pk_ItmeId);
            if (model != null)
            {
                BidParent();
                txtItemQuantity.Enabled = false;
                txtItemQuantity.Text = model.ItemQuantity.ToString();
                ddlCategoryId.SelectedValue = model.CategoryId.ToString();
                ddlSubCategory.SelectedValue = model.SubCategoryId.ToString();
                ddlSubSubCategory.SelectedValue = model.SubSubCategoryId.ToString();
                txtItemId.Text = model.ItemId;
                txtItemName.Text = model.Item;
                txtItemDesc.Text = model.ItemDescript;
                ddlUOM.SelectedValue = model.UOMId.ToString();
                txtPackSize.Text = model.PackSize;
                txtBrand.Text = model.Brand;
                txtPurchasePricePerPackSize.Text = Convert.ToString(model.PurchasePricePerPack);
                txtPurchasePriceUOM.Text = Convert.ToString(model.PurchasePricePerUOM);
                txtSalePriceUOM.Text = Convert.ToString(model.SalePricePerUOM);
                txtDiscount.Text = Convert.ToString(model.Discount);
                txtCommission.Text = Convert.ToString(model.CommissionRate);
                txtActivationFee.Text = Convert.ToString(model.ActivationFee);
                txtGST.Text = Convert.ToString(model.GST);
                ddlParent.SelectedValue = model.ParentItem.ToString();
                if (model.IsDeleted==false)
                    rbactive.SelectedValue = "0";
                else { rbactive.SelectedValue = "1"; }
                fillPhoneDetails(model.Item);
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            btnAdd_Click(null, null);
        }
        protected void btnDel_Click(object sender, EventArgs e)
        {
            ItemModel model = new ItemModel();
            deletePhone();
            var msgCode = ProductItemProvider.DeleteItem(pk_ItmeId);
            //BindItemGrid(model);
            BindItemGridList(ddlCategoryId.SelectedValue, ddlSubCategory.SelectedValue, ddlSubSubCategory.SelectedValue);
            Reset();
            if (msgCode > 0)
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Redit", "alert('Successfully saved !'); window.location='" + Request.ApplicationPath + "Master/Item.aspx';", true);
        }
        public void BindItemGrid(ItemModel searchParameter)
        {
            gvItem.DataSource = ProductItemProvider.GetItemList(searchParameter);
            gvItem.DataBind();
            string str = ddlCategoryId.SelectedItem.Text.Substring(0, 1) + "000";
            if (ddlCategoryId.SelectedIndex > 0)
                categoyId = Convert.ToInt32(ddlCategoryId.SelectedValue);
            txtItemId.Text = new ProductItemProvider().GenerateItemCode(str, categoyId);
            btnAdd.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }
        protected void txtPurchasePricePerPackSize_TextChanged(object sender, EventArgs e)
        {
            txtPurchasePriceUOM.Text = (Convert.ToDouble(txtPurchasePricePerPackSize.Text.Trim() != "" ? txtPurchasePricePerPackSize.Text : "0.00") - Convert.ToDouble(txtDiscount.Text.Trim() != "" ? txtDiscount.Text : "0.00")).ToString("0.00");
        }
        protected void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            txtPurchasePriceUOM.Text = (Convert.ToDouble(txtPurchasePricePerPackSize.Text.Trim() != "" ? txtPurchasePricePerPackSize.Text : "0.00") - Convert.ToDouble(txtDiscount.Text.Trim() != "" ? txtDiscount.Text : "0.00")).ToString("0.00");
        }
        private void Reset()
        {
            ddlSubCategory.SelectedIndex = ddlSubSubCategory.SelectedIndex = ddlUOM.SelectedIndex = 0;
            ddlCategoryId.SelectedIndex = 0;
            txtItemName.Text = txtDiscount.Text = txtPackSize.Text = txtPurchasePriceUOM.Text = txtSalePriceUOM.Text = txtItemQuantity.Text
                = txtItemDesc.Text = string.Empty;
        }
        void BindItemGridList(string CategoryId, string SubCategoryId, string SubSubCategoryId)
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetItemList] '" + CategoryId + "'," + SubCategoryId + ",'" + SubSubCategoryId + "',"+rbactive.SelectedValue+"";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                gvItem.DataSource = dt;
                gvItem.DataBind();
            }
            else
            {
                gvItem.DataSource = null;
                gvItem.DataBind();
            }
        }

        protected void rbactive_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindItemGridList(ddlCategoryId.SelectedValue, ddlSubCategory.SelectedValue, ddlSubSubCategory.SelectedValue);
        }
    }
}