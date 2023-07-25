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
    public partial class OtherStatus : System.Web.UI.Page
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
                    sql = "SELECT a.[SaleDocId],Convert(varchar,a.[SaleDocDate],106) AS [SaleDocDate],a.[SaleType],a.[InitiateBy],CASE WHEN a.[Status]='0' THEN 'Pending At DEO' WHEN a.[Status]='2' THEN 'Pending At Audit' WHEN a.[Status]='3' THEN 'Pending At Management' ELSE '--' END AS [Status],SUM(b.[SoldQty]) AS [SoldQty],SUM(b.[SoldAmt]) AS [SoldAmt],[dbo].[udf_Site](a.[SiteId]) AS [SiteNm] FROM [tbl_EODOther] a INNER JOIN [tbl_EODOtherDetail] b on a.SaleDocId=b.SaleDocId WHERE a.[Status]<>'7' AND a.[SaleType]='Other' GROUP BY a.[SaleDocId],a.[SaleDocDate],a.[SaleType],a.[InitiateBy],a.[Status],a.[SiteId]";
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