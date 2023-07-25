using System;
using System.Collections;
using System.Collections.Generic;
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
using Telerik.Web.UI;
using Methods;

namespace IMS.Payroll
{
    public partial class Compensation : System.Web.UI.Page
    {
        string tablename;
        string fieldName;
        string GridQuery;
        method mt = new method();
        static int ded_check = 0;
        public static double[] Totalvalues = new double[5];
        DataSet dsp = new DataSet();
        Class1 cl = new Class1();
        SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["ConString"]);
        DataSet dsss = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                try
                {
                    if (Convert.ToString(Session["Type"]) == "User")
                    {
                        Button1.Enabled = false;
                    }
                    Panel5.Visible = false;
                    TextboxClear();
                    Panel2.Visible = true;
                    Panel3.Visible = false;

                    //checkit = 0;
                    Totalvalues[0] = 0;
                    Totalvalues[1] = 0;
                    Totalvalues[2] = 0;
                    ImageButton ibt = new ImageButton();
                    System.Web.UI.ImageClickEventArgs ex = new ImageClickEventArgs(0, 0);
                    ImageButton3_Click(ibt, ex);
                    string query = "";
                    if (Convert.ToString(Session["Type"]) != "Admin")
                    {
                        query = "select EmpCode as EmpCode,(Fname+ ' '+Mname +' '+Lname) as Name from HRDMaster where EmpCode='" + Convert.ToString(Session["EmpCode"]) + "' order by Fname";
                    }
                    else
                    {
                        query = "select EmpCode as EmpCode,(Fname+ ' '+Mname +' '+Lname) as Name from HRDMaster order by Fname";
                    }
                    SqlDataAdapter dss = new SqlDataAdapter(query.ToString(), con);
                    dss.Fill(dsss);
                    //dp_EmpCode.DataSource = dsss;
                    //dp_EmpCode.DataTextField = "EmpCode";
                    //dp_EmpCode.DataValueField = "Name";
                    //dp_EmpCode.DataBind();
                    for (int a = 0; a < dsss.Tables[0].Rows.Count; a++)
                    {
                        ListItem lst1 = new ListItem(dsss.Tables[0].Rows[a]["Name"].ToString(), dsss.Tables[0].Rows[a]["EmpCode"].ToString());
                        dp_EmpCode.Items.Add(lst1);
                    }
                    ListItem lst = new ListItem("<Select>", "0");
                    dp_EmpCode.Items.Add(lst);
                    dp_EmpCode.SelectedValue = "0";
                    Label1.Text = "";
                }
                catch
                {
                }
                try
                {
                    if (container != "")
                    {
                        dsp.Clear();
                        idall = "";
                        Table1.Rows.Clear();
                        idall = "";
                        string qu = "";
                        if (container == "Earnings")
                        {

                            qu = "select * from PaySetup where Field_Name !='Pay_Band' and Field_Name !='G_P' and Category='Earnings'  and PayHistory='T'";
                            SqlDataAdapter da = new SqlDataAdapter(qu, con);
                            da.Fill(dsp);
                            CreateForm();
                        }
                        if (container == "Deduction")
                        {

                            qu = "select * from PaySetup where (Category='Deduction ' and Field_Name !='Pay_Band' and Field_Name !='G_P'  and  PayMaster='T' and PayHistory='T') OR (Category='Loan ' )";
                            SqlDataAdapter da = new SqlDataAdapter(qu, con);
                            da.Fill(dsp);
                            CreateForm();
                        }

                    }
                }
                catch
                {
                }
                
            }
        }
        public static string container = "";
        public void CreateForm()
        {
            idall = "";
            Table1.Rows.Clear();
            try
            {

                Table1.Rows.Clear();
                if (dsp.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsp.Tables[0].Rows.Count; i++)
                    {
                        TableRow tr = new TableRow();

                        Table1.Rows.Add(tr);
                        for (int j = 0; j < 2; j++)
                        {
                            TableCell tc = new TableCell();

                            Table1.Rows[i].Cells.Add(tc);
                            if (j == 1)
                            {
                                tc.HorizontalAlign = HorizontalAlign.Right;
                            }
                            tc.Width = 200;
                            if (j == 0)
                            {
                                if (dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "CPF_Subs")
                                {
                                    Table1.Rows[i].Cells[j].Text = dsp.Tables[0].Rows[i]["Print_Name"].ToString() + " ( % )" + "<table><tr><td></td></tr></table>" + dsp.Tables[0].Rows[i]["Print_Name"].ToString() + " ( Amount )";

                                }
                                else
                                {
                                    Table1.Rows[i].Cells[j].Text = dsp.Tables[0].Rows[i]["Print_Name"].ToString();
                                }
                            }
                            if (j == 1)
                            {
                                if (dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "CPF_Subs")
                                {
                                    Table1.Rows[i].Cells[j].Controls.Add(cont(dsp.Tables[0].Rows[i]["Field_Name"].ToString(), "TXT"));
                                    Table1.Rows[i].Cells[j].Controls.Add(cont(dsp.Tables[0].Rows[i]["Field_Name"].ToString() + "_Amt", "TXT"));
                                    TextBox t = (TextBox)Table1.Rows[i].Cells[j].FindControl("TXT_" + dsp.Tables[0].Rows[i]["Field_Name"].ToString());
                                    t.ReadOnly = false;
                                    TextBox tt = (TextBox)Table1.Rows[i].Cells[j].FindControl("TXT_" + dsp.Tables[0].Rows[i]["Field_Name"].ToString() + "_Amt");
                                    tt.ReadOnly = false;
                                }
                                else if (dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Per_Pay" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "LIC_Ded" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Income_Tax" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Surcharge" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Washing_Allow" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "EOL" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Grp_Insurance" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Electric_Charge" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Water_Charge" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Ded_Others" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "Earn_Others" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "H_R_A" || dsp.Tables[0].Rows[i]["Field_Name"].ToString() == "T_A")
                                {
                                    Table1.Rows[i].Cells[j].Controls.Add(cont(dsp.Tables[0].Rows[i]["Field_Name"].ToString(), "TXT"));
                                    TextBox tt = (TextBox)Table1.Rows[i].Cells[j].FindControl("TXT_" + dsp.Tables[0].Rows[i]["Field_Name"].ToString());
                                    tt.ReadOnly = false;
                                }
                                else
                                {
                                    if (dsp.Tables[0].Rows[i]["Field_Type"].ToString() != "DateTime")
                                    {
                                        Table1.Rows[i].Cells[j].Controls.Add(cont(dsp.Tables[0].Rows[i]["Field_Name"].ToString(), "TXT"));

                                    }
                                    else
                                    {
                                        Table1.Rows[i].Cells[j].Controls.Add(cont(dsp.Tables[0].Rows[i]["Field_Name"].ToString(), "RDP"));
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        string id;
        public static string idall = "";
        Control cont(string field, string type)
        {
            TextBox t = new TextBox();
            DropDownList d = new DropDownList();
            CheckBox cb = new CheckBox();
            RadDatePicker rp = new RadDatePicker();
            RadioButtonList rdl = new RadioButtonList();
            Control c = new Control();
            if (type == "TXT")
            {
                t.Text = "0";
                t.ReadOnly = true;
                c = t;
                c.ID = type + "_" + field;

                id = id + "@" + c.ID;

            }
            if (type == "RDP")
            {
                c = rp;
                c.ID = type + "_" + field;
            }
            if (type == "RDL")
            {
                rdl.Items.Add("Yes");
                rdl.Items.Add("No");
                rdl.SelectedValue = "Yes";
                rdl.RepeatDirection = RepeatDirection.Horizontal;
                c = rdl;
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
                if (ab == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker d = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    a = a + "'" + d.SelectedDate + "',";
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
                if (a == "Telerik.Web.UI.RadDatePicker")
                {
                    RadDatePicker d = Table1.Rows[i].Cells[1].Controls[0] as RadDatePicker;
                    update = update + Fild[i] + "='" + d.SelectedDate + "',";
                }
            }
            return update;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            double z1 = 0;
            if (dp_EmpCode.SelectedValue != "0")
            {
                if (container == "Earnings")
                {
                    for (int a = 0; a < Table1.Rows.Count; a++)
                    {
                        TextBox t = Table1.Rows[a].Cells[1].Controls[0] as TextBox;
                        z1 = z1 + Convert.ToDouble(t.Text);
                    }
                    Totalvalues[0] = z1;
                    Label2.Text = "";
                    Label1.Text = Totalvalues[0].ToString();
                }
                if (container == "Deduction")
                {
                    double per = 0, amt = 0, cpf_subs = 0;
                    for (int a = 0; a < Table1.Rows.Count; a++)
                    {
                        TextBox t = (TextBox)Table1.Rows[a].Cells[1].FindControl("TXT_CPF_Subs");
                        try
                        {
                            per = Convert.ToDouble(t.Text);
                        }
                        catch
                        {
                            per = 0;

                        }
                        TextBox tt = (TextBox)Table1.Rows[a].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                        try
                        {
                            amt = Convert.ToDouble(tt.Text);
                        }
                        catch
                        {
                            amt = 0;
                        }
                    }
                    if (per != 0)
                    {

                        try
                        {
                            cpf_subs = (gradepay + payband) * per / 100;
                            cpf_subs = Convert.ToDouble(decimal.Round(Convert.ToDecimal(cpf_subs), System.MidpointRounding.AwayFromZero));
                        }
                        catch { }
                        for (int b = 0; b < Table1.Rows.Count; b++)
                        {
                            TextBox t = (TextBox)Table1.Rows[b].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                            t.Text = cpf_subs.ToString();
                        }
                    }
                    else
                    {
                        cpf_subs = amt;
                    }
                    TotalSalary();
                }

            }

            int gh = 0;
            try
            {
                if (dp_EmpCode.SelectedValue != "0")
                {
                    int empcode = Convert.ToInt32(dp_EmpCode.SelectedValue.ToString());
                    SqlDataAdapter sd = new SqlDataAdapter("Select * from PayMast Where Emp_Code='" + empcode + "'", con);
                    DataSet dss = new DataSet();
                    sd.Fill(dss);
                    if (dss.Tables[0].Rows.Count == 0)
                    {
                        Label2.Text = "Please Select Employee Code ";
                    }
                    else
                    {
                        if (container == "Earnings")
                        {
                            double per_pay = 0, washing_Allow = 0, Earn_Others = 0;
                            for (int z = 0; z < Table1.Rows.Count; z++)
                            {
                                TextBox t = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Per_Pay");
                                try
                                {
                                    per_pay = Convert.ToDouble(t.Text);
                                }
                                catch
                                {
                                    per_pay = 0;
                                }
                                TextBox tt = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Washing_Allow");
                                try
                                {
                                    washing_Allow = Convert.ToDouble(tt.Text);
                                }
                                catch
                                {
                                    washing_Allow = 0;
                                }
                                TextBox ttt = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Earn_Others");
                                try
                                {
                                    Earn_Others = Convert.ToDouble(ttt.Text);
                                }
                                catch
                                {
                                    Earn_Others = 0;
                                }
                            }
                            SqlDataAdapter da9 = new SqlDataAdapter("update  PayMast  set Per_Pay=" + per_pay + ",Washing_Allow=" + washing_Allow + ",Earn_Others=" + Earn_Others + " where Emp_Code=" + empcode + "", con);
                            DataSet ds9 = new DataSet();
                            da9.Fill(ds9);
                            TextboxClear();
                            Label2.Text = "<< Record Updated Successfully >>";
                        }
                        if (container == "Deduction")
                        {
                            double cpf = 0, cpf_per = 0, Incometax = 0, surcharge = 0, lic = 0, gi = 0, eol = 0, ec = 0, wc = 0, Ded_Others = 0;
                            for (int z = 0; z < Table1.Rows.Count; z++)
                            {
                                TextBox t = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                                try
                                {
                                    cpf = Convert.ToDouble(t.Text);
                                }
                                catch
                                {
                                    cpf = 0;
                                }
                                TextBox tt = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_CPF_Subs");
                                try
                                {
                                    cpf_per = Convert.ToDouble(tt.Text);
                                }
                                catch
                                {
                                    cpf_per = 0;
                                }
                                TextBox ttt = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Income_Tax");
                                try
                                {
                                    Incometax = Convert.ToDouble(ttt.Text);
                                }
                                catch
                                {
                                    Incometax = 0;
                                }
                                TextBox ttt4 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Surcharge");
                                try
                                {
                                    surcharge = Convert.ToDouble(ttt4.Text);
                                }
                                catch
                                {
                                    surcharge = 0;
                                }
                                TextBox ttt5 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_LIC_Ded");
                                try
                                {
                                    lic = Convert.ToDouble(ttt5.Text);
                                }
                                catch
                                {
                                    lic = 0;
                                }
                                TextBox ttt6 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Grp_Insurance");
                                try
                                {
                                    gi = Convert.ToDouble(ttt6.Text);
                                }
                                catch
                                {
                                    gi = 0;
                                }
                                TextBox ttt7 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Electric_Charge");
                                try
                                {
                                    ec = Convert.ToDouble(ttt7.Text);
                                }
                                catch
                                {
                                    ec = 0;
                                }
                                TextBox ttt8 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_EOL");
                                try
                                {
                                    eol = Convert.ToDouble(ttt8.Text);
                                }
                                catch
                                {
                                    eol = 0;
                                }
                                TextBox ttt9 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Water_Charge");
                                try
                                {
                                    wc = Convert.ToDouble(ttt9.Text);
                                }
                                catch
                                {
                                    wc = 0;
                                }
                                TextBox ttt10 = (TextBox)Table1.Rows[z].Cells[1].FindControl("TXT_Ded_Others");
                                try
                                {
                                    Ded_Others = Convert.ToDouble(ttt10.Text);
                                }
                                catch
                                {
                                    Ded_Others = 0;
                                }
                            }
                            SqlDataAdapter da1 = new SqlDataAdapter("update  PayMast  set LIC_Ded=" + lic + ", CPF_Per=" + cpf_per + ",Income_Tax=" + Incometax + ",Surcharge=" + surcharge + ",CPF_Subs=" + cpf + ",Grp_Insurance=" + gi + ",Electric_Charge=" + ec + ",EOL=" + eol + ",Water_Charge=" + wc + ",Ded_Others=" + Ded_Others + " where Emp_Code=" + empcode + "", con);
                            DataSet ds1 = new DataSet();
                            da1.Fill(ds1);
                            TextboxClear();
                            Label2.Text = "<< Record Updated Successfully >>";
                        }
                        if (container == "Others")
                        {
                            string check1, check2, check3;
                            if (chk_HRA.Checked == true)
                            {
                                check1 = "T";
                                SqlDataAdapter da21 = new SqlDataAdapter("update  PayMast  set H_R_A=0 where Emp_Code=" + empcode + "", con);
                                DataSet ds21 = new DataSet();
                                da21.Fill(ds21);
                            }
                            else
                            {
                                check1 = "F";
                            }
                            if (chk_TA.Checked == true)
                            {
                                check2 = "T";
                                SqlDataAdapter da22 = new SqlDataAdapter("update  PayMast  set T_A=0 where Emp_Code=" + empcode + "", con);
                                DataSet ds22 = new DataSet();
                                da22.Fill(ds22);
                            }
                            else
                            {
                                check2 = "F";
                            }
                            if (chk_TDS.Checked == true)
                            {
                                check3 = "T";
                                SqlDataAdapter da23 = new SqlDataAdapter("update  PayMast  set Income_Tax=0 where Emp_Code=" + empcode + "", con);
                                DataSet ds23 = new DataSet();
                                da23.Fill(ds23);
                            }
                            else
                            {
                                check3 = "F";
                            }
                            DataSet df = mt.WithConditionTableReturnDataSet("Others", "Emp_Code", dp_EmpCode.SelectedValue.ToString());
                            if (df.Tables[0].Rows.Count > 0)
                            {
                                SqlDataAdapter da22 = new SqlDataAdapter("update  Others  set H_R_A='" + check1 + "',T_A='" + check2 + "',Income_Tax='" + check3 + "' where Emp_Code=" + empcode + "", con);
                                DataSet ds22 = new DataSet();
                                da22.Fill(ds22);
                                TextboxClear();
                                Label2.Text = "<< Record Updated Successfully >>";
                            }
                            else
                            {
                                SqlDataAdapter da23 = new SqlDataAdapter("insert into Others(Emp_Code,H_R_A,T_A,Income_Tax)values(" + empcode + ",'" + check1 + "','" + check2 + "','" + check3 + "')  ", con);
                                DataSet ds23 = new DataSet();
                                da23.Fill(ds23);
                                TextboxClear();
                                Label2.Text = "<< Record Inserted Successfully >>";
                                Label3.Text = "";
                                Label1.Text = "";
                                lbl_NetPay.Text = "";
                                lbl_deduction.Text = "";
                                Panel5.Visible = false;
                            }

                        }
                        Label3.Text = "";
                        Label1.Text = "";
                        lbl_NetPay.Text = "";
                        lbl_deduction.Text = "";
                        Panel5.Visible = false;
                    }
                }
                else
                {
                    Label2.Text = "Please Insert Employee Code";
                    Panel5.Visible = false;
                }
            }
            catch { }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
        }
        public void TotalSalary()
        {
            double z = 0;
            if (container == "Earnings")
            {
                for (int a = 0; a < Table1.Rows.Count; a++)
                {
                    TextBox t = Table1.Rows[a].Cells[1].Controls[0] as TextBox;
                    z = z + Convert.ToDouble(t.Text);
                }
                z = z + Convert.ToDouble(txt_GradePay.Text) + Convert.ToDouble(txt_PayBand.Text);
                Totalvalues[0] = z;
                Label2.Text = "";
                Label1.Text = Totalvalues[0].ToString();
                lbl_deduction.Text = Totalvalues[1].ToString();
                lbl_NetPay.Text = (Totalvalues[0] - Totalvalues[1]).ToString();
            }
            if (container == "Deduction")
            {
                for (int a = 0; a < Table1.Rows.Count; a++)
                {
                    TextBox t = Table1.Rows[a].Cells[1].Controls[0] as TextBox;
                    if (t.ID == "TXT_CPF_Subs")
                    {
                        TextBox tt = Table1.Rows[a].Cells[1].FindControl("TXT_CPF_Subs_Amt") as TextBox;
                        z = z + Convert.ToDouble(tt.Text);
                    }
                    else
                    {
                        z = z + Convert.ToDouble(t.Text);
                    }
                }
                Totalvalues[1] = z;
                Label2.Text = "";
                Label1.Text = Totalvalues[0].ToString();
                lbl_deduction.Text = Totalvalues[1].ToString();
                lbl_NetPay.Text = (Totalvalues[0] - Totalvalues[1]).ToString();
            }
        }
        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            Label1.Text = "";
            Table1.Rows.Clear();
            // container = "Deduction";
            //CreateForm("Deduction");
        }
        Button bt = new Button();
        protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
        {


            ded_check = 1;
            Panel2.Visible = true;
            Panel3.Visible = false;
            Panel4.Visible = false;
            Label1.Text = "";
            Table1.Rows.Clear();
            dsp.Clear();
            container = "Deduction";
            idall = "";
            SqlDataAdapter da = new SqlDataAdapter("select * from PaySetup where (Category='Deduction ' and Field_Name !='Pay_Band' and Field_Name !='G_P'  and  PayMaster='T' and PayHistory='T') OR (Category='Loan ' )", con);
            da.Fill(dsp);
            CreateForm();

            ImageButton3.ImageUrl = "images" + "/" + "earnings.jpg";
            ImageButton2.ImageUrl = "images" + "/" + "deductions1.jpg";
            ImageButton6.ImageUrl = "images" + "/" + "Others.jpg";
            if (dp_EmpCode.SelectedValue != "0")
            {
                DataSet dsw = mt.WithConditionTableReturnDataSet("PayMast", "Emp_Code", dp_EmpCode.SelectedValue.ToString());
                double cpfper = 0;
                if (dsw.Tables[0].Rows.Count > 0)
                {

                    try
                    {
                        cpfper = Convert.ToDouble(dsw.Tables[0].Rows[0]["CPF_Per"].ToString());
                    }
                    catch { }
                }
                if (dst != null)
                {

                    if (dst.Tables.Count > 0)
                    {
                        if (dst.Tables[0].Rows.Count > 0)
                        {
                            for (int x = 0; x < Table1.Rows.Count; x++)
                            {
                                if (dsp.Tables[0].Rows[x]["Field_Name"].ToString() == "CPF_Subs")
                                {
                                    TextBox t = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_" + dsp.Tables[0].Rows[x]["Field_Name"].ToString() + "_Amt");
                                    try
                                    {
                                        t.Text = Convert.ToDouble(dst.Tables[0].Rows[0][dsp.Tables[0].Rows[x]["Field_Name"].ToString()].ToString()).ToString();
                                    }
                                    catch
                                    {
                                        t.Text = "0";
                                    }
                                    TextBox tt = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_CPF_Subs");
                                    tt.Text = cpfper.ToString();

                                }
                                else
                                {
                                    TextBox t = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_" + dsp.Tables[0].Rows[x]["Field_Name"].ToString());
                                    try
                                    {
                                        t.Text = Convert.ToDouble(dst.Tables[0].Rows[0][dsp.Tables[0].Rows[x]["Field_Name"].ToString()].ToString()).ToString();
                                    }
                                    catch
                                    {
                                        t.Text = "0";
                                    }
                                }

                            }
                            TotalSalary();
                        }
                    }
                    else
                    {
                        TextboxClear();
                    }

                    for (int x = 0; x < Table1.Rows.Count; x++)
                    {
                        if (dsp.Tables[0].Rows[x]["Field_Name"].ToString() == "CPF_Subs")
                        {
                            TextBox t = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_" + dsp.Tables[0].Rows[x]["Field_Name"].ToString() + "_Amt");
                            try
                            {
                                t.Text = Convert.ToDouble(dst.Tables[0].Rows[0][dsp.Tables[0].Rows[x]["Field_Name"].ToString()].ToString()).ToString();
                            }
                            catch
                            {
                                t.Text = "0";
                            }
                            TextBox tt = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_CPF_Subs");
                            tt.Text = cpfper.ToString();

                        }
                    }
                }
            }
            else
            {
                TextboxClear();
            }

        }
        protected void ImageButton3_Click(object sender, ImageClickEventArgs e)
        {

            try
            {
                Panel2.Visible = true;
                Panel3.Visible = false;
                Panel4.Visible = true;
                Label1.Text = "";
                Table1.Rows.Clear();
                dsp.Clear();
                idall = "";
                container = "Earnings";
                SqlDataAdapter da = new SqlDataAdapter("select * from PaySetup where Field_Name !='Pay_Band' and Field_Name !='G_P' and Category='Earnings'   and PayHistory='T'", con);
                da.Fill(dsp);
                CreateForm();
                ImageButton3.ImageUrl = "images" + "/" + "earnings1.jpg";
                ImageButton2.ImageUrl = "images" + "/" + "deductions.jpg";
                ImageButton6.ImageUrl = "images" + "/" + "Others.jpg";
                if (dp_EmpCode.SelectedValue != "0")
                {

                    if (dst != null)
                    {
                        if (dst.Tables.Count > 0)
                        {
                            if (dst.Tables[0].Rows.Count > 0)
                            {
                                for (int x = 0; x < Table1.Rows.Count; x++)
                                {
                                    if (dsp.Tables[0].Rows[x]["Field_Name"].ToString() == "CPF_Subs")
                                    {
                                        TextBox t = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_" + dsp.Tables[0].Rows[x]["Field_Name"].ToString() + "_Amt");
                                        try
                                        {
                                            t.Text = Convert.ToDouble(dst.Tables[0].Rows[0][dsp.Tables[0].Rows[x]["Field_Name"].ToString()].ToString()).ToString();
                                        }
                                        catch
                                        {
                                            t.Text = "0";
                                        }
                                    }
                                    else
                                    {
                                        TextBox t = (TextBox)Table1.Rows[x].Cells[1].FindControl("TXT_" + dsp.Tables[0].Rows[x]["Field_Name"].ToString());
                                        try
                                        {
                                            t.Text = Convert.ToDouble(dst.Tables[0].Rows[0][dsp.Tables[0].Rows[x]["Field_Name"].ToString()].ToString()).ToString();
                                        }
                                        catch
                                        {
                                            t.Text = "0";
                                        }
                                    }
                                    TotalSalary();
                                }
                            }
                        }
                        else
                        {
                            TextboxClear();
                        }
                    }

                }
                else
                {
                    TextboxClear();
                }
            }
            catch
            {
            }
        }
        public void TextboxClear()
        {
            for (int d = 0; d < Table1.Rows.Count; d++)
            {
                TextBox t = (TextBox)Table1.Rows[d].Cells[1].Controls[0];
                t.Text = "0";
                if (t.ID == "TXT_CPF_Subs")
                {
                    TextBox tt = (TextBox)Table1.Rows[d].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                    tt.Text = "0";
                }

            }
            Label2.Text = "";
            Label1.Text = "";
            dp_EmpCode.SelectedValue = "0";
            txt_GradePay.Text = "0";
            txt_PayBand.Text = "0";
            chk_HRA.Checked = false;
            chk_TA.Checked = false;
            chk_TDS.Checked = false;
        }
        protected void ImageButton4_Click(object sender, ImageClickEventArgs e)
        {
        }
        public static int xs = 0;
        protected void Button3_Click(object sender, EventArgs e)
        {
        }
        static double payband = 0, gradepay = 0;
        static DataSet dst = new DataSet();
        protected void dp_EmpCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            Panel5.Visible = true;
            Panel2.Visible = true;
            Panel3.Visible = false;
            Panel4.Visible = true;
            Label1.Text = "";
            Table1.Rows.Clear();
            dsp.Clear();
            idall = "";
            container = "Earnings";
            SqlDataAdapter da = new SqlDataAdapter("select * from PaySetup where Field_Name !='Pay_Band' and Field_Name !='G_P' and Category='Earnings'   and PayHistory='T'", con);
            da.Fill(dsp);
            CreateForm();
            ImageButton3.ImageUrl = "images" + "/" + "earnings1.jpg";
            ImageButton2.ImageUrl = "images" + "/" + "deductions.jpg";
            ImageButton6.ImageUrl = "images" + "/" + "Others.jpg";
            string a = dp_EmpCode.SelectedValue.ToString();
            TextboxClear();
            dp_EmpCode.SelectedIndex = dp_EmpCode.Items.IndexOf(dp_EmpCode.Items.FindByValue(a.ToString()));
            if (dp_EmpCode.SelectedValue != "0")
            {
                SqlDataAdapter dss = new SqlDataAdapter("select * from HRDMaster where EmpCode=" + dp_EmpCode.SelectedValue.ToString() + "", con);
                DataSet dsfg = new DataSet();
                dss.Fill(dsfg);

                Label3.Text = dsfg.Tables[0].Rows[0]["Empcode"].ToString();
                dst.Clear();
                SqlDataAdapter dat = new SqlDataAdapter("select * from PayHistory h, PayMast m where h.EmpCode=m.Emp_Code and h.Date_Pay=m.Date_Pay and h.EmpCode=" + dp_EmpCode.SelectedValue.ToString() + "", con);
                dat.Fill(dst);
                try
                {
                    gradepay = Convert.ToDouble(dst.Tables[0].Rows[0]["G_P"].ToString());
                }
                catch
                {
                    gradepay = 0;
                }
                txt_GradePay.Text = gradepay.ToString();
                try
                {
                    payband = Convert.ToDouble(dst.Tables[0].Rows[0]["Pay_Band"].ToString());
                }
                catch
                { payband = 0; }
                txt_PayBand.Text = payband.ToString();
                //Button2_Click(sender, e);
            }
            else
            {
                Label2.Text = "Please Select Employee Code";
                dst.Clear();
                TextboxClear();
            }
            ImageButton ibt = new ImageButton();
            System.Web.UI.ImageClickEventArgs ex = new ImageClickEventArgs(0, 0);
            ImageButton3_Click(ibt, ex);
            ImageButton2_Click(ibt, ex);
            ImageButton3_Click(ibt, ex);
        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {

        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            TextboxClear();
            Label3.Text = "";
            lbl_deduction.Text = "";
            lbl_NetPay.Text = "";
            Label1.Text = "";
            Panel5.Visible = false;
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            double z = 0;
            if (dp_EmpCode.SelectedValue != "0")
            {
                if (container == "Earnings")
                {
                    for (int a = 0; a < Table1.Rows.Count; a++)
                    {
                        TextBox t = Table1.Rows[a].Cells[1].Controls[0] as TextBox;
                        z = z + Convert.ToDouble(t.Text);
                    }
                    Totalvalues[0] = z;
                    Label2.Text = "";
                    Label1.Text = Totalvalues[0].ToString();
                }
                if (container == "Deduction")
                {
                    double per = 0, amt = 0, cpf_subs = 0;
                    for (int a = 0; a < Table1.Rows.Count; a++)
                    {
                        TextBox t = (TextBox)Table1.Rows[a].Cells[1].FindControl("TXT_CPF_Subs");
                        try
                        {
                            per = Convert.ToDouble(t.Text);
                        }
                        catch
                        {
                            per = 0;

                        }
                        TextBox tt = (TextBox)Table1.Rows[a].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                        try
                        {
                            amt = Convert.ToDouble(tt.Text);
                        }
                        catch
                        {
                            amt = 0;
                        }
                    }
                    if (per != 0)
                    {

                        try
                        {
                            cpf_subs = (gradepay + payband) * per / 100;
                        }
                        catch { }
                        for (int b = 0; b < Table1.Rows.Count; b++)
                        {
                            TextBox t = (TextBox)Table1.Rows[b].Cells[1].FindControl("TXT_CPF_Subs_Amt");
                            t.Text = cpf_subs.ToString();
                        }
                    }
                    else
                    {
                        cpf_subs = amt;
                    }
                    TotalSalary();
                }

            }

        }
        protected void ImageButton6_Click(object sender, ImageClickEventArgs e)
        {
            container = "Others";
            Panel2.Visible = false;
            Panel3.Visible = true;
            Panel4.Visible = false;
            ImageButton3.ImageUrl = "images" + "/" + "earnings.jpg";
            ImageButton2.ImageUrl = "images" + "/" + "deductions.jpg";
            ImageButton6.ImageUrl = "images" + "/" + "Others1.jpg";
            //Label1.Text = "";
            Label2.Text = "";
            if (dp_EmpCode.SelectedValue != "0")
            {
                DataSet dsts = mt.WithConditionTableReturnDataSet("Others", "Emp_Code", dp_EmpCode.SelectedValue.ToString());
                if (dsts.Tables[0].Rows.Count > 0)
                {
                    if (dsts.Tables[0].Rows[0]["H_R_A"].ToString() == "T")
                    {
                        chk_HRA.Checked = true;
                    }
                    if (dsts.Tables[0].Rows[0]["T_A"].ToString() == "T")
                    {
                        chk_TA.Checked = true;
                    }
                    if (dsts.Tables[0].Rows[0]["Income_Tax"].ToString() == "T")
                    {
                        chk_TDS.Checked = true;
                    }
                }
            }
            else
            {
            }
        }
        protected void btn_Close_Click(object sender, EventArgs e)
        {
            Response.Redirect("frm_Blank.aspx");
        }
    }    

}