using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace IMS.EOD
{
    public partial class SettlementAdviceStatus : System.Web.UI.Page
    {
        string sql = "", sqlno, sqlrelchk;
        SqlDatabase db;
        DataTable srch;
        protected void Page_Load(object sender, EventArgs e)
        {
            db = new SqlDatabase(System.Configuration.ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ToString());
            if (!IsPostBack)
            {
                if (Session["mRoleID"] != null)
                {
                    sql = "SELECT [SettlementId],Convert(varchar,[SettlementDate],106) AS [SettlementDate],[InitiateBy],CASE WHEN [Status]='0' THEN 'Pending At DEO' WHEN [Status]='2' THEN 'Pending At Audit' WHEN [Status]='3' THEN 'Pending At Management' ELSE '--' END AS [Status],[dbo].[udf_Site]([SiteId]) AS [SiteNm] FROM [tbl_SettlementAdvice] WHERE [Status]<>'7' ORDER BY [SettlementDate]";
                    if (sql != "")
                    {
                        DataSet ds = db.ExecuteDataSet(CommandType.Text, sql);
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            gvStatus.DataSource = ds.Tables[0];
                            gvStatus.DataBind();
                        }
                        ds.Dispose();
                    } 
                }
                else { Response.Redirect("../default.aspx"); }
            }
        }
    }
}