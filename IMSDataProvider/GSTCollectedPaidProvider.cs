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

        public string SaveUpdateRecord(GSTCollectedPaidEntryModel model)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdateGSTCollectedPaid", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcId", model.ID > 0 ? 4 : 1);
                cmd.Parameters.AddWithValue("@ID", model.ID);
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? string.Empty);
                cmd.Parameters.AddWithValue("@SiteCode", model.SiteCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", model.FromDate);
                cmd.Parameters.AddWithValue("@ToDate", model.ToDate);
                cmd.Parameters.AddWithValue("@MonthNo", model.MonthNo);
                cmd.Parameters.AddWithValue("@MonthName", model.MonthName ?? string.Empty);
                cmd.Parameters.AddWithValue("@IsMonthly", model.IsMonthly);
                cmd.Parameters.AddWithValue("@SalesGstCollected", model.SalesGstCollected);
                cmd.Parameters.AddWithValue("@PdiGstCollectedReceived", model.PdiGstCollectedReceived);
                cmd.Parameters.AddWithValue("@OtherGstReceived", model.OtherGstReceived);
                cmd.Parameters.AddWithValue("@TotalGstReceived", model.TotalGstReceived);
                cmd.Parameters.AddWithValue("@InvoiceGstPaid", model.InvoiceGstPaid);
                cmd.Parameters.AddWithValue("@PdiGstPaid", model.PdiGstPaid);
                cmd.Parameters.AddWithValue("@OtherGstPaid", model.OtherGstPaid);
                cmd.Parameters.AddWithValue("@TotalGstPaid", model.TotalGstPaid);
                cmd.Parameters.AddWithValue("@TotalGstPayable", model.TotalGstPayable);
                cmd.Parameters.AddWithValue("@Adjustment", model.Adjustment);
                cmd.Parameters.AddWithValue("@NetGstPayable", model.NetGstPayable);
                cmd.Parameters.AddWithValue("@IsSubmitted", model.IsSubmitted);
                cmd.Parameters.AddWithValue("@InitiateBy", model.InitiateBy ?? string.Empty);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? string.Empty);
                cmd.Parameters.AddWithValue("@InvoiceGstAdjust", model.InvoiceGstAdjusted);
                cmd.Parameters.AddWithValue("@PdiGstAdjust", model.PdiGstAdjusted);
                cmd.Parameters.AddWithValue("@OtherGstAdjust", model.OtherGstAdjusted);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@OutID", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                cmd.Parameters["@OutID"].Precision = 18;
                cmd.Parameters["@OutID"].Scale = 0;

                cn.Open();
                cmd.ExecuteNonQuery();

                object outIdValue = cmd.Parameters["@OutID"].Value;
                if (outIdValue != null && outIdValue != DBNull.Value)
                {
                    model.ID = Convert.ToDecimal(outIdValue);
                }

                return cmd.Parameters["@Message"].Value == null || cmd.Parameters["@Message"].Value == DBNull.Value
                    ? string.Empty
                    : cmd.Parameters["@Message"].Value.ToString();
            }
        }

        public decimal GetEntryId(string siteCode, DateTime fromDate, DateTime toDate)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdateGSTCollectedPaid", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcId", 2);
                cmd.Parameters.AddWithValue("@ID", 0M);
                cmd.Parameters.AddWithValue("@CompanyName", string.Empty);
                cmd.Parameters.AddWithValue("@SiteCode", siteCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@MonthNo", 0);
                cmd.Parameters.AddWithValue("@MonthName", string.Empty);
                cmd.Parameters.AddWithValue("@IsMonthly", false);
                cmd.Parameters.AddWithValue("@SalesGstCollected", 0M);
                cmd.Parameters.AddWithValue("@PdiGstCollectedReceived", 0M);
                cmd.Parameters.AddWithValue("@OtherGstReceived", 0M);
                cmd.Parameters.AddWithValue("@TotalGstReceived", 0M);
                cmd.Parameters.AddWithValue("@InvoiceGstPaid", 0M);
                cmd.Parameters.AddWithValue("@PdiGstPaid", 0M);
                cmd.Parameters.AddWithValue("@OtherGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPayable", 0M);
                cmd.Parameters.AddWithValue("@Adjustment", 0M);
                cmd.Parameters.AddWithValue("@NetGstPayable", 0M);
                cmd.Parameters.AddWithValue("@IsSubmitted", false);
                cmd.Parameters.AddWithValue("@InitiateBy", string.Empty);
                cmd.Parameters.AddWithValue("@Remarks", string.Empty);
                cmd.Parameters.AddWithValue("@InvoiceGstAdjust", 0M);
                cmd.Parameters.AddWithValue("@PdiGstAdjust", 0M);
                cmd.Parameters.AddWithValue("@OtherGstAdjust", 0M);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@OutID", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                cmd.Parameters["@OutID"].Precision = 18;
                cmd.Parameters["@OutID"].Scale = 0;

                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read() && reader[0] != DBNull.Value)
                    {
                        return Convert.ToDecimal(reader[0]);
                    }
                }
            }

            return 0M;
        }

        public GSTCollectedPaidEntryModel GetEntryById(decimal id)
        {
            GSTCollectedPaidEntryModel model = new GSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdateGSTCollectedPaid", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcId", 3);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@CompanyName", string.Empty);
                cmd.Parameters.AddWithValue("@SiteCode", string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", DateTime.Today);
                cmd.Parameters.AddWithValue("@ToDate", DateTime.Today);
                cmd.Parameters.AddWithValue("@MonthNo", 0);
                cmd.Parameters.AddWithValue("@MonthName", string.Empty);
                cmd.Parameters.AddWithValue("@IsMonthly", false);
                cmd.Parameters.AddWithValue("@SalesGstCollected", 0M);
                cmd.Parameters.AddWithValue("@PdiGstCollectedReceived", 0M);
                cmd.Parameters.AddWithValue("@OtherGstReceived", 0M);
                cmd.Parameters.AddWithValue("@TotalGstReceived", 0M);
                cmd.Parameters.AddWithValue("@InvoiceGstPaid", 0M);
                cmd.Parameters.AddWithValue("@PdiGstPaid", 0M);
                cmd.Parameters.AddWithValue("@OtherGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPayable", 0M);
                cmd.Parameters.AddWithValue("@Adjustment", 0M);
                cmd.Parameters.AddWithValue("@NetGstPayable", 0M);
                cmd.Parameters.AddWithValue("@IsSubmitted", false);
                cmd.Parameters.AddWithValue("@InitiateBy", string.Empty);
                cmd.Parameters.AddWithValue("@Remarks", string.Empty);
                cmd.Parameters.AddWithValue("@InvoiceGstAdjust", 0M);
                cmd.Parameters.AddWithValue("@PdiGstAdjust",0M);
                cmd.Parameters.AddWithValue("@OtherGstAdjust",0M);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@OutID", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                cmd.Parameters["@OutID"].Precision = 18;
                cmd.Parameters["@OutID"].Scale = 0;

                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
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
                    }
                }
            }

            return model;
        }

        public GSTCollectedPaidSavedReportModel GetSavedReport(string companyName, string siteCode, DateTime fromDate, DateTime toDate)
        {
            GSTCollectedPaidSavedReportModel result = new GSTCollectedPaidSavedReportModel();
            List<string> siteCodes = ParseSiteCodes(siteCode);

            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(@"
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
    g.InitiateBy, g.Remarks,
    (SELECT COUNT(1) FROM dbo.tbl_GSTCollectedPaidInvoice i WHERE i.GSTCollectedPaidID = g.ID) AS InvoiceCount
FROM dbo.tbl_GSTCollectedPaid g
WHERE ISNULL(g.IsSubmitted, 0) = 1
  AND (@CompanyName = '' OR g.CompanyName = @CompanyName)
  AND CONVERT(DATE, g.FromDate) <= CONVERT(DATE, @ToDate)
  AND CONVERT(DATE, g.ToDate) >= CONVERT(DATE, @FromDate)
ORDER BY g.FromDate DESC, g.ID DESC;", cn))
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
                    ? Convert.ToDecimal(reader["OtherGstAdjust"]) : 0M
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
            GSTCollectedPaidEntryModel model = new GSTCollectedPaidEntryModel();
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("spInsertUpdateGSTCollectedPaid", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcId", 5);
                cmd.Parameters.AddWithValue("@ID", 0M);
                cmd.Parameters.AddWithValue("@CompanyName", string.Empty);
                cmd.Parameters.AddWithValue("@SiteCode", siteCode ?? string.Empty);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);
                cmd.Parameters.AddWithValue("@MonthNo", 0);
                cmd.Parameters.AddWithValue("@MonthName", string.Empty);
                cmd.Parameters.AddWithValue("@IsMonthly", false);
                cmd.Parameters.AddWithValue("@SalesGstCollected", 0M);
                cmd.Parameters.AddWithValue("@PdiGstCollectedReceived", 0M);
                cmd.Parameters.AddWithValue("@OtherGstReceived", 0M);
                cmd.Parameters.AddWithValue("@TotalGstReceived", 0M);
                cmd.Parameters.AddWithValue("@InvoiceGstPaid", 0M);
                cmd.Parameters.AddWithValue("@PdiGstPaid", 0M);
                cmd.Parameters.AddWithValue("@OtherGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPaid", 0M);
                cmd.Parameters.AddWithValue("@TotalGstPayable", 0M);
                cmd.Parameters.AddWithValue("@Adjustment", 0M);
                cmd.Parameters.AddWithValue("@NetGstPayable", 0M);
                cmd.Parameters.AddWithValue("@IsSubmitted", false);
                cmd.Parameters.AddWithValue("@InitiateBy", string.Empty);
                cmd.Parameters.AddWithValue("@Remarks", string.Empty);
                cmd.Parameters.AddWithValue("@InvoiceGstAdjust", 0M);
                cmd.Parameters.AddWithValue("@PdiGstAdjust",0M);
                cmd.Parameters.AddWithValue("@OtherGstAdjust",0M);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@OutID", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                cmd.Parameters["@OutID"].Precision = 18;
                cmd.Parameters["@OutID"].Scale = 0;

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
