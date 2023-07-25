using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class EODPhysicalInventory : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;//IDataReader
        bool _flag = false;
        static private int _CategoryId = 0;
        private static string companyId, siteId, _EmployeeId = string.Empty;
        #region [Physical Inventory Voucher Primary Key]
        /// <summary>
        /// Physical Inventory Voucher Primary Key
        /// </summary>
        public decimal Pk_SalesDocId
        {
            get
            {
                decimal id = 0;
                decimal.TryParse(pk_SalesDocId.Value, out id);
                return id;
            }
            set
            {
                pk_SalesDocId.Value = value.ToString();
            }
        }
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["mRoleID"].ToString().Trim() == "2")
                        btnApproved.Style["display"] = "none";
                    btnReturn.Style["display"] = "none";
                    lblMsg.Text = "";
                    if (Session["EODDt"].ToString() != "")
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }

                    if (Session["SId"].ToString() != string.Empty)
                        siteId = Session["SId"].ToString();

                    if (Session["EId"].ToString() != string.Empty)
                        _EmployeeId = Session["EId"].ToString();
                    gvbind();
                    BindItemCategory();
                    btnSubmit.Visible = true;
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void gvbind()
        {

            txtDocNo.Text = new PhysicalInventoryProvider().GenerateVoucherNoByItemCategory
                        (Session["VId"].ToString(), Session["SId"].ToString(), ItemCategoryEnum.Fuel,StockPointEnum.FrontOffice);
        }

        private void BindMilkGrid(DateTime dt, int _CategoryId, int subCategoryId = 0, int subSubCategoryId = 0)
        {
            try
            {
                dt = dt.Date;
                var voucherRecord = new PhysicalInventoryProvider().GetPhysicalInventoryVoucher(Convert.ToDateTime(txtDate.Text), _CategoryId, Session["SId"].ToString());
                var voucherRecord1 = new FrontOfficePhysicalInventoryProvider().GetPhysicalInventoryForFrontEndVoucher(Convert.ToDateTime(txtDate.Text), _CategoryId, Session["SId"].ToString());
                Pk_SalesDocId = voucherRecord.PhysicalInventoryId;
                gvFuel.DataSource = voucherRecord.PhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                      && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFuel.DataBind();

                gvFrontendTobaccoInventory.DataSource= voucherRecord1.FrontOfficePhysicalInventoryVoucherItemList.Where(cc => (cc.SubCategoryId == subCategoryId || subCategoryId == 0)
                                                       && (cc.SubSubCategoryId == subSubCategoryId || subSubCategoryId == 0)).ToList(); ;
                gvFrontendTobaccoInventory.DataBind();

                if (voucherRecord.PhysicalInventoryVoucherItemList.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvFuel.FooterRow.FindControl("lblFVolume");
                    TextBox txtFValueSold = (TextBox)gvFuel.FooterRow.FindControl("lblFValueSold");
                    foreach (GridViewRow rw in gvFuel.Rows)
                    {
                        TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");
                        TextBox txtValueSold = (TextBox)rw.FindControl("txtValueSold");
                        txtFVolume.Text = voucherRecord.PhysicalInventoryVoucherItemList.Sum(cc => cc.ItemQuantity).ToString();
                    }
                }
                if (voucherRecord.PhysicalInventoryVoucherDetailModelList.Count > 0)
                {
                    _flag = true;
                    txtDocNo.Text = voucherRecord.PhysicalInventoryDocNo;
                    btnSubmit.Style["display"] = "none";
                    btnUpdate.Style["display"] = "inline-block";
                }
                else
                {
                    _flag = false;
                    btnSubmit.Style["display"] = "inline-block";
                    btnUpdate.Style["display"] = "none";
                }
                gvbind();
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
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
            CommonFunctions.BindDropDownGeneric(result, "ItemCategoryId", "ItemCategoryName", ddlCategoryId);
        }
        private void BindSubSubCategory()
        {
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
        }
        private void BindSubCategory()
        {
            List<ItemCategoryModel> lstSubCategory = new SubCategoryProvider().GetSubCategoryForGrid()
                                                      .Where(cc => cc.ItemCategoryId == _CategoryId).ToList();
            lstSubCategory.Insert(0, new ItemCategoryModel
            {
                ItemSubCategoryId = 0,
                ItemSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubCategory, "ItemSubCategoryId", "ItemSubCategoryName", ddlSubCat);
        }
        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int categoryId = 0;
            int.TryParse(ddlCategoryId.SelectedValue, out categoryId);
            _CategoryId = categoryId;
            BindSubCategory();
            BindMilkGrid(dt, _CategoryId, 0, 0);
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            PhysicalInventoryModel physicalInventoryModel = new PhysicalInventoryModel();
            physicalInventoryModel.PhysicalInventoryId = Pk_SalesDocId;

            physicalInventoryModel.InitiateBy = _EmployeeId;
            physicalInventoryModel.InitiateComment = txtInit.Text.Trim();

            string NetSale = "", Redn = "", Refunds = "", PackSize = "";
            contran = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {
                //string txtFValueSold = ((TextBox)gvFuel.FooterRow.FindControl("lblFValueSold")).Text;
                decimal totalValue = 0;
                //decimal.TryParse(txtFValueSold, out totalValue);
                DateTime physicalInventoryDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out physicalInventoryDocDate);
                physicalInventoryModel.PhysicalInventoryDocNo = txtDocNo.Text.Trim();
                physicalInventoryModel.PhysicalInventoryDocDate = physicalInventoryDocDate;
                physicalInventoryModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                physicalInventoryModel.SiteId = siteId;

                foreach (GridViewRow rw in gvFuel.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                    Label lblFuelGrade = (Label)rw.FindControl("lblFuelGrade");//item
                    Label lblBalanceQuantity = (Label)rw.FindControl("lblBalanceQuantity");//balance quantity
                    Label lblDifferenceQuantity = (Label)rw.FindControl("lblDifferenceQuantity");//difference quantity
                    TextBox txtVolume = (TextBox)rw.FindControl("txtVolume");//qty
                    if (txtVolume.Text.Trim() == "") txtVolume.Text = "0";
                    NetSale = "0";
                    decimal soldAmount = 0, soldQty = 0, diffenceQty = 0M, balanceQty = 0M;
                    decimal.TryParse(txtVolume.Text, out soldQty);
                    //decimal.TryParse(lblDifferenceQuantity.Text, out diffenceQty);
                    decimal.TryParse(lblBalanceQuantity.Text, out balanceQty);
                    diffenceQty = soldQty - balanceQty;
                    if (soldQty > 0)
                    {
                        physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Add(new PhysicalInventoryDetailModel
                        {
                            Pk_ItemId = pk_ItemId,
                            Quantity = soldQty,
                            DifferenceQuantity = diffenceQty,
                        });
                    }
                }

                /**************************** Saving To New Physical Inventory Table ****************************************/
                /*****************************************************************************************************/

                physicalInventoryModel.TotalQuantity = physicalInventoryModel.PhysicalInventoryVoucherDetailModelList.Sum(cc => cc.Quantity);
                int screenMsgCode = new PhysicalInventoryProvider().SavePhysicalInventoryVoucher(physicalInventoryModel, _CategoryId);
                BindMilkGrid(physicalInventoryDocDate, Convert.ToInt32(ddlCategoryId.SelectedValue));
                tran.Commit(); contran.Close();
                lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch (Exception ex)
            {
                throw ex;
                //tran.Rollback();
                //lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }

        }

        protected void ddlSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subCategoryId = 0;
            int.TryParse(ddlSubCat.SelectedValue, out subCategoryId);
            // BindMilkGrid(dt, subCategoryId);
            List<ItemCategoryModel> lstSubSubCategory = new SubSubCategoryProvider().GetSubSubCategoryForGrid().Where(cc => cc.ItemSubCategoryId == subCategoryId).ToList();
            lstSubSubCategory.Insert(0, new ItemCategoryModel
            {
                SubSubCategoryId = 0,
                SubSubCategoryName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(lstSubSubCategory, "SubSubCategoryId", "SubSubCategoryName", ddlSubSubCat);
            BindSubSubCategory();
            BindMilkGrid(dt, _CategoryId, subCategoryId, 0);
        }
        protected void ddlSubSubCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime dt = new DateTime();
            if (!DateTime.TryParse(txtDate.Text, out dt)) dt = DateTime.Now;
            int subSubCategoryId = 0;
            int.TryParse(ddlSubSubCat.SelectedValue, out subSubCategoryId);
            BindMilkGrid(dt, _CategoryId, 0, subSubCategoryId);
        }
    }
}