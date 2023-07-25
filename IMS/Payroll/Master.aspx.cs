using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using Methods;
using Telerik.Web.UI;

namespace IMS.Payroll
{
    public partial class Master : System.Web.UI.Page
    {
        string tablename;
        string fieldName;
        string GridQuery;
        method mt = new method();
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString);

        public void ddlState(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                DropDownList dy = (DropDownList)Table1.Rows[y].Cells[1].FindControl("CMB_State");
                string we = "select * from CityMaster where StateID=" + dy.Text + "";
                ds = mt.ExeCommond(we.ToString());
            }
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                DropDownList dy = (DropDownList)Table1.Rows[y].Cells[1].FindControl("CMB_City");
                dy.DataSource = ds.Tables[0];
                dy.DataTextField = "City";
                dy.DataValueField = "ID";
                dy.DataBind();
            }
        }
        public void GenerateEndDate(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            DateTime enddate = new DateTime();
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                RadDatePicker dy = (RadDatePicker)Table1.Rows[y].Cells[1].FindControl("RDP_Start_Date");
                DateTime dt = Convert.ToDateTime(dy.SelectedDate);
                enddate = dt.AddYears(1).AddDays(-1);



            }
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                RadDatePicker dy = (RadDatePicker)Table1.Rows[y].Cells[1].FindControl("RDP_End_Date");
                dy.SelectedDate = enddate;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request.QueryString["id"].ToString();
            Label1.Text = id + " Master";
            if (id != "")
            {



                SqlDataAdapter da = new SqlDataAdapter("select * from MasterControl where Code='" + id + "' order by aseqID", con);
                DataSet ds = new DataSet();
                da.Fill(ds);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    GridQuery = ds.Tables[0].Rows[0]["GridQuery"].ToString();
                    tablename = ds.Tables[0].Rows[0]["TableName"].ToString();
                    //  fieldName = fieldName + "," + ds.Tables[0].Rows[i]["FieldName"].ToString();
                    TableRow tr = new TableRow();
                    Table1.Rows.Add(tr);
                    //tr.HorizontalAlign = "Left";
                    for (int j = 0; j < 2; j++)
                    {
                        TableCell tc = new TableCell();
                        Table1.Rows[i].Cells.Add(tc);
                        //tc.HorizontalAlign = "Left";

                        if (j == 0)
                        {
                            tc.Width = 100;
                            Table1.Rows[i].Cells[j].Text = ds.Tables[0].Rows[i]["AliaseName"].ToString();
                        }
                        if (j == 1)
                        {
                            tc.Width = 200;
                            Table1.Rows[i].Cells[j].Controls.Add(cont(ds.Tables[0].Rows[i]["FieldName"].ToString(), ds.Tables[0].Rows[i]["ContType"].ToString()));


                            if (Table1.Rows[i].Cells[j].Controls[0].ToString() == "System.Web.UI.WebControls.DropDownList")
                            {
                                DropDownList d = (DropDownList)Table1.Rows[i].Cells[j].Controls[0];
                                SqlDataAdapter da1 = new SqlDataAdapter(ds.Tables[0].Rows[i]["SQLString"].ToString(), con);
                                DataSet ds1 = new DataSet();
                                da1.Fill(ds1);
                                d.Width = 200;
                                d.DataSource = ds1.Tables[0];
                                d.DataTextField = ds.Tables[0].Rows[i]["DisplayField"].ToString();
                                d.DataValueField = ds.Tables[0].Rows[i]["ValField"].ToString();
                                d.DataBind();

                            }
                        }
                    }
                }
            }
            if (id == "Bank")
            {

            }
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                DropDownList dy = (DropDownList)Table1.Rows[y].Cells[1].FindControl("CMB_State");
                if (dy != null)
                {
                    dy.SelectedIndexChanged += new EventHandler(ddlState);
                    dy.AutoPostBack = true;
                }

            }

            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                RadDatePicker dy = (RadDatePicker)Table1.Rows[y].Cells[1].FindControl("RDP_Start_Date");
                if (dy != null)
                {
                    //dy.SelectedDateChanged += new EventHandler(GenerateEndDate);
                    dy.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(GenerateEndDate);
                    dy.AutoPostBack = true;
                }

            }
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                TextBox dy = (TextBox)Table1.Rows[y].Cells[1].FindControl("TXT_Bank_Address");
                if (dy != null)
                {
                    dy.TextMode = TextBoxMode.MultiLine;
                    dy.Height = 50;
                    dy.Width = 200;
                }

            }
            for (int y = 0; y < Table1.Rows.Count; y++)
            {
                TextBox dy = (TextBox)Table1.Rows[y].Cells[1].FindControl("TXT_Fiscal_Year");
                if (dy != null)
                {
                    dy.Width = 177;
                }

            }


        }

        string id;
        string idall;
        Control cont(string field, string type)
        {
            TextBox t = new TextBox();
            DropDownList d = new DropDownList();
            CheckBox cb = new CheckBox();
            Control c = new Control();
            RadDatePicker rdp = new RadDatePicker();
            RadioButtonList rbt = new RadioButtonList();
            if (type == "TXT")
            {
                t.Width = 200;
                c = t;
                c.ID = type + "_" + field;
                id = id + "@" + c.ID;

            }
            if (type == "CMB")
            {

                d.Width = 200;
                c = d;
                c.ID = type + "_" + field;

            }
            if (type == "CHK")
            {
                c = cb;
                c.ID = type + "_" + field;

            }
            if (type == "RDP")
            {
                c = rdp;
                rdp.Width = 200;
                rdp.DateInput.DateFormat = "dd-MMM-yyyy";
                c.ID = type + "_" + field;
            }
            if (type == "RBT")
            {
                rbt.Items.Add("Male");
                rbt.Items.Add("Female");
                rbt.RepeatDirection = RepeatDirection.Horizontal;
                rbt.SelectedValue = "Male";
                c = rbt;
                c.ID = type + "_" + field;
            }
            idall = idall + '@' + c.ID;
            fieldName = fieldName + "," + field;
            return c;
        }
        int check;
        string type1()
        {
            idall = idall.Substring(1, idall.Length - 1);
            string[] spt = idall.Split('@');
            string a = "";
            string ab = "";
            for (int i = 0; i < spt.Length; i++)
            {
                if (spt[i] != "")
                {
                    ab = Table1.Rows[i].Cells[1].FindControl(spt[i]).ToString();
                }
                if (ab == "System.Web.UI.WebControls.TextBox")
                {
                    TextBox t = Table1.Rows[i].Cells[1].Controls[0] as TextBox;
                    if (t.Text.Contains("'"))
                    {
                        t.Text = t.Text.Replace("'", "");
                    }
                    if (t.Text != "")
                    {
                        a = a + "'" + t.Text + "',";
                        check = 1;
                    }
                    else
                    {
                        check = 0;
                    }
                }
                if (ab == "System.Web.UI.WebControls.DropDownList")
                {
                    DropDownList d = Table1.Rows[i].Cells[1].Controls[0] as DropDownList;
                    a = a + "'" + d.SelectedValue + "',";
                }
                if (ab == "System.Web.UI.WebControls.CheckBox")
                {
                    CheckBox cb = Table1.Rows[i].Cells[1].Controls[0] as CheckBox;
                    //cb.Checked = ds.Tables[0].Rows[0][i + 1].ToString();
                    a = a + "'" + cb.Checked.ToString() + "',";
                }
                if (ab == "System.Web.UI.WebControls.RadioButtonList")
                {
                    RadioButtonList cb = Table1.Rows[i].Cells[1].Controls[0] as RadioButtonList;
                    a = a + "'" + cb.SelectedItem.ToString() + "',";
                }
                if (ab == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker cb = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    a = a + "'" + cb.SelectedDate.ToString() + "',";
                }
            }
            return a;
        }
        string type2()
        {
            string update = "";
            string a = "";
            fieldName = fieldName.Substring(1, fieldName.Length - 1);
            string[] Fild = fieldName.Split(',');
            for (int i = 0; i < Fild.Length; i++)
            {
                if (Fild[i] != "")
                {
                    a = Table1.Rows[i].Cells[1].Controls[0].ToString();
                }
                if (a == "System.Web.UI.WebControls.TextBox")
                {
                    TextBox t = Table1.Rows[i].Cells[1].Controls[0] as TextBox;
                    if (t.Text.Contains("'"))
                    {
                        t.Text = t.Text.Replace("'", "");
                    }
                    if (t.Text != "")
                    {
                        update = update + Fild[i] + "='" + t.Text + "',";
                        check = 1;
                    }
                    else
                    {
                        check = 0;
                    }
                }
                if (a == "System.Web.UI.WebControls.DropDownList")
                {
                    DropDownList d = Table1.Rows[i].Cells[1].Controls[0] as DropDownList;
                    update = update + Fild[i] + "='" + d.SelectedValue + "',";
                }
                if (a == "System.Web.UI.WebControls.CheckBox")
                {
                    CheckBox cb = Table1.Rows[i].Cells[1].Controls[0] as CheckBox;
                    // cb.Checked = ds.Tables[0].Rows[0][i + 1].ToString();
                    update = update + Fild[i] + "='" + cb.Checked.ToString() + "',";
                }
                if (a == "System.Web.UI.WebControls.RadioButtonList")
                {
                    RadioButtonList cb = Table1.Rows[i].Cells[1].Controls[0] as RadioButtonList;
                    update = update + Fild[i] + "='" + cb.SelectedItem.ToString() + "',";
                }
                if (a == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker cb = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    // cb.Checked = ds.Tables[0].Rows[0][i + 1].ToString();
                    update = update + Fild[i] + "='" + cb.SelectedDate.ToString() + "',";
                }
            }
            return update;
        }
        string validate = "";
        protected void Button2_Click(object sender, EventArgs e)
        {
            updateid = 0;
            for (int i = 0; i < Table1.Rows.Count; i++)
            {
                string a = Table1.Rows[i].Cells[1].Controls[0].ToString();
                if (a == "System.Web.UI.WebControls.TextBox")
                {
                    TextBox t = Table1.Rows[i].Cells[1].Controls[0] as TextBox;
                    t.Text = string.Empty;
                    validate = t.Text;
                }
                if (a == "System.Web.UI.WebControls.CheckBox")
                {
                    CheckBox cb = Table1.Rows[i].Cells[1].Controls[0] as CheckBox;
                    cb.Checked = false;
                }
                if (a == "System.Web.UI.WebControls.RadioButtonList")
                {
                    RadioButtonList cb = Table1.Rows[i].Cells[1].Controls[0] as RadioButtonList;
                    cb.SelectedValue = "Male";
                }
                if (a == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker cb = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    cb.Clear();
                }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string up = "";
            if (updateid == 0 && validate == "")
            {
                string values = type1();
                if (check == 1)
                {
                    values = values.Substring(0, values.Length - 1);
                    string fill = fieldName;
                    fill = fill.Substring(1, fill.Length - 1);
                    SqlDataAdapter da = new SqlDataAdapter("insert into " + tablename + " (" + fill + ") values (" + values + ")", con);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                }
            }
            if (updateid != 0)
            {
                up = type2();
                if (check == 1)
                {
                    up = up.Substring(0, up.Length - 1);
                    SqlDataAdapter da1 = new SqlDataAdapter("update " + tablename + " set " + up + " where ID=" + updateid + "", con);
                    //da1.SelectCommand.Parameters.AddWithValue("@tablename", tablename); 
                    DataSet ds1 = new DataSet();
                    da1.Fill(ds1);
                }
            }
            Button2_Click(sender, e);
        }
        static int updateid;
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            idall = idall.Substring(1, idall.Length - 1);
            string[] a = idall.Split('@');
            string ab = "";
            fieldName = fieldName.Substring(1, fieldName.Length - 1);
            string[] Fild = fieldName.Split(',');
            GridViewRow r = GridView1.SelectedRow;
            string updatevalue = r.Cells[1].Text.ToString();
            if (updatevalue.Contains("'"))
            {
                updatevalue.Replace("'", "");
            }
            SqlDataAdapter da = new SqlDataAdapter("select ID," + fieldName + " from " + tablename + " where " + Fild[0] + "='" + updatevalue + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            updateid = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            for (int i = 0; i < ds.Tables[0].Columns.Count - 1; i++)
            {
                //if (a[i] != "")
                {
                    ab = Table1.Rows[i].Cells[1].Controls[0].ToString();
                }
                if (ab == "System.Web.UI.WebControls.TextBox")
                {
                    TextBox t = Table1.Rows[i].Cells[1].Controls[0] as TextBox;
                    t.Text = ds.Tables[0].Rows[0][i + 1].ToString();
                }
                if (ab == "System.Web.UI.WebControls.DropDownList")
                {
                    DropDownList d = Table1.Rows[i].Cells[1].Controls[0] as DropDownList;
                    //d.Text = r.Cells[i + 1].Text.ToString();
                    if (d.ID == "CMB_City")
                    {
                        string q = "select * from CityMaster where StateID='" + ds.Tables[0].Rows[0]["State"].ToString() + "'";
                        DataSet ds1 = mt.ExeCommond(q.ToString());
                        d.DataSource = ds1.Tables[0];
                        d.DataTextField = "City";
                        d.DataValueField = "ID";
                        d.DataBind();
                    }
                    d.SelectedValue = ds.Tables[0].Rows[0][i + 1].ToString();
                }
                if (ab == "System.Web.UI.WebControls.CheckBox")
                {
                    CheckBox cb = Table1.Rows[i].Cells[1].Controls[0] as CheckBox;
                    cb.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0][i + 1]);
                }
                if (ab == "System.Web.UI.WebControls.RadioButtonList")
                {
                    RadioButtonList cb = Table1.Rows[i].Cells[1].Controls[0] as RadioButtonList;
                    cb.SelectedValue = ds.Tables[0].Rows[0][i + 1].ToString();
                }
                if (ab == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker cb = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    cb.SelectedDate = Convert.ToDateTime(ds.Tables[0].Rows[0][i + 1]);
                }
            }
            GridView1.Visible = false;
        }
        public void bind()
        {
            SqlDataAdapter da = new SqlDataAdapter(GridQuery, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
            GridView1.Visible = true;
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            bind();
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("frm_Blank.aspx");
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            bind();
        }
    }

}