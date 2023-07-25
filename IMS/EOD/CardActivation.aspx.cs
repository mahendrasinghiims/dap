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
    public partial class CardActivation : System.Web.UI.Page
    {
        public List<OtherModel> ItemList
        {
            get
            {
                if (ViewState["AllItems"] != null) return ViewState["AllItems"] as List<OtherModel>;
                else return new List<OtherModel>();
            }
            set { ViewState["AllItems"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindSite();
                BindItems();

                txtActivationFee.ReadOnly = true;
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
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0 && ddlItem.SelectedIndex > 0 && !string.IsNullOrEmpty(txtActivationAmout.Text))
            {
                List<OtherModel> otherList = new List<OtherModel>();
                decimal amount = 0M, activationFee = 0M;
                decimal pkItemId = 0M;
                decimal.TryParse(txtActivationAmout.Text, out amount);
                decimal.TryParse(txtActivationFee.Text, out activationFee);
                decimal.TryParse(ddlItem.Text, out pkItemId);
                otherList = ItemList;
                otherList.Add(new OtherModel
                {
                    ItemName = txtItemName.Text.Trim(),
                    PkItemId = pkItemId,
                    ActivationAmount = amount,
                    ActivationFee=activationFee,
                    StrSessionDate = txtDate.Text.Trim(),
                    ActivationDate = Convert.ToDateTime(txtDate.Text),
                    SiteName = ddlSite.SelectedItem.Text,
                    SiteCode = ddlSite.SelectedValue,
                });
                ItemList = otherList;
                gvPhoneCardActivation.DataSource = ItemList;
                gvPhoneCardActivation.DataBind();
                if (ItemList.Count > 0)
                    btnSubmit.Visible = true;
                ResetFields();
            }
        }

        void ResetFields()
        {
            txtItemName.Text = txtActivationAmout.Text = string.Empty;
            ddlSite.SelectedIndex = 0;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ItemList.Count > 0)
            {

                List<OtherModel> otherItemList = new List<OtherModel>();
                foreach (var item in ItemList)
                {
                    OtherModel model = new OtherModel();
                    model.ActivationAmount = item.ActivationAmount;
                    model.EmployeeId = Session["EId"].ToString();
                    model.ItemName = item.ItemName;
                    model.SiteCode = item.SiteCode;
                    model.SiteName = item.SiteName;
                    model.StrSessionDate = item.StrSessionDate;
                    model.ActivationDate = item.ActivationDate;
                    model.PkItemId = item.PkItemId;
                    model.ActivationFee = item.ActivationFee;
                    otherItemList.Add(model);
                }
                int screenMsgCode = new OtherProvider().SavePhoneCardActivation(otherItemList);
                ItemList = new List<OtherModel>();
                gvPhoneCardActivation.DataSource = ItemList;
                gvPhoneCardActivation.DataBind();
                BindPhoneCardDetails();
                btnSubmit.Visible = false;
                Response.Write("<script>alert('" + ScreenMessage.GetScreenMessage(screenMsgCode) + "')</script>");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('No data found, please add items.');", true);
                return;
            }
        }

        void BindPhoneCardDetails()
        {
            string date = txtDate.Text.Trim();
            decimal itemId = 0M;
            decimal.TryParse(ddlItem.SelectedValue, out itemId);
            List<OtherModel> result = new OtherProvider().GetItemsListByDate(date, itemId);
            grdActivationDetails.DataSource = result;
            grdActivationDetails.DataBind();
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtDate.Text))
                BindPhoneCardDetails();
        }

        protected void gvPhoneCardActivation_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("DeleteRow"))
            {
                GridViewRow oItem = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                int RowIndex = oItem.RowIndex;
                string itemName = ((Label)gvPhoneCardActivation.Rows[RowIndex].Cells[1].FindControl("lblItemDesc")).Text;
                List<OtherModel> lstOthers = ItemList.ToList();
                foreach (var item in lstOthers)
                {
                    if (item.ItemName == itemName)
                    {
                        ItemList.Remove(item);
                        gvPhoneCardActivation.DataSource = ItemList;
                        gvPhoneCardActivation.DataBind();
                    }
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
                if (itemId == (decimal)OthersEnum.PhoneCard)
                {
                    txtActivationFee.ReadOnly = true;
                }
                else
                {
                    txtActivationFee.ReadOnly = false;
                }
            }
            else
            {
                txtActivationFee.ReadOnly = true;
            }
        }
    }
}