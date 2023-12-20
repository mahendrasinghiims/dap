using IMSCommon;
using IMSCommon.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMSDataProvider
{
    public class GSTPayableProvider : BaseDataProvider, IGSTPayable
    {
        string str = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
        public string SaveUpdateRecord(GSTPayableModel model)
        {
            SqlConnection cn = new SqlConnection(str);
            SqlCommand cmd = new SqlCommand("spInsertUpdateGSTPayable", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            if (model.ID > 0)
                cmd.Parameters.AddWithValue("@ProcId", 4);
            else
                cmd.Parameters.AddWithValue("@ProcId", 1);
            cmd.Parameters.AddWithValue("@ID", model.ID);
            cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName);
            cmd.Parameters.AddWithValue("@MonthName", model.MonthName == "Select Month" ? "" : model.MonthName);
            cmd.Parameters.AddWithValue("@MonthNo", model.MonthNo);
            cmd.Parameters.AddWithValue("@TotalGSTPaid", model.TotalGSTPaid);
            cmd.Parameters.AddWithValue("@TotalGSTReceived", model.TotalGSTReceived);
            cmd.Parameters.AddWithValue("@TotalGSTPayable", model.TotalGSTPayable);
            cmd.Parameters.AddWithValue("@TotalAmountPaid", model.TotalAmountPaid);
            cmd.Parameters.AddWithValue("@TotalBalance", model.TotalBalance);
            cmd.Parameters.AddWithValue("@IsQuaterly", model.IsQuaterly);
            cmd.Parameters.AddWithValue("@QuarterName", model.QuarterName);
            cmd.Parameters.AddWithValue("@IsPenality", model.IsPenality);
            cmd.Parameters.AddWithValue("@PenalityAmount", model.PenalityAmount);
            cmd.Parameters.AddWithValue("@PenalityAmountPaid", model.PenalityAmountPaid);
            cmd.Parameters.AddWithValue("@FileName", model.GSTFileName);
            cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            cn.Open();
            cmd.ExecuteNonQuery();
            // Retrieve the message or code
            string message = cmd.Parameters["@Message"].Value.ToString();
            cn.Close();
            return message;
        }

        public decimal GetGSTPayableID(string companyName, int month = 0, string quarter = "")
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            decimal id = 0M;
            SqlCommand cmd = new SqlCommand("spInsertUpdateGSTPayable", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProcId", 2);
            cmd.Parameters.AddWithValue("@ID", 0);
            cmd.Parameters.AddWithValue("@CompanyName", companyName);
            cmd.Parameters.AddWithValue("@MonthName", "");
            cmd.Parameters.AddWithValue("@MonthNo", month);
            cmd.Parameters.AddWithValue("@TotalGSTPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTReceived", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTPayable", 0M);
            cmd.Parameters.AddWithValue("@TotalAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalBalance", 0M);
            cmd.Parameters.AddWithValue("@IsQuaterly", false);
            cmd.Parameters.AddWithValue("@QuarterName", quarter == "Select Quarter" ? "" : quarter);
            cmd.Parameters.AddWithValue("@IsPenality", "");
            cmd.Parameters.AddWithValue("@PenalityAmount", 0M);
            cmd.Parameters.AddWithValue("@PenalityAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@FileName", "");
            cmd.Parameters.AddWithValue("@Remarks", "");
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                id = reader.GetDecimal(0);

            }
            connection.Close();
            return id;
        }

        public GSTPayableModel GetGSTPayableListById(decimal id)
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            GSTPayableModel model = new GSTPayableModel();
            SqlCommand cmd = new SqlCommand("spInsertUpdateGSTPayable", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProcId", 3);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@CompanyName", "");
            cmd.Parameters.AddWithValue("@MonthName", "");
            cmd.Parameters.AddWithValue("@MonthNo", 0);
            cmd.Parameters.AddWithValue("@TotalGSTPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTReceived", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTPayable", 0M);
            cmd.Parameters.AddWithValue("@TotalAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalBalance", 0M);
            cmd.Parameters.AddWithValue("@IsQuaterly", false);
            cmd.Parameters.AddWithValue("@QuarterName", "");
            cmd.Parameters.AddWithValue("@IsPenality", "");
            cmd.Parameters.AddWithValue("@PenalityAmount", 0M);
            cmd.Parameters.AddWithValue("@PenalityAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@FileName", "");
            cmd.Parameters.AddWithValue("@Remarks", "");
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                model.ID = Convert.ToDecimal(reader["ID"]);
                model.CompanyName = reader["CompanyName"].ToString();
                model.MonthName = reader["MonthName"].ToString();
                model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
                model.TotalGSTPaid = Convert.ToDecimal(reader["TotalGSTPaid"]);
                model.TotalGSTReceived = Convert.ToDecimal(reader["TotalGSTReceived"]);
                model.TotalGSTPayable = Convert.ToDecimal(reader["TotalGSTPayable"]);
                model.TotalAmountPaid = Convert.ToDecimal(reader["TotalAmountPaid"]);
                model.TotalBalance = Convert.ToDecimal(reader["TotalBalance"]);
                model.IsQuaterly = Convert.ToBoolean(reader["IsQuaterly"]);
                model.QuarterName = Convert.ToString(reader["QuarterName"]);
                model.IsPenality = Convert.ToBoolean(reader["IsPenality"]);
                model.PenalityAmount = Convert.ToDecimal(reader["PenalityAmount"]);
                model.PenalityAmountPaid = Convert.ToDecimal(reader["PenalityAmountPaid"]);
                model.GSTFileName = Convert.ToString(reader["GSTFileName"]);
                model.Remarks = Convert.ToString(reader["Remarks"]);
            }
            connection.Close();
            return model;
        }
        public List<GSTPayableModel> GetGSTPayableReport(string company, string paramName, bool isMonthly)
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            GSTPayableModel model = new GSTPayableModel();
            List<GSTPayableModel> lstGst = new List<GSTPayableModel>();
            SqlCommand cmd = new SqlCommand("spInsertUpdateGSTPayable", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProcId", 5);
            cmd.Parameters.AddWithValue("@ID", 0);
            cmd.Parameters.AddWithValue("@CompanyName", company);
            cmd.Parameters.AddWithValue("@MonthName", isMonthly && paramName!= "Select Month" ? paramName : "");
            cmd.Parameters.AddWithValue("@MonthNo", 0);
            cmd.Parameters.AddWithValue("@TotalGSTPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTReceived", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTPayable", 0M);
            cmd.Parameters.AddWithValue("@TotalAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalBalance", 0M);
            cmd.Parameters.AddWithValue("@IsQuaterly", false);
            cmd.Parameters.AddWithValue("@QuarterName", !isMonthly && paramName!= "Select Quater" ? paramName: "");
            cmd.Parameters.AddWithValue("@IsPenality", "");
            cmd.Parameters.AddWithValue("@PenalityAmount", 0M);
            cmd.Parameters.AddWithValue("@PenalityAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@FileName", "");
            cmd.Parameters.AddWithValue("@Remarks", "");
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                model.ID = Convert.ToDecimal(reader["ID"]);
                model.CompanyName = reader["CompanyName"].ToString();
                model.MonthName = reader["MonthName"].ToString();
                model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
                model.TotalGSTPaid = Convert.ToDecimal(reader["TotalGSTPaid"]);
                model.TotalGSTReceived = Convert.ToDecimal(reader["TotalGSTReceived"]);
                model.TotalGSTPayable = Convert.ToDecimal(reader["TotalGSTPayable"]);
                model.TotalAmountPaid = Convert.ToDecimal(reader["TotalAmountPaid"]);
                model.TotalBalance = Convert.ToDecimal(reader["TotalBalance"]);
                model.IsQuaterly = Convert.ToBoolean(reader["IsQuaterly"]);
                model.QuarterName = Convert.ToString(reader["QuarterName"]);
                model.IsPenality = Convert.ToBoolean(reader["IsPenality"]);
                model.PenalityAmount = Convert.ToDecimal(reader["PenalityAmount"]);
                model.PenalityAmountPaid = Convert.ToDecimal(reader["PenalityAmountPaid"]);
                model.GSTFileName = Convert.ToString(reader["GSTFileName"]);
                model.Remarks = Convert.ToString(reader["Remarks"]);
                lstGst.Add(model);
            }
            connection.Close();
            return lstGst;
        }

        public List<GSTPayableModel> GetGSTPayableForGrid()
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            GSTPayableModel model = new GSTPayableModel();
            List<GSTPayableModel> lstGst = new List<GSTPayableModel>();
            SqlCommand cmd = new SqlCommand("spInsertUpdateGSTPayable", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProcId", 6);
            cmd.Parameters.AddWithValue("@ID", 0);
            cmd.Parameters.AddWithValue("@CompanyName", "");
            cmd.Parameters.AddWithValue("@MonthName", "");
            cmd.Parameters.AddWithValue("@MonthNo", 0);
            cmd.Parameters.AddWithValue("@TotalGSTPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTReceived", 0M);
            cmd.Parameters.AddWithValue("@TotalGSTPayable", 0M);
            cmd.Parameters.AddWithValue("@TotalAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@TotalBalance", 0M);
            cmd.Parameters.AddWithValue("@IsQuaterly", false);
            cmd.Parameters.AddWithValue("@QuarterName", "");
            cmd.Parameters.AddWithValue("@IsPenality", "");
            cmd.Parameters.AddWithValue("@PenalityAmount", 0M);
            cmd.Parameters.AddWithValue("@PenalityAmountPaid", 0M);
            cmd.Parameters.AddWithValue("@FileName", "");
            cmd.Parameters.AddWithValue("@Remarks", "");
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 255).Direction = ParameterDirection.Output;
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                model.ID = Convert.ToDecimal(reader["ID"]);
                model.CompanyName = reader["CompanyName"].ToString();
                model.MonthName = reader["MonthName"].ToString();
                model.MonthNo = Convert.ToInt32(reader["MonthNo"]);
                model.TotalGSTPaid = Convert.ToDecimal(reader["TotalGSTPaid"]);
                model.TotalGSTReceived = Convert.ToDecimal(reader["TotalGSTReceived"]);
                model.TotalGSTPayable = Convert.ToDecimal(reader["TotalGSTPayable"]);
                model.TotalAmountPaid = Convert.ToDecimal(reader["TotalAmountPaid"]);
                model.TotalBalance = Convert.ToDecimal(reader["TotalBalance"]);
                model.IsQuaterly = Convert.ToBoolean(reader["IsQuaterly"]);
                model.QuarterName = Convert.ToString(reader["QuarterName"]);
                model.IsPenality = Convert.ToBoolean(reader["IsPenality"]);
                model.PenalityAmount = Convert.ToDecimal(reader["PenalityAmount"]);
                model.PenalityAmountPaid = Convert.ToDecimal(reader["PenalityAmountPaid"]);
                model.GSTFileName = Convert.ToString(reader["GSTFileName"]);
                model.Remarks = Convert.ToString(reader["Remarks"]);
                lstGst.Add(model);
            }
            connection.Close();
            return lstGst;
        }

    }

}
