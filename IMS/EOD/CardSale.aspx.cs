using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class CardSale : System.Web.UI.Page
    {
        #region [Sales Document Voucher Primary Key]
        /// <summary>
        /// Sales Document Voucher Primary Key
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
                BindSite();
                BindItems();
                GenerateDocNo();
                if (Session["mRoleID"] != null)
                {
                    if (Session["DEODt"].ToString() != "")
                    {
                        txtDate.Text = Session["DEODt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }

                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
        private void GenerateDocNo()
        {
            if (ddlItem.SelectedIndex > 0)
            {
                decimal pkItemId = 0M;
                decimal.TryParse(ddlItem.SelectedValue, out pkItemId);
                txtDocNo.Text = new OtherProvider().GenerateVoucherNoByItemCategory
                     (Session["VId"].ToString(), Session["SId"].ToString(), pkItemId);
            }
        }
        public void BindItems()
        {
            List<ItemModel> result = new OtherProvider().GetItems().Skip(6).ToList();
            result.Insert(0, new ItemModel
            {
                Pk_ItemId = 0,
                Item = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(result, "Pk_ItemId", "Item", ddlItem);
        }
        public void BindSite()
        {
            List<OtherModel> result = new OtherProvider().GetSiteList();
            result.Insert(0, new OtherModel
            {
                SiteCode = "0",
                SiteName = "--Select--"
            });
            CommonFunctions.BindDropDownGeneric(result, "SiteCode", "SiteName", ddlSite);
        }
        void BindPhoneCardDetails()
        {
            string date = txtDate.Text.Trim();
            decimal itemId = 0M;
            decimal.TryParse(ddlItem.SelectedValue, out itemId);

            if (itemId > 0M)
            {
                List<OtherModel> result = new OtherProvider().GetItemsListByDate(date, itemId);
                if (result.Count > 0)
                {
                    gvCardItems.DataSource = result;
                    gvCardItems.DataBind();
                    TextBox txtTotalActivationFee = (TextBox)gvCardItems.FooterRow.FindControl("lblTotalActivationFee");
                    TextBox txtTotalActivation = (TextBox)gvCardItems.FooterRow.FindControl("lblTotalActivation");
                    txtTotalActivationFee.Text = result.Sum(cc => cc.ActivationFee).ToString();
                    txtTotalActivation.Text = result.Sum(cc => cc.ActivationAmount).ToString();
                    lblTotalActivation.Text = new OtherProvider().GetGrandTotalOfActivationAmt(date).ToString("#.##") + " $ ";
                    dvGrandTotal.Visible = true;
                    btnSubmit.Visible = true;
                }
                else
                {
                    gvCardItems.DataSource = null;
                    gvCardItems.DataBind();
                    dvGrandTotal.Visible = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No records found.');", true);
                    return;
                }
            }

        }
        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlItem.SelectedIndex > 0)
            {
                decimal itemId = 0M;
                decimal.TryParse(ddlItem.SelectedValue, out itemId);
                BindPhoneCardDetails();
                GenerateDocNo();
            }
            else
            {
                txtDocNo.Text = string.Empty;
                gvCardItems.DataSource = null;
                gvCardItems.DataBind();
                btnSubmit.Visible = false;
            }
        }
        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDate.Text))
                BindPhoneCardDetails();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            OtherModel salesDocVoucherModel = new OtherModel();
            salesDocVoucherModel.CardActivationId = Pk_SalesDocId;
            salesDocVoucherModel.EmployeeId = Session["EId"].ToString();
            decimal pkItemId = 0M;
            decimal.TryParse(ddlItem.SelectedValue, out pkItemId);
            try
            {
                DateTime salesDocDate = new DateTime();
                DateTime.TryParse(txtDate.Text, out salesDocDate);
                salesDocVoucherModel.CardSaleDocVoucher = txtDocNo.Text.Trim();
                salesDocVoucherModel.VoucherDate = salesDocDate;
                salesDocVoucherModel.StrSessionDate = txtDate.Text.Trim();
                salesDocVoucherModel.CompId = Session["VId"] != null ? Session["VId"].ToString() : string.Empty;
                salesDocVoucherModel.SiteCode = ddlSite.SelectedValue;
                foreach (GridViewRow rw in gvCardItems.Rows)
                {
                    decimal pk_ItemId = 0;
                    HiddenField hdfPk_ItemId = (HiddenField)rw.FindControl("hdfItemId");//itemId
                    decimal.TryParse(hdfPk_ItemId.Value, out pk_ItemId);
                    Label lblFuelGrade = (Label)rw.FindControl("lblItemName");//item
                    TextBox txtSoldAmount = (TextBox)rw.FindControl("txtSoldAmount");//totamt
                    string txtItemName = ((Label)rw.FindControl("lblItemName")).Text;
                    if (txtSoldAmount.Text.Trim() == "") txtSoldAmount.Text = "0";
                    decimal soldAmount = 0;
                    decimal.TryParse(txtSoldAmount.Text, out soldAmount);
                    if (soldAmount > 0)
                    {
                        salesDocVoucherModel.SalesDocVoucherDetailModelList.Add(new OtherModel
                        {
                            CardActivationId = pk_ItemId,
                            SoldAmount = soldAmount,
                            ItemName = txtItemName,
                        });
                    }
                }

                /**************************** Saving To New Sales Doc Table ****************************************/
                /*****************************************************************************************************/

                salesDocVoucherModel.TotalAmount = salesDocVoucherModel.SalesDocVoucherDetailModelList.Sum(cc => cc.SoldAmount);
                int screenMsgCode = new OtherProvider().SaveDocVoucher(salesDocVoucherModel, pkItemId);
                lblMsg.Text = ScreenMessage.GetScreenMessage(screenMsgCode);
            }
            catch
            {
                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }

        }
    }
}