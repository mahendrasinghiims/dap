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
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class AuditPhoneCardSale : System.Web.UI.Page
    {
        static ArrayList arr = new ArrayList();
        SqlDatabase db; SqlConnection contran; SqlCommand cmd;
        String sql, field; DataSet ds; IDataReader DataReader = null;
        bool _flag = false;
        int _gvTotQty = 0;
        double _gvTotAmt = 0.00;
        static int PhoneCardSaleVoucherID = 0;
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
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Request.QueryString["VId"] != null)
                {
                    PhoneCardSaleVoucherID = Convert.ToInt32(Request.QueryString["vid"]);
                    txtDate.Text = Request.QueryString["Date"];
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();

                    Query.FillDDNon(ddlItem, "SELECT [ItemId],[Item] FROM [tbl_Item] WHERE [ItemCategoryID] IN('8','9') ORDER BY [Item]", "Item", "ItemId");
                    ddlItem.Items.Insert(0, new ListItem("---Select---", "0"));
                    bindgv();
                    fillForwardTo();
                    BindUploadedEODfile();
                    GetCurrentStatusOfTransaction();
                    FillConversation();
                    FillPhoneCardGidtCard();

                }
                else { Response.Redirect("Default.aspx"); }

            }
        }
        private void fillForwardTo()
        {
            DataTable dt = Query.ShowResult.FetchDataTable("EXEC usp_getforwardto '" + Session["EId"].ToString() + "','" + Session["SId"].ToString() + "'");
            if (dt.Rows.Count > 0)
            {

                ddlForwardTo.Items.Clear();
                ddlForwardTo.DataSource = dt;
                ddlForwardTo.DataTextField = "EmpName";
                ddlForwardTo.DataValueField = "ForwardedTo";
                ddlForwardTo.DataBind();
                ddlForwardTo.Items.Insert(0, "<-Select->");
            }
        }
        public void BindUploadedEODfile()
        {
            string saleType = "Phone Card";
            List<EODFileModel> result = new SalesDocProvider().GetEodFileLinksByDate(saleType, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            string GiftCard = "Gift Card";
            List<EODFileModel> resultGiftCard = new SalesDocProvider().GetEodFileLinksByDate(GiftCard, Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            //var final = result.Concat(resultGiftCard);

            List<EODFileModel> result1 = new SalesDocProvider().GetEodFileLinksByDateSurveyShift("Merchandise Sales", Convert.ToDateTime(txtDate.Text), Session["SId"].ToString());
            var newList = result.Concat(resultGiftCard).Concat(result1);

            dlImg.DataSource = newList;
            dlImg.DataBind();
        }
        private void GenerateDocNo()
        {
            if (Request.QueryString["v"] == null)
            {
                txtDocNo.Text = new PhoneCardProvider().GenerateVoucherNo
                     (Session["VId"].ToString(), Session["SId"].ToString());
            }
            else
            {
                txtDocNo.Text = Request.QueryString["v"].ToString();
            }
        }
        public void BindPhoneCardGrid()
        {
            try
            {

                if (Session["mDesig"].ToString().Trim() == "1")
                {
                    // Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [DEO]='" + Session["EId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                    ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                    ddlSite.SelectedValue = Session["SId"].ToString();
                }
                else
                {
                    Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [SiteCode]='" + Session["SId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                }
                var voucherRecord = new PhoneCardProvider().GetPhoneCard(txtDate.Text, ddlSite.SelectedValue);
                //txtApp1.Text = voucherRecord.Select(cc => cc.App1Comment).FirstOrDefault();
                //txtApp2.Text = voucherRecord.Select(cc => cc.App2Comment).FirstOrDefault();

                txtDocNo.Text = voucherRecord.Select(cc => cc.PhoneCardSaleVoucherNo).FirstOrDefault();
                if (string.IsNullOrEmpty(txtDocNo.Text))
                {
                    GenerateDocNo();
                }
                gvPhoneCardSale.DataSource = voucherRecord;
                gvPhoneCardSale.DataBind();
                if (gvPhoneCardSale.Rows.Count > 0)
                {
                    TextBox txtFVolume = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalQuantity");
                    TextBox lblTotal = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotal");
                    TextBox lblTotalPrice = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalPrice");
                    TextBox lblTotalActivationFee = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalActivationFee");
                    TextBox lblTotalGST = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalGST");


                    foreach (GridViewRow rw in gvPhoneCardSale.Rows)
                    {

                        txtFVolume.Text = voucherRecord.Sum(cc => cc.Quantity).ToString();
                        lblTotal.Text = voucherRecord.Sum(cc => cc.Total).ToString();
                        lblTotalPrice.Text = voucherRecord.Sum(cc => cc.Price).ToString();
                        lblTotalActivationFee.Text = voucherRecord.Sum(cc => cc.ActivationFee).ToString();// Convert.ToDecimal(lblTotalActivationFee.Text) + Convert.ToDecimal(((TextBox)rw.FindControl("lblActivationFees")).Text).ToString();
                        lblTotalGST.Text = voucherRecord.Sum(cc => cc.GST).ToString();
                    }
                }
            }
            catch (Exception ex)
            {

                lblMsg.Text = ScreenMessage.GetScreenMessage((int)ScreenMessageEnum.SomethingWentWorng);
            }

        }

        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            //GridViewRow currentRow = (GridViewRow)((TextBox)sender).Parent.Parent.Parent.Parent;
            TextBox tb = (TextBox)sender;
            GridViewRow currentRow = (GridViewRow)tb.Parent.Parent;
            //int rowindex = gvr.RowIndex;
            TextBox txtQuantity = (TextBox)currentRow.FindControl("txtQuantity");
            Label lblPrice = (Label)currentRow.FindControl("lblPrice");
            TextBox lblActivationFees = (TextBox)currentRow.FindControl("lblActivationFees");
            TextBox lblGST = (TextBox)currentRow.FindControl("lblGST");
            Label lblTotallPrice = (Label)currentRow.FindControl("lblTotallPrice");
            decimal count = Convert.ToDecimal(txtQuantity.Text);
            lblTotallPrice.Text = (Convert.ToDecimal(txtQuantity.Text) * (Convert.ToDecimal(lblPrice.Text) + Convert.ToDecimal(lblActivationFees.Text) + Convert.ToDecimal(lblGST.Text))).ToString();

            TextBox txtFVolume = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalQuantity");
            TextBox lblTotal = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotal");
            TextBox lblTotalPrice = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalPrice");
            TextBox lblTotalActivationFee = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalActivationFee");
            TextBox lblTotalGST = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalGST");
            decimal TotalActivationFee = 0;
            decimal TQty = 0;
            decimal TPrice = 0, TGST = 0;
            foreach (GridViewRow rw in gvPhoneCardSale.Rows)
            {

                //txtFVolume.Text = voucherRecord.Sum(cc => cc.Quantity).ToString();
                //lblTotal.Text = voucherRecord.Sum(cc => cc.Total).ToString();
                //lblTotalPrice.Text = voucherRecord.Sum(cc => cc.Price).ToString();
                TextBox txtafee = (TextBox)rw.FindControl("lblActivationFees");
                TextBox txtQty = (TextBox)rw.FindControl("txtQuantity");
                Label txtPrice = (Label)rw.FindControl("lblTotallPrice");
                TextBox txtgst = (TextBox)rw.FindControl("lblGST");

                TotalActivationFee = TotalActivationFee + Convert.ToDecimal(txtafee.Text);
                lblTotalActivationFee.Text = (TotalActivationFee).ToString();

                TQty = TQty + Convert.ToDecimal(txtQty.Text);
                txtFVolume.Text = TQty.ToString();

                TPrice = TPrice + Convert.ToDecimal(txtPrice.Text);
                lblTotal.Text = TPrice.ToString();

                TGST = TGST + Convert.ToDecimal(txtgst.Text);
                lblTotalGST.Text = TGST.ToString();
                //lblTotalGST.Text = voucherRecord.Sum(cc => cc.GST).ToString();
            }
        }

        private void FillPhoneCardGidtCard()
        {
            sql = "EXEC [dbo].[usp_GetPhoneCardGiftcardSale] '" + txtDate.Text + "','" + Session["SId"].ToString() + "'";
            ds = db.ExecuteDataSet(CommandType.Text, sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtPhoneCard.Text = ds.Tables[0].Rows[0]["PhoneCard"].ToString();
                txtGiftCard.Text = ds.Tables[0].Rows[0]["GiftCard"].ToString();
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (ddlItem.SelectedIndex > 0)
            {
                DataTable dtItem = new DataTable();
                DataTable dtItemSearch = new DataTable();
                dtItem = Query.ShowResult.FetchDataTable("SELECT [SiteId],[ItemId],[Item],[Pk_ItemId][PK_PhoneCardID],ISNULL([SalePricePerUOM],0) [Price],ISNULL([ActivationFee],0) ActivationFee,ISNULL([GST],0) GST,ISNULL([SalePricePerUOM],0)+ISNULL([ActivationFee],0)+ISNULL([GST],0) AS Total FROM  [tbl_Item] WHERE [ItemId]='" + ddlItem.SelectedValue + "'");
                if (dtItem != null)
                {
                    if (dtItem.Rows.Count > 0)
                    {
                        dtItemSearch = Query.ShowResult.FetchDataTable("SELECT [PhoneCardSaleVoucherID] FROM [Tbl_PhoneCardSaleVoucher] WHERE [PhoneCardSaleVoucherNo]='" + txtDocNo.Text + "' AND [StrSessionDate]='" + txtDate.Text + "'");
                        if (dtItemSearch != null)
                        {
                            if (dtItemSearch.Rows.Count > 0)
                            {
                                Query.ShowResult.DMLanguage("INSERT INTO [Tbl_PhoneCardSaleVoucherDetail]([PhoneCardSaleVoucherID],[PK_PhoneCardID],[Quantity],[Total],[ItemId],[Item],[Price],[ActivationFee],[GST],[VoucherNo],[voucherDate],[InitDate]) VALUES('" + dtItemSearch.Rows[0]["PhoneCardSaleVoucherID"].ToString() + "','" + dtItem.Rows[0]["PK_PhoneCardID"].ToString() + "','" + "1" + "','" + dtItem.Rows[0]["Total"].ToString() + "','" + dtItem.Rows[0]["ItemId"].ToString() + "','" + dtItem.Rows[0]["Item"].ToString().Replace("'", " ") + "','" + dtItem.Rows[0]["Price"].ToString() + "','" + dtItem.Rows[0]["ActivationFee"].ToString() + "','" + dtItem.Rows[0]["GST"].ToString() + "','" + txtDocNo.Text + "','" + txtDate.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");

                                Query.ShowResult.DMLanguage("UPDATE [Tbl_PhoneCardSaleVoucher] SET [TotalAmount]='" + _gvTotAmt.ToString() + "',[TotalQuantity]='" + _gvTotQty.ToString() + "',[PhoneCardSale]='" + txtPhoneCard.Text + "',[GiftCardSale]='" + txtGiftCard.Text + "' WHERE [PhoneCardSaleVoucherNo]='" + txtDocNo.Text + "' AND [StrSessionDate]='" + txtDate.Text + "'");
                                bindgv();
                            }
                            else
                            {
                                sql = "";
                                sql = "select * from [TBL_EMPLOYEEAPPROVAL] where FORM_NAME='PhoneCardSale' and [RequestedID]='1' and [SiteId]='" + Session["SId"].ToString() + "'";
                                DataReader = db.ExecuteReader(CommandType.Text, sql);
                                if (DataReader.Read())
                                {
                                    arr.Clear();
                                    arr.Add(DataReader.GetValue(5).ToString().Trim());
                                    arr.Add(DataReader.GetValue(6).ToString().Trim());
                                    arr.Add(DataReader.GetValue(7).ToString().Trim());
                                    arr.Add(DataReader.GetValue(8).ToString().Trim());
                                    arr.Add(DataReader.GetValue(9).ToString().Trim());
                                    arr.Add(DataReader.GetValue(10).ToString().Trim());
                                    arr.Add(DataReader.GetValue(14).ToString().Trim());
                                    arr.Add(DataReader.GetValue(15).ToString().Trim());

                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Approval authority details not filled. Contact Administrator.');", true);
                                    return;
                                }
                                DataReader.Close();
                                Query.ShowResult.DMLanguage("INSERT INTO [Tbl_PhoneCardSaleVoucher]([PhoneCardSaleVoucherNo],[TotalAmount],[TotalQuantity],[SiteID],[CreatedDate],[StrSessionDate],[CreatedBy],[App1],[App2],[App3],[App4],[Status],[PhoneCardSale],[GiftCardSale]) VALUES('" + txtDocNo.Text + "','" + dtItem.Rows[0]["Price"].ToString() + "','" + "1" + "','" + Session["SId"].ToString() + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "','" + txtDate.Text + "','" + Session["EId"].ToString() + "','" + arr[0].ToString() + "','" + arr[1].ToString() + "','" + arr[2].ToString() + "','" + arr[3].ToString() + "',0,'" + txtPhoneCard.Text + "','" + txtGiftCard.Text + "')");
                                dtItemSearch = Query.ShowResult.FetchDataTable("SELECT [PhoneCardSaleVoucherID] FROM [Tbl_PhoneCardSaleVoucher] WHERE [PhoneCardSaleVoucherNo]='" + txtDocNo.Text + "' AND [StrSessionDate]='" + txtDate.Text + "'");
                                if (dtItemSearch != null && dtItemSearch.Rows.Count > 0)
                                {
                                    Query.ShowResult.DMLanguage("INSERT INTO [Tbl_PhoneCardSaleVoucherDetail]([PhoneCardSaleVoucherID],[PK_PhoneCardID],[Quantity],[Total],[ItemId],[Price],[ActivationFee],[GST],[VoucherNo],[voucherDate],[InitDate]) VALUES('" + dtItemSearch.Rows[0]["PhoneCardSaleVoucherID"].ToString() + "','" + dtItem.Rows[0]["PK_PhoneCardID"].ToString() + "','" + "1" + "','" + dtItem.Rows[0]["Total"].ToString() + "','" + dtItem.Rows[0]["ItemId"].ToString() + "','" + dtItem.Rows[0]["Price"].ToString() + "','" + dtItem.Rows[0]["ActivationFee"].ToString() + "','" + dtItem.Rows[0]["GST"].ToString() + "','" + txtDocNo.Text + "','" + txtDate.Text + "','" + DateTime.Now.ToString("dd-MMM-yyyy") + "')");
                                }
                                bindgv();
                            }
                        }


                    }
                }
                FillPhoneCardGidtCard();
            }
        }
        public void bindgv()
        {
            DataTable dtSrchHead = Query.ShowResult.FetchDataTable("SELECT [PhoneCardSaleVoucherNo],[PhoneCardSale],GiftCardSale,App1Comment FROM [Tbl_PhoneCardSaleVoucher] WHERE [StrSessionDate]='" + txtDate.Text + "' AND SIteId='" + Session["SId"].ToString() + "'");// AND [SiteID]='"++"'
            if (dtSrchHead != null)
            {
                if (dtSrchHead.Rows.Count > 0)
                {
                    txtDocNo.Text = dtSrchHead.Rows[0]["PhoneCardSaleVoucherNo"].ToString();
                    txtPhoneCard.Text = dtSrchHead.Rows[0]["PhoneCardSale"].ToString();
                    txtGiftCard.Text = dtSrchHead.Rows[0]["GiftCardSale"].ToString();
                   // txtApp1.Text = dtSrchHead.Rows[0]["App1Comment"].ToString();
                }
                else
                {
                    GenerateDocNo();
                }
            }
            else
            {
                GenerateDocNo();
            }
            DataTable dtSrch = Query.ShowResult.FetchDataTable("SELECT PhoneCardSaleVoucherDetailID,b.PhoneCardSaleVoucherID,PK_PhoneCardID,Quantity,Total,a.ItemId,Price,a.ActivationFee,a.GST,VoucherNo,voucherDate,InitDate,tbl_Item.Item FROM [Tbl_PhoneCardSaleVoucherDetail] a INNER JOIN [Tbl_PhoneCardSaleVoucher] b ON a.[PhoneCardSaleVoucherID]=b.[PhoneCardSaleVoucherID] INNER JOIN tbl_Item ON a.PK_PhoneCardID=tbl_Item.Pk_ItemId WHERE b.[PhoneCardSaleVoucherNo]='" + txtDocNo.Text + "' AND b.[StrSessionDate]='" + txtDate.Text + "' AND b.SiteId='" + Session["SId"].ToString() + "'");
            if (dtSrch != null)
            {
                if (dtSrch.Rows.Count > 0)
                {
                    gvPhoneCardSale.DataSource = dtSrch;
                    gvPhoneCardSale.DataBind();
                }
                else
                {
                    gvPhoneCardSale.DataSource = gvPhoneCardSale.EmptyDataText;
                    gvPhoneCardSale.DataBind();
                }
                dtSrch.Clear();
                dtSrch = null;
            }
            if (gvPhoneCardSale.Rows.Count > 0)
            {
                TextBox txtFVolume = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalQuantity");
                TextBox lblTotal = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotal");
                TextBox lblTotalPrice = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalPrice");
                TextBox lblTotalActivationFee = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalActivationFee");
                TextBox lblTotalGST = (TextBox)gvPhoneCardSale.FooterRow.FindControl("lblTotalGST");

                txtFVolume.Text = "0";
                lblTotal.Text = "0.00";
                lblTotalPrice.Text = "0.00";
                lblTotalActivationFee.Text = "0.00";
                lblTotalGST.Text = "0.00";
                _gvTotQty = 0; _gvTotAmt = 0.00;
                foreach (GridViewRow rw in gvPhoneCardSale.Rows)
                {
                    TextBox lblPrice = (TextBox)rw.FindControl("lblPrice");
                    TextBox lblActivationFees = (TextBox)rw.FindControl("lblActivationFees");
                    TextBox lblGST = (TextBox)rw.FindControl("lblGST");
                    TextBox txtQuantity = (TextBox)rw.FindControl("txtQuantity");
                    TextBox lblTotallPrice = (TextBox)rw.FindControl("lblTotallPrice");
                    txtFVolume.Text = (Convert.ToInt32(txtFVolume.Text) + Convert.ToInt32(txtQuantity.Text)).ToString();
                    lblTotal.Text = (Convert.ToDecimal(lblTotal.Text) + Convert.ToDecimal(lblTotallPrice.Text)).ToString("0.00");//voucherRecord.Sum(cc => cc.Total).ToString();
                    lblTotalPrice.Text = (Convert.ToDecimal(lblTotalPrice.Text) + Convert.ToDecimal(lblPrice.Text)).ToString("0.00");
                    lblTotalActivationFee.Text = (Convert.ToDecimal(lblTotalActivationFee.Text) + Convert.ToDecimal(lblActivationFees.Text)).ToString("0.00"); //voucherRecord.Sum(cc => cc.ActivationFee).ToString();// Convert.ToDecimal(lblTotalActivationFee.Text) + Convert.ToDecimal(((TextBox)rw.FindControl("lblActivationFees")).Text).ToString();
                    lblTotalGST.Text = (Convert.ToDecimal(lblTotalGST.Text) + Convert.ToDecimal(lblGST.Text)).ToString("0.00");// voucherRecord.Sum(cc => cc.GST).ToString();
                    _gvTotQty += Convert.ToInt32(txtQuantity.Text);
                    _gvTotAmt += Convert.ToDouble(lblTotallPrice.Text);
                }
            }
        }

        protected void gvPhoneCardSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "gvupdate")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow rw = gvPhoneCardSale.Rows[rowIndex];
                HiddenField hfSnoDetail = (HiddenField)rw.FindControl("hfSnoDetail");
                TextBox lblActivationFees = (TextBox)rw.FindControl("lblActivationFees");
                TextBox lblGST = (TextBox)rw.FindControl("lblGST");
                TextBox lblTotallPrice = (TextBox)rw.FindControl("lblTotallPrice");
                lblActivationFees.Text = lblActivationFees.Text.Trim() == "" ? "0.00" : lblActivationFees.Text;
                lblGST.Text = lblGST.Text.Trim() == "" ? "0.00" : lblGST.Text;
                Query.ShowResult.DMLanguage("UPDATE [Tbl_PhoneCardSaleVoucherDetail] SET [ActivationFee]='" + lblActivationFees.Text + "',[GST]='" + lblGST.Text + "',[Total]='" + lblTotallPrice.Text + "' WHERE [PhoneCardSaleVoucherDetailID]='" + hfSnoDetail.Value + "'");
                string message = "Update Successfully.";
                System.Text.StringBuilder sbmail = new System.Text.StringBuilder();
                sbmail.Append("<script type = 'text/javascript'>");
                sbmail.Append("window.onload=function(){");
                sbmail.Append("alert('");
                sbmail.Append(message);
                sbmail.Append("')};");
                sbmail.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sbmail.ToString());
            }
            else if (e.CommandName == "gvdelete")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow rw = gvPhoneCardSale.Rows[rowIndex];
                HiddenField hfSnoDetail = (HiddenField)rw.FindControl("hfSnoDetail");
                //TextBox lblActivationFees = (TextBox)rw.FindControl("lblActivationFees");
                //TextBox lblGST = (TextBox)rw.FindControl("lblGST");
                //lblActivationFees.Text = lblActivationFees.Text.Trim() == "" ? "0.00" : lblActivationFees.Text;
                //lblGST.Text = lblGST.Text.Trim() == "" ? "0.00" : lblGST.Text;
                Query.ShowResult.DMLanguage("DELETE FROM [Tbl_PhoneCardSaleVoucherDetail] WHERE [PhoneCardSaleVoucherDetailID]='" + hfSnoDetail.Value + "'");
                string message = "Deleted Successfully.";
                System.Text.StringBuilder sbmail = new System.Text.StringBuilder();
                sbmail.Append("<script type = 'text/javascript'>");
                sbmail.Append("window.onload=function(){");
                sbmail.Append("alert('");
                sbmail.Append(message);
                sbmail.Append("')};");
                sbmail.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sbmail.ToString());
            }
            bindgv();
            FillPhoneCardGidtCard();
        }
        protected void lblActivationFees_TextChanged(object sender, EventArgs e)
        {
            GridViewRow row = ((GridViewRow)((TextBox)sender).NamingContainer);
            TextBox lblPrice = (TextBox)row.FindControl("lblPrice");
            TextBox lblActivationFees = (TextBox)row.FindControl("lblActivationFees");
            TextBox lblGST = (TextBox)row.FindControl("lblGST");
            TextBox lblTotallPrice = (TextBox)row.FindControl("lblTotallPrice");
            lblPrice.Text = lblPrice.Text.Trim() == "" ? "0.00" : lblPrice.Text;
            lblActivationFees.Text = lblActivationFees.Text.Trim() == "" ? "0.00" : lblActivationFees.Text;
            lblGST.Text = lblGST.Text.Trim() == "" ? "0.00" : lblGST.Text;
            lblTotallPrice.Text = (Convert.ToDouble(lblPrice.Text) + Convert.ToDouble(lblActivationFees.Text) + Convert.ToDouble(lblGST.Text)).ToString("0.00");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/EOD/PhoneSalesComp.aspx?sy=" + Request.QueryString["sy"].ToString());
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Query.ShowResult.DMLanguage("UPDATE [Tbl_PhoneCardSaleVoucher] SET [App1Comment]='" + txtInit.Text + "' WHERE [PhoneCardSaleVoucherNo]='" + txtDocNo.Text + "' AND [StrSessionDate]='" + txtDate.Text + "'");
                string message = "Saved Successfully.";
                System.Text.StringBuilder sbmail = new System.Text.StringBuilder();
                sbmail.Append("<script type = 'text/javascript'>");
                sbmail.Append("window.onload=function(){");
                sbmail.Append("alert('");
                sbmail.Append(message);
                sbmail.Append("')};");
                sbmail.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sbmail.ToString());
                //UpdateStatus();
                //InsertConversation(1, "PCS", Session["EId"].ToString());
            }
            catch (Exception ex)
            {
                string message = "Error in Saving.";
                System.Text.StringBuilder sbmail = new System.Text.StringBuilder();
                sbmail.Append("<script type = 'text/javascript'>");
                sbmail.Append("window.onload=function(){");
                sbmail.Append("alert('");
                sbmail.Append(message);
                sbmail.Append("')};");
                sbmail.Append("</script>");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", sbmail.ToString());
            }
        }
        protected void btnApproved_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=0,App2Comment='" + txtInit.Text + "', Status=3,IsApproved=1,ApprovedDate='" + System.DateTime.Now.ToString("yyyy-MM-dd") + "' where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                }
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(77, "PCS", Session["EId"].ToString()); //Forward to management
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Phone Card Sale is approved.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch (Exception ex)
            {

                tran.Rollback();
                contran.Close();
            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                if (Session["mRoleID"].ToString() == "3") // For Auditor Role
                {
                    sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=1,App1Comment='" + txtInit.Text.Trim() + "',Status=1 where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                }
                else if (Session["mRoleID"].ToString() == "4")// for Management Role
                {
                    sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=1,App2Comment='" + txtInit.Text.Trim() + "',Status=1 where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                }

                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                InsertConversation(0, "PCS", Session["EId"].ToString());
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Phone Card Sale is returned back to initiator.');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;
                btnForwardToManagement.Visible = false;
            }
            catch
            {
                tran.Rollback();
            }
        }

        protected void btnForwardToManagement_Click(object sender, EventArgs e)
        {
            if (ddlForwardTo.SelectedIndex > 0 && txtInit.Text != "")
            {
                string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
                contran = new SqlConnection(cmg);
                contran.Open();
                SqlTransaction tran = contran.BeginTransaction("mytran");
                try
                {

                    sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=0,App1Comment='" + txtInit.Text + "', Status=2 where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                    cmd = new SqlCommand(sql, contran);
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                    InsertConversation(2, "PCS", Session["EId"].ToString()); //Forward to management
                    tran.Commit();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Phone Card Sale is forward to next level.');", true);
                    btnApproved.Visible = false;
                    //btnReturn.Visible = false;
                    btnForwardToManagement.Visible = false;

                }
                catch (Exception ex)
                {
                    tran.Rollback();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Please select forward to and enter remark');", true);
            }
        }
        private void InsertConversation(int Status, string FlowType, string ForwardedBy)
        {
            try
            {

                sql = "";
                //string str = "EXEC [dbo].[usp_GetCurrentStatusBankDrops]  " + _CashPayoutId + ",'" + dtFlow.Rows[0][0].ToString() + "' " + Convert.ToInt32(Session["EId"]) + "";
                sql = "EXEC [dbo].[usp_InsertConversation]  " + PhoneCardSaleVoucherID + "," + Session["EId"].ToString() + ",'" + ddlForwardTo.SelectedValue + "','" + txtInit.Text + "','PCS'";
                bool val = Query.ShowResult.DMLanguage(sql);




            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void FillConversation()
        {
            try
            {
                sql = "";
                sql = "SELECT TransactionID,dbo.udf_Emp(ForwardedBy)ForwardedBy,dbo.udf_Emp(ForwardedTo)ForwardedTo,Remarks,Datetime FROM Tbl_Conversation WHERE TransactionType='PCS' AND TransactionID=" + PhoneCardSaleVoucherID;
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (dt.Rows.Count > 0)
                {
                    gvConversation.DataSource = dt;
                    gvConversation.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void DisableControl()
        {
            //txtInvNo.Enabled = false;
            //txtInvDate.Enabled = false;
            //txtInvAmt.Enabled = false;
            //txtInvGSTAmt.Enabled = false;
            //txtTotalInvAmount.Enabled = false;
            //ddlInvoiceList.Enabled = false;
        }
        private void UpdateStatus()
        {
            string cmg = System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString();
            contran = new SqlConnection(cmg);
            contran.Open();
            SqlTransaction tran = contran.BeginTransaction("mytran");
            try
            {

                sql = "update Tbl_PhoneCardSaleVoucher set IsReturn=0, Status=4 where  PhoneCardSaleVoucherID=" + PhoneCardSaleVoucherID;
                cmd = new SqlCommand(sql, contran);
                cmd.Transaction = tran;
                cmd.ExecuteNonQuery();
                tran.Commit();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg", "alert('Phone Card Sale is forward to next level');", true);
                btnApproved.Visible = false;
                //btnReturn.Visible = false;

            }
            catch (Exception ex)
            {
                tran.Rollback();
                contran.Close();
            }
        }
        private void GetCurrentStatusOfTransaction()
        {
            try
            {
                sql = "";
                sql = "EXEC usp_GetTransactionCurrentStatus " + PhoneCardSaleVoucherID + ",'PCS'";
                DataTable dt = Query.ShowResult.FetchDataTable(sql);
                if (Session["mRoleID"].ToString() == "3" || Session["mRoleID"].ToString() == "4")
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (Session["EId"].ToString() == dt.Rows[0]["ForwardedTo"].ToString())
                        {
                            btnApproved.Visible = true;
                            btnForwardToManagement.Visible = true;
                            btnSubmit.Visible = true;
                        }
                        else { btnApproved.Visible = false; btnForwardToManagement.Visible = false; btnSubmit.Visible = false; }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                        btnApproved.Visible = false;
                        btnForwardToManagement.Visible = false;
                    }
                }
                else if (Session["mRoleID"].ToString() == "1")
                {
                    //DisableEnable();
                    btnSubmit.Visible = false;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }
                else
                {
                    btnSubmit.Visible = true;
                    btnApproved.Visible = false;
                    btnForwardToManagement.Visible = true;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}