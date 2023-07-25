using Data_Access;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class MiscDoc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                if (Session["EODDt"] != null)
                {
                    string dt = Session["EODDt"].ToString();
                    txtDate.Text = Session["EODDt"].ToString();
                }
                else if(Request.QueryString["Date"]!=null)
                {
                    txtDate.Text = Request.QueryString["Date"].ToString();
                }
                else if(Session["DEODt"]!=null)
                {
                    txtDate.Text = Session["DEODt"].ToString();
                }
                else
                {
                    txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
                }
                DataTable srch = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EODFile] WHERE [VendorId]='" + Session["VId"].ToString() + "' And [SiteId]='" + Session["SId"].ToString() + "' And [InitDate]='" + txtDate.Text + "' AND [SaleType]='Misc'");
                if (srch != null)
                {
                    gvMisc.DataSource = srch;
                    gvMisc.DataBind();
                    if (srch.Rows.Count > 0)
                    {
                        ViewState["_gvMisc"] = "1";
                    }
                    srch.Dispose(); srch.Clear(); srch = null;
                }
            }
        }
    }
}