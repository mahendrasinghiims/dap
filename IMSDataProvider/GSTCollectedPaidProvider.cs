using IMSCommon;
using IMSCommon.Interfaces;
using System;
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
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

                cn.Open();
                cmd.ExecuteNonQuery();
                return cmd.Parameters["@Message"].Value.ToString();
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
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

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
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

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
                    }
                }
            }

            return model;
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
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;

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
