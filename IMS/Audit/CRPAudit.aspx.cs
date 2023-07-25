using Data_Access;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class CRPAudit : System.Web.UI.Page
    {
        SqlDatabase db;
        string sessionEntryDate = string.Empty;
        string siteId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                string SiteCode = Request.QueryString["SiteId"];
                //DateTime TDate = Convert.ToDateTime(Request.QueryString["Date"]);
                txtDate.Text = Request.QueryString["Date"].ToString();
                ddlSite.SelectedValue = SiteCode;
                BindCRPData(txtDate.Text, ddlSite.SelectedValue);
                ddlSite.Enabled = false;
                txtDate.Enabled = false;
            }
        }
        void BindCRPData(string sessionEntryDate, string siteId)
        {
            decimal actualBankDrops = 0M, cashCADBankDrop = 0M, totalCashChequeBankDrops = 0M, chequeAmount = 0M;
            var result = new AuditProvider().GetConsolidateRecordDateorSiteId(sessionEntryDate, siteId);
            if (!string.IsNullOrEmpty(sessionEntryDate) && siteId != "0")
            {
                decimal id = new AuditProvider().GetEodCashPayoutId(Convert.ToDateTime(sessionEntryDate), siteId);
                decimal bankDropId = new AuditProvider().GetEodBankDropId(Convert.ToDateTime(sessionEntryDate), siteId);
                if (id > 0M)
                {
                    result.CashPayoutId = id;
                    bool isApproved = new AuditProvider().GetStatusByCashPayoutId(id, Session["SId"].ToString());
                    if (isApproved)
                    {
                        cashPayoutStatus.Text = "Approved";
                        cashPayoutStatus.ForeColor = Color.Green;
                    }
                    else
                    {
                        cashPayoutStatus.Text = "Pending";
                        cashPayoutStatus.ForeColor = Color.Red;
                    }

                }
                else
                    cashPayoutStatus.Text = "";

                if (bankDropId > 0M)
                {
                    result.BankdropId = bankDropId;
                    bool isApproved = new AuditProvider().GetStatusByBankdropId(bankDropId);
                    if (isApproved)
                    {
                        bankDropStatus.Text = "Approved";
                        cashPayoutStatus.ForeColor = Color.Green;
                    }

                    else
                    {
                        bankDropStatus.Text = "Pending";
                        bankDropStatus.ForeColor = Color.Red;
                    }

                }
                else
                    bankDropStatus.Text = "";

            }
            if (result != null)
            {
                actualBankDrops = result.ActualBankDrop;
            }

            DataTable dtNewCash = new DataTable();
            DataColumn DocNmCash = new DataColumn("DocNmCash", typeof(string));
            DocNmCash.ColumnName = "DocNmCash";
            dtNewCash.Columns.Add(DocNmCash);
            DataColumn DocFileCash = new DataColumn("DocFileCash", typeof(string));
            DocFileCash.ColumnName = "DocFileCash";
            dtNewCash.Columns.Add(DocFileCash);
            DataColumn DocFileLink = new DataColumn("DocFileLink", typeof(string));
            DocFileLink.ColumnName = "DocFileLink";
            dtNewCash.Columns.Add(DocFileLink);

            if (result != null)
            {


                if (result.CashPaid > 0M)
                    dtNewCash.Rows.Add("Cash Payout", result.CashPaid, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Cash Payout", "0.00", result.CashPayoutId);
                if (result.CashPayoutFromDrawer > 0M)
                    dtNewCash.Rows.Add("Safe Payout", result.CashPayoutFromDrawer, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Safe Payout", "0.00", result.CashPayoutId);
                if (result.LottoPayout > 0M)
                    dtNewCash.Rows.Add("Lotto Payout", result.LottoPayout, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Lotto Payout", "0.00", result.CashPayoutId);
                if (result.ThirdPartyEmpPO > 0M)
                    dtNewCash.Rows.Add("Third parties/employee Payout", result.ThirdPartyEmpPO, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Third parties/employee Payout", "0.00");
                if (result.MgtPO > 0M)
                    dtNewCash.Rows.Add("Management Payout", result.MgtPO, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Management Payout", "0.00", result.CashPayoutId);
                if (result.GiftCertificateUSDollar > 0M)
                    dtNewCash.Rows.Add("Gift Certificate", result.GiftCertificateUSDollar, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Gift Certificate", "0.00", result.CashPayoutId);
                if (result.CashShortAddedChange > 0M)
                    dtNewCash.Rows.Add("Cash Short/Added", result.CashShortAddedChange, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Cash Short/Added", "0.00", result.CashPayoutId);
                if (result.CashPaid > 0M)
                    dtNewCash.Rows.Add("Total Cash Paid", result.CashPaid, result.CashPayoutId);
                else
                    dtNewCash.Rows.Add("Total Cash Paid", "0.00", result.CashPayoutId);

                gvCS3.DataSource = dtNewCash;
                gvCS3.DataBind();

                DataTable dtNewSD = new DataTable();
                DataColumn DocNmSD = new DataColumn("DocNmSD", typeof(string));
                DocNmSD.ColumnName = "DocNmSD";
                dtNewSD.Columns.Add(DocNmSD);
                DataColumn DocFileSD = new DataColumn("DocFileSD", typeof(string));
                DocFileSD.ColumnName = "DocFileSD";
                dtNewSD.Columns.Add(DocFileSD);
                DataColumn BankDropId = new DataColumn("BankDropId", typeof(string));
                BankDropId.ColumnName = "BankDropId";
                dtNewSD.Columns.Add(BankDropId);
                if (result != null)
                {
                    if (result.CashReceived > 0M)
                        dtNewSD.Rows.Add("Cash Received", result.CashReceived, result.BankdropId);
                    else
                        dtNewSD.Rows.Add("Cash Received", "0.00", result.BankdropId);
                    if (result.AvailBankDrop > 0M)
                        dtNewSD.Rows.Add("Available Bank Drops", result.AvailBankDrop, result.BankdropId);
                    else
                        dtNewSD.Rows.Add("Available Bank Drops", "0.00", result.BankdropId);
                }
                if (result.ActualBankDrop > 0M)
                    dtNewSD.Rows.Add("Actual Bank Drop", result.ActualBankDrop, result.BankdropId);
                else
                    dtNewSD.Rows.Add("Actual Bank Drop", "0.00", result.BankdropId);
                if (chequeAmount > 0M)
                    dtNewSD.Rows.Add("Cheque BankDrops", chequeAmount, result.BankdropId);
                else
                    dtNewSD.Rows.Add("Cheque BankDrops", "0.00", result.BankdropId);
                if (cashCADBankDrop > 0M)
                    dtNewSD.Rows.Add("Cash BankDrops", cashCADBankDrop, result.BankdropId);
                else
                    dtNewSD.Rows.Add("Cash BankDrops", "0.00", result.BankdropId);
                if (totalCashChequeBankDrops > 0M)
                    dtNewSD.Rows.Add("Total Cash/Cheque BankDrops", totalCashChequeBankDrops, result.BankdropId);
                else
                    dtNewSD.Rows.Add("Total Cash/Cheque BankDrops", "0.00", result.BankdropId);
                gvCS2.DataSource = dtNewSD;
                gvCS2.DataBind();
            }


        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            sessionEntryDate = txtDate.Text;
            ViewState["_date"] = txtDate.Text;
            BindCRPData(txtDate.Text, ddlSite.SelectedValue);

        }
        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            siteId = ddlSite.SelectedValue;
            ViewState["_siteId"] = siteId;
            BindCRPData(txtDate.Text, ddlSite.SelectedValue);

        }
    }
}