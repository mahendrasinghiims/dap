using System;
using System.Collections.Generic;
using System.Linq;
using Data_Access;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IMS.Payroll
{
    public partial class ShiftMaster : System.Web.UI.Page
    {
        DataTable dtShift = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='"+Session["VId"].ToString()+"' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0,new ListItem("---Select---","0"));
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0)
            {
                foreach (GridViewRow rw in gvShift.Rows)
                {
                    TimeSpan duration;
                    string _duration;
                    double _dur = 0.00;
                    //TextBox txtTimeFrom = (TextBox)rw.FindControl("txtTimeFrom");
                    //TextBox txtTimeTo = (TextBox)rw.FindControl("txtTimeTo");
                    DropDownList ddlTimeFrom = (DropDownList)rw.FindControl("ddlTimeFrom");
                    DropDownList ddlTimeTo = (DropDownList)rw.FindControl("ddlTimeTo");
                    TextBox txtHrs = (TextBox)rw.FindControl("txtHrs");
                    Label lblShift = (Label)rw.FindControl("lblShift");
                    HiddenField hfShift = (HiddenField)rw.FindControl("hfShift");
                    if (ddlTimeFrom.SelectedValue.Contains("PM") && ddlTimeTo.SelectedValue.Contains("AM"))
                    {
                        duration = DateTime.Parse("11:59:59 PM").Subtract(DateTime.Parse(ddlTimeFrom.SelectedValue));
                        if (duration.Minutes.ToString().Replace("-", "") == "59")
                        {
                            _duration = (Convert.ToInt16(duration.Hours.ToString().Replace("-", "")) + 1).ToString();
                        }
                        else
                        {
                            _duration = duration.Hours.ToString().Replace("-", "") + "." + (Convert.ToInt16(duration.Minutes.ToString().Replace("-", "")) + 1).ToString();
                        }                        
                        _dur = Convert.ToDouble(_duration);

                        duration = DateTime.Parse(ddlTimeTo.SelectedValue).Subtract(DateTime.Parse("00:00:00 AM"));
                        _duration = duration.Hours.ToString().Replace("-", "") + "." + duration.Minutes.ToString().Replace("-", "");
                        _dur = _dur+Convert.ToDouble(_duration);
                        _duration = _dur.ToString("0.00");
                    }
                    else
                    {
                        duration = DateTime.Parse(ddlTimeTo.SelectedValue).Subtract(DateTime.Parse(ddlTimeFrom.SelectedValue));
                        _duration = duration.Hours.ToString() + "." + duration.Minutes.ToString();
                    }
                    dtShift = Query.ShowResult.FetchDataTable("SELECT [ShiftId],[ShiftName],[TimeFrom],[TimeTo],[TotHrs] FROM [tbl_ShiftMaster] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [ShiftId]='"+hfShift.Value+"'");
                    if (dtShift != null)
                    {
                        if (dtShift.Rows.Count > 0)
                        {
                            Query.ShowResult.DMLanguage("UPDATE [tbl_ShiftMaster] SET [TimeFrom]='" + ddlTimeFrom.SelectedValue + "',[TimeTo]='" + ddlTimeTo.SelectedValue + "',[TotHrs]='" + _duration + "' WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [ShiftId]='" + hfShift.Value + "'");//txtHrs.Text
                        }
                        else
                        {
                            Query.ShowResult.DMLanguage("INSERT INTO [tbl_ShiftMaster]([CmpId],[SiteId],[ShiftId],[ShiftName],[TimeFrom],[TimeTo],[TotHrs]) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + hfShift.Value + "','" + lblShift.Text + "','" + ddlTimeFrom.SelectedValue + "','" + ddlTimeTo.SelectedValue + "','" + _duration + "')");//txtHrs.Text
                        }
                        dtShift.Dispose(); dtShift.Clear(); dtShift = null;
                    }
                }
                ScriptManager.RegisterStartupScript(this,this.GetType(),"alert","alert('Shift Master is Save/Updated Successfully.');",true);
            }
        }

        protected void ddlSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSite.SelectedIndex > 0)
            {
                dtShift = Query.ShowResult.FetchDataTable("SELECT [ShiftId],[ShiftName],[ShortName],CONVERT(varchar(15),CAST([TimeFrom] AS Time),100) AS [TimeFrom],CONVERT(varchar(15),CAST([TimeTo] AS Time),100) AS [TimeTo],[TotHrs] FROM [tbl_ShiftMaster] WHERE [CmpId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                if (dtShift != null)
                {
                    if (dtShift.Rows.Count > 0)
                    {
                        gvShift.DataSource = dtShift;
                        gvShift.DataBind();
                        string _from = "",_To="";
                        foreach (GridViewRow rw in gvShift.Rows)
                        {
                            HiddenField hfTimeFrom = (HiddenField)rw.FindControl("hfTimeFrom");
                            HiddenField hfTimeTo = (HiddenField)rw.FindControl("hfTimeTo");
                            DropDownList ddlTimeFrom = (DropDownList)rw.FindControl("ddlTimeFrom");
                            DropDownList ddlTimeTo = (DropDownList)rw.FindControl("ddlTimeTo");
                            if (hfTimeFrom.Value.Length == 6) hfTimeFrom.Value = "0"+hfTimeFrom.Value;
                            if (hfTimeTo.Value.Length == 6) hfTimeTo.Value = "0" + hfTimeTo.Value;
                            _from = hfTimeFrom.Value.Replace("AM", ":00 AM").Replace("PM", ":00 PM");
                            _To= hfTimeTo.Value.Replace("AM", ":00 AM").Replace("PM", ":00 PM");
                            ddlTimeFrom.SelectedValue =_from;
                            ddlTimeTo.SelectedValue = _To;
                        }
                    }
                    else
                    {
                        gvShift.DataSource = Query.ShowResult.FetchDataTable("SELECT [ShiftId],[ShiftName],[ShortName],'' [TimeFrom],'' [TimeTo],'' [TotHrs] FROM [tbl_Shift] ");
                        gvShift.DataBind();
                    }
                    dtShift.Dispose(); dtShift.Clear(); dtShift = null;
                }
            }
            else
            {
                gvShift.DataSource = gvShift.EmptyDataText;
                gvShift.DataBind();
            }
        }
    }
}