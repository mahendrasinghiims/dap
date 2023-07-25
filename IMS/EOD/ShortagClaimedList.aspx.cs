using Data_Access;
using IMS.Helper;
using IMSCommon;
using IMSDataProvider;
using Microsoft.Practices.EnterpriseLibrary.Data.Sql;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.EOD
{
    public partial class ShortagClaimedList : System.Web.UI.Page
    {
        private String sql;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Datetime"] = System.DateTime.Now.ToString("yyyy-MM-dd");
                FillShortageList();
            }
        }
        private void FillShortageList()
        {
            sql = "";
            sql = "EXEC [dbo].[usp_GetShortageClaimedList] '" + Session["SId"].ToString() + "'";
            DataTable dt = Query.ShowResult.FetchDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                grdShortageItem.DataSource = dt;
                grdShortageItem.DataBind();
            }
            //HighlightDuplicate(this.grdShortageItem);
        }

        //private void fillColor()
        //{
        //    string CurrentClaimNo = "", OldClaimNo = "";
        //    for (int currentRow = 0; currentRow < grdShortageItem.Rows.Count - 1; currentRow++)
        //    {
        //        GridViewRow row = grdShortageItem.Rows[currentRow];
        //        if (currentRow == 0)
        //        {
        //            OldClaimNo = row.Cells[10].Text;
        //        }
        //        else
        //        {
        //            CurrentClaimNo = row.Cells[10].Text;
        //        }
        //        if (OldClaimNo == CurrentClaimNo)
        //        {

        //        }
        //    }
        //}
        //public void HighlightDuplicate(GridView grv)
        //{
        //    int duplicateCount = 1;
        //    int ccase = 1;
        //    for (int currentRow = 0; currentRow < grv.Rows.Count - 1; currentRow++)
        //    {
        //        GridViewRow rowToCompare = grv.Rows[currentRow];
        //        for (int otherRow = currentRow + 1; otherRow < grv.Rows.Count; otherRow++)
        //        {
        //            GridViewRow row = grv.Rows[otherRow];
        //            bool duplicateRow = true;
        //            if ((rowToCompare.Cells[10].Text != row.Cells[10].Text))
        //            {
        //                duplicateRow = false;
        //                break;
        //            }

        //            if (duplicateRow)
        //            {
        //                switch (duplicateCount)
        //                {
        //                    case 1:

        //                        rowToCompare.BackColor = Color.Pink;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.Pink;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 2:

        //                        rowToCompare.BackColor = Color.Green;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.Green;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 3:

        //                        rowToCompare.BackColor = Color.Yellow;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.Yellow;
        //                        row.ForeColor = Color.Black;

        //                        break;
        //                    case 4:
        //                        rowToCompare.BackColor = Color.SkyBlue;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 5:
        //                        rowToCompare.BackColor = Color.Navy;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 6:
        //                        rowToCompare.BackColor = Color.DarkBlue;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 7:
        //                        rowToCompare.BackColor = Color.DarkGray;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 8:
        //                        rowToCompare.BackColor = Color.DarkMagenta;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 9:
        //                        rowToCompare.BackColor = Color.DarkOrange;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 10:
        //                        rowToCompare.BackColor = Color.DarkSalmon;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 11:
        //                        rowToCompare.BackColor = Color.DarkSlateGray;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 12:
        //                        rowToCompare.BackColor = Color.DarkTurquoise;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 13:
        //                        rowToCompare.BackColor = Color.DarkViolet;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 14:
        //                        rowToCompare.BackColor = Color.DarkTurquoise;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    case 15:
        //                        rowToCompare.BackColor = Color.DarkOrchid;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                    default:
        //                        rowToCompare.BackColor = Color.SkyBlue;
        //                        rowToCompare.ForeColor = Color.Black;
        //                        row.BackColor = Color.SkyBlue;
        //                        row.ForeColor = Color.Black;
        //                        break;
        //                }
        //                duplicateCount++;
        //            }
        //        }
        //    }
        //}

        protected void grdShortageItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grdShortageItem.PageIndex = e.NewPageIndex;
            FillShortageList();
        }

        protected void grdShortageItem_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int Group = Convert.ToInt32(e.Row.Cells[16].Text);
                if (Group == 1)
                {
                    e.Row.BackColor = System.Drawing.Color.Red;
                }
                if (Group == 2)
                {
                    e.Row.BackColor = System.Drawing.Color.Green;
                }
                if (Group == 3)
                {
                    e.Row.BackColor = System.Drawing.Color.Pink;
                }
                if (Group == 0)
                {
                    e.Row.BackColor = System.Drawing.Color.DarkSlateGray;
                }
            }
        }

        protected void grdShortageItem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "select")
                {
                    string InvoiceDetailId = e.CommandArgument.ToString();
                    Response.Redirect("ClaimSettle.aspx?InvoiceDetailTwoID=" + InvoiceDetailId);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}