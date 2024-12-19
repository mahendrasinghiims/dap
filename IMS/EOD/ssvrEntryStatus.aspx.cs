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
    public partial class ssvrEntryStatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            DataTable srch = Query.ShowResult.FetchDataTable("EXEC usp_GetSSVREntryStatus'" + txtDate.Text + "'");
            if (srch != null)
            {
                gvMisc.DataSource = srch;
                gvMisc.DataBind();                
            }
        }
    }
}