using IMSCommon;
using IMSCommon.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace IMSDataProvider
{
    public class PSTPayableProvider : BaseDataProvider, IPSTPayable
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        private static readonly object _schemaLock = new object();
        private static bool _schemaEnsured;

        public List<PSTPayableModel> GetPSTPayableReport(string company, string paramName, bool isMonthly)
        {
            EnsureTable();
            List<PSTPayableModel> result = new List<PSTPayableModel>();
            string companyName = company ?? string.Empty;
            if (companyName == "Select an option")
                companyName = string.Empty;

            string monthName = isMonthly && paramName != "Select Month" ? (paramName ?? string.Empty) : string.Empty;
            string quarterName = !isMonthly && paramName != "Select Quater" ? (paramName ?? string.Empty) : string.Empty;

            const string sql = @"
SELECT
    ID, CompanyName, MonthName, MonthNo,
    TotalPSTPaid, TotalPSTReceived, TotalPSTPayable,
    TotalAmountPaid, TotalBalance, IsQuaterly, QuarterName,
    IsPenality, PenalityAmount, PenalityAmountPaid, PSTFileName, Remarks
FROM dbo.tbl_PSTPayable
WHERE (@CompanyName = '' OR CompanyName = @CompanyName)
  AND (
        (@IsMonthly = 1 AND ISNULL(IsQuaterly, 0) = 0 AND (@MonthName = '' OR MonthName = @MonthName))
     OR (@IsMonthly = 0 AND ISNULL(IsQuaterly, 0) = 1 AND (@QuarterName = '' OR QuarterName = @QuarterName))
  )
ORDER BY MonthNo, QuarterName, ID;";

            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@CompanyName", companyName);
                cmd.Parameters.AddWithValue("@MonthName", monthName);
                cmd.Parameters.AddWithValue("@QuarterName", quarterName);
                cmd.Parameters.Add("@IsMonthly", SqlDbType.Bit).Value = isMonthly;
                cn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new PSTPayableModel
                        {
                            ID = Convert.ToDecimal(reader["ID"]),
                            CompanyName = reader["CompanyName"].ToString(),
                            MonthName = reader["MonthName"].ToString(),
                            MonthNo = reader["MonthNo"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MonthNo"]),
                            TotalPSTPaid = Convert.ToDecimal(reader["TotalPSTPaid"]),
                            TotalPSTReceived = Convert.ToDecimal(reader["TotalPSTReceived"]),
                            TotalPSTPayable = Convert.ToDecimal(reader["TotalPSTPayable"]),
                            TotalAmountPaid = Convert.ToDecimal(reader["TotalAmountPaid"]),
                            TotalBalance = Convert.ToDecimal(reader["TotalBalance"]),
                            IsQuaterly = Convert.ToBoolean(reader["IsQuaterly"]),
                            QuarterName = reader["QuarterName"].ToString(),
                            IsPenality = Convert.ToBoolean(reader["IsPenality"]),
                            PenalityAmount = reader["PenalityAmount"] == DBNull.Value ? 0M : Convert.ToDecimal(reader["PenalityAmount"]),
                            PenalityAmountPaid = reader["PenalityAmountPaid"] == DBNull.Value ? 0M : Convert.ToDecimal(reader["PenalityAmountPaid"]),
                            PSTFileName = reader["PSTFileName"].ToString(),
                            Remarks = reader["Remarks"].ToString()
                        });
                    }
                }
            }

            return result;
        }

        private void EnsureTable()
        {
            if (_schemaEnsured)
                return;

            lock (_schemaLock)
            {
                if (_schemaEnsured)
                    return;

                const string sql = @"
IF OBJECT_ID('dbo.tbl_PSTPayable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_PSTPayable
    (
        ID DECIMAL(18, 0) IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        CompanyName NVARCHAR(200) NOT NULL,
        MonthName NVARCHAR(50) NULL,
        MonthNo INT NULL,
        TotalPSTPaid DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTPaid DEFAULT (0),
        TotalPSTReceived DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTReceived DEFAULT (0),
        TotalPSTPayable DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalPSTPayable DEFAULT (0),
        TotalAmountPaid DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalAmountPaid DEFAULT (0),
        TotalBalance DECIMAL(18, 2) NOT NULL CONSTRAINT DF_tbl_PSTPayable_TotalBalance DEFAULT (0),
        IsQuaterly BIT NOT NULL CONSTRAINT DF_tbl_PSTPayable_IsQuaterly DEFAULT (0),
        QuarterName NVARCHAR(10) NULL,
        IsPenality BIT NOT NULL CONSTRAINT DF_tbl_PSTPayable_IsPenality DEFAULT (0),
        PenalityAmount DECIMAL(18, 2) NULL,
        PenalityAmountPaid DECIMAL(18, 2) NULL,
        PSTFileName NVARCHAR(MAX) NULL,
        Remarks NVARCHAR(500) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_tbl_PSTPayable_CreatedDate DEFAULT (GETDATE()),
        UpdatedDate DATETIME NOT NULL CONSTRAINT DF_tbl_PSTPayable_UpdatedDate DEFAULT (GETDATE())
    );
END";

                using (SqlConnection cn = new SqlConnection(_connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }

                _schemaEnsured = true;
            }
        }
    }
}
