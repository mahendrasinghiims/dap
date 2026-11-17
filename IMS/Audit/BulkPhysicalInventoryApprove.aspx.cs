using Data_Access;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Audit
{
    public partial class BulkPhysicalInventoryApprove : Page
    {
        private const string SessionDateFromKey = "BulkPIDateFrom";
        private const string SessionDateToKey = "BulkPIDateTo";
        private static readonly string[] DateFormats = {
            "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMMM-yyyy", "d-MMMM-yyyy",
            "dd-MMM-yy", "d-MMM-yy", "dd MMM yyyy", "d MMM yyyy",
            "dd-MM-yyyy", "d-M-yyyy", "dd/MM/yyyy", "d/M/yyyy",
            "dd/MMM/yyyy", "d/MMM/yyyy", "MM/dd/yyyy", "M/d/yyyy",
            "yyyy-MM-dd", "yyyy/MM/dd"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["mRoleID"] == null)
            {
                Response.Redirect("../Default.aspx");
                return;
            }

            string roleId = Session["mRoleID"].ToString();
            if (roleId != "3" && roleId != "4")
            {
                Response.Redirect("../Common/Dashboard.aspx");
                return;
            }

            RegisterDatePicker();
            if (!IsPostBack)
            {
                txtDateFrom.Text = System.DateTime.Now.ToString();
                txtToDate.Text = System.DateTime.Now.ToString();
                RestoreFilterFromSession();
                BindPending();
            }
        }

        private void RegisterDatePicker()
        {
            string script = "if(window.jQuery&&jQuery.fn.datepicker){jQuery('#txtDateFrom,#txtToDate').datepicker({autoclose:true,format:'dd-M-yyyy',todayHighlight:true});}";
            ClientScript.RegisterStartupScript(GetType(), "bulkPiDatePicker", script, true);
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
                ShowMessage("Date From is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.", Color.DarkRed);
                return;
            }
            if (toText.Length > 0 && !hasTo)
            {
                ShowMessage("Date To is not a valid date. Use dd-MMM-yyyy, for example 16-Oct-2026.", Color.DarkRed);
                return;
            }
            if (hasFrom && hasTo && fromDate.Date > toDate.Date)
            {
                ShowMessage("Date From cannot be later than Date To.", Color.DarkRed);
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
            BindPending();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtDateFrom.Text = "";
            txtToDate.Text = "";
            lblFilterMsg.Text = "";
            Session.Remove(SessionDateFromKey);
            Session.Remove(SessionDateToKey);
            BindPending();
        }

        protected void btnApproveSelected_Click(object sender, EventArgs e)
        {
            string roleId = Session["mRoleID"].ToString();
            string employeeId = EmployeeId();
            string remark = txtRemark.Text.Trim();
            if (remark.Length == 0)
                remark = "Bulk approved";
            if (remark.Length > 500)
                remark = remark.Substring(0, 500);

            int approved = 0;
            int skipped = 0;
            var seen = new HashSet<string>();

            foreach (GridViewRow row in gvPending.Rows)
            {
                CheckBox chk = row.FindControl("chkSelect") as CheckBox;
                HiddenField hfId = row.FindControl("hfId") as HiddenField;
                HiddenField hfFlow = row.FindControl("hfFlow") as HiddenField;
                if (chk == null || !chk.Checked || hfId == null || hfFlow == null)
                    continue;

                decimal inventoryId;
                if (!decimal.TryParse(hfId.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out inventoryId) || inventoryId <= 0)
                {
                    skipped++;
                    continue;
                }

                InventoryTarget target;
                if (!TryGetTarget(hfFlow.Value, out target))
                {
                    skipped++;
                    continue;
                }

                string key = target.FlowType + "|" + inventoryId.ToString("0.################", CultureInfo.InvariantCulture);
                if (!seen.Add(key))
                    continue;

                if (ApproveOne(target, inventoryId, roleId, employeeId, remark))
                    approved++;
                else
                    skipped++;
            }

            if (approved == 0 && skipped == 0)
            {
                ShowMessage("Select at least one physical inventory form.", Color.DarkRed);
                BindPending();
                return;
            }

            string message = approved + " physical inventory form" + (approved == 1 ? "" : "s") + " approved.";
            if (skipped > 0)
                message += " " + skipped + " skipped because they are no longer waiting for your approval.";
            ShowMessage(message, approved > 0 ? Color.DarkGreen : Color.DarkRed);
            BindPending();
        }

        private void BindPending()
        {
            try
            {
                DataTable pending = LoadPending();
                gvPending.DataSource = pending;
                gvPending.DataBind();
                SetFilterMessage(pending.Rows.Count);
            }
            catch (Exception ex)
            {
                gvPending.DataSource = CreatePendingTable();
                gvPending.DataBind();
                ShowMessage(ex.Message, Color.DarkRed);
            }
        }

        private DataTable LoadPending()
        {
            DataTable result = CreatePendingTable();
            if (Session["SId"] == null)
                return result;

            string employeeId = EmployeeId();
            if (employeeId.Length == 0)
                return result;

            string sql = "EXEC [dbo].[usp_GetBulkAuditStatus_V1] '" + Session["SId"].ToString().Replace("'", "''") + "','"+txtDateFrom.Text+"','"+txtToDate.Text+"'";
            DataSet ds = Query.ShowResult.FetchDataSet(sql);
            if (ds == null || ds.Tables.Count < 3)
                return result;

            DateTime fromDate;
            DateTime toDate;
            DateTime? from = TryParseFilterDate(txtDateFrom.Text, out fromDate) ? fromDate : (DateTime?)null;
            DateTime? to = TryParseFilterDate(txtToDate.Text, out toDate) ? toDate : (DateTime?)null;
            //HashSet<string> assigned = LoadAssignedKeys(employeeId);

            foreach (DataRow source in ds.Tables[2].Rows)
            {
                string url = ColumnValue(source, "Url");
                InventoryTarget target;
                if (!TryGetTarget(FlowFromUrl(url), out target))
                    continue;

                decimal inventoryId;
                if (!decimal.TryParse(ColumnValue(source, "TransID"), NumberStyles.Any, CultureInfo.InvariantCulture, out inventoryId)
                    && !decimal.TryParse(ColumnValue(source, "TransID"), out inventoryId))
                    continue;

                DateTime rowDate;
                string dateText = ColumnValue(source, "TransactionDocDate");
                object rawDate = source.Table.Columns.Contains("TransactionDocDate") ? source["TransactionDocDate"] : null;
                if (!TryGetRowDate(rawDate, out rowDate))
                {
                    if (from.HasValue || to.HasValue)
                        continue;
                }
                else
                {
                    if (from.HasValue && rowDate.Date < from.Value.Date)
                        continue;
                    if (to.HasValue && rowDate.Date > to.Value.Date)
                        continue;
                    dateText = rowDate.ToString("dd-MMM-yyyy");
                }

                //string key = target.FlowType + "|" + inventoryId.ToString("0.################", CultureInfo.InvariantCulture);
                //if (!assigned.Contains(key))
                //    continue;
                //if (IsAlreadyApproved(target, inventoryId))
                //    continue;

                DataRow row = result.NewRow();
                row["TransID"] = inventoryId.ToString("0.################", CultureInfo.InvariantCulture);
                row["FlowType"] = target.FlowType;
                row["TransactionDocDate"] = dateText;
                row["SiteName"] = ColumnValue(source, "SiteName");
                row["SiteId"] = ColumnValue(source, "Siteid", "SiteId");
                row["FormName"] = target.FormName;
                row["ItemCategoryName"] = ColumnValue(source, "ItemCategoryName");
                row["StockPointName"] = ColumnValue(source, "StockPointName");
                row["Status"] = ColumnValue(source, "Status");
                row["Url"] = url;
                result.Rows.Add(row);
            }

            return result;
        }

        private HashSet<string> LoadAssignedKeys(string employeeId)
        {
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string sql = @"
SELECT c.TransactionID, c.TransactionType
FROM Tbl_Conversation c
INNER JOIN (
    SELECT TransactionID, TransactionType, MAX(Datetime) AS MaxDt
    FROM Tbl_Conversation
    WHERE TransactionType IN ('ALB','ALF','ATB','ATF','APIM','APIW','AOPI','AECB','AECF')
    GROUP BY TransactionID, TransactionType
) latest ON c.TransactionID = latest.TransactionID
    AND c.TransactionType = latest.TransactionType
    AND c.Datetime = latest.MaxDt
WHERE c.ForwardedTo = @employeeId";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@employeeId", SqlDbType.VarChar, 50).Value = employeeId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal inventoryId;
                        string idText = Convert.ToString(reader["TransactionID"]);
                        string flow = Convert.ToString(reader["TransactionType"]).Trim().ToUpperInvariant();
                        if (!decimal.TryParse(idText, NumberStyles.Any, CultureInfo.InvariantCulture, out inventoryId)
                            && !decimal.TryParse(idText, out inventoryId))
                            continue;
                        keys.Add(flow + "|" + inventoryId.ToString("0.################", CultureInfo.InvariantCulture));
                    }
                }
            }

            return keys;
        }

        private bool ApproveOne(InventoryTarget target, decimal inventoryId, string roleId, string employeeId, string remark)
        {
            if (!IsAssignedToEmployee(target, inventoryId, employeeId))
                return false;
            if (IsAlreadyApproved(target, inventoryId))
                return false;

            string commentColumn = roleId == "4" ? "App2Comment" : "App1Comment";
            string dateColumn = roleId == "4" ? "App2Date" : "App1Date";
            string sql = "UPDATE " + target.TableName
                + " SET IsReturn=0, " + commentColumn + "=@comment, Status=3, IsApproved=1, "
                + dateColumn + "=@today, ApprovedDate=@today WHERE " + target.IdColumn + "=@id AND ISNULL(IsApproved,0)=0";

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    int updated;
                    using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.Add("@comment", SqlDbType.VarChar, 500).Value = remark;
                        command.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                        command.Parameters.Add("@id", SqlDbType.Decimal).Value = inventoryId;
                        updated = command.ExecuteNonQuery();
                    }

                    if (updated != 1)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    using (SqlCommand command = new SqlCommand("EXEC [dbo].[usp_InsertConversation] @id, @forwardedBy, @forwardedTo, @remarks, @transactionType", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(inventoryId);
                        command.Parameters.Add("@forwardedBy", SqlDbType.VarChar, 50).Value = employeeId;
                        command.Parameters.Add("@forwardedTo", SqlDbType.VarChar, 50).Value = employeeId;
                        command.Parameters.Add("@remarks", SqlDbType.VarChar, 500).Value = remark;
                        command.Parameters.Add("@transactionType", SqlDbType.VarChar, 10).Value = target.FlowType;
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        private bool IsAssignedToEmployee(InventoryTarget target, decimal inventoryId, string employeeId)
        {
            string sql = "EXEC usp_GetTransactionCurrentStatus @id, @flow";
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Decimal).Value = inventoryId;
                command.Parameters.Add("@flow", SqlDbType.VarChar, 10).Value = target.FlowType;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;
                    int ordinal = reader.GetOrdinal("ForwardedTo");
                    return string.Equals(Convert.ToString(reader.GetValue(ordinal)).Trim(), employeeId, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private bool IsAlreadyApproved(InventoryTarget target, decimal inventoryId)
        {
            string sql = "SELECT ISNULL(IsApproved,0) FROM " + target.TableName + " WHERE " + target.IdColumn + "=@id";
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Decimal).Value = inventoryId;
                object value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                    return true;
                return Convert.ToBoolean(value);
            }
        }

        private static bool TryGetTarget(string flowType, out InventoryTarget target)
        {
            switch ((flowType ?? "").Trim().ToUpperInvariant())
            {
                case "ALB":
                    target = new InventoryTarget("ALB", "Lotto Back Office", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "ALF":
                    target = new InventoryTarget("ALF", "Lotto Front Office", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "ATB":
                    target = new InventoryTarget("ATB", "Tobacco Back Office", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "ATF":
                    target = new InventoryTarget("ATF", "Tobacco Front Office", "Tbl_FrontOfficePhysicalInventory", "FrontOfficePhysicalInventoryID");
                    return true;
                case "APIM":
                    target = new InventoryTarget("APIM", "Milk", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "APIW":
                    target = new InventoryTarget("APIW", "WWF", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "AOPI":
                    target = new InventoryTarget("AOPI", "Other", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "AECB":
                    target = new InventoryTarget("AECB", "E-Cigarette Back Office", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                case "AECF":
                    target = new InventoryTarget("AECF", "E-Cigarette Front Office", "tbl_PhysicalInventory", "PhysicalInventoryID");
                    return true;
                default:
                    target = null;
                    return false;
            }
        }

        private static string FlowFromUrl(string url)
        {
            string value = (url ?? "").ToLowerInvariant();
            if (value.Contains("auditlottoback"))
                return "ALB";
            if (value.Contains("auditlottofront"))
                return "ALF";
            if (value.Contains("tobacco_backoff") || value.Contains("tobacco_back"))
                return "ATB";
            if (value.Contains("tobacco_fontoffice") || value.Contains("tobacco_font") || value.Contains("tobacco_front"))
                return "ATF";
            if (value.Contains("auditphysicalinventorymilk"))
                return "APIM";
            if (value.Contains("auditphysicalinventorywwf"))
                return "APIW";
            if (value.Contains("physicalinventory_other"))
                return "AOPI";
            if (value.Contains("e_cigback") || value.Contains("ecigback"))
                return "AECB";
            if (value.Contains("e_cigfront") || value.Contains("ecigfront"))
                return "AECF";
            return null;
        }

        private static DataTable CreatePendingTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("TransID");
            table.Columns.Add("FlowType");
            table.Columns.Add("TransactionDocDate");
            table.Columns.Add("SiteName");
            table.Columns.Add("SiteId");
            table.Columns.Add("FormName");
            table.Columns.Add("ItemCategoryName");
            table.Columns.Add("StockPointName");
            table.Columns.Add("Status");
            table.Columns.Add("Url");
            return table;
        }

        private void SetFilterMessage(int count)
        {
            DateTime fromDate;
            DateTime toDate;
            bool hasFrom = TryParseFilterDate(txtDateFrom.Text, out fromDate);
            bool hasTo = TryParseFilterDate(txtToDate.Text, out toDate);
            string waiting = count + " physical inventory form" + (count == 1 ? "" : "s") + " waiting for your approval";
            if (!hasFrom && !hasTo)
            {
                ShowMessage(waiting + ".", count == 0 ? Color.DarkRed : Color.DarkGreen);
                return;
            }

            string range = (hasFrom ? fromDate.ToString("dd-MMM-yyyy") : "start")
                + " to "
                + (hasTo ? toDate.ToString("dd-MMM-yyyy") : "end");
            ShowMessage(waiting + " for " + range + ".", count == 0 ? Color.DarkRed : Color.DarkGreen);
        }

        private void ShowMessage(string message, Color color)
        {
            lblFilterMsg.ForeColor = color;
            lblFilterMsg.Text = message;
        }

        private void RestoreFilterFromSession()
        {
            if (Session[SessionDateFromKey] != null)
                txtDateFrom.Text = Session[SessionDateFromKey].ToString();
            if (Session[SessionDateToKey] != null)
                txtToDate.Text = Session[SessionDateToKey].ToString();
        }

        private string EmployeeId()
        {
            object value = Session["EId"] ?? Session["EID"];
            return value == null ? "" : value.ToString().Trim();
        }

        private static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMS"].ToString());
            connection.Open();
            return connection;
        }

        private static string ColumnValue(DataRow row, params string[] names)
        {
            foreach (string name in names)
            {
                if (row.Table.Columns.Contains(name) && row[name] != DBNull.Value)
                    return Convert.ToString(row[name]).Trim();
            }
            return "";
        }

        private static bool TryGetRowDate(object value, out DateTime date)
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

        private static bool TryParseFilterDate(string text, out DateTime date)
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

        private sealed class InventoryTarget
        {
            public InventoryTarget(string flowType, string formName, string tableName, string idColumn)
            {
                FlowType = flowType;
                FormName = formName;
                TableName = tableName;
                IdColumn = idColumn;
            }

            public string FlowType { get; private set; }
            public string FormName { get; private set; }
            public string TableName { get; private set; }
            public string IdColumn { get; private set; }
        }
    }
}
