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

namespace IMS.Payroll
{
    public partial class Formula : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString);
        public static string formula = "";
        public static string condition = "";
        method mt = new method();
        public void filldrop(string valx)
        {
            DropDownList7.Items.Clear();
            SqlDataAdapter da = new SqlDataAdapter("select * from PaySetup where Category='" + valx + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            DropDownList7.Items.Clear();
            ListItem l = new ListItem("", "0");
            DropDownList7.DataSource = ds.Tables[0];
            DropDownList7.DataTextField = "Print_Name";
            DropDownList7.DataValueField = "Field_Name";
            DropDownList7.DataBind();
            DropDownList7.Items.Add(l);
            DropDownList7.SelectedValue = "0";

        }
        public static DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    ds.Clear();
                    formula = ""; condition = "";
                    RadioButtonList1.SelectedValue = "PayHead";
                    dp_PayHead2.Visible = true;
                    txt_value.Visible = false;
                    Panel2.Visible = false;
                    dp_PayHead3.Visible = true;
                    RadioButtonList2.SelectedValue = "PayHead";
                    txt_value0.Visible = false;
                    rdl_selectpayhead.SelectedValue = "Earnings";
                    filldrop("Earnings");
                    ds = mt.TableReturnDataSet("SelectAll", "FormulaMaster");
                    SqlDataAdapter daq = new SqlDataAdapter("select * from PaySetup", con);
                    DataSet dsq = new DataSet();
                    daq.Fill(dsq);
                    dp_PayHead2.DataSource = dsq.Tables[0];
                    dp_PayHead3.DataSource = dsq.Tables[0];
                    dp_PayHead2.DataTextField = "Print_Name";
                    dp_PayHead2.DataValueField = "Field_Name";
                    dp_PayHead3.DataTextField = "Print_Name";
                    dp_PayHead3.DataValueField = "Field_Name";
                    dp_PayHead2.DataBind();
                    dp_PayHead3.DataBind();
                    ListItem l = new ListItem("", "0");
                    dp_PayHead2.Items.Add(l);
                    dp_PayHead2.SelectedValue = "0";
                    dp_PayHead3.Items.Add(l);
                    dp_PayHead3.SelectedValue = "0";


                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();
                    foreach (GridViewRow r in GridView1.Rows)
                    {
                        CheckBox chk = (CheckBox)r.FindControl("CheckBox1");
                        if (ds.Tables[0].Rows[r.RowIndex]["Active"].ToString() == "T")
                        {
                            chk.Checked = true;
                        }
                    }
                }
            }
            catch { }
        }
        public bool chekoperator(string form)
        {
            if (form.Length > 0)
            {
                string last = form.Substring(form.Length - 1, 1);
                if (last.ToString() != "*" && last.ToString() != "/" && last.ToString() != "+" && last.ToString() != "-" && last.ToString() != "<" && last.ToString() != ">" && last.ToString() != ">=" && last.ToString() != "<=" && last.ToString() != "==" && last.ToString() != "!=" && last.ToString() != "||" && last.ToString() != "&&")
                {
                    Label1.Text = "";
                    return true;
                }
                else
                {
                    Label1.Text = "Two operator can not work together";
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public bool chekbricket(string form)
        {
            if (form.Length > 0)
            {
                string last = form.Substring(form.Length - 1, 1);
                if (last.ToString() != "[")
                {
                    Label1.Text = "";
                    return true;
                }
                else
                {
                    Label1.Text = "Can not be open bracket before operator";
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Condition.Checked == true)
            {
                Panel2.Visible = true;
            }
            else
            {
                Panel2.Visible = false;
            }
        }
        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList1.SelectedValue == "Value")
            {
                dp_PayHead2.Visible = false;
                txt_value.Visible = true;
            }
            if (RadioButtonList1.SelectedValue == "PayHead")
            {
                dp_PayHead2.Visible = true;
                txt_value.Visible = false;
            }
        }





        protected void dp_PayHead2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string xx = txt_FormulaShow.Text;
            txt_FormulaShow.Text = xx.ToString() + dp_PayHead2.SelectedValue.ToString();
            formula = formula + dp_PayHead2.SelectedValue.ToString() + "#";
            Label1.Text = "";
            dp_PayHead2.SelectedValue = "0";
            dp_PayHead2.Enabled = false;
            txt_value.Enabled = false;
            Button5.Enabled = false;

        }
        protected void txt_value_TextChanged(object sender, EventArgs e)
        {
            string xx = txt_FormulaShow.Text;
            txt_FormulaShow.Text = xx.ToString() + txt_value.Text;
            formula = formula + txt_value.Text + "#";
            txt_value.Text = "";
            dp_PayHead2.Enabled = false;
            txt_value.Enabled = false;
            Button5.Enabled = false;
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            txt_FormulaShow.Text = string.Empty;
            formula = "";
            dp_PayHead2.Enabled = true;
            txt_value.Enabled = true;
            Button5.Enabled = true;
        }


        protected void Button4_Click(object sender, EventArgs e)
        {
            txt_CONDShow.Text = string.Empty;
            condition = "";
            txt_value0.Enabled = true;
            dp_PayHead3.Enabled = true;

        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (formula.Length > 0)
                {
                    {
                        string last = formula.Substring(formula.Length - 1, 1);
                        if (last.ToString() != "*" && last.ToString() != "/" && last.ToString() != "+" && last.ToString() != "-")
                        {
                            mt.InsertFormulaP(DropDownList7.SelectedValue.ToString(), formula.ToString(), condition.ToString(), DateTime.Now, "T");
                            Label1.Text = "Formula successfully inserted";
                            txt_CONDShow.Text = "";
                            txt_FormulaShow.Text = "";
                            formula = "";
                            condition = "";
                            txt_value0.Enabled = true;
                            dp_PayHead2.Enabled = true;
                            dp_PayHead3.Enabled = true;
                            txt_value.Enabled = true;
                            Button5.Enabled = true;
                        }

                    }
                }
            }
            catch { }
        }
        protected void Button5_Click(object sender, EventArgs e)
        {
            try
            {

                string form = txt_FormulaShow.Text;
                if (form.Length > 0)
                {
                    string last = form.Substring(form.Length - 1, 1);
                    if (last.ToString() != "]")
                    {
                        string xx = txt_FormulaShow.Text;
                        txt_FormulaShow.Text = xx.ToString() + "[";
                        formula = formula + "[" + "#";
                        dp_PayHead2.Enabled = true;
                        txt_value.Enabled = true;
                        Label1.Text = "";
                    }
                }
                else
                {
                    string xx = txt_FormulaShow.Text;
                    txt_FormulaShow.Text = xx.ToString() + "[";
                    formula = formula + "[" + "#";
                    dp_PayHead2.Enabled = true;
                    txt_value.Enabled = true;
                    Label1.Text = "";

                }
            }
            catch
            { }
        }
        protected void Button7_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_FormulaShow.Text);
                if (t == true)
                {
                    bool tt = chekbricket(txt_FormulaShow.Text);
                    if (tt == true)
                    {
                        string xx = txt_FormulaShow.Text;
                        txt_FormulaShow.Text = xx.ToString() + "*";
                        formula = formula + "*" + "#";
                        Label1.Text = "";
                        dp_PayHead2.Enabled = true;
                        txt_value.Enabled = true;
                        Button5.Enabled = true;
                    }
                }
            }
            catch
            { }
        }
        protected void Button8_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_FormulaShow.Text);
                if (t == true)
                {
                    bool tt = chekbricket(txt_FormulaShow.Text);
                    if (tt == true)
                    {
                        string xx = txt_FormulaShow.Text;
                        txt_FormulaShow.Text = xx.ToString() + "/";
                        formula = formula + "/" + "#";
                        Label1.Text = "";
                        dp_PayHead2.Enabled = true;
                        txt_value.Enabled = true;
                        Button5.Enabled = true;
                    }
                }
            }
            catch
            { }
        }
        protected void Button9_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_FormulaShow.Text);
                if (t == true)
                {
                    bool tt = chekbricket(txt_FormulaShow.Text);
                    if (tt == true)
                    {
                        string xx = txt_FormulaShow.Text;
                        txt_FormulaShow.Text = xx.ToString() + "+";
                        formula = formula + "+" + "#";
                        Label1.Text = "";
                        dp_PayHead2.Enabled = true;
                        txt_value.Enabled = true;
                        Button5.Enabled = true;
                    }
                }
            }
            catch
            { }
        }
        protected void Button10_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_FormulaShow.Text);
                if (t == true)
                {
                    bool tt = chekbricket(txt_FormulaShow.Text);
                    if (tt == true)
                    {
                        string xx = txt_FormulaShow.Text;
                        txt_FormulaShow.Text = xx.ToString() + "-";
                        formula = formula + "-" + "#";
                        Label1.Text = "";
                        dp_PayHead2.Enabled = true;
                        txt_value.Enabled = true;
                        Button5.Enabled = true;
                    }
                }
            }
            catch
            { }

        }
        protected void Button11_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_CONDShow.Text);
                if (t == true)
                {
                    string xx = txt_CONDShow.Text;
                    txt_CONDShow.Text = xx.ToString() + "<";
                    condition = condition + "<" + "#";
                    dp_PayHead3.Enabled = true;
                    txt_value0.Enabled = true;
                    Label2.Text = "";
                }
            }
            catch { }
        }
        protected void Button12_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_CONDShow.Text);
                if (t == true)
                {
                    string xx = txt_CONDShow.Text;
                    txt_CONDShow.Text = xx.ToString() + ">";
                    condition = condition + ">" + "#";
                    dp_PayHead3.Enabled = true;
                    txt_value0.Enabled = true;
                    Label2.Text = "";
                }
            }
            catch { }
        }
        protected void Button13_Click(object sender, EventArgs e)
        {
            try
            {
                bool t = chekoperator(txt_CONDShow.Text);
                if (t == true)
                {
                    string xx = txt_CONDShow.Text;
                    txt_CONDShow.Text = xx.ToString() + "==";
                    condition = condition + "==" + "#";
                    dp_PayHead3.Enabled = true;
                    txt_value0.Enabled = true;
                    Label2.Text = "";
                }
            }
            catch { }
        }
        protected void Button14_Click(object sender, EventArgs e)
        {
            bool t = chekoperator(txt_CONDShow.Text);
            if (t == true)
            {
                string xx = txt_CONDShow.Text;
                txt_CONDShow.Text = xx.ToString() + "<=";
                condition = condition + "<=" + "#";
                dp_PayHead3.Enabled = true;
                txt_value0.Enabled = true;
            }
        }
        protected void Button15_Click(object sender, EventArgs e)
        {
            bool t = chekoperator(txt_CONDShow.Text);
            if (t == true)
            {
                string xx = txt_CONDShow.Text;
                txt_CONDShow.Text = xx.ToString() + ">=";
                condition = condition + ">=" + "#";
                dp_PayHead3.Enabled = true;
                txt_value0.Enabled = true;
            }
        }
        protected void Button16_Click(object sender, EventArgs e)
        {
            bool t = chekoperator(txt_CONDShow.Text);
            if (t == true)
            {
                string xx = txt_CONDShow.Text;
                txt_CONDShow.Text = xx.ToString() + "!=";
                condition = condition + "!=" + "#";
                dp_PayHead3.Enabled = true;
                txt_value0.Enabled = true;
            }
        }
        protected void Button17_Click(object sender, EventArgs e)
        {
            bool t = chekoperator(txt_CONDShow.Text);
            if (t == true)
            {
                string xx = txt_CONDShow.Text;
                txt_CONDShow.Text = xx.ToString() + "||";
                condition = condition + "||" + "#";
                dp_PayHead3.Enabled = true;
                txt_value0.Enabled = true;
            }
        }
        protected void Button18_Click(object sender, EventArgs e)
        {
            bool t = chekoperator(txt_CONDShow.Text);
            if (t == true)
            {
                string xx = txt_CONDShow.Text;
                txt_CONDShow.Text = xx.ToString() + "&&";
                condition = condition + "&&" + "#";
                dp_PayHead3.Enabled = true;
                txt_value0.Enabled = true;
            }
        }
        protected void dp_PayHead3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string xx = txt_CONDShow.Text;
            txt_CONDShow.Text = xx.ToString() + dp_PayHead3.SelectedValue.ToString();
            condition = condition + dp_PayHead3.SelectedValue.ToString() + "#";
            dp_PayHead3.SelectedValue = "0";
            dp_PayHead3.Enabled = false;
            txt_value0.Enabled = false;
        }
        protected void txt_value0_TextChanged(object sender, EventArgs e)
        {
            string xx = txt_CONDShow.Text;
            txt_CONDShow.Text = xx.ToString() + txt_value0.Text;
            condition = condition + txt_value0.Text + "#";
            txt_value0.Text = "";
            dp_PayHead3.Enabled = false;
            txt_value0.Enabled = false;

        }
        protected void Button6_Click(object sender, EventArgs e)
        {
            string form = txt_FormulaShow.Text;
            if (form.Length > 0)
            {
                string last = form.Substring(form.Length - 1, 1);
                if (last.ToString() != "*" && last.ToString() != "/" && last.ToString() != "+" && last.ToString() != "-" && last.ToString() != "[")
                {
                    string xx = txt_FormulaShow.Text;
                    txt_FormulaShow.Text = xx.ToString() + "]";
                    formula = formula + "]" + "#";
                    Label1.Text = "";
                    dp_PayHead2.Enabled = true;
                    txt_value.Enabled = true;
                    Button5.Enabled = true;
                }
                else
                {
                    Label1.Text = "can not be operator before close bracket";
                }
            }
        }
        protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RadioButtonList2.SelectedValue == "Value")
            {
                dp_PayHead3.Visible = false;
                txt_value0.Visible = true;
            }
            if (RadioButtonList2.SelectedValue == "PayHead")
            {
                dp_PayHead3.Visible = true;
                txt_value0.Visible = false;
            }
        }
        protected void rdl_selectpayhead_SelectedIndexChanged(object sender, EventArgs e)
        {
            filldrop(rdl_selectpayhead.SelectedValue.ToString());
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            try
            {
                GridViewRow row = ((LinkButton)sender).Parent.Parent as GridViewRow;
                int a = row.RowIndex;
                LinkButton link = (LinkButton)GridView1.Rows[a].FindControl("LinkButton1");
                string id = link.Text.ToString();
                string[] formula1 = (ds.Tables[0].Rows[a]["FormulaString"].ToString()).Split('#');
                string[] conditoin1 = (ds.Tables[0].Rows[a]["ConditionID"].ToString()).Split('#');
                for (int s = 0; s < formula1.Length; s++)
                {
                    TextBox1.Text = TextBox1.Text + formula1[s].ToString();
                }
                for (int d = 0; d < conditoin1.Length; d++)
                {
                    TextBox2.Text = TextBox2.Text + conditoin1[d].ToString();
                }
            }
            catch
            { }

        }
        protected void Button19_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow r in GridView1.Rows)
            {
                int id = Convert.ToInt32(GridView1.Rows[r.RowIndex].Cells[0].Text.ToString());
                CheckBox chk = (CheckBox)r.FindControl("CheckBox1");
                string ch = "";
                if (chk.Checked == true)
                {
                    ch = "T";
                }
                else
                {
                    ch = "F";
                }
                mt.updateactiveformula(ch, id);
            }

        }
        protected void Button20_Click(object sender, EventArgs e)
        {
            GridView1.Visible = true;
            Panel4.Visible = true;

        }
        protected void CheckBox2_CheckedChanged1(object sender, EventArgs e)
        {
            if (CheckBox2.Checked == true)
            {
                GridView1.Visible = true;
                Panel4.Visible = true;
            }
            else
            {
                GridView1.Visible = false;
                Panel4.Visible = false;
            }
        }
    }

}