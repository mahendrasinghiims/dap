using IMSCommon;
using IMSCommon.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace IMSDataProvider
{
    public class GSTCollectedPaidProvider : BaseDataProvider, IGSTCollectedPaidEntry
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        private static readonly object _schemaLock = new object();
        private static bool _schemaEnsured;

        /// <summary>
        /// Adds GST adjust / totals columns if the SP was deployed before the table was altered.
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
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'InvoiceGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD InvoiceGstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'PdiGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD PdiGstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'OtherGstAdjust') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD OtherGstAdjust DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalSales') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalSales DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'TotalInvoiceAmount') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD TotalInvoiceAmount DECIMAL(18, 2) NULL;
IF COL_LENGTH('dbo.tbl_GSTCollectedPaid', 'GstPaidDate') IS NULL
    ALTER TABLE dbo.tbl_GSTCollectedPaid ADD GstPaidDate DATETIME NULL;
IF COL_LENGTH('dbo.tbl_Invoice', 'IsGSTPaid') IS NULL
    ALTER TABLE dbo.tbl_Invoice ADD IsGSTPaid BIT NULL;";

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
WHERE p.object_id = OBJECT_ID('dbo.spInsertUpdateGSTCollectedPaid');", cn))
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

        public string SaveUpdateRecord(GSTCollectedPaidEntryModel model)
        {
            EnsureSchema();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdateGSTCollectedPaid", cn))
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
                AddSpParam(cmd, "@SalesGstCollected", model.SalesGstCollected);
                AddSpParam(cmd, "@PdiGstCollectedReceived", model.PdiGstCollectedReceived);
                AddSpParam(cmd, "@OtherGstReceived", model.OtherGstReceived);
                AddSpParam(cmd, "@TotalGstReceived", model.TotalGstReceived);
                AddSpParam(cmd, "@InvoiceGstPaid", model.InvoiceGstPaid);
                AddSpParam(cmd, "@PdiGstPaid", model.PdiGstPaid);
                AddSpParam(cmd, "@OtherGstPaid", model.OtherGstPaid);
                AddSpParam(cmd, "@TotalGstPaid", model.TotalGstPaid);
                AddSpParam(cmd, "@TotalGstPayable", model.TotalGstPayable);
                AddSpParam(cmd, "@Adjustment", model.Adjustment);
                AddSpParam(cmd, "@NetGstPayable", model.NetGstPayable);
                AddSpParam(cmd, "@IsSubmitted", model.IsSubmitted);
                AddSpParam(cmd, "@InitiateBy", model.InitiateBy ?? string.Empty);
                AddSpParam(cmd, "@Remarks", model.Remarks ?? string.Empty);
                AddSpParam(cmd, "@InvoiceGstAdjust", model.InvoiceGstAdjusted);
                AddSpParam(cmd, "@PdiGstAdjust", model.PdiGstAdjusted);
                AddSpParam(cmd, "@OtherGstAdjust", model.OtherGstAdjusted);
                AddSpParam(cmd, "@TotalSales", model.TotalSales);
                AddSpParam(cmd, "@TotalInvoiceAmount", model.TotalInvoiceAmount);
                AddSpParam(cmd, "@GstPaidDate", (object)model.GstPaidDate ?? DBNull.Value);
                AddSpOutputParams(cmd);

                cn.Open();
                cmd.ExecuteNonQuery();

                object outIdValue = cmd.Parameters["@OutID"].Value;
                if (outIdValue != null && outIdValue != DBNull.Value)
                {
                    model.ID = Convert.ToDecimal(outIdValue);
                }

                // Persist GstPaidDate even when SP does not yet accept @GstPaidDate
                if (model.ID > 0 && model.GstPaidDate.HasValue
                    && (_spParameterNames == null || !_spParameterNames.Contains("@GstPaidDate")))
                {
                    using (SqlCommand upd = new SqlCommand(@"
UPDATE dbo.tbl_GSTCollectedPaid
SET GstPaidDate = @GstPaidDate, UpdatedDate = GETDATE()
WHERE ID = @ID;", cn))
                    {
                        upd.Parameters.AddWithValue("@GstPaidDate", model.GstPaidDate.Value);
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
FROM dbo.tbl_GSTCollectedPaid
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

        public GSTCollectedPaidEntryModel GetEntryById(decimal id)
        {
            EnsureSchema();
            GSTCollectedPaidEntryModel model = new GSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT
    ID, CompanyName, SiteCode, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
    SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
    InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
    Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks,
    InvoiceGstAdjust, PdiGstAdjust, OtherGstAdjust, TotalSales, TotalInvoiceAmount, GstPaidDate
FROM dbo.tbl_GSTCollectedPaid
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
    SalesGstCollected, PdiGstCollectedReceived, OtherGstReceived, TotalGstReceived,
    InvoiceGstPaid, PdiGstPaid, OtherGstPaid, TotalGstPaid, TotalGstPayable,
    Adjustment, NetGstPayable, IsSubmitted, InitiateBy, Remarks
FROM dbo.tbl_GSTCollectedPaid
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

        private static void MapEntryById(SqlDataReader reader, GSTCollectedPaidEntryModel model)
        {
            model.ID = Convert.ToDecimal(reader["ID"]);
            model.CompanyName = reader["CompanyName"].ToString();
            model.SiteCode = reader["SiteCode"].ToString();
            model.FromDate = Convert.ToDateTime(reader["FromDate"]);
            model.ToDate = Convert.ToDateTime(reader["ToDate"]);
            model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
            model.MonthName = reader["MonthName"].ToString();
            model.IsMonthly = Convert.ToBoolean(reader["IsMonthly"]);
            model.SalesGstCollected = Convert.ToDecimal(reader["SalesGstCollected"]);
            model.PdiGstCollectedReceived = Convert.ToDecimal(reader["PdiGstCollectedReceived"]);
            model.OtherGstReceived = Convert.ToDecimal(reader["OtherGstReceived"]);
            model.TotalGstReceived = Convert.ToDecimal(reader["TotalGstReceived"]);
            model.InvoiceGstPaid = Convert.ToDecimal(reader["InvoiceGstPaid"]);
            model.PdiGstPaid = Convert.ToDecimal(reader["PdiGstPaid"]);
            model.OtherGstPaid = Convert.ToDecimal(reader["OtherGstPaid"]);
            model.TotalGstPaid = Convert.ToDecimal(reader["TotalGstPaid"]);
            model.TotalGstPayable = Convert.ToDecimal(reader["TotalGstPayable"]);
            model.Adjustment = Convert.ToDecimal(reader["Adjustment"]);
            model.NetGstPayable = Convert.ToDecimal(reader["NetGstPayable"]);
            model.IsSubmitted = Convert.ToBoolean(reader["IsSubmitted"]);
            model.InitiateBy = reader["InitiateBy"].ToString();
            model.Remarks = reader["Remarks"].ToString();
            model.InvoiceGstAdjusted = HasColumn(reader, "InvoiceGstAdjust") && reader["InvoiceGstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["InvoiceGstAdjust"]) : 0M;
            model.PdiGstAdjusted = HasColumn(reader, "PdiGstAdjust") && reader["PdiGstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["PdiGstAdjust"]) : 0M;
            model.OtherGstAdjusted = HasColumn(reader, "OtherGstAdjust") && reader["OtherGstAdjust"] != DBNull.Value
                ? Convert.ToDecimal(reader["OtherGstAdjust"]) : 0M;
            model.TotalSales = HasColumn(reader, "TotalSales") && reader["TotalSales"] != DBNull.Value
                ? Convert.ToDecimal(reader["TotalSales"]) : 0M;
            model.TotalInvoiceAmount = HasColumn(reader, "TotalInvoiceAmount") && reader["TotalInvoiceAmount"] != DBNull.Value
                ? Convert.ToDecimal(reader["TotalInvoiceAmount"]) : 0M;
            if (HasColumn(reader, "GstPaidDate") && reader["GstPaidDate"] != DBNull.Value)
            {
                model.GstPaidDate = Convert.ToDateTime(reader["GstPaidDate"]);
                model.StrGstPaidDate = model.GstPaidDate.Value.ToString("dd-MMM-yyyy");
            }
        }

        public GSTCollectedPaidSavedReportModel GetSavedReport(string companyName, string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureSchema();
            GSTCollectedPaidSavedReportModel result = new GSTCollectedPaidSavedReportModel();
            List<string> siteCodes = ParseSiteCodes(siteCode);

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                string sql = @"
SELECT
    g.ID, g.CompanyName, g.SiteCode, g.FromDate, g.ToDate, g.MonthNo, g.MonthName, g.IsMonthly,
    ISNULL(g.SalesGstCollected, 0) AS SalesGstCollected,
    ISNULL(g.PdiGstCollectedReceived, 0) AS PdiGstCollectedReceived,
    ISNULL(g.OtherGstReceived, 0) AS OtherGstReceived,
    ISNULL(g.TotalGstReceived, 0) AS TotalGstReceived,
    ISNULL(g.InvoiceGstPaid, 0) AS InvoiceGstPaid,
    ISNULL(g.PdiGstPaid, 0) AS PdiGstPaid,
    ISNULL(g.OtherGstPaid, 0) AS OtherGstPaid,
    ISNULL(g.TotalGstPaid, 0) AS TotalGstPaid,
    ISNULL(g.TotalGstPayable, 0) AS TotalGstPayable,
    ISNULL(g.Adjustment, 0) AS Adjustment,
    ISNULL(g.NetGstPayable, 0) AS NetGstPayable,
    ISNULL(g.IsSubmitted, 0) AS IsSubmitted,
    ISNULL(g.InvoiceGstAdjust, 0) AS InvoiceGstAdjust,
    ISNULL(g.PdiGstAdjust, 0) AS PdiGstAdjust,
    ISNULL(g.OtherGstAdjust, 0) AS OtherGstAdjust,
    ISNULL(g.TotalSales, 0) AS TotalSales,
    ISNULL(g.TotalInvoiceAmount, 0) AS TotalInvoiceAmount,
    g.GstPaidDate,
    g.InitiateBy, g.Remarks,
    (SELECT COUNT(1) FROM dbo.tbl_GSTCollectedPaidInvoice i WHERE i.GSTCollectedPaidID = g.ID) AS InvoiceCount
FROM dbo.tbl_GSTCollectedPaid g
WHERE ISNULL(g.IsSubmitted, 0) = 1
  AND (@CompanyName = '' OR g.CompanyName = @CompanyName)
  AND CONVERT(DATE, g.FromDate) <= CONVERT(DATE, @ToDate)
  AND CONVERT(DATE, g.ToDate) >= CONVERT(DATE, @FromDate)
ORDER BY g.FromDate DESC, g.ID DESC;";

                // Fallback if adjust columns are not yet created in DB
                string sqlWithoutAdjust = @"
SELECT
    g.ID, g.CompanyName, g.SiteCode, g.FromDate, g.ToDate, g.MonthNo, g.MonthName, g.IsMonthly,
    ISNULL(g.SalesGstCollected, 0) AS SalesGstCollected,
    ISNULL(g.PdiGstCollectedReceived, 0) AS PdiGstCollectedReceived,
    ISNULL(g.OtherGstReceived, 0) AS OtherGstReceived,
    ISNULL(g.TotalGstReceived, 0) AS TotalGstReceived,
    ISNULL(g.InvoiceGstPaid, 0) AS InvoiceGstPaid,
    ISNULL(g.PdiGstPaid, 0) AS PdiGstPaid,
    ISNULL(g.OtherGstPaid, 0) AS OtherGstPaid,
    ISNULL(g.TotalGstPaid, 0) AS TotalGstPaid,
    ISNULL(g.TotalGstPayable, 0) AS TotalGstPayable,
    ISNULL(g.Adjustment, 0) AS Adjustment,
    ISNULL(g.NetGstPayable, 0) AS NetGstPayable,
    ISNULL(g.IsSubmitted, 0) AS IsSubmitted,
    g.InitiateBy, g.Remarks,
    (SELECT COUNT(1) FROM dbo.tbl_GSTCollectedPaidInvoice i WHERE i.GSTCollectedPaidID = g.ID) AS InvoiceCount
FROM dbo.tbl_GSTCollectedPaid g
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
                foreach (GSTCollectedPaidEntryModel entry in result.Entries)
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
            GSTCollectedPaidSavedReportModel result)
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
                        GSTCollectedPaidEntryModel entry = MapEntry(reader);
                        if (siteCodes.Count == 0 || SiteCodeMatches(entry.SiteCode, siteCodes))
                        {
                            result.Entries.Add(entry);
                        }
                    }
                }
            }
        }

        public List<GSTCollectedPaidInvoiceModel> GetSavedInvoicesByEntryId(decimal gstCollectedPaidId)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();
                return GetInvoicesForEntryIds(cn, new List<decimal> { gstCollectedPaidId }, new List<string>());
            }
        }

        private static List<GSTCollectedPaidInvoiceModel> GetInvoicesForEntryIds(
            SqlConnection cn,
            List<decimal> entryIds,
            List<string> siteCodes)
        {
            List<GSTCollectedPaidInvoiceModel> invoices = new List<GSTCollectedPaidInvoiceModel>();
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
    inv.GSTCollectedPaidID,
    inv.InvoiceID,
    inv.SiteId,
    ISNULL(s.SiteName, inv.SiteId) AS SiteName,
    inv.InvoiceDate,
    inv.InvoiceNo,
    ISNULL(inv.InvoiceGSTAmount, 0) AS InvoiceGSTAmount,
    ISNULL(inv.PaidGSTAmount, 0) AS PaidGSTAmount,
    e.CompanyName,
    e.FromDate,
    e.ToDate,
    ISNULL(e.Adjustment, 0) AS Adjustment
FROM dbo.tbl_GSTCollectedPaidInvoice inv
INNER JOIN dbo.tbl_GSTCollectedPaid e ON e.ID = inv.GSTCollectedPaidID
LEFT JOIN dbo.tbl_Site s ON s.SiteCode = inv.SiteId
WHERE inv.GSTCollectedPaidID IN (" + string.Join(",", idParams) + @")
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

                        invoices.Add(new GSTCollectedPaidInvoiceModel
                        {
                            ID = Convert.ToDecimal(reader["ID"]),
                            GSTCollectedPaidID = Convert.ToDecimal(reader["GSTCollectedPaidID"]),
                            InvoiceID = Convert.ToDecimal(reader["InvoiceID"]),
                            SiteId = invSite,
                            SiteName = reader["SiteName"] == DBNull.Value ? invSite : reader["SiteName"].ToString(),
                            InvoiceDate = invoiceDate,
                            StrInvoiceDate = invoiceDate.HasValue ? invoiceDate.Value.ToString("dd-MMM-yyyy") : string.Empty,
                            InvoiceNo = reader["InvoiceNo"] == DBNull.Value ? string.Empty : reader["InvoiceNo"].ToString(),
                            InvoiceGSTAmount = Convert.ToDecimal(reader["InvoiceGSTAmount"]),
                            PaidGSTAmount = Convert.ToDecimal(reader["PaidGSTAmount"]),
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

        private static GSTCollectedPaidEntryModel MapEntry(SqlDataReader reader)
        {
            DateTime fromDate = Convert.ToDateTime(reader["FromDate"]);
            DateTime toDate = Convert.ToDateTime(reader["ToDate"]);
            return new GSTCollectedPaidEntryModel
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
                SalesGstCollected = Convert.ToDecimal(reader["SalesGstCollected"]),
                PdiGstCollectedReceived = Convert.ToDecimal(reader["PdiGstCollectedReceived"]),
                OtherGstReceived = Convert.ToDecimal(reader["OtherGstReceived"]),
                TotalGstReceived = Convert.ToDecimal(reader["TotalGstReceived"]),
                InvoiceGstPaid = Convert.ToDecimal(reader["InvoiceGstPaid"]),
                PdiGstPaid = Convert.ToDecimal(reader["PdiGstPaid"]),
                OtherGstPaid = Convert.ToDecimal(reader["OtherGstPaid"]),
                TotalGstPaid = Convert.ToDecimal(reader["TotalGstPaid"]),
                TotalGstPayable = Convert.ToDecimal(reader["TotalGstPayable"]),
                Adjustment = Convert.ToDecimal(reader["Adjustment"]),
                NetGstPayable = Convert.ToDecimal(reader["NetGstPayable"]),
                IsSubmitted = reader["IsSubmitted"] != DBNull.Value && Convert.ToBoolean(reader["IsSubmitted"]),
                InitiateBy = reader["InitiateBy"] == DBNull.Value ? string.Empty : reader["InitiateBy"].ToString(),
                Remarks = reader["Remarks"] == DBNull.Value ? string.Empty : reader["Remarks"].ToString(),
                InvoiceCount = HasColumn(reader, "InvoiceCount") && reader["InvoiceCount"] != DBNull.Value
                    ? Convert.ToInt32(reader["InvoiceCount"]) : 0,
                InvoiceGstAdjusted = HasColumn(reader, "InvoiceGstAdjust") && reader["InvoiceGstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["InvoiceGstAdjust"]) : 0M,
                PdiGstAdjusted = HasColumn(reader, "PdiGstAdjust") && reader["PdiGstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["PdiGstAdjust"]) : 0M,
                OtherGstAdjusted = HasColumn(reader, "OtherGstAdjust") && reader["OtherGstAdjust"] != DBNull.Value
                    ? Convert.ToDecimal(reader["OtherGstAdjust"]) : 0M,
                TotalSales = HasColumn(reader, "TotalSales") && reader["TotalSales"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TotalSales"]) : 0M,
                TotalInvoiceAmount = HasColumn(reader, "TotalInvoiceAmount") && reader["TotalInvoiceAmount"] != DBNull.Value
                    ? Convert.ToDecimal(reader["TotalInvoiceAmount"]) : 0M,
                GstPaidDate = HasColumn(reader, "GstPaidDate") && reader["GstPaidDate"] != DBNull.Value
                    ? (DateTime?)Convert.ToDateTime(reader["GstPaidDate"]) : null,
                StrGstPaidDate = HasColumn(reader, "GstPaidDate") && reader["GstPaidDate"] != DBNull.Value
                    ? Convert.ToDateTime(reader["GstPaidDate"]).ToString("dd-MMM-yyyy") : string.Empty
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

        public GSTCollectedPaidEntryModel GetOverlappingSubmittedEntry(string siteCode, DateTime fromDate, DateTime toDate)
        {
            EnsureSchema();
            GSTCollectedPaidEntryModel model = new GSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP 1
    ID, FromDate, ToDate, MonthNo, MonthName, IsMonthly,
    Adjustment, IsSubmitted
FROM dbo.tbl_GSTCollectedPaid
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
