using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using Data_Access;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace IMS.Payroll
{
    public partial class DutyRoster : System.Web.UI.Page
    {
        DataTable dtRoster = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Query.FillDDNon(ddlSite, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlSite.Items.Insert(0, new ListItem("---Select---", "0"));
                Query.FillDDNon(ddlEmpShift, "SELECT [ShiftId],[ShortName] FROM [tbl_Shift] ORDER BY [ShortName]", "ShortName", "ShiftId");
                ddlEmpShift.Items.Insert(0, new ListItem("---Select---", "0"));
                //Query.FillDDNon(ddlYear, "SELECT [SiteCode],[SiteName] FROM [tbl_Site] WHERE [VendorId]='" + Session["VId"].ToString() + "' ORDER BY [SiteName]", "SiteName", "SiteCode");
                ddlYear.Items.Insert(0, new ListItem(DateTime.Now.AddYears(1).Year.ToString(), DateTime.Now.AddYears(1).Year.ToString()));
                ddlYear.Items.Insert(0, new ListItem(DateTime.Now.Year.ToString(), DateTime.Now.Year.ToString()));
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //DateTime ab;
            //int a=ab.DayOfWeek;
            DataTable sdt;
            int _noFind = 0,loop=0;
            string strShift="";
            if (ViewState["_dayNm"].ToString() == "Mon")
                _noFind = 6;
            else if(ViewState["_dayNm"].ToString() == "Tue")
                _noFind = 7;
            else if (ViewState["_dayNm"].ToString() == "Wed")
                _noFind = 8;
            else if (ViewState["_dayNm"].ToString() == "Thu")
                _noFind = 9;
            else if (ViewState["_dayNm"].ToString() == "Fri")
                _noFind = 10;
            else if (ViewState["_dayNm"].ToString() == "Sat")
                _noFind = 11;
            else if (ViewState["_dayNm"].ToString() == "Sun")
                _noFind = 12;
            foreach (GridViewRow rw in gvRoster.Rows)
            {
                HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                DropDownList ddlWk1 = (DropDownList)rw.FindControl("ddlWk1");
                DropDownList ddlWk2 = (DropDownList)rw.FindControl("ddlWk2");
                DropDownList ddlWk3 = (DropDownList)rw.FindControl("ddlWk3");
                DropDownList ddlWk4 = (DropDownList)rw.FindControl("ddlWk4");
                DropDownList ddlWk5 = (DropDownList)rw.FindControl("ddlWk5");
                DropDownList ddlWk6 = (DropDownList)rw.FindControl("ddlWk6");
                sdt = Query.ShowResult.FetchDataTable("SELECT * FROM [tbl_EmpRoster] WHERE [CompId]='" + Session["VId"].ToString().Trim() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [EmpId]='" + hfEmp.Value + "' AND [Year]='" + ddlYear.SelectedValue + "' AND [Month]='" + ddlMonth.SelectedValue + "'");
                if (sdt != null)
                {
                    if (sdt.Rows.Count > 0)
                    {
                        Query.ShowResult.DMLanguage("UPDATE [tbl_EmpRoster] SET [WK1]='" + ddlWk1.SelectedValue + "',[WK2]='" + ddlWk2.SelectedValue + "',[WK3]='" + ddlWk3.SelectedValue + "',[WK4]='" + ddlWk4.SelectedValue + "',[WK5]='" + ddlWk5.SelectedValue + "',[WK6]='" + ddlWk6.SelectedValue + "'  WHERE [CompId]='" + Session["VId"].ToString().Trim() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [EmpId]='" + hfEmp.Value + "' AND [Year]='" + ddlYear.SelectedValue + "' AND [Month]='" + ddlMonth.SelectedValue + "'");
                    }
                    else
                    {
                        Query.ShowResult.DMLanguage("INSERT INTO [tbl_EmpRoster]([CompId],[SiteId],[EmpId],[Year],[Month],[WK1],[WK2],[WK3],[WK4],[WK5],[WK6],[InitBy],[InitDate]) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + hfEmp.Value + "','" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + ddlWk1.SelectedValue + "','" + ddlWk2.SelectedValue + "','" + ddlWk3.SelectedValue + "','" + ddlWk4.SelectedValue + "','" + ddlWk5.SelectedValue + "','" + ddlWk6.SelectedValue + "','"+Session["EId"].ToString()+"','"+DateTime.Now+"')");
                    }
                    sdt.Dispose(); sdt.Clear(); sdt = null;
                }
                loop = Convert.ToInt16(ViewState["_firstOfMonth"].ToString());
                for (int i = 1; i <= loop; i++)
                {
                    if(((_noFind+i)/7)==1)strShift=ddlWk1.SelectedValue;
                    else if(((_noFind+i)/7)==2)strShift=ddlWk2.SelectedValue;
                    else if(((_noFind+i)/7)==3)strShift=ddlWk3.SelectedValue;
                    else if(((_noFind+i)/7)==4)strShift=ddlWk4.SelectedValue;
                    else if(((_noFind+i)/7)==5)strShift=ddlWk5.SelectedValue;
                    else if(((_noFind+i)/7)==6)strShift=ddlWk6.SelectedValue;
                    Query.ShowResult.DMLanguage("INSERT INTO [tbl_EmpRosterDetail]([CompId],[SiteId],[EmpId],[Year],[Month],[Day],[ShiftId],[ShiftDate],[WK],[InitBy],[InitDate]) VALUES('" + Session["VId"].ToString() + "','" + ddlSite.SelectedValue + "','" + hfEmp.Value + "','" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + i + "','" + strShift + "','" + i.ToString() + "-" + ddlMonth.SelectedItem.Text + "-" + ddlYear.SelectedValue + "','" + ((_noFind + i) / 7).ToString() + "','" + Session["EId"].ToString() + "','" + DateTime.Now + "')");
                }
            }
        }

        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMonth.SelectedIndex > 0)
            {
                //System.Globalization.CultureInfo cult_info = System.Globalization.CultureInfo.CreateSpecificCulture("no");
                //System.Globalization.Calendar cal = cult_info.Calendar;
                //int weekCount = cal.GetWeekOfYear(ddlMonth.SelectedItem.Text, cult_info.DateTimeFormat.CalendarWeekRule, cult_info.DateTimeFormat.FirstDayOfWeek);
                DateTime today = Convert.ToDateTime("01-" + ddlMonth.SelectedItem.Text.ToString() + "-" + ddlYear.SelectedValue.ToString());// DateTime.Now;
                //extract the month
                int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
                DateTime firstOfMonth = new DateTime(today.Year, today.Month, 1);
                //days of week starts by default as Sunday = 0
                string _dayNm1 = firstOfMonth.ToString("ddd");
                ViewState["_dayNm"] = firstOfMonth.ToString("ddd");
                ViewState["_firstOfMonth"] = daysInMonth;
                int firstDayOfMonth = (int)firstOfMonth.DayOfWeek;
                int weeksInMonth = (int)Math.Ceiling((firstDayOfMonth + daysInMonth) / 7.0);
                //Label1.Text = weeksInMonth.ToString();
                //Console.WriteLine("5 weeks in month");
                dtRoster = Query.ShowResult.FetchDataTable("SELECT [EmpId],[EmpName],'' [WK1],'' [WK2],'' [WK3],'' [WK4],'' [WK5],'' [WK6] FROM [tbl_Employee] WHERE [VendorId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "'");
                gvRoster.DataSource = dtRoster;
                gvRoster.DataBind();
                dtRoster.Dispose(); dtRoster.Clear(); dtRoster = null;
                Query.FillDDNon(ddlEmployee, "SELECT DISTINCT [EmpId],[dbo].[udf_Emp](EmpId) AS EmpNm FROM [tbl_EmpRosterDetail] WHERE [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [Year]='" + ddlYear.SelectedValue + "' AND [Month]='" + ddlMonth.SelectedValue + "'", "EmpNm", "EmpId");
                ddlEmployee.Items.Insert(0,new ListItem("---Select---","0"));
                dtRoster = Query.ShowResult.FetchDataTable("SELECT a.[VendorId],a.[SiteId],a.[EmpId],a.[EmpName],b.[WK1],b.[WK2],b.[WK3],b.[WK4],b.[WK5],b.[WK6]  FROM [tbl_Employee] a INNER JOIN [tbl_EmpRoster] b ON a.VendorId=b.CompId AND a.SiteId=b.SiteId AND a.EmpId=b.EmpId WHERE a.[VendorId]='" + Session["VId"].ToString() + "' AND a.[SiteId]='" + ddlSite.SelectedValue + "' AND b.[Year]='" + ddlYear.SelectedValue + "' AND b.[Month]='" + ddlMonth.SelectedValue + "'");
                foreach (GridViewRow rw in gvRoster.Rows)
                {
                    HiddenField hfEmp = (HiddenField)rw.FindControl("hfEmp");
                    DropDownList ddlWk1 = (DropDownList)rw.FindControl("ddlWk1");
                    DropDownList ddlWk2 = (DropDownList)rw.FindControl("ddlWk2");
                    DropDownList ddlWk3 = (DropDownList)rw.FindControl("ddlWk3");
                    DropDownList ddlWk4 = (DropDownList)rw.FindControl("ddlWk4");
                    DropDownList ddlWk5 = (DropDownList)rw.FindControl("ddlWk5");
                    DropDownList ddlWk6 = (DropDownList)rw.FindControl("ddlWk6");
                    foreach (DataRow drw in dtRoster.Rows)
                    {
                        if (hfEmp.Value.Trim() == drw["EmpId"].ToString().Trim())
                        {
                            ddlWk1.SelectedValue = drw["WK1"].ToString();
                            ddlWk2.SelectedValue = drw["WK2"].ToString();
                            ddlWk3.SelectedValue = drw["WK3"].ToString();
                            ddlWk4.SelectedValue = drw["WK4"].ToString();
                            ddlWk5.SelectedValue = drw["WK5"].ToString();
                            ddlWk6.SelectedValue = drw["WK6"].ToString();
                        }
                    }
                    if (weeksInMonth == 5)
                        rw.Cells[6].Style["display"] = "none";
                    else if (weeksInMonth == 4)
                    {
                        rw.Cells[6].Style["display"] = "none";
                        rw.Cells[5].Style["display"] = "none";
                    }
                    else if (weeksInMonth == 3)
                    {
                        rw.Cells[6].Style["display"] = "none";
                        rw.Cells[5].Style["display"] = "none";
                        rw.Cells[4].Style["display"] = "none";
                    }
                }
                if (dtRoster != null)
                {
                    dtRoster.Dispose(); dtRoster.Clear(); dtRoster = null;
                }
                if (ddlMonth.SelectedValue == "1" || ddlMonth.SelectedValue == "3" || ddlMonth.SelectedValue == "5" || ddlMonth.SelectedValue == "7" || ddlMonth.SelectedValue == "8" || ddlMonth.SelectedValue == "10" || ddlMonth.SelectedValue == "12")
                {
                    dtRoster = Query.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp](EmpId) AS [Employee Name],[dbo].[udf_Shift]([1]) AS [1],[dbo].[udf_Shift]([2]) AS [2],[dbo].[udf_Shift]([3]) AS [3],[dbo].[udf_Shift]([4]) AS [4],[dbo].[udf_Shift]([5]) AS [5],[dbo].[udf_Shift]([6]) AS [6],[dbo].[udf_Shift]([7]) AS [7],[dbo].[udf_Shift]([8]) AS [8],[dbo].[udf_Shift]([9]) AS [9],[dbo].[udf_Shift]([10]) AS [10],[dbo].[udf_Shift]([11]) AS [11],[dbo].[udf_Shift]([12]) AS [12],[dbo].[udf_Shift]([13]) AS [13],[dbo].[udf_Shift]([14]) AS [14],[dbo].[udf_Shift]([15]) AS [15],[dbo].[udf_Shift]([16]) AS [16],[dbo].[udf_Shift]([17]) AS [17],[dbo].[udf_Shift]([18]) AS [18],[dbo].[udf_Shift]([19]) AS [19],[dbo].[udf_Shift]([20]) AS [20],[dbo].[udf_Shift]([21]) AS [21],[dbo].[udf_Shift]([22]) AS [22],[dbo].[udf_Shift]([23]) AS [23],[dbo].[udf_Shift]([24]) AS [24],[dbo].[udf_Shift]([25]) AS [25],[dbo].[udf_Shift]([26]) AS [26],[dbo].[udf_Shift]([27]) AS [27],[dbo].[udf_Shift]([28]) AS [28],[dbo].[udf_Shift]([29]) AS [29],[dbo].[udf_Shift]([30]) AS [30],[dbo].[udf_Shift]([31]) AS [31] FROM (SELECT EmpId,[Day],[ShiftId] FROM [tbl_EmpRosterDetail] WHERE [CompId]='SL-V001' AND [SiteId]='CR023(102102)' AND [Year]='2019' AND [Month]='4') p PIVOT(SUM([ShiftId]) FOR [DAY] IN([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],[28],[29],[30],[31])) V ");
                }
                else if (ddlMonth.SelectedValue == "4" || ddlMonth.SelectedValue == "6" || ddlMonth.SelectedValue == "9" || ddlMonth.SelectedValue == "11")
                {
                    dtRoster = Query.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp](EmpId) AS [Employee Name],[dbo].[udf_Shift]([1]) AS [1],[dbo].[udf_Shift]([2]) AS [2],[dbo].[udf_Shift]([3]) AS [3],[dbo].[udf_Shift]([4]) AS [4],[dbo].[udf_Shift]([5]) AS [5],[dbo].[udf_Shift]([6]) AS [6],[dbo].[udf_Shift]([7]) AS [7],[dbo].[udf_Shift]([8]) AS [8],[dbo].[udf_Shift]([9]) AS [9],[dbo].[udf_Shift]([10]) AS [10],[dbo].[udf_Shift]([11]) AS [11],[dbo].[udf_Shift]([12]) AS [12],[dbo].[udf_Shift]([13]) AS [13],[dbo].[udf_Shift]([14]) AS [14],[dbo].[udf_Shift]([15]) AS [15],[dbo].[udf_Shift]([16]) AS [16],[dbo].[udf_Shift]([17]) AS [17],[dbo].[udf_Shift]([18]) AS [18],[dbo].[udf_Shift]([19]) AS [19],[dbo].[udf_Shift]([20]) AS [20],[dbo].[udf_Shift]([21]) AS [21],[dbo].[udf_Shift]([22]) AS [22],[dbo].[udf_Shift]([23]) AS [23],[dbo].[udf_Shift]([24]) AS [24],[dbo].[udf_Shift]([25]) AS [25],[dbo].[udf_Shift]([26]) AS [26],[dbo].[udf_Shift]([27]) AS [27],[dbo].[udf_Shift]([28]) AS [28],[dbo].[udf_Shift]([29]) AS [29],[dbo].[udf_Shift]([30]) AS [30] FROM (SELECT EmpId,[Day],[ShiftId] FROM [tbl_EmpRosterDetail] WHERE [CompId]='SL-V001' AND [SiteId]='CR023(102102)' AND [Year]='2019' AND [Month]='4') p PIVOT(SUM([ShiftId]) FOR [DAY] IN([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],[28],[29],[30])) V ");
                }
                else
                {
                    if (Convert.ToInt32(ddlYear.SelectedValue) % 4 != 0)
                    {
                        dtRoster = Query.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp](EmpId) AS [Employee Name],[dbo].[udf_Shift]([1]) AS [1],[dbo].[udf_Shift]([2]) AS [2],[dbo].[udf_Shift]([3]) AS [3],[dbo].[udf_Shift]([4]) AS [4],[dbo].[udf_Shift]([5]) AS [5],[dbo].[udf_Shift]([6]) AS [6],[dbo].[udf_Shift]([7]) AS [7],[dbo].[udf_Shift]([8]) AS [8],[dbo].[udf_Shift]([9]) AS [9],[dbo].[udf_Shift]([10]) AS [10],[dbo].[udf_Shift]([11]) AS [11],[dbo].[udf_Shift]([12]) AS [12],[dbo].[udf_Shift]([13]) AS [13],[dbo].[udf_Shift]([14]) AS [14],[dbo].[udf_Shift]([15]) AS [15],[dbo].[udf_Shift]([16]) AS [16],[dbo].[udf_Shift]([17]) AS [17],[dbo].[udf_Shift]([18]) AS [18],[dbo].[udf_Shift]([19]) AS [19],[dbo].[udf_Shift]([20]) AS [20],[dbo].[udf_Shift]([21]) AS [21],[dbo].[udf_Shift]([22]) AS [22],[dbo].[udf_Shift]([23]) AS [23],[dbo].[udf_Shift]([24]) AS [24],[dbo].[udf_Shift]([25]) AS [25],[dbo].[udf_Shift]([26]) AS [26],[dbo].[udf_Shift]([27]) AS [27],[dbo].[udf_Shift]([28]) AS [28] FROM (SELECT EmpId,[Day],[ShiftId] FROM [tbl_EmpRosterDetail] WHERE [CompId]='SL-V001' AND [SiteId]='CR023(102102)' AND [Year]='2019' AND [Month]='4') p PIVOT(SUM([ShiftId]) FOR [DAY] IN([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],[28])) V ");
                    }
                    else
                    {
                        dtRoster = Query.ShowResult.FetchDataTable("SELECT [dbo].[udf_Emp](EmpId) AS [Employee],[dbo].[udf_Shift]([1]) AS [1],[dbo].[udf_Shift]([2]) AS [2],[dbo].[udf_Shift]([3]) AS [3],[dbo].[udf_Shift]([4]) AS [4],[dbo].[udf_Shift]([5]) AS [5],[dbo].[udf_Shift]([6]) AS [6],[dbo].[udf_Shift]([7]) AS [7],[dbo].[udf_Shift]([8]) AS [8],[dbo].[udf_Shift]([9]) AS [9],[dbo].[udf_Shift]([10]) AS [10],[dbo].[udf_Shift]([11]) AS [11],[dbo].[udf_Shift]([12]) AS [12],[dbo].[udf_Shift]([13]) AS [13],[dbo].[udf_Shift]([14]) AS [14],[dbo].[udf_Shift]([15]) AS [15],[dbo].[udf_Shift]([16]) AS [16],[dbo].[udf_Shift]([17]) AS [17],[dbo].[udf_Shift]([18]) AS [18],[dbo].[udf_Shift]([19]) AS [19],[dbo].[udf_Shift]([20]) AS [20],[dbo].[udf_Shift]([21]) AS [21],[dbo].[udf_Shift]([22]) AS [22],[dbo].[udf_Shift]([23]) AS [23],[dbo].[udf_Shift]([24]) AS [24],[dbo].[udf_Shift]([25]) AS [25],[dbo].[udf_Shift]([26]) AS [26],[dbo].[udf_Shift]([27]) AS [27],[dbo].[udf_Shift]([28]) AS [28],[dbo].[udf_Shift]([29]) AS [29] FROM (SELECT EmpId,[Day],[ShiftId] FROM [tbl_EmpRosterDetail] WHERE [CompId]='SL-V001' AND [SiteId]='CR023(102102)' AND [Year]='2019' AND [Month]='4') p PIVOT(SUM([ShiftId]) FOR [DAY] IN([1],[2],[3],[4],[5],[6],[7],[8],[9],[10],[11],[12],[13],[14],[15],[16],[17],[18],[19],[20],[21],[22],[23],[24],[25],[26],[27],[28],[29])) V ");
                    }
                }
                
                if (dtRoster != null)
                {
                    gvDetail.DataSource = dtRoster;
                    gvDetail.DataBind();
                    int _getday=Convert.ToInt16(ViewState["_firstOfMonth"].ToString());

                    int _noFind = 0, loop = 0;
                    string strShift = "";
                    if (ViewState["_dayNm"].ToString() == "Mon")
                        _noFind = 0;
                    else if (ViewState["_dayNm"].ToString() == "Tue")
                        _noFind = 1;
                    else if (ViewState["_dayNm"].ToString() == "Wed")
                        _noFind = 2;
                    else if (ViewState["_dayNm"].ToString() == "Thu")
                        _noFind = 3;
                    else if (ViewState["_dayNm"].ToString() == "Fri")
                        _noFind = 4;
                    else if (ViewState["_dayNm"].ToString() == "Sat")
                        _noFind = 5;
                    else if (ViewState["_dayNm"].ToString() == "Sun")
                        _noFind = 6;
                    for(int i=1;i<=_getday;i++)
                    {
                        if((_noFind+i)%7==0)
                        {
                            gvDetail.HeaderRow.Cells[i].Style["color"] = "red";
                        }
                    }
                    foreach (GridViewRow rw in gvDetail.Rows)
                    {
                        for (int i = 1; i <= _getday; i++)
                        {
                            if ((_noFind + i) % 7 == 0)
                            {
                                rw.Cells[i].Style["color"] = "red";
                            }
                        }
                    }
                    //gvDetail.FooterRow.Cells[_noFind].Style["color"]="red";
                    //gvDetail.FooterRow.Cells[_noFind+7].Style["color"]="red";
                    //gvDetail.FooterRow.Cells[_noFind+14].Style["color"]="red";
                    //gvDetail.FooterRow.Cells[_noFind+21].Style["color"]="red";
                    
                    dtRoster.Dispose(); dtRoster.Clear(); dtRoster = null;
                }
                else
                {
                    gvDetail.DataSource = gvDetail.EmptyDataText;
                    gvDetail.DataBind();

                }
            }
            else
            {
                gvRoster.DataSource = gvRoster.EmptyDataText;
                gvRoster.DataBind();
                gvDetail.DataSource = gvDetail.EmptyDataText;
                gvDetail.DataBind();
            }
        }

        protected void gvRoster_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //Find the DropDownList in the Row
                DropDownList ddlWk1 = (e.Row.FindControl("ddlWk1") as DropDownList);
                DropDownList ddlWk2 = (e.Row.FindControl("ddlWk2") as DropDownList);
                DropDownList ddlWk3 = (e.Row.FindControl("ddlWk3") as DropDownList);
                DropDownList ddlWk4 = (e.Row.FindControl("ddlWk4") as DropDownList);
                DropDownList ddlWk5 = (e.Row.FindControl("ddlWk5") as DropDownList);
                DropDownList ddlWk6 = (e.Row.FindControl("ddlWk6") as DropDownList);
                DataSet _getds = GetData("SELECT [ShiftId],[ShortName] [ShiftName] FROM [tbl_Shift]");
                if (_getds != null)
                {
                    ddlWk1.DataSource = _getds.Tables[0];
                    ddlWk1.DataTextField = "ShiftName";
                    ddlWk1.DataValueField = "ShiftId";
                    ddlWk1.DataBind();
                    ddlWk2.DataSource = _getds.Tables[0];
                    ddlWk2.DataTextField = "ShiftName";
                    ddlWk2.DataValueField = "ShiftId";
                    ddlWk2.DataBind();
                    ddlWk3.DataSource = _getds.Tables[0];
                    ddlWk3.DataTextField = "ShiftName";
                    ddlWk3.DataValueField = "ShiftId";
                    ddlWk3.DataBind();
                    ddlWk4.DataSource = _getds.Tables[0];
                    ddlWk4.DataTextField = "ShiftName";
                    ddlWk4.DataValueField = "ShiftId";
                    ddlWk4.DataBind();
                    ddlWk5.DataSource = _getds.Tables[0];
                    ddlWk5.DataTextField = "ShiftName";
                    ddlWk5.DataValueField = "ShiftId";
                    ddlWk5.DataBind();
                    ddlWk6.DataSource = _getds.Tables[0];
                    ddlWk6.DataTextField = "ShiftName";
                    ddlWk6.DataValueField = "ShiftId";
                    ddlWk6.DataBind();
                    _getds.Dispose(); _getds.Clear(); _getds = null;
                }
                //Add Default Item in the DropDownList
                ddlWk1.Items.Insert(0, new ListItem("---select---", "0"));
                ddlWk2.Items.Insert(0, new ListItem("---select---", "0"));
                ddlWk3.Items.Insert(0, new ListItem("---select---", "0"));
                ddlWk4.Items.Insert(0, new ListItem("---select---", "0"));
                ddlWk5.Items.Insert(0, new ListItem("---select---", "0"));
                ddlWk6.Items.Insert(0, new ListItem("---select---", "0"));

                //Select the Country of Customer in DropDownList
                //string country = (e.Row.FindControl("lblCountry") as Label).Text;
                //ddlCountries.Items.FindByValue(country).Selected = true;
            }
        }
        private DataSet GetData(string query)
        {
            string conString = ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString;
            SqlCommand cmd = new SqlCommand(query);
            using (SqlConnection con = new SqlConnection(conString))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    using (DataSet ds = new DataSet())
                    {
                        sda.Fill(ds);
                        return ds;
                    }
                }
            }            
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (ddlEmployee.SelectedIndex > 0 && txtDate.Text.Trim() != "")
            {
                Query.ShowResult.DMLanguage("UPDATE [tbl_EmpRosterDetail] SET [ShiftId]='"+ddlEmpShift.SelectedValue+"' WHERE  [CompId]='" + Session["VId"].ToString() + "' AND [SiteId]='" + ddlSite.SelectedValue + "' AND [Year]='" + ddlYear.SelectedValue + "' AND [Month]='" + ddlMonth.SelectedValue + "' AND [ShiftDate]='"+txtDate.Text+"' AND [EmpId]='"+ddlEmployee.SelectedValue+"' ");
                ddlMonth_SelectedIndexChanged(sender,e);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please Select Employee and Date...!');", true);
            }
        }
    }
}