using Data_Access;
using IMS.Helpers;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class DeoAudit : System.Web.UI.Page
    {
        string sql = "";
        SqlDatabase db;
        private const string SessionDateFromKey = "DEOAuditDateFrom";
        private const string SessionDateToKey = "DEOAuditDateTo";
        private static readonly string[] DateFormats = {
            "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMMM-yyyy", "d-MMMM-yyyy",
            "dd-MMM-yy", "d-MMM-yy", "dd MMM yyyy", "d MMM yyyy",
            "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy",
            "dd/MMM/yyyy", "d/MMM/yyyy", "MM/dd/yyyy", "M/d/yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] != null)
            {
                if (Session["mRoleID"].ToString() == "3")
                {
                    db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
                    RegisterDatePicker();
                    if (!IsPostBack)
                    {
                        if (Session["SId"] != null)
                        {
                            Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                            RestoreFilterFromSession();
                            string notice = LoadAudit();
                            SetFilterMessage();
                            ShowPendingAuditNotice(notice);
                            Session["AuditType"] = "deo";
                        }
                    }
                }
                else
                {
                    Response.Redirect("../Common/Dashboard.aspx");
                }
            }
            else
            {
                Response.Redirect("../Default.aspx");
            }
        }

        private void RegisterDatePicker()
        {
            string script = "if(window.jQuery&&jQuery.fn.datepicker){jQuery('#txtDateFrom,#txtToDate').datepicker({autoclose:true,format:'dd-M-yyyy',todayHighlight:true});}";
            ClientScript.RegisterStartupScript(GetType(), "deoAuditDatePicker", script, true);
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            string fromText = txtDateFrom.Text.Trim();
            string toText = txtToDate.Text.Trim();
            DateTime fromDate;
            DateTime toDate;
            bool hasFrom = TryParseFilterDate(fromText, out fromDate);
            bool hasTo = TryParseFilterDate(toText, out toDate);

            if (fromText.Length > 0 && !hasFrom)
            {
                ShowFilterError("Date From is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.");
                RebindSavedFilter(fromText, toText);
                return;
            }
            if (toText.Length > 0 && !hasTo)
            {
                ShowFilterError("Date To is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.");
                RebindSavedFilter(fromText, toText);
                return;
            }
            if (hasFrom && hasTo && fromDate.Date > toDate.Date)
            {
                ShowFilterError("Date From cannot be later than Date To.");
                RebindSavedFilter(fromText, toText);
                return;
            }

            if (hasFrom)
                fromText = fromDate.ToString("dd-MMM-yyyy");
            if (hasTo)
                toText = toDate.ToString("dd-MMM-yyyy");
            txtDateFrom.Text = fromText;
            txtToDate.Text = toText;
            Session[SessionDateFromKey] = fromText;
            Session[SessionDateToKey] = toText;
            string notice = LoadAudit();
            SetFilterMessage();
            ShowPendingAuditNotice(notice);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtDateFrom.Text = "";
            txtToDate.Text = "";
            lblFilterMsg.Text = "";
            Session.Remove(SessionDateFromKey);
            Session.Remove(SessionDateToKey);
            ShowPendingAuditNotice(LoadAudit());
        }

        private void ShowFilterError(string message)
        {
            lblFilterMsg.ForeColor = Color.DarkRed;
            lblFilterMsg.Text = message;
        }

        private void RebindSavedFilter(string typedFrom, string typedTo)
        {
            RestoreFilterFromSession();
            LoadAudit();
            txtDateFrom.Text = typedFrom;
            txtToDate.Text = typedTo;
        }

        private void RestoreFilterFromSession()
        {
            if (Session[SessionDateFromKey] != null)
                txtDateFrom.Text = Session[SessionDateFromKey].ToString();
            if (Session[SessionDateToKey] != null)
                txtToDate.Text = Session[SessionDateToKey].ToString();
        }

        private void ShowPendingAuditNotice(string notice)
        {
            if (string.IsNullOrEmpty(notice))
                return;
            ShowFilterError(notice);
        }

        private string LoadAudit()
        {
            sql = "EXEC [dbo].[usp_GetAuditStatusForDEO]'" + Session["SId"].ToString() + "'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            DateTime fromDate;
            DateTime toDate;
            DateTime? from = TryParseFilterDate(txtDateFrom.Text, out fromDate) ? fromDate : (DateTime?)null;
            DateTime? to = TryParseFilterDate(txtToDate.Text, out toDate) ? toDate : (DateTime?)null;
            string notice = LimitToPendingAudit(ref from, ref to);

            BindSales(FilterByDate(ds.Tables[0], from, to));
            BindTenderSales(FilterByDate(ds.Tables[1], from, to));
            BindOtherSales(FilterByDate(ds.Tables[2], from, to));
            BindInvoices(FilterByDate(ds.Tables[3], from, to));
            BindFuelInvoices(FilterByDate(ds.Tables[4], from, to));
            BindSettlement(FilterByDate(ds.Tables[5], from, to));
            BindReturnInvoices(FilterByDate(ds.Tables[6], from, to));
            BindCreditInvoice(FilterByDate(ds.Tables[7], from, to));
            BindOtherCreditinvoice(FilterByDate(ds.Tables[8], from, to));
            return notice;
        }

        private string LimitToPendingAudit(ref DateTime? from, ref DateTime? to)
        {
            DateTime pending;
            if (!AuditDateGate.IsEnabled || Session["SId"] == null || !AuditDateGate.TryGetEarliestPending(Session["SId"].ToString(), out pending))
                return null;

            DateTime allowed = AuditDateGate.AllowedThrough(pending);
            if (from.HasValue && from.Value.Date > allowed.Date)
            {
                from = pending.Date;
                to = allowed.Date;
                txtDateFrom.Text = pending.ToString("dd-MMM-yyyy");
                txtToDate.Text = allowed.ToString("dd-MMM-yyyy");
                Session[SessionDateFromKey] = txtDateFrom.Text;
                Session[SessionDateToKey] = txtToDate.Text;
                return AuditDateGate.PendingMessage(pending);
            }
            if (!to.HasValue || to.Value.Date > allowed.Date)
            {
                bool askedLater = to.HasValue && to.Value.Date > allowed.Date;
                to = allowed.Date;
                if (askedLater)
                {
                    txtToDate.Text = allowed.ToString("dd-MMM-yyyy");
                    Session[SessionDateToKey] = txtToDate.Text;
                }
                return AuditDateGate.PendingMessage(pending);
            }
            return null;
        }

        private void SetFilterMessage()
        {
            DateTime fromDate;
            DateTime toDate;
            bool hasFrom = TryParseFilterDate(txtDateFrom.Text, out fromDate);
            bool hasTo = TryParseFilterDate(txtToDate.Text, out toDate);
            if (!hasFrom && !hasTo)
            {
                lblFilterMsg.Text = "";
                return;
            }

            int count = gvCS3.Rows.Count + gvTender.Rows.Count + gvOtherSales.Rows.Count
                + gvInvoice.Rows.Count + gvFuelInvoice.Rows.Count + gvsattlement.Rows.Count
                + gvReturnInvoice.Rows.Count + gvCreditInvoice.Rows.Count + gvOtherCreditinvoice.Rows.Count;
            string range = (hasFrom ? fromDate.ToString("dd-MMM-yyyy") : "start")
                + " to "
                + (hasTo ? toDate.ToString("dd-MMM-yyyy") : "end");
            if (count == 0)
            {
                lblFilterMsg.ForeColor = Color.DarkRed;
                lblFilterMsg.Text = "No records found for " + range + ".";
            }
            else
            {
                lblFilterMsg.ForeColor = Color.DarkGreen;
                lblFilterMsg.Text = "Showing " + count + " records for " + range + ".";
            }
        }

        private DataTable FilterByDate(DataTable source, DateTime? from, DateTime? to)
        {
            if (source == null)
                return source;
            if (!from.HasValue && !to.HasValue)
                return source;

            string column = null;
            if (source.Columns.Contains("TransactionDocDate"))
                column = "TransactionDocDate";
            else if (source.Columns.Contains("ReceiptDate"))
                column = "ReceiptDate";

            if (column == null)
                return source;

            DataTable filtered = source.Clone();
            foreach (DataRow row in source.Rows)
            {
                DateTime rowDate;
                if (!TryGetRowDate(row[column], out rowDate))
                    continue;
                if (from.HasValue && rowDate.Date < from.Value.Date)
                    continue;
                if (to.HasValue && rowDate.Date > to.Value.Date)
                    continue;
                filtered.ImportRow(row);
            }
            return filtered;
        }

        private bool TryGetRowDate(object value, out DateTime date)
        {
            date = DateTime.MinValue;
            if (value == null || value == DBNull.Value)
                return false;
            if (value is DateTime)
            {
                date = (DateTime)value;
                return true;
            }
            return TryParseFilterDate(Convert.ToString(value), out date);
        }

        private bool TryParseFilterDate(string text, out DateTime date)
        {
            date = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim().TrimStart('-');
            if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            if (DateTime.TryParse(text, CultureInfo.GetCultureInfo("en-GB"), DateTimeStyles.AllowWhiteSpaces, out date))
                return true;
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out date);
        }

        void BindSales(DataTable dt)
        {
            gvCS3.DataSource = dt;
            gvCS3.DataBind();
        }
        void BindTenderSales(DataTable dt)
        {
            gvTender.DataSource = dt;
            gvTender.DataBind();
        }
        void BindOtherSales(DataTable dt)
        {
            gvOtherSales.DataSource = dt;
            gvOtherSales.DataBind();
        }
        void BindSettlement(DataTable dt)
        {
            gvsattlement.DataSource = dt;
            gvsattlement.DataBind();
        }
        void BindInvoices(DataTable dt)
        {
            gvInvoice.DataSource = dt;
            gvInvoice.DataBind();
        }
        void BindFuelInvoices(DataTable dt)
        {
            gvFuelInvoice.DataSource = dt;
            gvFuelInvoice.DataBind();
        }
        void BindReturnInvoices(DataTable dt)
        {
            gvReturnInvoice.DataSource = dt;
            gvReturnInvoice.DataBind();
        }
        void BindCreditInvoice(DataTable dt)
        {
            gvCreditInvoice.DataSource = dt;
            gvCreditInvoice.DataBind();
        }

        void BindOtherCreditinvoice(DataTable dt)
        {
            gvOtherCreditinvoice.DataSource = dt;
            gvOtherCreditinvoice.DataBind();
        }
    }
}