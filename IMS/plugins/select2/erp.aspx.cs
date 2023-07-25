using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Data_Access;
using System.Web.UI;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.plugins.select2
{
    public partial class erp : System.Web.UI.Page
    {
        SqlDatabase db;
        String sql, field; DataSet ds; IDataReader DataReader = null;

        protected void btnNew_Click(object sender, EventArgs e)
        {
            //db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            sql = "EXEC usp_GetSpName '1'";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
        }

        protected void btnOld_Click(object sender, EventArgs e)
        {
            //db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            sql = "EXEC usp_GetSpName '2'";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
        }

        protected void btnDrop_Click(object sender, EventArgs e)
        {
            sql = "DROP PROCEDURE dbo." + txt.Text;
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (DataReader != null) DataReader.Close();
            DataReader = db.ExecuteReader(CommandType.Text, sql);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            sql = "SELECT SPECIFIC_NAME  FROM RetailERPDb.INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_TYPE = 'PROCEDURE'";
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            DataSet dt = db.ExecuteDataSet(CommandType.Text, sql);
            if (dt.Tables[0].Rows.Count > 0)
            {
                grdview.DataSource = dt.Tables[0];
                grdview.DataBind();
            }
        }
    }
}