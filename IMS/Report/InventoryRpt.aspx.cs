using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Data_Access;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Report
{
    public partial class InventoryRpt : System.Web.UI.Page
    {
        DataTable dtInv = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                Query.FillDDNon(ddlCat, "SELECT [CategoryId],[CategoryName] FROM [tbl_Category] ORDER BY [CategoryName]", "CategoryName", "CategoryId");
                ddlCat.Items.Insert(0, new ListItem("---Select---", "0"));
                txtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy");
            }
        }
        
        protected void btnView_Click(object sender, EventArgs e)
        {
            if (ddlCat.SelectedIndex > 0 && txtDate.Text.Trim() != "")
            {
                dtInv = Query.ShowResult.FetchDataTable("SELECT FROM ");
            }
            else
            {
                gvInventory.DataSource = gvInventory.EmptyDataText;
                gvInventory.DataBind();
            }
        }
    }
}