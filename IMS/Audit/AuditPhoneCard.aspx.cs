using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditPhoneCard : System.Web.UI.Page
    {
        decimal pK_phoneCardId = 0M;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                BindGrid();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            PhoneCardModel model = new PhoneCardModel();
            decimal activationfee = 0M, gst = 0M, rate = 0M;
            if (!string.IsNullOrEmpty(txtItemName.Text))
                model.PhoneCard = txtItemName.Text.Trim();
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter item name!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtActivationFee.Text))
            {
                decimal.TryParse(txtActivationFee.Text.Trim(), out activationfee);
                model.ActivationFee = activationfee;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter activation fee!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtGST.Text))
            {
                decimal.TryParse(txtGST.Text.Trim(), out gst);
                model.GST = gst;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter gst amount!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtItemRate.Text))
            {
                decimal.TryParse(txtItemRate.Text.Trim(), out rate);
                model.Price = rate;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter item price!');", true);
                return;
            }
            model.CreatedBy = Session["EId"].ToString();
            model.StrCreatedDate = DateTime.Now.ToString("dd-MMM-yyyy");
            var messageCode = new PhoneCardProvider().SaveUpdatePhoneCard(model);
            if (messageCode > 0)
            {
                ResetFields();
                BindGrid();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record saved successfully!');", true);
                return;
            }
        }
        public void BindGrid()
        {
            List<PhoneCardSalesDocVoucherDetailModel> lst = new PhoneCardProvider().GetPhoneCard("", "");
            grdItem.DataSource = lst;
            grdItem.DataBind();
        }
        public void ResetFields()
        {
            txtActivationFee.Text = txtGST.Text = txtItemName.Text = txtItemRate.Text = string.Empty;
            ViewState["PK_PhoneCardId"] = 0;
            btnSave.Style["display"] = "inline-block";
            btnUpdate.Style["display"] = "none";
            btnDel.Style["display"] = "none";
        }

        protected void grdItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            btnSave.Style["display"] = "none";
            btnUpdate.Style["display"] = "inline-block";
            btnDel.Style["display"] = "inline-block";
            HiddenField pK_PhoneCardId = (HiddenField)grdItem.Rows[Convert.ToInt32(e.CommandArgument)].FindControl("PK_PhoneCardId");
            ViewState["PK_PhoneCardId"] = Convert.ToDecimal(pK_PhoneCardId.Value);
            pK_phoneCardId = Convert.ToDecimal(ViewState["PK_PhoneCardId"]);
            PhoneCardModel model = new PhoneCardProvider().GetItemByItemId(pK_phoneCardId);
            if (model != null)
            {
                txtActivationFee.Text = model.ActivationFee.ToString("#.##");
                txtGST.Text = model.GST.ToString("#.##");
                txtItemName.Text = model.PhoneCard;
                txtItemRate.Text = model.Price.ToString("#.##");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            PhoneCardModel model = new PhoneCardModel();
            decimal activationfee = 0M, gst = 0M, rate = 0M;
            model.PK_PhoneCardId = Convert.ToInt64(ViewState["PK_PhoneCardId"]);
            if (!string.IsNullOrEmpty(txtItemName.Text))
                model.PhoneCard = txtItemName.Text.Trim();
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter item name!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtActivationFee.Text))
            {
                decimal.TryParse(txtActivationFee.Text.Trim(), out activationfee);
                model.ActivationFee = activationfee;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter activation fee!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtGST.Text))
            {
                decimal.TryParse(txtGST.Text.Trim(), out gst);
                model.GST = gst;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter gst amount!');", true);
                return;
            }
            if (!string.IsNullOrEmpty(txtItemRate.Text))
            {
                decimal.TryParse(txtItemRate.Text.Trim(), out rate);
                model.Price = rate;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please enter item price!');", true);
                return;
            }
            model.CreatedBy = Session["EId"].ToString();
            model.StrCreatedDate = DateTime.Now.ToString("dd-MMM-yyyy");
            var messageCode = new PhoneCardProvider().SaveUpdatePhoneCard(model);
            if (messageCode > 0)
            {
                ResetFields();
                BindGrid();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record updated successfully!');", true);
                return;
            }
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            PhoneCardModel model = new PhoneCardModel();
            pK_phoneCardId = Convert.ToDecimal(ViewState["PK_PhoneCardId"]);
            var msgCode = PhoneCardProvider.DeleteItem(pK_phoneCardId);
            if (msgCode > 0)
            {
                ResetFields();
                BindGrid();
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(msgCode) + "')</script>");
            }

        }
    }
}