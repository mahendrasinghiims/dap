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
                model.PurchasePricePerPack=Convert.ToDecimal(reader["PurchasePricePerPack"]);
                lstItem.Add(model);
            }
            connection.Close();
            return lstItem;
        }
    }
}
