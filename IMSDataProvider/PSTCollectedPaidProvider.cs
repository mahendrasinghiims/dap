using IMSCommon;
using IMSCommon.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace IMSDataProvider
{
    public class PSTCollectedPaidProvider : BaseDataProvider, IPSTCollectedPaidEntry
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        private static readonly object _schemaLock = new object();
        private static bool _schemaEnsured;

        /// <summary>
        /// Adds PST adjust / totals columns if the SP was deployed before the table was altered.
        /// </summary>
        private void EnsureSchema()
        {
            if (_schemaEnsured)
                return;

            lock (_schemaLock)
            {
                if (_schemaEnsured)
                    return;

                const string sql = @"
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'InvoicePstAdjust') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD InvoicePstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'PdiPstAdjust') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD PdiPstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'OtherPstAdjust') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD OtherPstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'TotalSales') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD TotalSales DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'TotalInvoiceAmount') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD TotalInvoiceAmount DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_PSTCollectedPaid', 'PstPaidDate') IS NULL
    ALTER TABLE dbo.tbl_PSTCollectedPaid ADD PstPaidDate DATETIME NULL;
IF COL_LENGTH('dbo.tbl_Invoice', 'IsPSTPaid') IS NULL
    ALTER TABLE dbo.tbl_Invoice ADD IsPSTPaid BIT NULL;";

                using (SqlConnection cn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                _schemaEnsured = true;
            }
        }

        private static HashSet<string> _spParameterNames;
        private static bool _spParametersLoaded;

        private HashSet<string> GetSpParameterNames()
        {
            if (_spParametersLoaded)
                return _spParameterNames;

            lock (_schemaLock)
            {
                if (_spParametersLoaded)
                    return _spParameterNames;

                HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (SqlConnection cn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT p.name
FROM sys.parameters p
WHERE p.object_id = OBJECT_ID('dbo.spInsertUpdatePSTCollectedPaid');", cn))
                {
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                                names.Add(reader.GetString(0));
                        }
                    }
                }

                _spParameterNames = names;
                _spParametersLoaded = true;
                return _spParameterNames;
            }
        }

        private void AddSpParam(SqlCommand cmd, string name, object value)
        {
            HashSet<string> names = GetSpParameterNames();
            // If SP metadata unavailable, keep current behavior and add the parameter.
            if (names == null || names.Count == 0 || names.Contains(name))
            {
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
        }

        private void AddSpOutputParams(SqlCommand cmd)
        {
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@OutID", SqlDbType.Decimal).Direction = ParameterDirection.Output;
            cmd.Parameters["@OutID"].Precision = 18;
            cmd.Parameters["@OutID"].Scale = 0;
        }

        public string SaveUpdateRecord(PSTCollectedPaidEntryModel model)
        {
            EnsureSchema();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdatePSTCollectedPaid", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                AddSpParam(cmd, "@ProcId", model.ID > 0 ? 4 : 1);
                AddSpParam(cmd, "@ID", model.ID);
                AddSpParam(cmd, "@CompanyName", model.CompanyName ?? string.Empty);
                AddSpParam(cmd, "@SiteCode", model.SiteCode ?? string.Empty);
                AddSpParam(cmd, "@FromDate", model.FromDate);
                AddSpParam(cmd, "@ToDate", model.ToDate);
                AddSpParam(cmd, "@MonthNo", model.MonthNo);
                AddSpParam(cmd, "@MonthName", model.MonthName ?? string.Empty);
                AddSpParam(cmd, "@IsMonthly", model.IsMonthly);
                AddSpParam(cmd, "@SalesPstCollected", model.SalesPstCollected);
                AddSpParam(cmd, "@PdiPstCollectedReceived", model.PdiPstCollectedReceived);
                AddSpParam(cmd, "@OtherPstReceived", model.OtherPstReceived);
                AddSpParam(cmd, "@TotalPstReceived", model.TotalPstReceived);
                AddSpParam(cmd, "@InvoicePstPaid", model.InvoicePstPaid);
                AddSpParam(cmd, "@PdiPstPaid", model.PdiPstPaid);
                AddSpParam(cmd, "@OtherPstPaid", model.OtherPstPaid);
                AddSpParam(cmd, "@TotalPstPaid", model.TotalPstPaid);
                AddSpParam(cmd, "@TotalPstPayable", model.TotalPstPayable);
                AddSpParam(cmd, "@Adjustment", model.Adjustment);
                AddSpParam(cmd, "@NetPstPayable", model.NetPstPayable);
                AddSpParam(cmd, "@IsSubmitted", model.IsSubmitted);
                AddSpParam(cmd, "@InitiateBy", model.InitiateBy ?? string.Empty);
                AddSpParam(cmd, "@Remarks", model.Remarks ?? string.Empty);
                AddSpParam(cmd, "@InvoicePstAdjust", model.InvoicePstAdjusted);
                AddSpParam(cmd, "@PdiPstAdjust", model.PdiPstAdjusted);
                AddSpParam(cmd, "@OtherPstAdjust", model.OtherPstAdjusted);
                AddSpParam(cmd, "@TotalSales", model.TotalSales);
                AddSpParam(cmd, "@TotalInvoiceAmount", model.TotalInvoiceAmount);
                AddSpParam(cmd, "@PstPaidDate", (object)model.PstPaidDate ?? DBNull.Value);
                AddSpOutputParams(cmd);

                cn.Open();
                cmd.ExecuteNonQuery();

                object outIdValue = cmd.Parameters["@OutID"].Value;
                if (outIdValue != null && outIdValue != DBNull.Value)
                {
                    model.ID = Convert.ToDecimal(outIdValue);
                }

                // Persist PstPaidDate even when SP does not yet accept @PstPaidDate
                if (model.ID > 0 && model.PstPaidDate.HasValue
                    && (_spParameterNames == null || !_spParameterNames.Contains("@PstPaidDate")))
                {
                    using (SqlCommand upd = new SqlCommand(@"
UPDATE dbo.tbl_PSTCollectedPaid
SET PstPaidDate = @PstPaidDate, UpdatedDate = GETDATE()
WHERE ID = @ID;", cn))
                    {
                        upd.Parameters.AddWithValue("@PstPaidDate", model.PstPaidDate.Value);
                        upd.Parameters.AddWithValue("@ID", model.ID);
                        upd.ExecuteNonQuery();
                    }
                }

                return cmd.Parameters["@Message"].Value == null || cmd.Parameters["@Message"].Value == DBNull.Value
                    ? string.Empty
                    : cmd.Parameters["@Message"].Value.ToString();
            }
        }

        public decimal GetEntryId(string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureSchema();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1 ID
FROM dbo.tbl_PSTCollectedPaid
WHERE SiteCode = @SiteCode
  AND CONVERT(DATE, FromDate) = CONVERT(DATE, @FromDate)
  AND CONVERT(DATE, ToDate) = CONVERT(DATE, @ToDate)
ORDER BY ID DESC;", cn))
            {
                cmd.Parameters.AddWithValue("@SiteCode", siteCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cn.Open();
                object value = cmd.ExecuteScalar();
                if (value != null && value != DBNull.Value)
                    return Convert.ToDecimal(value);
            }

            return 0M;
        }

        public PSTCollectedPaidEntryModel GetEntryById(decimal id)
        {
            EnsureSchema();
            PSTCollectedPaidEntryModel model = new PSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT
    ID, CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
    SalesPstCollected, PdiPstCollectedReceived, OtherPstReceived, TotalPstReceived,
    InvoicePstPaid, PdiPstPaid, OtherPstPaid, TotalPstPaid, TotalPstPayable,
    Adjustment, NetPstPayable, IsSubmitted, InitiateBy, Remarks,
    InvoicePstAdjust, PdiPstAdjust, OtherPstAdjust, TotalSales, TotalInvoiceAmount, PstPaidDate
FROM dbo.tbl_PSTCollectedPaid
WHERE ID = @ID;", cn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cn.Open();
                try
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            MapEntryById(reader, model);
                    }
                }
                catch (SqlException)
                {
                    // Fallback when newer columns are not present yet
                    using (SqlCommand fallback = new SqlCommand(@"
SELECT
    ID, CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
    SalesPstCollected, PdiPstCollectedReceived, OtherPstReceived, TotalPstReceived,
    InvoicePstPaid, PdiPstPaid, OtherPstPaid, TotalPstPaid, TotalPstPayable,
    Adjustment, NetPstPayable, IsSubmitted, InitiateBy, Remarks
FROM dbo.tbl_PSTCollectedPaid
WHERE ID = @ID;", cn))
                    {
                        fallback.Parameters.AddWithValue("@ID", id);
                        using (SqlDataReader reader = fallback.ExecuteReader())
                        {
                            if (reader.Read())
                                MapEntryById(reader, model);
                        }
                    }
                }
            }

            return model;
        }

        private static void MapEntryById(SqlDataReader reader, PSTCollectedPaidEntryModel model)
        {
            model.ID = Convert.ToDecimal(reader["ID"]);
            model.CompanyName = reader["CompanyName"].ToString();
            model.SiteCode = reader["SiteCode"].ToString();
            model.FromDate = Convert.ToDateTime(reader["FromDate"]);
            model.ToDate = Convert.ToDateTime(reader["ToDate"]);
            model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
            model.MonthName = reader["MonthName"].ToString();
            model.IsMonthly = Convert.ToBoolean(reader["IsMonthly"]);
            model.SalesPstCollected = Convert.ToDecimal(reader["SalesPstCollected"]);
            model.PdiPstCollectedReceived = Convert.ToDecimal(reader["PdiPstCollectedReceived"]);
            model.OtherPstReceived = Convert.ToDecimal(reader["OtherPstReceived"]);
            model.TotalPstReceived = Convert.ToDecimal(reader["TotalPstReceived"]);
            model.InvoicePstPaid = Convert.ToDecimal(reader["InvoicePstPaid"]);
            model.PdiPstPaid = Convert.ToDecimal(reader["PdiPstPaid"]);
            model.OtherPstPaid = Convert.ToDecimal(reader["OtherPstPaid"]);
            model.TotalPstPaid = Convert.ToDecimal(reader["TotalPstPaid"]);
            model.TotalPstPayable = Convert.ToDecimal(reader["TotalPstPayable"]);
            model.Adjustment = Convert.ToDecimal(reader["Adjustment"]);
            model.NetPstPayable = Convert.ToDecimal(reader["NetPstPayable"]);
            model.IsSubmitted = Convert.ToBoolean(reader["IsSubmitted"]);
            model.InitiateBy = reader["InitiateBy"].ToString();
            model.Remarks = reader["Remarks"].ToString();
            model.InvoicePstAdjusted = HasColumn(reader, "InvoicePstAdjust") && reader["InvoicePstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["InvoicePstAdjust"]) : 0M;
            model.PdiPstAdjusted = HasColumn(reader, "PdiPstAdjust") && reader["PdiPstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["PdiPstAdjust"]) : 0M;
            model.OtherPstAdjusted = HasColumn(reader, "OtherPstAdjust") && reader["OtherPstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["OtherPstAdjust"]) : 0M;
            model.TotalSales = HasColumn(reader, "TotalSales") && reader["TotalSales"] != DBNull.Value
                ? Convert.ToDecimal(reader["TotalSales"]) : 0M;
            model.TotalInvoiceAmount = HasColumn(reader, "TotalInvoiceAmount") && reader["TotalInvoiceAmount"] != DBNull.Value
                ? Convert.ToDecimal(reader["TotalInvoiceAmount"]) : 0M;
            if (HasColumn(reader, "PstPaidDate") && reader["PstPaidDate"] != DBNull.Value)
            {
                model.PstPaidDate = Convert.ToDateTime(reader["PstPaidDate"]);
                model.StrPstPaidDate = model.PstPaidDate.Value.ToString("dd-MMM-yyyy");
            }
        }

        public PSTCollectedPaidSavedReportModel GetSavedReport(string companyName, string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureSchema();
            PSTCollectedPaidSavedReportModel result = new PSTCollectedPaidSavedReportModel();
            List<string> siteCodes = ParseSiteCodes(siteCode);

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                string sql = @"
SELECT
    g.ID, g.CompanyName, g.SiteCode, g.FromDate, g.ToDate, g.MonthNo, g.MonthName, g.IsMonthly,
    ISNULL(g.SalesPstCollected, 0) AS SalesPstCollected,
    ISNULL(g.PdiPstCollectedReceived, 0) AS PdiPstCollectedReceived,
    ISNULL(g.OtherPstReceived, 0) AS OtherPstReceived,
    ISNULL(g.TotalPstReceived, 0) AS TotalPstReceived,
    ISNULL(g.InvoicePstPaid, 0) AS InvoicePstPaid,
    ISNULL(g.PdiPstPaid, 0) AS PdiPstPaid,
    ISNULL(g.OtherPstPaid, 0) AS OtherPstPaid,
    ISNULL(g.TotalPstPaid, 0) AS TotalPstPaid,
    ISNULL(g.TotalPstPayable, 0) AS TotalPstPayable,
    ISNULL(g.Adjustment, 0) AS Adjustment,
    ISNULL(g.NetPstPayable, 0) AS NetPstPayable,
    ISNULL(g.IsSubmitted, 0) AS IsSubmitted,
    ISNULL(g.InvoicePstAdjust, 0) AS InvoicePstAdjust,
    ISNULL(g.PdiPstAdjust, 0) AS PdiPstAdjust,
    ISNULL(g.OtherPstAdjust, 0) AS OtherPstAdjust,
    ISNULL(g.TotalSales, 0) AS TotalSales,
    ISNULL(g.TotalInvoiceAmount, 0) AS TotalInvoiceAmount,
    g.PstPaidDate,
    g.InitiateBy, g.Remarks,
    (SELECT COUNT(1) FROM dbo.tbl_PSTCollectedPaidInvoice i WHERE i.PSTCollectedPaidID = g.ID) AS InvoiceCount
FROM dbo.tbl_PSTCollectedPaid g
WHERE ISNULL(g.IsSubmitted, 0) = 1
  AND (@CompanyName = '' OR g.CompanyName = @CompanyName)
  AND CONVERT(DATE, g.FromDate) <= CONVERT(DATE, @ToDate)
  AND CONVERT(DATE, g.ToDate) >= CONVERT(DATE, @FromDate)
ORDER BY g.FromDate DESC, g.ID DESC;";

                // Fallback if adjust columns are not yet created in DB
                string sqlWithoutAdjust = @"
SELECT
    g.ID, g.CompanyName, g.SiteCode, g.FromDate, g.ToDate, g.MonthNo, g.MonthName, g.IsMonthly,
    ISNULL(g.SalesPstCollected, 0) AS SalesPstCollected,
    ISNULL(g.PdiPstCollectedReceived, 0) AS PdiPstCollectedReceived,
    ISNULL(g.OtherPstReceived, 0) AS OtherPstReceived,
    ISNULL(g.TotalPstReceived, 0) AS TotalPstReceived,
    ISNULL(g.InvoicePstPaid, 0) AS InvoicePstPaid,
    ISNULL(g.PdiPstPaid, 0) AS PdiPstPaid,
    ISNULL(g.OtherPstPaid, 0) AS OtherPstPaid,
    ISNULL(g.TotalPstPaid, 0) AS TotalPstPaid,
    ISNULL(g.TotalPstPayable, 0) AS TotalPstPayable,
    ISNULL(g.Adjustment, 0) AS Adjustment,
    ISNULL(g.NetPstPayable, 0) AS NetPstPayable,
    ISNULL(g.IsSubmitted, 0) AS IsSubmitted,
    g.InitiateBy, g.Remarks,
    (SELECT COUNT(1) FROM dbo.tbl_PSTCollectedPaidInvoice i WHERE i.PSTCollectedPaidID = g.ID) AS InvoiceCount
FROM dbo.tbl_PSTCollectedPaid g
WHERE ISNULL(g.IsSubmitted, 0) = 1
  AND (@CompanyName = '' OR g.CompanyName = @CompanyName)
  AND CONVERT(DATE, g.FromDate) <= CONVERT(DATE, @ToDate)
  AND CONVERT(DATE, g.ToDate) >= CONVERT(DATE, @FromDate)
ORDER BY g.FromDate DESC, g.ID DESC;";

                try
                {
                    LoadSavedEntries(cn, sql, companyName, fromDate, toDate, siteCodes, result);
                }
                catch (SqlException)
                {
                    result.Entries.Clear();
                    LoadSavedEntries(cn, sqlWithoutAdjust, companyName, fromDate, toDate, siteCodes, result);
                }

                if (result.Entries.Count == 0)
                {
                    return result;
                }

                List<decimal> entryIds = new List<decimal>();
                foreach (PSTCollectedPaidEntryModel entry in result.Entries)
                {
                    entryIds.Add(entry.ID);
                }

                result.Invoices = GetInvoicesForEntryIds(cn, entryIds, siteCodes);
            }

            return result;
        }

        private static void LoadSavedEntries(
            SqlConnection cn,
            string sql,
            string companyName,
            DateTime fromDate,
            DateTime toDate,
            List<string> siteCodes,
            PSTCollectedPaidSavedReportModel result)
        {
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@CompanyName", companyName ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", fromDate.Date);
                cmd.Parameters.AddWithValue("@ToDate", toDate.Date);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PSTCollectedPaidEntryModel entry = MapEntry(reader);
                        if (siteCodes.Count == 0 || SiteCodeMatches(entry.SiteCode, siteCodes))
                        {
                            result.Entries.Add(entry);
                        }
                    }
                }
            }
        }

        public List<PSTCollectedPaidInvoiceModel> GetSavedInvoicesByEntryId(decimal pstCollectedPaidId)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                return GetInvoicesForEntryIds(cn, new List<decimal> { pstCollectedPaidId }, new List<string>());
            }
        }

        private static List<PSTCollectedPaidInvoiceModel> GetInvoicesForEntryIds(
            SqlConnection cn,
            List<decimal> entryIds,
            List<string> siteCodes)
        {
            List<PSTCollectedPaidInvoiceModel> invoices = new List<PSTCollectedPaidInvoiceModel>();
            if (entryIds == null || entryIds.Count == 0)
            {
                return invoices;
            }

            List<string> idParams = new List<string>();
            for (int i = 0; i < entryIds.Count; i++)
            {
                idParams.Add("@Id" + i);
            }

            string sql = @"
SELECT
    inv.ID,
    inv.PSTCollectedPaidID,
    inv.InvoiceID,
    inv.SiteId,
    ISNULL(s.SiteName, inv.SiteId) AS SiteName,
    inv.InvoiceDate,
    inv.InvoiceNo,
    ISNULL(inv.InvoicePSTAmount, 0) AS InvoicePSTAmount,
    ISNULL(inv.PaidPSTAmount, 0) AS PaidPSTAmount,
    e.CompanyName,
    e.FromDate,
    e.ToDate,
    ISNULL(e.Adjustment, 0) AS Adjustment
FROM dbo.tbl_PSTCollectedPaidInvoice inv
INNER JOIN dbo.tbl_PSTCollectedPaid e ON e.ID = inv.PSTCollectedPaidID
LEFT JOIN dbo.tbl_Site s ON s.SiteCode = inv.SiteId
WHERE inv.PSTCollectedPaidID IN (" + string.Join(",", idParams) + @")
ORDER BY inv.InvoiceDate, inv.InvoiceNo;";

            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                for (int i = 0; i < entryIds.Count; i++)
                {
                    cmd.Parameters.AddWithValue("@Id" + i, entryIds[i]);
                }

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string invSite = reader["SiteId"] == DBNull.Value ? string.Empty : reader["SiteId"].ToString();
                        if (siteCodes.Count > 0 && !string.IsNullOrEmpty(invSite) && !siteCodes.Contains(invSite))
                        {
                            continue;
                        }

                        DateTime? invoiceDate = reader["InvoiceDate"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["InvoiceDate"]);

                        invoices.Add(new PSTCollectedPaidInvoiceModel
                        {
                            ID = Convert.ToDecimal(reader["ID"]),
                            PSTCollectedPaidID = Convert.ToDecimal(reader["PSTCollectedPaidID"]),
                            InvoiceID = Convert.ToDecimal(reader["InvoiceID"]),
                            SiteId = invSite,
                            SiteName = reader["SiteName"] == DBNull.Value ? invSite : reader["SiteName"].ToString(),
                            InvoiceDate = invoiceDate,
                            StrInvoiceDate = invoiceDate.HasValue ? invoiceDate.Value.ToString("dd-MMM-yyyy") : string.Empty,
                            InvoiceNo = reader["InvoiceNo"] == DBNull.Value ? string.Empty : reader["InvoiceNo"].ToString(),
                            InvoicePSTAmount = Convert.ToDecimal(reader["InvoicePSTAmount"]),
                            PaidPSTAmount = Convert.ToDecimal(reader["PaidPSTAmount"]),
                            CompanyName = reader["CompanyName"] == DBNull.Value ? string.Empty : reader["CompanyName"].ToString(),
                            StrFromDate = Convert.ToDateTime(reader["FromDate"]).ToString("dd-MMM-yyyy"),
                            StrToDate = Convert.ToDateTime(reader["ToDate"]).ToString("dd-MMM-yyyy"),
                            Adjustment = Convert.ToDecimal(reader["Adjustment"])
                        });
                    }
                }
            }

            return invoices;
        }

        private static PSTCollectedPaidEntryModel MapEntry(SqlDataReader reader)
        {
            DateTime fromDate = Convert.ToDateTime(reader["FromDate"]);
            DateTime toDate = Convert.ToDateTime(reader["ToDate"]);
            return new PSTCollectedPaidEntryModel
            {
                ID = Convert.ToDecimal(reader["ID"]),
                CompanyName = reader["CompanyName"] == DBNull.Value ? string.Empty : reader["CompanyName"].ToString(),
                SiteCode = reader["SiteCode"] == DBNull.Value ? string.Empty : reader["SiteCode"].ToString(),
                FromDate = fromDate,
                ToDate = toDate,
                StrFromDate = fromDate.ToString("dd-MMM-yyyy"),
                StrToDate = toDate.ToString("dd-MMM-yyyy"),
                MonthNo = reader["MonthNo"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MonthNo"]),
                MonthName = reader["MonthName"] == DBNull.Value ? string.Empty : reader["MonthName"].ToString(),
                IsMonthly = reader["IsMonthly"] != DBNull.Value && Convert.ToBoolean(reader["IsMonthly"]),
                SalesPstCollected = Convert.ToDecimal(reader["SalesPstCollected"]),
                PdiPstCollectedReceived = Convert.ToDecimal(reader["PdiPstCollectedReceived"]),
                OtherPstReceived = Convert.ToDecimal(reader["OtherPstReceived"]),
                TotalPstReceived = Convert.ToDecimal(reader["TotalPstReceived"]),
                InvoicePstPaid = Convert.ToDecimal(reader["InvoicePstPaid"]),
                PdiPstPaid = Convert.ToDecimal(reader["PdiPstPaid"]),
                OtherPstPaid = Convert.ToDecimal(reader["OtherPstPaid"]),
                TotalPstPaid = Convert.ToDecimal(reader["TotalPstPaid"]),
                TotalPstPayable = Convert.ToDecimal(reader["TotalPstPayable"]),
                Adjustment = Convert.ToDecimal(reader["Adjustment"]),
                NetPstPayable = Convert.ToDecimal(reader["NetPstPayable"]),
                IsSubmitted = reader["IsSubmitted"] != DBNull.Value && Convert.ToBoolean(reader["IsSubmitted"]),
                InitiateBy = reader["InitiateBy"] == DBNull.Value ? string.Empty : reader["InitiateBy"].ToString(),
                Remarks = reader["Remarks"] == DBNull.Value ? string.Empty : reader["Remarks"].ToString(),
                InvoiceCount = HasColumn(reader, "InvoiceCount") && reader["InvoiceCount"] != DBNull.Value
                    ? Convert.ToInt32(reader["InvoiceCount"]) : 0,
                InvoicePstAdjusted = HasColumn(reader, "InvoicePstAdjust") && reader["InvoicePstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["InvoicePstAdjust"]) : 0M,
                PdiPstAdjusted = HasColumn(reader, "PdiPstAdjust") && reader["PdiPstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["PdiPstAdjust"]) : 0M,
                OtherPstAdjusted = HasColumn(reader, "OtherPstAdjust") && reader["OtherPstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["OtherPstAdjust"]) : 0M,
                TotalSales = HasColumn(reader, "TotalSales") && reader["TotalSales"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TotalSales"]) : 0M,
                TotalInvoiceAmount = HasColumn(reader, "TotalInvoiceAmount") && reader["TotalInvoiceAmount"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TotalInvoiceAmount"]) : 0M,
                PstPaidDate = HasColumn(reader, "PstPaidDate") && reader["PstPaidDate"] != DBNull.Value
                    ? (DateTime?)Convert.ToDateTime(reader["PstPaidDate"]) : null,
                StrPstPaidDate = HasColumn(reader, "PstPaidDate") && reader["PstPaidDate"] != DBNull.Value
                    ? Convert.ToDateTime(reader["PstPaidDate"]).ToString("dd-MMM-yyyy") : string.Empty
            };
        }

        private static List<string> ParseSiteCodes(string siteCode)
        {
            List<string> codes = new List<string>();
            if (string.IsNullOrWhiteSpace(siteCode))
            {
                return codes;
            }

            foreach (string part in siteCode.Split(','))
            {
                string code = (part ?? string.Empty).Trim();
                if (code.Length > 0 && !codes.Contains(code))
                {
                    codes.Add(code);
                }
            }

            return codes;
        }

        private static bool SiteCodeMatches(string entrySiteCode, List<string> selectedSites)
        {
            if (selectedSites == null || selectedSites.Count == 0)
            {
                return true;
            }

            List<string> entrySites = ParseSiteCodes(entrySiteCode);
            foreach (string selected in selectedSites)
            {
                if (entrySites.Contains(selected))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        public PSTCollectedPaidEntryModel GetOverlappingSubmittedEntry(string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureSchema();
            PSTCollectedPaidEntryModel model = new PSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    ID, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
    Adjustment, IsSubmitted
FROM dbo.tbl_PSTCollectedPaid
WHERE SiteCode = @SiteCode
  AND ISNULL(IsSubmitted, 0) = 1
  AND CONVERT(DATE, @FromDate) <= CONVERT(DATE, ToDate)
  AND CONVERT(DATE, @ToDate) >= CONVERT(DATE, FromDate)
ORDER BY ID DESC;", cn))
            {
                cmd.Parameters.AddWithValue("@SiteCode", siteCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.ID = Convert.ToDecimal(reader["ID"]);
                        model.FromDate = Convert.ToDateTime(reader["FromDate"]);
                        model.ToDate = Convert.ToDateTime(reader["ToDate"]);
                        model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
                        model.MonthName = reader["MonthName"].ToString();
                        model.IsMonthly = Convert.ToBoolean(reader["IsMonthly"]);
                        model.Adjustment = Convert.ToDecimal(reader["Adjustment"]);
                        model.IsSubmitted = Convert.ToBoolean(reader["IsSubmitted"]);
                    }
                }
            }

            return model;
        }
    }
}
