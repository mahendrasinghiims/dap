using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace IMS.EOD
{
    public partial class LotteryActivation : System.Web.UI.Page
    {
        public List<ItemModel> ItemList
        {
            get
            { if (ViewState["AllItems"] != null) return ViewState["AllItems"] as List<ItemModel>; else return new List<ItemModel>(); }
            set { ViewState["AllItems"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["mRoleID"] != null)
                {
                    if (Session["EODDt"].ToString() != "")
                    {
                        txtDate.Text = Session["EODDt"].ToString();
                    }
                    else
                    {
                        txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                    }
                    BindItemsInGrid();
                    BindEODfile();
                }
                else { Response.Redirect("../default.aspx"); }
                DisableEnable();
            }
        }
        private void DisableEnable()
        {
            DataTable dtCon = Query.ShowResult.FetchDataTable("EXEC usp_GetConsolidateStatus '" + txtDate.Text + "','" + Session["SId"].ToString() + "'");
            if (dtCon.Rows[0][0].ToString() != "0")
            {
                if (Session["mRoleID"].ToString() != "8")
                {
                    form.Style["pointer-events"] = "none";
                }
            }
        }
        public void BindEODfile()
        {
            string saleType = "Lotto";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            dlImg.DataSource = result;
            dlImg.DataBind();
        }
        private void BindItemsInGrid()
        {
            ItemList = new LottoryProvider().GetAllItemsForLottoActivation(Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            List<ItemModel> lstItems = ItemList;
            CommonFunctions.BindGridViewGeneric(lstItems, gvItems);

            //TextBox txtConvertedStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtConvertedStockInHand");
            TextBox txtPurchasedQty = (TextBox)gvItems.FooterRow.FindControl("txtPurchasedQty");
            TextBox txtStockInHand = (TextBox)gvItems.FooterRow.FindControl("txtStockInHand");
            TextBox txtTodayActivated = (TextBox)gvItems.FooterRow.FindControl("txtTodayActivated");
            //txtConvertedStockInHand.Text = lstItems.Sum(cc => Convert.ToDecimal(cc.StrStockInHand)).ToString();
            txtPurchasedQty.Text = lstItems.Sum(cc => cc.PurchasedQuantity).ToString();
            txtStockInHand.Text = lstItems.Sum(cc => cc.ItemQuantity).ToString();
            txtTodayActivated.Text = lstItems.Sum(cc => cc.CurrentQty).ToString();
            
        }

        protected void btnActivate_Click(object sender, EventArgs e)
        {
            btnActivate.Enabled = false;
            List<LottoryActivationModel> lstItem = new List<LottoryActivationModel>();
            string siteId = string.Empty;
            string sessionDate = string.Empty;
            if (Session["SId"] != null) siteId = Session["SId"].ToString();
            else siteId = "1";
            //model.SiteId = Session["SId"].ToString();
            //model.EmployeeId = Session["EId"].ToString();
            //model.CreatedBy = Session["EId"].ToString();
            sessionDate = txtDate.Text.Trim();
            foreach (GridViewRow row in gvItems.Rows)
            {
                LottoryActivationModel items = new LottoryActivationModel();
                decimal itemQuantity = 0M;
                string itemPrimaryKey = (row.FindControl("lblItemId") as Label).Text; ;
                string uomId = (row.FindControl("lblUOMId") as Label).Text; ;
                string uomName = (row.FindControl("lblUOMName") as Label).Text; ;
                string itemCompoundQty = (row.FindControl("lblCompoundValue") as Label).Text;
                string itemQty = (row.FindControl("lblActivatedQuantity") as TextBox).Text; ;
                string uomValue = (row.FindControl("txtInventoryUOM") as Label).Text;
                string employeeId = string.Empty;
                employeeId = Session["EId"].ToString();
                decimal.TryParse(itemPrimaryKey, out decimal pkItemId);
                decimal.TryParse(itemQty, out decimal quantity);
                decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);
                items.ActivationDate = Convert.ToDateTime(txtDate.Text);
                if (quantity != 0M)
                {
                    if (itemCompoundQuantity > 0M)
                        itemQuantity = quantity * itemCompoundQuantity;
                    else
                        itemQuantity = quantity;
                }
                int.TryParse(uomId, out int uom_Id);
                if (itemQuantity != 0)
                    lstItem.Add(new LottoryActivationModel { Pk_ItemId = pkItemId, InwardQuantity = itemQuantity, EmployeeId = employeeId, CreatedBy = employeeId, ActivationDate = Convert.ToDateTime(txtDate.Text) });
            }
            if (lstItem.Count > 0)
            {
                int msgCode = new LottoryProvider().SaveLottoryActivationQuantity(lstItem, sessionDate, siteId);
                //lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                BindItemsInGrid();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record Saved Successfully');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fields Cannot Be Left Blank');", true);
                return;
            }
        }
        protected void btnReturn_Click(object sender, EventArgs e)
        {
            btnActivate.Enabled = false;
            List<LottoryReturnModel> lstItem = new List<LottoryReturnModel>();
            string siteId = string.Empty;
            string sessionDate = string.Empty;
            if (Session["SId"] != null) siteId = Session["SId"].ToString();
            else siteId = "1";
            //model.SiteId = Session["SId"].ToString();
            //model.EmployeeId = Session["EId"].ToString();
            //model.CreatedBy = Session["EId"].ToString();
            sessionDate = txtDate.Text.Trim();
            foreach (GridViewRow row in gvItems.Rows)
            {
                LottoryReturnModel items = new LottoryReturnModel();
                decimal itemQuantity = 0M;
                string itemPrimaryKey = (row.FindControl("lblItemId") as Label).Text; ;
                string uomId = (row.FindControl("lblUOMId") as Label).Text; ;
                string uomName = (row.FindControl("lblUOMName") as Label).Text; ;
                string itemCompoundQty = (row.FindControl("lblCompoundValue") as Label).Text;
                string itemQty = (row.FindControl("lblReturnQuantity") as TextBox).Text; ;
                string uomValue = (row.FindControl("txtInventoryUOM") as Label).Text;
                string employeeId = string.Empty;
                employeeId = Session["EId"].ToString();
                decimal.TryParse(itemPrimaryKey, out decimal pkItemId);
                decimal.TryParse(itemQty, out decimal quantity);
                decimal.TryParse(itemCompoundQty, out decimal itemCompoundQuantity);
                items.ReturnDate = Convert.ToDateTime(txtDate.Text);
                if (quantity != 0M)
                {
                    if (itemCompoundQuantity > 0M)
                        itemQuantity = quantity * itemCompoundQuantity;
                    else
                        itemQuantity = quantity;
                }
                int.TryParse(uomId, out int uom_Id);
                if (itemQuantity != 0)
                    lstItem.Add(new LottoryReturnModel { Pk_ItemId = pkItemId, OutwardQuantity = itemQuantity, InwardQuantity = 0, EmployeeId = employeeId, CreatedBy = employeeId, ReturnDate = Convert.ToDateTime(txtDate.Text) });
            }
            if (lstItem.Count > 0)
            {
                int msgCode = new LottoryProvider().SaveLottoryReturnQuantity(lstItem, sessionDate, siteId);
                //lblMsg.Text = ScreenMessage.GetScreenMessage(msgCode);
                BindItemsInGrid();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Record Saved Successfully');", true);
                return;
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Fields Cannot Be Left Blank');", true);
                return;
            }
        }
    }
}