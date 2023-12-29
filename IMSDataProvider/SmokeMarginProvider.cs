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
    public class SmokeMarginProvider : BaseDataProvider, ISmokeMargin
    {
        string str = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;

        public List<ItemModel> GetItemList(int categoryId)
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            ItemModel model = new ItemModel();
            List<ItemModel> lstItem = new List<ItemModel>();
            SqlCommand cmd = new SqlCommand("sp_GetItemsByCategoryId", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ItemCategoryID", categoryId);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                model = new ItemModel();
                model.Pk_ItemId = Convert.ToDecimal(reader["Pk_ItemId"]);
                model.Item = reader["Item"].ToString();
                model.ItemCategoryName = reader["ItemCategoryName"].ToString();
                model.PackSize = reader["PackSize"].ToString();
                model.PurchasePricePerPack = Convert.ToDecimal(reader["PurchasePricePerPack"]);
                lstItem.Add(model);
            }
            connection.Close();
            return lstItem;
        }
        public int SaveRecords(SmokeMarginModel model)
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand cmd = new SqlCommand("sp_SmokeMargin", connection);
           
            foreach (var item in model.LstSmokeMarginModels)
            {
                cmd = new SqlCommand("sp_SmokeMargin", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@procId", 1);
                cmd.Parameters.AddWithValue("@Id", 0);
                cmd.Parameters.AddWithValue("@ItemCategoryId", item.ItemCategoryId);
                cmd.Parameters.AddWithValue("@Pk_ItemId", item.Pk_ItemId);
                cmd.Parameters.AddWithValue("@PackSize", item.PackSize);
                cmd.Parameters.AddWithValue("@BuyingPrice", item.BuyingPrice);
                cmd.Parameters.AddWithValue("@MarkUp", item.MarkUp);
                cmd.Parameters.AddWithValue("@SPOnePk", item.SPOnePk);
                cmd.Parameters.AddWithValue("@MarginOnePk", item.MarginOnePk);
                cmd.Parameters.AddWithValue("@MarginOnePkDeal", item.MarginOnePkDeal);
                cmd.Parameters.AddWithValue("@SPOnePkDeal", item.SPOnePkDeal);
                cmd.Parameters.AddWithValue("@SPTwoPk", item.SPTwoPk);
                cmd.Parameters.AddWithValue("@MarginTwoPk", item.MarginTwoPk);
                cmd.Parameters.AddWithValue("@MarginTwoPkDeal", item.MarginTwoPkDeal);
                cmd.Parameters.AddWithValue("@SPTwoPkDeal", item.SPTwoPkDeal);
                cmd.Parameters.AddWithValue("@RegularCarton", item.RegularCarton);
                cmd.Parameters.AddWithValue("@MarginRegularCarton", item.MarginRegularCarton);
                cmd.Parameters.AddWithValue("@DiscountedCarton", item.DiscountedCarton);
                cmd.Parameters.AddWithValue("@MarginDiscountedCarton", item.MarginDiscountedCarton);
                cmd.Parameters.AddWithValue("@CreatedBy", item.CreatedBy);
                cmd.Parameters.AddWithValue("@SiteCode", item.SiteCode);
                cmd.Parameters.AddWithValue("@UpdatedBy", item.CreatedBy);
                cmd.Parameters.AddWithValue("@TransactionDate", item.TransactionDate);
                int i = cmd.ExecuteNonQuery();
                model.Id = i;
            }
            connection.Close();
            return model.Id;
        }

        public List<SmokeMarginModel> GetRecordBySiteAndDate(DateTime transactionDate, string siteCode, int itemCategoryId)
        {
            string connectionString = str;
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SmokeMarginModel model = new SmokeMarginModel();
            List<SmokeMarginModel> lstItem = new List<SmokeMarginModel>();
            SqlCommand cmd = new SqlCommand("sp_SmokeMargin", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@procId", 2);
            cmd.Parameters.AddWithValue("@Id", 0);
            cmd.Parameters.AddWithValue("@ItemCategoryId", itemCategoryId);
            cmd.Parameters.AddWithValue("@Pk_ItemId", 0);
            cmd.Parameters.AddWithValue("@PackSize", 0M);
            cmd.Parameters.AddWithValue("@BuyingPrice", 0M);
            cmd.Parameters.AddWithValue("@MarkUp", 0M);
            cmd.Parameters.AddWithValue("@SPOnePk", 0M);
            cmd.Parameters.AddWithValue("@MarginOnePk", 0M);
            cmd.Parameters.AddWithValue("@MarginOnePkDeal", 0M);
            cmd.Parameters.AddWithValue("@SPOnePkDeal", 0M);
            cmd.Parameters.AddWithValue("@SPTwoPk", 0M);
            cmd.Parameters.AddWithValue("@MarginTwoPk", 0M);
            cmd.Parameters.AddWithValue("@MarginTwoPkDeal", 0M);
            cmd.Parameters.AddWithValue("@SPTwoPkDeal", 0M);
            cmd.Parameters.AddWithValue("@RegularCarton", 0M);
            cmd.Parameters.AddWithValue("@MarginRegularCarton", 0M);
            cmd.Parameters.AddWithValue("@DiscountedCarton", 0M);
            cmd.Parameters.AddWithValue("@MarginDiscountedCarton", 0M);
            cmd.Parameters.AddWithValue("@CreatedBy", "");
            cmd.Parameters.AddWithValue("@SiteCode", siteCode);
            cmd.Parameters.AddWithValue("@UpdatedBy", "");
            cmd.Parameters.AddWithValue("@TransactionDate", transactionDate);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                model = new SmokeMarginModel();
                model.ItemCategoryId = Convert.ToInt32(reader["ItemCategoryID"]);
                model.Item = reader["Item"].ToString();
                model.ItemCategoryName = reader["ItemCategoryName"].ToString();
                model.Pk_ItemId = Convert.ToDecimal(reader["Pk_ItemID"]);
                model.PackSize = Convert.ToInt32(reader["PackSize"]);
                model.BuyingPrice = Convert.ToDecimal(reader["BuyingPrice"]);
                model.MarkUp = Convert.ToDecimal(reader["MarkUp"]);
                model.SPOnePk = Convert.ToDecimal(reader["SPOnePk"]);
                model.MarginOnePk = Convert.ToDecimal(reader["MarginOnePk"]);
                model.MarginOnePkDeal = Convert.ToDecimal(reader["MarginOnePkDeal"]);
                model.SPOnePkDeal = Convert.ToDecimal(reader["SPOnePkDeal"]);
                model.SPTwoPk = Convert.ToDecimal(reader["SPTwoPk"]);
                model.MarginTwoPk = Convert.ToDecimal(reader["MarginTwoPk"]);
                model.MarginTwoPkDeal = Convert.ToDecimal(reader["MarginTwoPkDeal"]);
                model.SPTwoPkDeal = Convert.ToDecimal(reader["SPTwoPkDeal"]);
                model.RegularCarton = Convert.ToDecimal(reader["RegularCarton"]);
                model.MarginRegularCarton = Convert.ToDecimal(reader["MarginRegularCarton"]);
                model.DiscountedCarton = Convert.ToDecimal(reader["DiscountedCarton"]);
                model.MarginDiscountedCarton = Convert.ToDecimal(reader["MarginDiscountedCarton"]);
                lstItem.Add(model);
            }
            connection.Close();
            return lstItem;
        }
    }
}
