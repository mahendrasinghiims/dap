using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
namespace Methods
{

    public class method
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["SwiftIMSPark"].ConnectionString);
        //DataSet ds;
        public DataSet ExeCommond(string que)
        {
            SqlDataAdapter da = new SqlDataAdapter(que, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public string FISCALYEAR()
        {
            SqlDataAdapter da = new SqlDataAdapter("select Fiscal_Year from CompanySetUpInfo", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            string fiscal_year = ds.Tables[0].Rows[0]["Fiscal_Year"].ToString();
            return fiscal_year;
        }

        public DataSet SingleFldDataSet(string proc, string tablename, string fldname)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter(proc, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@name", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@Fieldname", fldname);
            sd.Fill(ds);
            return ds;
        }
        public DataSet DropDownFillMethod(string tablename, string fldname)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("SelectField", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@name", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@Fieldname", fldname);
            sd.Fill(ds);
            return ds;
        }
        public DataSet TableReturnDataSet(string proc, string tablename)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter(proc, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@name", tablename);
            sd.Fill(ds);
            return ds;
        }
        public int MaxNO(string tablename, string fldname)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("GetNextNo", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@tablename", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@fieldname", fldname);
            sd.Fill(ds);
            int a = int.Parse(ds.Tables[0].Rows[0][0].ToString());
            return a;
        }
        public DataSet WithConditionTableReturnDataSet(string tablename, string Fieldname, string Value)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("SelectTableCon", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@table_name", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@Fieldname", Fieldname);
            sd.SelectCommand.Parameters.AddWithValue("@Value", Value);
            sd.Fill(ds);
            return ds;
        }
        public DataSet WithConditionTableReturnDataSetForCity(string Value)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("Select * from CityMaster  where StateID='" + Value + "' order by City", con);
            sd.Fill(ds);
            return ds;
        }
        public DataSet selectfrompaysetup(string Value)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("SelectPaySetUp", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Value", Value.ToString());
            sd.Fill(ds);
            return ds;
        }
        public DataSet AddColoumntoTable(string tablename, string Fieldname, string Value)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("ColField", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@TabName1", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@FldName", Fieldname);
            sd.SelectCommand.Parameters.AddWithValue("@FldType", Value.ToString());
            sd.Fill(ds);
            return ds;
        }
        public DataSet Official_Insert(string SPName, int EmpCode, string Designation, string Report_Manager, string Work_Location, string Admin_Location, string Section, string Pay_Location, string Category, string Cost_Center, string Classification, string Sub_Department, DateTime Confirmed, DateTime Retirement_Date, DateTime Due_Date, DateTime Promotion_Date, DateTime Duration_Upto, DateTime Last_IncrementDate, DateTime Probation_Period, DateTime Next_IncrementDate, string Department, string AppointMent, string PayBandName, string PayBandScale, string GradePay, string PayBand)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Designation ", Designation);
            sd.SelectCommand.Parameters.AddWithValue("@Report_Manager", Report_Manager);
            sd.SelectCommand.Parameters.AddWithValue("@Work_Location", Work_Location);
            sd.SelectCommand.Parameters.AddWithValue("@Admin_Location", Admin_Location);
            sd.SelectCommand.Parameters.AddWithValue("@Section", Section);
            sd.SelectCommand.Parameters.AddWithValue("@Pay_Location", Pay_Location);
            sd.SelectCommand.Parameters.AddWithValue("@Category", Category);
            sd.SelectCommand.Parameters.AddWithValue("@Cost_Center ", Cost_Center);
            sd.SelectCommand.Parameters.AddWithValue("@Classification", Classification);
            sd.SelectCommand.Parameters.AddWithValue("@Department", Department);
            sd.SelectCommand.Parameters.AddWithValue("@Sub_Department", Sub_Department);
            sd.SelectCommand.Parameters.AddWithValue("@Confirmed", Confirmed);
            sd.SelectCommand.Parameters.AddWithValue("@Retirement_Date", Retirement_Date);
            sd.SelectCommand.Parameters.AddWithValue("@Due_Date", Due_Date);
            sd.SelectCommand.Parameters.AddWithValue("@Promotion_Date", Promotion_Date);
            sd.SelectCommand.Parameters.AddWithValue("@Duration_Upto ", Duration_Upto);
            sd.SelectCommand.Parameters.AddWithValue("@Last_IncrementDate ", Last_IncrementDate);
            sd.SelectCommand.Parameters.AddWithValue("@Probation_Period", Probation_Period);
            sd.SelectCommand.Parameters.AddWithValue("@Next_IncrementDate", Next_IncrementDate);
            sd.SelectCommand.Parameters.AddWithValue("@AppointMent", AppointMent);
            sd.SelectCommand.Parameters.AddWithValue("@PayBandName", PayBandName);
            sd.SelectCommand.Parameters.AddWithValue("@PayBandScale", PayBandScale);
            sd.SelectCommand.Parameters.AddWithValue("@GradePay", GradePay);
            sd.SelectCommand.Parameters.AddWithValue("@PayBand", PayBand);
            sd.Fill(ds);
            return ds;

        }
        public void OtherInfo_Insert(string SPName, int EmpCode, string Bank_Name, string Sb_account, string Pf_No, string Esi_No, string pan_no, string Tan_No, DateTime Contract_EndDate,  DateTime Last_AppraisalDate, DateTime Transfer_date)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Bank_Name", Bank_Name);
            sd.SelectCommand.Parameters.AddWithValue("@Sb_account", Sb_account);
            sd.SelectCommand.Parameters.AddWithValue("@Pf_No", Pf_No);
            sd.SelectCommand.Parameters.AddWithValue("@Esi_No", Esi_No);
            sd.SelectCommand.Parameters.AddWithValue("@Pan_No", pan_no);
            sd.SelectCommand.Parameters.AddWithValue("@Tan_No ", Tan_No);
            sd.SelectCommand.Parameters.AddWithValue("@Contract_EndDate", Contract_EndDate);
            sd.SelectCommand.Parameters.AddWithValue("@Last_AppraisalDate", Last_AppraisalDate);
            sd.SelectCommand.Parameters.AddWithValue("@Transfer_date", Transfer_date);
            sd.Fill(ds);


        }
        public void Insert_FamilyPensioner(string PROC, int PensionerCode, string PensionType, string FamilyPensionCode, string Fname, string Mname, string Lname, string Address, string City, string State, string PinCode, string Relation, string Bank_name, string Bank_Ac_No, DateTime Start_Date, string Old_Pension, string New_Pension, string Country, string BankAdd)
        {
            SqlDataAdapter da = new SqlDataAdapter(PROC, con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@PensionerCode", PensionerCode);
            da.SelectCommand.Parameters.AddWithValue("@PensionType", PensionType);
            da.SelectCommand.Parameters.AddWithValue("@FamilyPensionCode", FamilyPensionCode);
            da.SelectCommand.Parameters.AddWithValue("@Fname", Fname);
            da.SelectCommand.Parameters.AddWithValue("@Mname", Mname);
            da.SelectCommand.Parameters.AddWithValue("@Lname", Lname);
            da.SelectCommand.Parameters.AddWithValue("@Address", Address);
            da.SelectCommand.Parameters.AddWithValue("@City", City);
            da.SelectCommand.Parameters.AddWithValue("@State", State);
            da.SelectCommand.Parameters.AddWithValue("@PinCode", PinCode);
            da.SelectCommand.Parameters.AddWithValue("@Relation", Relation);
            //da.SelectCommand.Parameters.AddWithValue("@Active",Active);
            da.SelectCommand.Parameters.AddWithValue("@Bank_name", Bank_name);
            da.SelectCommand.Parameters.AddWithValue("@Bank_Ac_No", Bank_Ac_No);
            da.SelectCommand.Parameters.AddWithValue("@Start_Date", Start_Date);
            da.SelectCommand.Parameters.AddWithValue("@Old_Pension", Old_Pension);
            da.SelectCommand.Parameters.AddWithValue("@New_Pension", New_Pension);
            da.SelectCommand.Parameters.AddWithValue("@Country", Country);
            da.SelectCommand.Parameters.AddWithValue("@BankAdd", BankAdd);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void InsertPensioner(string PROC, int Emp_Code, int PensionerCode, string Active, string Fname, string Mname, string Lname, string Per_Add, string Per_City, string Per_State, string Country, string Per_Pincode, String Phone, string Mbb_No, string Email_Add, string Gender, string Marital, DateTime DOB, string Birth_Palace, string Bank_Ac_No, string Bank_Name, string Last_Disg, DateTime DOR, string Gratuty, string Last_pay_Scale, string Last_Pay_Drawn, string Old_Pension, string New_Pension, string CVP, string Notes, DateTime DPC, DateTime DRC, DateTime DPG, DateTime DLE, DateTime DOD, string CPF_Benificialy, string ALE, string photo)
        {
            SqlDataAdapter da = new SqlDataAdapter(PROC, con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Emp_Code", Emp_Code);
            da.SelectCommand.Parameters.AddWithValue("@PensionerCode", PensionerCode);
            da.SelectCommand.Parameters.AddWithValue("@Active", Active);
            da.SelectCommand.Parameters.AddWithValue("@Fname", Fname);
            da.SelectCommand.Parameters.AddWithValue("@Mname", Mname);
            da.SelectCommand.Parameters.AddWithValue("@Lname", Lname);
            da.SelectCommand.Parameters.AddWithValue("@Per_Add", Per_Add);
            da.SelectCommand.Parameters.AddWithValue("@Per_city", Per_City);
            da.SelectCommand.Parameters.AddWithValue("@Per_State", Per_State);
            da.SelectCommand.Parameters.AddWithValue("@Country", Country);
            da.SelectCommand.Parameters.AddWithValue("@Per_Pincode", Per_Pincode);
            da.SelectCommand.Parameters.AddWithValue("@Phone", Phone);
            da.SelectCommand.Parameters.AddWithValue("@Mbb_No", Mbb_No);
            da.SelectCommand.Parameters.AddWithValue("@Email_Add", Email_Add);
            da.SelectCommand.Parameters.AddWithValue("@Gender", Gender);
            da.SelectCommand.Parameters.AddWithValue("@Marital", Marital);
            da.SelectCommand.Parameters.AddWithValue("@DOB", DOB);
            da.SelectCommand.Parameters.AddWithValue("@Birth_Palace", Birth_Palace);
            da.SelectCommand.Parameters.AddWithValue("@Bank_Ac_No", Bank_Ac_No);
            da.SelectCommand.Parameters.AddWithValue("@Bank_Name", Bank_Name);
            da.SelectCommand.Parameters.AddWithValue("@Last_Disg", Last_Disg);
            da.SelectCommand.Parameters.AddWithValue("@DOR", DOR);
            da.SelectCommand.Parameters.AddWithValue("@Gratuty", Gratuty);
            da.SelectCommand.Parameters.AddWithValue("@Last_pay_Scale", Last_pay_Scale);
            da.SelectCommand.Parameters.AddWithValue("@Last_Pay_Drawn", Last_Pay_Drawn);
            da.SelectCommand.Parameters.AddWithValue("@Old_Pension", Old_Pension);
            da.SelectCommand.Parameters.AddWithValue("@New_Pension", New_Pension);
            da.SelectCommand.Parameters.AddWithValue("@CVP", CVP);
            da.SelectCommand.Parameters.AddWithValue("@Notes", Notes);
            da.SelectCommand.Parameters.AddWithValue("@DPC", DPC);
            da.SelectCommand.Parameters.AddWithValue("@DRC", DRC);
            da.SelectCommand.Parameters.AddWithValue("@DPG", DPG);
            da.SelectCommand.Parameters.AddWithValue("@DLE", DLE);
            da.SelectCommand.Parameters.AddWithValue("@DOD", DOD);
            da.SelectCommand.Parameters.AddWithValue("@CPF_Benificialy", CPF_Benificialy);
            da.SelectCommand.Parameters.AddWithValue("@ALE ", ALE);
            da.SelectCommand.Parameters.AddWithValue("@photo ", photo);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void HrdQual_Insert(string SPName, int EmpCode, string Qual_Code, string Univ_Code, string College, string Place, int Passing_Year, double Percentage, string Div_Grade, string Subject)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Qual_Code", Qual_Code);
            sd.SelectCommand.Parameters.AddWithValue("@Univ_Code", Univ_Code);
            sd.SelectCommand.Parameters.AddWithValue("@College", College);
            sd.SelectCommand.Parameters.AddWithValue("@Place", Place);
            sd.SelectCommand.Parameters.AddWithValue("@Passing_Year ", Passing_Year);
            sd.SelectCommand.Parameters.AddWithValue("@Percentage ", Percentage);
            sd.SelectCommand.Parameters.AddWithValue("@Div_Grade", Div_Grade);
            sd.SelectCommand.Parameters.AddWithValue("@Subject", Subject);
            sd.Fill(ds);

        }
        public void HrdFamily_Insert(string SPName, int EmpCode, string RName, string Relation, DateTime RDOB, double Age, string Dependent, string Nominee)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@RName", RName);
            sd.SelectCommand.Parameters.AddWithValue("@Relation", Relation);
            sd.SelectCommand.Parameters.AddWithValue("@RDOB", RDOB);
            sd.SelectCommand.Parameters.AddWithValue("@Age", Age);
            sd.SelectCommand.Parameters.AddWithValue("@Dependent ", Dependent);
            sd.SelectCommand.Parameters.AddWithValue("@Nominee ", Nominee);
            sd.Fill(ds);
        }
        public DataSet WithConditionTableDelete(string tablename, string Fieldname, string Value)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("DeleteTableCon", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@table_name", tablename);
            sd.SelectCommand.Parameters.AddWithValue("@Fieldname", Fieldname);
            sd.SelectCommand.Parameters.AddWithValue("@Value", Value);
            sd.Fill(ds);
            return ds;
        }
        public void HrdExp_Insert(string SPName, int EmpCode, string org_name, string Dsg_Name, DateTime FromDate, DateTime Todate, int Year, double Salary, string JobProfile, string LReason)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Org_Name", org_name);
            sd.SelectCommand.Parameters.AddWithValue("@Dsg_Name", Dsg_Name);
            sd.SelectCommand.Parameters.AddWithValue("@Exp_From", FromDate);
            sd.SelectCommand.Parameters.AddWithValue("@Exp_To", Todate);
            sd.SelectCommand.Parameters.AddWithValue("@Exp_Year ", Year);
            sd.SelectCommand.Parameters.AddWithValue("@Exp_Salary ", Salary);
            sd.SelectCommand.Parameters.AddWithValue("@Job_Profile", JobProfile);
            sd.SelectCommand.Parameters.AddWithValue("@Leave_Reason ", LReason);
            sd.Fill(ds);
        }
        public void GenralInsert(string PROC, int empcode, string category, string fname, string mname, string lname, string perAddress, string percity, string perstate, string perpincode, string PerCountry, string mailstreet, string mailcity, string mailstate, string mailpin, string mailCountry, string phoneno, string mobno, string email, string a, string b, string c, string d, string e, string f, string g, string h, string gender, string marital, string blood, string religion, DateTime dob, string birthplace, string spousename, DateTime Mar_Date, string PassNO, DateTime Pass_Date, string DL, string Nationaly, string Domicile, string photo, string CityType, int Seniority_No)
        {
            SqlDataAdapter da = new SqlDataAdapter(PROC, con);

            DataSet ds = new DataSet();
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", empcode);
            da.SelectCommand.Parameters.AddWithValue("@Category", category);
            da.SelectCommand.Parameters.AddWithValue("@Fname", fname);
            da.SelectCommand.Parameters.AddWithValue("@Mname", mname);
            da.SelectCommand.Parameters.AddWithValue("@Lname", lname);
            da.SelectCommand.Parameters.AddWithValue("@Per_Address", perAddress);
            da.SelectCommand.Parameters.AddWithValue("@Per_City", percity);
            da.SelectCommand.Parameters.AddWithValue("@Per_State", perstate);
            da.SelectCommand.Parameters.AddWithValue("@Per_Pincode", perpincode);
            da.SelectCommand.Parameters.AddWithValue("@Per_country", PerCountry);
            da.SelectCommand.Parameters.AddWithValue("@Mail_Address", mailstreet);
            da.SelectCommand.Parameters.AddWithValue("@Mail_City", mailcity);
            da.SelectCommand.Parameters.AddWithValue("@Mail_State", mailstate);
            da.SelectCommand.Parameters.AddWithValue("@Mail_Pin", mailpin);
            da.SelectCommand.Parameters.AddWithValue("@Mail_country", mailCountry);
            da.SelectCommand.Parameters.AddWithValue("@Phone_No", phoneno);
            da.SelectCommand.Parameters.AddWithValue("@Mbb_No", mobno);
            da.SelectCommand.Parameters.AddWithValue("@Email_Add", email);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_ConPerson", a);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_Peradd", b);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_Phone", c);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_FamilyDoc", d);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_FamilyDocAdd", e);
            da.SelectCommand.Parameters.AddWithValue("@Emergen_FamilyDocPhone", f);
            da.SelectCommand.Parameters.AddWithValue("@Garden_Type", g);
            da.SelectCommand.Parameters.AddWithValue("@Garden_Name", h);
            da.SelectCommand.Parameters.AddWithValue("@Gender", gender);
            da.SelectCommand.Parameters.AddWithValue("@Marital", marital);
            da.SelectCommand.Parameters.AddWithValue("@Blood", blood);
            da.SelectCommand.Parameters.AddWithValue("@Religion", religion);
            da.SelectCommand.Parameters.AddWithValue("@DOB", dob);
            da.SelectCommand.Parameters.AddWithValue("@Birth_Place", birthplace);
            da.SelectCommand.Parameters.AddWithValue("@Spouse_Name", spousename);
            da.SelectCommand.Parameters.AddWithValue("@Mariage_Date", Mar_Date);
            da.SelectCommand.Parameters.AddWithValue("@Passport_No", PassNO);
            da.SelectCommand.Parameters.AddWithValue("@Passport_Date", Pass_Date);
            da.SelectCommand.Parameters.AddWithValue("@DL", DL);
            da.SelectCommand.Parameters.AddWithValue("@Nationality", Nationaly);
            da.SelectCommand.Parameters.AddWithValue("@Domicile", Domicile);
            da.SelectCommand.Parameters.AddWithValue("@photo", photo);
            da.SelectCommand.Parameters.AddWithValue("@CityType", CityType);
            da.SelectCommand.Parameters.AddWithValue("@Seniority_No", Seniority_No);

            da.Fill(ds);

        }
        public DataSet FillFamilyPensioner()
        {
            SqlDataAdapter da = new SqlDataAdapter("FetchActive", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void PaySetupMaster_Insert(string SPName, string FieldName, string PrintName, string Category, string Desc, string rated, string fieldtype, int witdh, int decim, string startingmaonth, string paymast, string payhist, string incr, string Investments)
        {
            SqlDataAdapter sd = new SqlDataAdapter(SPName, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@Field_Name", FieldName);
            sd.SelectCommand.Parameters.AddWithValue("@Print_Name", PrintName);
            sd.SelectCommand.Parameters.AddWithValue("@Category", Category);
            sd.SelectCommand.Parameters.AddWithValue("@Description ", Desc);
            sd.SelectCommand.Parameters.AddWithValue("@Rated", rated);
            sd.SelectCommand.Parameters.AddWithValue("@Field_Type ", fieldtype);
            sd.SelectCommand.Parameters.AddWithValue("@Width", witdh);
            sd.SelectCommand.Parameters.AddWithValue("@Decimal1", decim);
            sd.SelectCommand.Parameters.AddWithValue("@Starting_Month", startingmaonth);
            sd.SelectCommand.Parameters.AddWithValue("@PayMaster", paymast);
            sd.SelectCommand.Parameters.AddWithValue("@PayHistory", payhist);
            sd.SelectCommand.Parameters.AddWithValue("@Increment", incr);
            sd.SelectCommand.Parameters.AddWithValue("@INVESTMENTS", Investments);
            sd.Fill(ds);
        }
        public void ExecuteCmd(string que)
        {
            SqlDataAdapter da = new SqlDataAdapter(que, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void uploadphoto(string PROC, string photo, int pencode)
        {
            SqlDataAdapter sd = new SqlDataAdapter(PROC, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@photo", photo);
            sd.SelectCommand.Parameters.AddWithValue("@pencode", pencode);
            sd.Fill(ds);
        }
        public void CreteCol(string a, string b, string c)
        {
            SqlDataAdapter da = new SqlDataAdapter("ColField", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@TabName1", a);
            da.SelectCommand.Parameters.AddWithValue("@FldName", b);
            da.SelectCommand.Parameters.AddWithValue("@FldType", c);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public DataSet FetchFormula()
        {
            SqlDataAdapter da = new SqlDataAdapter("ShowFormulaField", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FillFormula(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("FetchTrcPaysetup", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@FIELD_NAME", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FillFormulaDrop()
        {
            SqlDataAdapter da = new SqlDataAdapter("FillDropFormula", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FillDescription(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("SelectDescription", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@value", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void InsertFormu(string a, DateTime b, string c, string d, DateTime f)
        {
            SqlDataAdapter da = new SqlDataAdapter("InsertFormula", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Field_name", a);
            da.SelectCommand.Parameters.AddWithValue("@Entry_Date", b);
            da.SelectCommand.Parameters.AddWithValue("@Expression", c);
            da.SelectCommand.Parameters.AddWithValue("@Condition", d);
            da.SelectCommand.Parameters.AddWithValue("@EffectedDate", f);
            DataSet ds = new DataSet();
            da.Fill(ds);

        }
        public void InsertPromotion(string EmpCode, string PayScale, string Designation, string BasicPay, string PrevPayScale, string PrevBasicPay, string PrevSI, string DOP, string PrevNPA, string PrevTA, string PrevDA, string PrevHRA, string PrevCCA)
        {
            SqlDataAdapter da = new SqlDataAdapter("Insert_Promotion", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@PayScale", PayScale);
            da.SelectCommand.Parameters.AddWithValue("@Designation", Designation);
            da.SelectCommand.Parameters.AddWithValue("@BasicPay", BasicPay);
            da.SelectCommand.Parameters.AddWithValue("@PrevPayScale", PrevPayScale);
            da.SelectCommand.Parameters.AddWithValue("@PrevBasicPay", PrevBasicPay);
            da.SelectCommand.Parameters.AddWithValue("@PrevSI", PrevSI);
            da.SelectCommand.Parameters.AddWithValue("@DOP", DOP);
            da.SelectCommand.Parameters.AddWithValue("@PrevNPA", PrevNPA);
            da.SelectCommand.Parameters.AddWithValue("@PrevTA", PrevTA);
            da.SelectCommand.Parameters.AddWithValue("@PrevDA", PrevDA);
            da.SelectCommand.Parameters.AddWithValue("@PrevHRA", PrevHRA);
            da.SelectCommand.Parameters.AddWithValue("@PrevCCA", PrevCCA);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void InsertFormulaP(string PayHeadName, string Formula, string Condition, DateTime date, string active)
        {
            SqlDataAdapter da = new SqlDataAdapter("InsertFormulaP", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@FormulaPayHead", PayHeadName);
            da.SelectCommand.Parameters.AddWithValue("@Formula", Formula);
            da.SelectCommand.Parameters.AddWithValue("@Condition", Condition);
            da.SelectCommand.Parameters.AddWithValue("@date", date);
            da.SelectCommand.Parameters.AddWithValue("@Active", active);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public DataSet SelectFormula(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("SelectFormulaMaster", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@value", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FillForm16(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("Fetch_HRDMaster", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@value", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FillPromotion(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("Select_Promotion", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@value", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void InsertLanguage(string PROC, int EmpCode, string Language, string Read, string Write, string Speak)
        {
            SqlDataAdapter sd = new SqlDataAdapter(PROC, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Language", Language);
            sd.SelectCommand.Parameters.AddWithValue("@Lang_Read", Read);
            sd.SelectCommand.Parameters.AddWithValue("@Lang_Write", Write);
            sd.SelectCommand.Parameters.AddWithValue("@Lang_Speak", Speak);
            sd.Fill(ds);
        }
        public void updateactiveformula(string str, int st)
        {
            SqlDataAdapter sd = new SqlDataAdapter("update FormulaMaster set Active='" + str + "' where FormulaID='" + st + "'", con);
            DataSet ds = new DataSet();
            sd.Fill(ds);
        }
        public DataSet PayHistoryDateWiseRecord(int EmpCode)
        {
            SqlDataAdapter da = new SqlDataAdapter("PayHistoryDateWise", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet form16insert(int EmpCode, string Panno_Ded, string Tanno_Ded, string Pan_Emp, string Ack_No, DateTime FromDate, DateTime ToDate, string Assestment_Year, double GrossSalary, double Deduction, double TotIncome, double Surcharge, double TaxonIncome, double Education_Cess, double TaxPayableontst, double Relief_80, double Relief_90, double Tax_ded_192, double Tax_Pay_Refund)
        {
            SqlDataAdapter da = new SqlDataAdapter("ITRForm16_Insert", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Panno_Ded", Panno_Ded);
            da.SelectCommand.Parameters.AddWithValue("@Tanno_Ded", Tanno_Ded);
            da.SelectCommand.Parameters.AddWithValue("@Pan_Emp", Pan_Emp);
            da.SelectCommand.Parameters.AddWithValue("@Ack_No", Ack_No);
            da.SelectCommand.Parameters.AddWithValue("@FromDate", FromDate);
            da.SelectCommand.Parameters.AddWithValue("@ToDate", ToDate);
            da.SelectCommand.Parameters.AddWithValue("@Assestment_Year", Assestment_Year);
            da.SelectCommand.Parameters.AddWithValue("@GrossSalary", GrossSalary);
            da.SelectCommand.Parameters.AddWithValue("@Deduction", Deduction);
            da.SelectCommand.Parameters.AddWithValue("@TotIncome", TotIncome);
            da.SelectCommand.Parameters.AddWithValue("@Surcharge", Surcharge);
            da.SelectCommand.Parameters.AddWithValue("@TaxonIncome", TaxonIncome);
            da.SelectCommand.Parameters.AddWithValue("@Education_Cess", Education_Cess);
            da.SelectCommand.Parameters.AddWithValue("@TaxPayableontst", TaxPayableontst);
            da.SelectCommand.Parameters.AddWithValue("@Relief_80", Relief_80);
            da.SelectCommand.Parameters.AddWithValue("@Relief_90", Relief_90);
            da.SelectCommand.Parameters.AddWithValue("@Tax_ded_192", Tax_ded_192);
            da.SelectCommand.Parameters.AddWithValue("@Tax_Pay_Refund", Tax_Pay_Refund);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void LoanInsert(string Action, int EmpCode, string LoanType, string SanctionMonth, string SanctionYear, string LoanStartMonth, string LoanStartYear, double LoanAmount, double InstallmentAmount, double ELL_Amount, double ELL_installment, double LoanRecovered, double RecoverableAmount, double Percentage, double Add_Amount, double Add_Recved, double Add_Recble, double Add_installment, double InterestAmount, double TotPayable, string RecoveryMonth, double lN_Installments, double lN_Recved, double lN_Recble)
        {
            SqlDataAdapter da = new SqlDataAdapter("InsertLoan", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Action", Action);
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@LoanType", LoanType);
            da.SelectCommand.Parameters.AddWithValue("@SanctionMonth", SanctionMonth);
            da.SelectCommand.Parameters.AddWithValue("@SanctionYear", SanctionYear);
            da.SelectCommand.Parameters.AddWithValue("@LoanStartMonth", LoanStartMonth);
            da.SelectCommand.Parameters.AddWithValue("@LoanStartYear", LoanStartYear);
            da.SelectCommand.Parameters.AddWithValue("@LoanAmount", LoanAmount);
            da.SelectCommand.Parameters.AddWithValue("@InstallmentAmount", InstallmentAmount);
            da.SelectCommand.Parameters.AddWithValue("@ELL_Amount", ELL_Amount);
            da.SelectCommand.Parameters.AddWithValue("@ELL_installment", ELL_installment);
            da.SelectCommand.Parameters.AddWithValue("@LoanRecovered", LoanRecovered);
            da.SelectCommand.Parameters.AddWithValue("@RecoverableAmount", RecoverableAmount);
            da.SelectCommand.Parameters.AddWithValue("@Percentage", Percentage);
            da.SelectCommand.Parameters.AddWithValue("@Add_Amount", Add_Amount);
            da.SelectCommand.Parameters.AddWithValue("@Add_Recved", Add_Recved);
            da.SelectCommand.Parameters.AddWithValue("@Add_Recble", Add_Recble);
            da.SelectCommand.Parameters.AddWithValue("@Add_installment", Add_installment);
            da.SelectCommand.Parameters.AddWithValue("@InterestAmount", InterestAmount);
            da.SelectCommand.Parameters.AddWithValue("@TotPayable", TotPayable);
            da.SelectCommand.Parameters.AddWithValue("@RecoveryMonth", RecoveryMonth);
            da.SelectCommand.Parameters.AddWithValue("@lN_Installments", lN_Installments);

            da.SelectCommand.Parameters.AddWithValue("@lN_Recved", lN_Recved);
            da.SelectCommand.Parameters.AddWithValue("@lN_Recble", lN_Recble);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public DataSet FIllLoan(string a)
        {
            SqlDataAdapter da = new SqlDataAdapter("FetchFromLoan", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@val", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public DataSet FIllLoanSeacond(int a)
        {
            SqlDataAdapter da = new SqlDataAdapter("FetchFromLoanSeacond", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@val", a);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }
        public void LoanUpdate(int EmpCode, string LoanType, string LoanStartMonth, string LoanStartYear, string LoanAmount, string InstallmentAmount, string LoanRecovered, string InterestAmount, string TotPayable, string RecoveryMonth, string RecoverableAmount, string percentage)
        {
            SqlDataAdapter da = new SqlDataAdapter("UpdateLoan", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@LoanType", LoanType);

            // da.SelectCommand.Parameters.AddWithValue("@SanctionMonth", SanctionMonth);

            // da.SelectCommand.Parameters.AddWithValue("@SanctionYear", SanctionYear);

            da.SelectCommand.Parameters.AddWithValue("@LoanStartMonth", LoanStartMonth);

            da.SelectCommand.Parameters.AddWithValue("@LoanStartYear", LoanStartYear);

            da.SelectCommand.Parameters.AddWithValue("@LoanAmount", LoanAmount);

            da.SelectCommand.Parameters.AddWithValue("@InstallmentAmount", InstallmentAmount);

            da.SelectCommand.Parameters.AddWithValue("@LoanRecovered", LoanRecovered);
            da.SelectCommand.Parameters.AddWithValue("@RecoverableAmount", RecoverableAmount);


            da.SelectCommand.Parameters.AddWithValue("@Percentage", percentage);
            da.SelectCommand.Parameters.AddWithValue("@InterestAmount", InterestAmount);
            da.SelectCommand.Parameters.AddWithValue("@TotPayable", TotPayable);

            da.SelectCommand.Parameters.AddWithValue("@RecoveryMonth", RecoveryMonth);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public DataSet LoanType(string table, string fld)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("SelectFieldLoan", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@name", table);
            sd.SelectCommand.Parameters.AddWithValue("@Fieldname", fld);
            sd.Fill(ds);
            return ds;
        }
        public int LoanRecord(string Action, int EmpCode, string L_Type, DateTime L_StartDate, double L_InstallmentAmount, double Ins_amount, double Ins_Recved, double Ins_Recble, double Ell_amount, double Ell_Recved, double Ell_Recble, double Add_amount, double Add_Recved, double Add_Recble)
        {
            int output = 0;
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("LoanRecord", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Action", Action);

            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@L_Type", L_Type);
            sd.SelectCommand.Parameters.AddWithValue("@L_StartDate", L_StartDate);
            sd.SelectCommand.Parameters.AddWithValue("@L_InstallmentAmount", L_InstallmentAmount);
            sd.SelectCommand.Parameters.AddWithValue("@Ins_amount", Ins_amount);
            sd.SelectCommand.Parameters.AddWithValue("@Ins_Recved", Ins_Recved);
            sd.SelectCommand.Parameters.AddWithValue("@Ins_Recble", Ins_Recble);
            sd.SelectCommand.Parameters.AddWithValue("@Ell_amount", Ell_amount);
            sd.SelectCommand.Parameters.AddWithValue("@Ell_Recved", Ell_Recved);
            sd.SelectCommand.Parameters.AddWithValue("@Ell_Recble", Ell_Recble);
            sd.SelectCommand.Parameters.AddWithValue("@Add_amount", Add_amount);
            sd.SelectCommand.Parameters.AddWithValue("@Add_Recved", Add_Recved);
            sd.SelectCommand.Parameters.AddWithValue("@Add_Recble", Add_Recble);
            sd.SelectCommand.Parameters.AddWithValue("@output", output).Direction = ParameterDirection.Output;
            sd.Fill(ds);
            output = Convert.ToInt32(sd.SelectCommand.Parameters["@output"].Value);
            return output;
        }
        public DataSet SUM_INSTALLMENT(int EmpCode)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("SUM_LOAN_INS", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.Fill(ds);
            return ds;
        }
        public void UpdateLoanAmountInPayMast(int EmpCode, double totalInstallment)
        {
            SqlDataAdapter da = new SqlDataAdapter("update PayMast set Loan_Installment='" + totalInstallment + "' where Emp_Code='" + EmpCode + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void Company_Insert(string proc, string Code, string CName, string Abbrevation, string Address, string City, string State, string PinCode, string Pf_No, string Tan_No, string Esi_No, string Pan_no, string Tds_Circle, string Fiscal_Year)
        {
            SqlDataAdapter sd = new SqlDataAdapter(proc, con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@Code", Code);
            sd.SelectCommand.Parameters.AddWithValue("@CName", CName);
            sd.SelectCommand.Parameters.AddWithValue("@Abbrevation", Abbrevation);
            sd.SelectCommand.Parameters.AddWithValue("@Address", Address);
            sd.SelectCommand.Parameters.AddWithValue("@City ", City);
            sd.SelectCommand.Parameters.AddWithValue("@State ", State);
            sd.SelectCommand.Parameters.AddWithValue("@PinCode", PinCode);
            sd.SelectCommand.Parameters.AddWithValue("@Pf_No", Pf_No);
            sd.SelectCommand.Parameters.AddWithValue("@Tan_No", Tan_No);
            sd.SelectCommand.Parameters.AddWithValue("@Esi_No", Esi_No);
            sd.SelectCommand.Parameters.AddWithValue("@Pan_no", Pan_no);
            sd.SelectCommand.Parameters.AddWithValue("@Tds_Circle", Tds_Circle);
            sd.SelectCommand.Parameters.AddWithValue("@Fiscal_Year", Fiscal_Year);
            sd.Fill(ds);

        }
        public void updateintopaymast(double value, string column, int empcode)
        {
            string add = column + "='" + value + "'";

            SqlDataAdapter da = new SqlDataAdapter("update PayMast set " + add + " where Emp_Code=" + empcode + "", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void LeaveE_Insert(int EmpCode, double Leave_Salary, double Less_Relief, double NetTaxable_LeaveSalary, double CompYear_Service, double TotSal_LastTenMon, double ActualAmount_LeaveEncRec, double Statutory_Limit, double Exemption, double Amount_TOTax, double TOTAL)
        {
            SqlDataAdapter sd = new SqlDataAdapter("Leave", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Leave_Salary", Leave_Salary);
            sd.SelectCommand.Parameters.AddWithValue("@Less_Relief", Less_Relief);
            sd.SelectCommand.Parameters.AddWithValue("@NetTaxable_LeaveSalary", NetTaxable_LeaveSalary);
            sd.SelectCommand.Parameters.AddWithValue("@CompYear_Service ", CompYear_Service);
            sd.SelectCommand.Parameters.AddWithValue("@TotSal_LastTenMon ", TotSal_LastTenMon);
            sd.SelectCommand.Parameters.AddWithValue("@ActualAmount_LeaveEncRec", ActualAmount_LeaveEncRec);
            sd.SelectCommand.Parameters.AddWithValue("@Statutory_Limit", Statutory_Limit);
            sd.SelectCommand.Parameters.AddWithValue("@Exemption", Exemption);
            sd.SelectCommand.Parameters.AddWithValue("@Amount_TOTax", Amount_TOTax);
            sd.SelectCommand.Parameters.AddWithValue("@TOTAL", TOTAL);
            sd.Fill(ds);
        }
        public void OtherInc_Insert(int EmpCode, double Loss_From, double Rental_Income, double Income_LongGains, double Income_ShortGains, double ShortGain_OnShare, double Income_MinorWife, double Interest_OnBank, double Accured_Interest, double Interest_OnGovtSecur, double Other_Interest, double Income_winning, double TDS_Ddeducted)
        {
            SqlDataAdapter sd = new SqlDataAdapter("OtherIncome_Insert", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Loss_From", Loss_From);
            sd.SelectCommand.Parameters.AddWithValue("@Rental_Income", Rental_Income);
            sd.SelectCommand.Parameters.AddWithValue("@Income_LongGains", Income_LongGains);
            sd.SelectCommand.Parameters.AddWithValue("@Income_ShortGains ", Income_ShortGains);
            sd.SelectCommand.Parameters.AddWithValue("@ShortGain_OnShare ", ShortGain_OnShare);
            sd.SelectCommand.Parameters.AddWithValue("@Income_MinorWife", Income_MinorWife);
            sd.SelectCommand.Parameters.AddWithValue("@Interest_OnBank", Interest_OnBank);
            sd.SelectCommand.Parameters.AddWithValue("@Accured_Interest", Accured_Interest);
            sd.SelectCommand.Parameters.AddWithValue("@Interest_OnGovtSecur", Interest_OnGovtSecur);
            sd.SelectCommand.Parameters.AddWithValue("@Other_Interest", Other_Interest);
            sd.SelectCommand.Parameters.AddWithValue("@Income_winning", Income_winning);
            sd.SelectCommand.Parameters.AddWithValue("@TDS_Ddeducted", TDS_Ddeducted);
            sd.Fill(ds);
        }
        public void OtherAllow_Insert(int EmpCode, double Trans_Allow, double ETrans_Allow, double TTrans_Allow, double VLTC, double EVLTC, double TVLTC, double HRA, double EHRA, double THRA, double PRVT, double EPRVT, double TPRVT, double ASLIC, double EASLIC, double TASLIC, double APRPF, double EAPRPF, double TEAPRPF, double RCR, double ERCR, double TRCR, double ASASEC10, double EASASEC10, double TASASEC10, double IR, double EIR, double TIR, double FP, double EFP, double TFP, double APSVI, double EAPSVI, double TAPSVI, double Allow_Sec10, double EAllow_Sec10, double TAllow_Sec10, double Special_Allow, double ESpecial_Allow, double TSpecial_Allow, double Total_Amount, double Total_Exempted, double Total_Taxable)
        {
            SqlDataAdapter sd = new SqlDataAdapter("OtherAllow_Insert", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@Trans_Allow", Trans_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@ETrans_Allow", ETrans_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@TTrans_Allow", TTrans_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@VLTC ", VLTC);
            sd.SelectCommand.Parameters.AddWithValue("@EVLTC ", EVLTC);
            sd.SelectCommand.Parameters.AddWithValue("@TVLTC", TVLTC);
            sd.SelectCommand.Parameters.AddWithValue("@HRA", HRA);
            sd.SelectCommand.Parameters.AddWithValue("@EHRA", EHRA);
            sd.SelectCommand.Parameters.AddWithValue("@THRA", THRA);
            sd.SelectCommand.Parameters.AddWithValue("@PRVT", PRVT);
            sd.SelectCommand.Parameters.AddWithValue("@EPRVT", EPRVT);
            sd.SelectCommand.Parameters.AddWithValue("@TPRVT", TPRVT);
            sd.SelectCommand.Parameters.AddWithValue("@ASLIC", ASLIC);
            sd.SelectCommand.Parameters.AddWithValue("@EASLIC", EASLIC);
            sd.SelectCommand.Parameters.AddWithValue("@TASLIC", TASLIC);
            sd.SelectCommand.Parameters.AddWithValue("@APRPF", APRPF);
            sd.SelectCommand.Parameters.AddWithValue("@EAPRPF ", EAPRPF);
            sd.SelectCommand.Parameters.AddWithValue("@TEAPRPF ", TEAPRPF);
            sd.SelectCommand.Parameters.AddWithValue("@RCR", RCR);
            sd.SelectCommand.Parameters.AddWithValue("@ERCR", ERCR);
            sd.SelectCommand.Parameters.AddWithValue("@TRCR", TRCR);
            sd.SelectCommand.Parameters.AddWithValue("@ASASEC10", ASASEC10);
            sd.SelectCommand.Parameters.AddWithValue("@EASASEC10", EASASEC10);
            sd.SelectCommand.Parameters.AddWithValue("@TASASEC10", TASASEC10);
            sd.SelectCommand.Parameters.AddWithValue("@IR", IR);
            sd.SelectCommand.Parameters.AddWithValue("@EIR", EIR);
            sd.SelectCommand.Parameters.AddWithValue("@TIR", TIR);
            sd.SelectCommand.Parameters.AddWithValue("@FP", FP);
            sd.SelectCommand.Parameters.AddWithValue("@EFP", EFP);
            sd.SelectCommand.Parameters.AddWithValue("@TFP ", TFP);
            sd.SelectCommand.Parameters.AddWithValue("@APSVI ", APSVI);
            sd.SelectCommand.Parameters.AddWithValue("@EAPSVI", EAPSVI);
            sd.SelectCommand.Parameters.AddWithValue("@TAPSVI", TAPSVI);
            sd.SelectCommand.Parameters.AddWithValue("@Allow_Sec10", Allow_Sec10);
            sd.SelectCommand.Parameters.AddWithValue("@EAllow_Sec10", EAllow_Sec10);
            sd.SelectCommand.Parameters.AddWithValue("@TAllow_Sec10", TAllow_Sec10);
            sd.SelectCommand.Parameters.AddWithValue("@Special_Allow", Special_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@ESpecial_Allow ", ESpecial_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@TSpecial_Allow ", TSpecial_Allow);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Amount", Total_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Exempted", Total_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Taxable", Total_Taxable);
            sd.Fill(ds);
        }
        public void IncomeExemp_Insert(int EmpCode, double HRA_Amount, double HRA_Exempted, double HRA_Taxable, double LeaveTravel_ConAmount, double LeaveTravel_ConExempted, double LeaveTravel_ConTaxable, double TA_Amount, double TA_Exempted, double TA_Taxable, double VRS_Amount, double VRS_Exempted, double VRS_Taxable, double Sum_LICAmount, double Sum_LICExempted, double Sum_LICTaxable, double PF_Amount, double PF_Exempted, double PF_Taxable, double Retrench_Amount, double Retrench_Exempted, double Retrench_Taxable, double SpecialAllo_Amount, double SpecialAllo_Exempted, double SpecialAllo_Taxable, double InterestRec_Amount, double InterestRec_Exempted, double InterestRec_Taxable, double Family_Amount, double Family_Exempted, double Family_Taxable, double Sum_RefferedAmount, double Sum_RefferedExempted, double Sum_RefferedTaxable, double SplAllowance_Amount, double SplAllowance_Exempted, double SplAllowance_Taxable, double AnySpl_Amount, double AnySpl_Exempted, double AnySpl_Taxable, double Total_Amount, double Total_Exempted, double Total_Taxable)
        {
            SqlDataAdapter sd = new SqlDataAdapter("IncomeExempted_Insert", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@HRA_Amount", HRA_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@HRA_Exempted", HRA_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@HRA_Taxable", HRA_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@LeaveTravel_ConAmount ", LeaveTravel_ConAmount);
            sd.SelectCommand.Parameters.AddWithValue("@LeaveTravel_ConExempted ", LeaveTravel_ConExempted);
            sd.SelectCommand.Parameters.AddWithValue("@LeaveTravel_ConTaxable", LeaveTravel_ConTaxable);
            sd.SelectCommand.Parameters.AddWithValue("@TA_Amount", TA_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@TA_Exempted", TA_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@TA_Taxable", TA_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@VRS_Amount", VRS_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@VRS_Exempted", VRS_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@VRS_Taxable", VRS_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_LICAmount", Sum_LICAmount);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_LICExempted", Sum_LICExempted);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_LICTaxable", Sum_LICTaxable);
            sd.SelectCommand.Parameters.AddWithValue("@PF_Amount", PF_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@PF_Exempted ", PF_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@PF_Taxable ", PF_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@Retrench_Amount", Retrench_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@Retrench_Exempted", Retrench_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@Retrench_Taxable", Retrench_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@SpecialAllo_Amount", SpecialAllo_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@SpecialAllo_Exempted", SpecialAllo_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@SpecialAllo_Taxable", SpecialAllo_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@InterestRec_Amount", InterestRec_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@InterestRec_Exempted", InterestRec_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@InterestRec_Taxable", InterestRec_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@Family_Amount", Family_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@Family_Exempted", Family_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@Family_Taxable ", Family_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_RefferedAmount ", Sum_RefferedAmount);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_RefferedExempted", Sum_RefferedExempted);
            sd.SelectCommand.Parameters.AddWithValue("@Sum_RefferedTaxable", Sum_RefferedTaxable);
            sd.SelectCommand.Parameters.AddWithValue("@SplAllowance_Amount", SplAllowance_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@SplAllowance_Exempted", SplAllowance_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@SplAllowance_Taxable", SplAllowance_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@AnySpl_Amount", AnySpl_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@AnySpl_Exempted", AnySpl_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@AnySpl_Taxable", AnySpl_Taxable);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Amount", Total_Amount);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Exempted", Total_Exempted);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Taxable", Total_Taxable);
            sd.Fill(ds);
        }
        public void TDS_Insert(int EmpCode, string EmpName, double Salary_Wages, double Other_Allowance, double Prerequesties, double Commision, double Exempted_Income, double Gross_Salary, double Professional_Tax, double Other_income, double Gross_TotalIncome, double Less_Deduction, double Total_Income, double TaxOn_NormalIncome, double TaxOn_Ltcg, double TaxOn_Stcg, double TaxonWinning, double Total_IncomeTax, double Surcharge, double Education_Cess, double Total_TaxLiability, double Less_Relief, double Net_TaxPayable, double Less_TaxDeducted, double Balance_Tax, double Annuity, double Gratuity, double Leave_Encashment)
        {
            SqlDataAdapter sd = new SqlDataAdapter("TDS_Insert", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@EmpName", EmpName);
            sd.SelectCommand.Parameters.AddWithValue("@Salary_Wages", Salary_Wages);
            sd.SelectCommand.Parameters.AddWithValue("@Other_Allowance", Other_Allowance);
            sd.SelectCommand.Parameters.AddWithValue("@Prerequesties ", Prerequesties);
            sd.SelectCommand.Parameters.AddWithValue("@Commision ", Commision);
            sd.SelectCommand.Parameters.AddWithValue("@Exempted_Income", Exempted_Income);
            sd.SelectCommand.Parameters.AddWithValue("@Gross_Salary", Gross_Salary);
            sd.SelectCommand.Parameters.AddWithValue("@Professional_Tax", Professional_Tax);
            sd.SelectCommand.Parameters.AddWithValue("@Other_income", Other_income);
            sd.SelectCommand.Parameters.AddWithValue("@Gross_TotalIncome", Gross_TotalIncome);
            sd.SelectCommand.Parameters.AddWithValue("@Less_Deduction", Less_Deduction);
            sd.SelectCommand.Parameters.AddWithValue("@Total_Income", Total_Income);
            sd.SelectCommand.Parameters.AddWithValue("@TaxOn_NormalIncome", TaxOn_NormalIncome);
            sd.SelectCommand.Parameters.AddWithValue("@TaxOn_Ltcg", TaxOn_Ltcg);
            sd.SelectCommand.Parameters.AddWithValue("@TaxOn_Stcg", TaxOn_Stcg);
            sd.SelectCommand.Parameters.AddWithValue("@TaxonWinning", TaxonWinning);
            sd.SelectCommand.Parameters.AddWithValue("@Total_IncomeTax ", Total_IncomeTax);
            sd.SelectCommand.Parameters.AddWithValue("@Surcharge ", Surcharge);
            sd.SelectCommand.Parameters.AddWithValue("@Education_Cess", Education_Cess);
            sd.SelectCommand.Parameters.AddWithValue("@Total_TaxLiability", Total_TaxLiability);
            sd.SelectCommand.Parameters.AddWithValue("@Less_Relief", Less_Relief);
            sd.SelectCommand.Parameters.AddWithValue("@Net_TaxPayable", Net_TaxPayable);
            sd.SelectCommand.Parameters.AddWithValue("@Less_TaxDeducted", Less_TaxDeducted);
            sd.SelectCommand.Parameters.AddWithValue("@Balance_Tax", Balance_Tax);
            sd.SelectCommand.Parameters.AddWithValue("@Annuity", Annuity);
            sd.SelectCommand.Parameters.AddWithValue("@Gratuity", Gratuity);
            sd.SelectCommand.Parameters.AddWithValue("@Leave_Encashment", Leave_Encashment);
            sd.Fill(ds);
        }
        public void RentAmount_Insert(int EmpCode, double jan, double feb, double mar, double apr, double may, double jun, double jul, double aug, double sep, double oct, double nov, double dec, double total)
        {
            SqlDataAdapter sd = new SqlDataAdapter("TDS_Insert", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            sd.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            sd.SelectCommand.Parameters.AddWithValue("@jan", jan);
            sd.SelectCommand.Parameters.AddWithValue("@feb", feb);
            sd.SelectCommand.Parameters.AddWithValue("@mar", mar);
            sd.SelectCommand.Parameters.AddWithValue("@apr ", apr);
            sd.SelectCommand.Parameters.AddWithValue("@may ", may);
            sd.SelectCommand.Parameters.AddWithValue("@jun", jun);
            sd.SelectCommand.Parameters.AddWithValue("@jul", jul);
            sd.SelectCommand.Parameters.AddWithValue("@aug", aug);
            sd.SelectCommand.Parameters.AddWithValue("@sep", sep);
            sd.SelectCommand.Parameters.AddWithValue("@oct", oct);
            sd.SelectCommand.Parameters.AddWithValue("@nov", nov);
            sd.SelectCommand.Parameters.AddWithValue("@dec", dec);
            sd.SelectCommand.Parameters.AddWithValue("@total", total);
            sd.Fill(ds);
        }
        public void ITRPrequistes(int EmpCode, double Acc_Amt, double Acc_Rec, double Acc_Exm, double Acc_Tax, double Swe_Amt, double Swe_Rec, double Swe_Exm, double Swe_Tax, double Gas_Amt, double Gas_Rec, double Gas_Exm, double Gas_Tax, double Int_Amt, double Int_Rec, double Int_Exm, double Int_Tax, double Fee_Amt, double Fee_Rec, double Fee_Exm, double Fee_Tax, double Trans_Amt, double Trans_Rec, double Trans_Exm, double Trans_Tax, double Total_Taxable)
        {
            SqlDataAdapter da = new SqlDataAdapter("Prequisites", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Acc_Amt", Acc_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Acc_Rec", Acc_Rec);
            da.SelectCommand.Parameters.AddWithValue("@Acc_Exm", Acc_Exm);
            da.SelectCommand.Parameters.AddWithValue("@Acc_Tax", Acc_Tax);
            da.SelectCommand.Parameters.AddWithValue("@Swe_Amt", Swe_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Swe_Rec", Swe_Rec);
            da.SelectCommand.Parameters.AddWithValue("@Swe_Exm", Swe_Exm);
            da.SelectCommand.Parameters.AddWithValue("@Swe_Tax", Swe_Tax);
            da.SelectCommand.Parameters.AddWithValue("@Gas_Amt", Gas_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Gas_Rec", Gas_Rec);
            da.SelectCommand.Parameters.AddWithValue("@Gas_Exm", Gas_Exm);
            da.SelectCommand.Parameters.AddWithValue("@Gas_Tax", Gas_Tax);
            da.SelectCommand.Parameters.AddWithValue("@Int_Amt", Int_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Int_Rec", Int_Rec);
            da.SelectCommand.Parameters.AddWithValue("@Int_Exm", Int_Exm);
            da.SelectCommand.Parameters.AddWithValue("@Int_Tax", Int_Tax);
            da.SelectCommand.Parameters.AddWithValue("@Fee_Amt", Fee_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Fee_Rec", Fee_Rec);
            da.SelectCommand.Parameters.AddWithValue("@Fee_Exm", Fee_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Fee_Tax", Fee_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Trans_Amt", Trans_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Trans_Rec", Trans_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Trans_Exm", Trans_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Trans_Tax", Trans_Amt);
            da.SelectCommand.Parameters.AddWithValue("@Total_Taxable", Total_Taxable);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void ITRAnnuity(int EmpCode, double Total_PensionRec, string Reciept_OfGratuity, double Total_PensionValue, double Exempt, double Taxable_Commpension, double Net_TaxPension, int AmountAnnuity_DuringYear)
        {
            SqlDataAdapter da = new SqlDataAdapter("Annuity", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Total_PensionRec", Total_PensionRec);
            da.SelectCommand.Parameters.AddWithValue("@Reciept_OfGratuity", Reciept_OfGratuity);
            da.SelectCommand.Parameters.AddWithValue("@Total_PensionValue", Total_PensionValue);
            da.SelectCommand.Parameters.AddWithValue("@Exempt", Exempt);
            da.SelectCommand.Parameters.AddWithValue("@Taxable_Commpension", Taxable_Commpension);
            da.SelectCommand.Parameters.AddWithValue("@Net_TaxPension", Net_TaxPension);
            da.SelectCommand.Parameters.AddWithValue("@AmountAnnuity_DuringYear", AmountAnnuity_DuringYear);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void ITRGratuity(int EmpCode, string Gratuity_Act, double Last_SalaryDrawn, double Statutory_Limit, int Completed_Year, string Completed_Month, int Completed_Days, double Actual_AmountGratuity, double Exempted_Gratuity, double Taxable_Gratuity)
        {
            SqlDataAdapter da = new SqlDataAdapter("Gratuity", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Gratuity_Act", Gratuity_Act);
            da.SelectCommand.Parameters.AddWithValue("Last_SalaryDrawn", Last_SalaryDrawn);
            da.SelectCommand.Parameters.AddWithValue("Statutory_Limit", Statutory_Limit);
            da.SelectCommand.Parameters.AddWithValue("Completed_Year", Completed_Year);
            da.SelectCommand.Parameters.AddWithValue("Completed_Month", Completed_Month);
            da.SelectCommand.Parameters.AddWithValue("Completed_Days", Completed_Days);
            da.SelectCommand.Parameters.AddWithValue("Actual_AmountGratuity", Actual_AmountGratuity);
            da.SelectCommand.Parameters.AddWithValue("Exempted_Gratuity", Exempted_Gratuity);
            da.SelectCommand.Parameters.AddWithValue("Taxable_Gratuity", Taxable_Gratuity);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void ITRDeductionEighty(int EmpCode, double PPLIC, double PF, double ESI_CG, double NSC, double TFC1, double TFC2, double RPAHL, double PPF, double UTI, double POD, double IB, double LICP, double OP1, double OP2, double OP3, double AOLIC, double PFSCG, double UPF, double NCGS, double CULIPL, double APLSG, double SUMFN, double CPFMFN, double SPFDNHB1987, double SPPSCE, double PSD, double TDFP, double SCSS, double POTD, double Total_Savings, double Eligible_Amount)
        {
            SqlDataAdapter da = new SqlDataAdapter("Deduction_EightyC", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@PPLIC", PPLIC);
            da.SelectCommand.Parameters.AddWithValue("@PF", PF);
            da.SelectCommand.Parameters.AddWithValue("@ESI_CG", ESI_CG);
            da.SelectCommand.Parameters.AddWithValue("@NSC", NSC);
            da.SelectCommand.Parameters.AddWithValue("@TFC1", TFC1);
            da.SelectCommand.Parameters.AddWithValue("@TFC2", TFC2);
            da.SelectCommand.Parameters.AddWithValue("@RPAHL", RPAHL);
            da.SelectCommand.Parameters.AddWithValue("@PPF", PPF);
            da.SelectCommand.Parameters.AddWithValue("@UTI", UTI);
            //da.SelectCommand.Parameters.AddWithValue("NSCI", NSCI);
            da.SelectCommand.Parameters.AddWithValue("@POD", POD);
            da.SelectCommand.Parameters.AddWithValue("@IB", IB);
            da.SelectCommand.Parameters.AddWithValue("@LICP", LICP);
            da.SelectCommand.Parameters.AddWithValue("@OP1", OP1);
            da.SelectCommand.Parameters.AddWithValue("@OP2", OP2);
            da.SelectCommand.Parameters.AddWithValue("@OP3", OP3);
            da.SelectCommand.Parameters.AddWithValue("@AOLIC", AOLIC);
            da.SelectCommand.Parameters.AddWithValue("@PFSCG", PFSCG);
            da.SelectCommand.Parameters.AddWithValue("@UPF", UPF);
            //da.SelectCommand.Parameters.AddWithValue("ASAF", ASAF);
            da.SelectCommand.Parameters.AddWithValue("@NCGS", NCGS);
            da.SelectCommand.Parameters.AddWithValue("@CULIPL", CULIPL);
            da.SelectCommand.Parameters.AddWithValue("@APLSG", APLSG);
            da.SelectCommand.Parameters.AddWithValue("@SUMFN", SUMFN);
            da.SelectCommand.Parameters.AddWithValue("@CPFMFN", CPFMFN);
            da.SelectCommand.Parameters.AddWithValue("@SPFDNHB1987", SPFDNHB1987);
            da.SelectCommand.Parameters.AddWithValue("@SPPSCE", SPPSCE);
            da.SelectCommand.Parameters.AddWithValue("@PSD", PSD);
            da.SelectCommand.Parameters.AddWithValue("@TDFP", TDFP);
            da.SelectCommand.Parameters.AddWithValue("@SCSS", SCSS);
            da.SelectCommand.Parameters.AddWithValue("@POTD", POTD);
            da.SelectCommand.Parameters.AddWithValue("@Total_Savings", Total_Savings);
            da.SelectCommand.Parameters.AddWithValue("@Eligible_Amount", Eligible_Amount);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void ITRDeductionSix(int EmpCode, double Payment_toPensionAmount, double Payment_toPensionEligible, double Pensionscheme_forGovt, double Pensionscheme_forGovtEligible, double DeductionAmount, double DuductionEligible, double cheque_toMedicalPremiaAmount, double cheque_toMedicalPremiaEligible, double chequefor_parentsAmount, double chequefor_parentsEligible, double maintenance_dependentAmount, double maintenance_dependentEligible, double Deduction_RepayofLoanAmount, double Deduction_RepayofLoanEligible, double Deduction_InRentPaidAmount, double Deduction_InRentPaidEligible, double Person_WithDisabilityAmount, double Person_WithDisabilityEligible, double PM_ReliefFundAmount, double PM_ReliefFundEligible, double CM_ReliefFundAmount, double CM_ReliefFundEligible, double Any_TrustOrInsAmount, double Any_TrustOrInsEligible, double National_ReliefAmount, double National_ReliefEligible, double Jawahar_MemFundAmount, double Jawahar_MemFundEligible, double National_ChildrenFundAmount, double National_ChildrenFundEligible, double Rajeev_GandhiFoundationAmount, double Rajeev_GandhiFoundationEligible, double PM_DroughtReliefAmount, double PM_DroughtReliefEligible, double tot_amt, double tot_el)
        {
            SqlDataAdapter da = new SqlDataAdapter("Deduction_ChapSixA", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Payment_toPensionAmount", Payment_toPensionAmount);
            da.SelectCommand.Parameters.AddWithValue("@Payment_toPensionEligible", Payment_toPensionEligible);
            da.SelectCommand.Parameters.AddWithValue("@Pensionscheme_forGovt", Pensionscheme_forGovt);
            da.SelectCommand.Parameters.AddWithValue("@Pensionscheme_forGovtEligible", Pensionscheme_forGovtEligible);
            da.SelectCommand.Parameters.AddWithValue("@DeductionAmount", DeductionAmount);
            da.SelectCommand.Parameters.AddWithValue("@DuductionEligible", DuductionEligible);
            da.SelectCommand.Parameters.AddWithValue("@PM_ReliefFundAmount", PM_ReliefFundAmount);
            da.SelectCommand.Parameters.AddWithValue("@cheque_toMedicalPremiaAmount", cheque_toMedicalPremiaAmount);
            da.SelectCommand.Parameters.AddWithValue("@cheque_toMedicalPremiaEligible", cheque_toMedicalPremiaEligible);
            da.SelectCommand.Parameters.AddWithValue("@chequefor_parentsAmount", chequefor_parentsAmount);
            da.SelectCommand.Parameters.AddWithValue("@chequefor_parentsEligible", chequefor_parentsEligible);
            da.SelectCommand.Parameters.AddWithValue("@maintenance_dependentAmount", maintenance_dependentAmount);
            da.SelectCommand.Parameters.AddWithValue("@Deduction_RepayofLoanEligible", Deduction_RepayofLoanEligible);
            da.SelectCommand.Parameters.AddWithValue("@Deduction_InRentPaidAmount", Deduction_InRentPaidAmount);
            da.SelectCommand.Parameters.AddWithValue("@Deduction_InRentPaidEligible", Deduction_InRentPaidEligible);
            da.SelectCommand.Parameters.AddWithValue("@Person_WithDisabilityAmount", Person_WithDisabilityAmount);
            da.SelectCommand.Parameters.AddWithValue("@PM_ReliefFundEligible", PM_ReliefFundEligible);
            da.SelectCommand.Parameters.AddWithValue("@PM_ReliefFundEligible", PM_ReliefFundEligible);
            da.SelectCommand.Parameters.AddWithValue("@CM_ReliefFundAmount", CM_ReliefFundAmount);
            da.SelectCommand.Parameters.AddWithValue("@CM_ReliefFundEligible", CM_ReliefFundEligible);
            da.SelectCommand.Parameters.AddWithValue("@Any_TrustOrInsAmount", Any_TrustOrInsAmount);
            da.SelectCommand.Parameters.AddWithValue("@Any_TrustOrInsEligible", Any_TrustOrInsEligible);
            da.SelectCommand.Parameters.AddWithValue("@National_ReliefAmount", National_ReliefAmount);
            da.SelectCommand.Parameters.AddWithValue("@National_ReliefEligible", National_ReliefEligible);
            da.SelectCommand.Parameters.AddWithValue("@Jawahar_MemFundAmount", Jawahar_MemFundAmount);
            da.SelectCommand.Parameters.AddWithValue("@Jawahar_MemFundEligible", Jawahar_MemFundEligible);
            da.SelectCommand.Parameters.AddWithValue("@National_ChildrenFundAmount", National_ChildrenFundAmount);
            da.SelectCommand.Parameters.AddWithValue("@National_ChildrenFundEligible", National_ChildrenFundEligible);
            da.SelectCommand.Parameters.AddWithValue("@Rajeev_GandhiFoundationAmount", Rajeev_GandhiFoundationAmount);
            da.SelectCommand.Parameters.AddWithValue("@Rajeev_GandhiFoundationEligible", Rajeev_GandhiFoundationEligible);
            da.SelectCommand.Parameters.AddWithValue("@PM_DroughtReliefAmount", PM_DroughtReliefAmount);
            da.SelectCommand.Parameters.AddWithValue("@PM_DroughtReliefEligible", PM_DroughtReliefEligible);
            da.SelectCommand.Parameters.AddWithValue("@tot_amt", tot_amt);
            da.SelectCommand.Parameters.AddWithValue("@tot_el", tot_el);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public DataSet Others_Compensation(string Action, string PayHead, string ManualEntry)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("Others_INS_UPD", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Action", Action);
            sd.SelectCommand.Parameters.AddWithValue("@PayHead", PayHead);
            sd.SelectCommand.Parameters.AddWithValue("@ManualEntry", ManualEntry);
            sd.Fill(ds);
            return ds;
        }
        public void Insert_TDSCHALLANMASTER(string Action, int Ref_No, string CHALLAN_NO, float TDS_AMT, float SURCH_AMT, DateTime Date_Pay, DateTime CHALLAN_DATE, string COMP_CODE, string BANK_CODE, string BSR_CODE, float CESS_AMT, string ChqDDNo)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("INSERT_TDSCHALLANMASTER", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Action", Action);
            sd.SelectCommand.Parameters.AddWithValue("@REF_NO", Ref_No);
            sd.SelectCommand.Parameters.AddWithValue("@CHALLAN_NO", CHALLAN_NO);
            sd.SelectCommand.Parameters.AddWithValue("@TDS_AMT", TDS_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@SURCH_AMT", SURCH_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@Date_Pay", Date_Pay);
            sd.SelectCommand.Parameters.AddWithValue("@CHALLAN_DATE", CHALLAN_DATE);
            sd.SelectCommand.Parameters.AddWithValue("@COMP_CODE", COMP_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@BANK_CODE", BANK_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@BSR_CODE", BSR_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@CESS_AMT", CESS_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@ChqDDNo", ChqDDNo);
            sd.Fill(ds);

        }
        public DataSet Insert_Payment_WithHold(string Emp_Code, string Fiscal_Year, DateTime Pay_Date)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("InsertPayment_WithHold", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Emp_Code", Emp_Code);
            sd.SelectCommand.Parameters.AddWithValue("@Fiscal_Year", Fiscal_Year);
            sd.SelectCommand.Parameters.AddWithValue("@Pay_Date", Pay_Date);
            sd.Fill(ds);
            return ds;
        }
        public void Insert_LAMAST(string action, string EMP_CODE, string L_CODE, DateTime L_DATE, decimal I_AMT, decimal I_INST_AMT, int I_INST_NO, decimal I_RATE, decimal I_REC, string I_SDATE, decimal L_AMT, decimal @L_INST_AMT, int L_INST_NO, decimal L_REC, string L_SDATE, int Inst_Type, string L_REFNO, int OPENING_RECV_INS, decimal OPENING_RECV_AMT)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("INSERT_LAMAST", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Action", action);
            sd.SelectCommand.Parameters.AddWithValue("@EMP_CODE", EMP_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@L_CODE", L_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@L_DATE", L_DATE);
            sd.SelectCommand.Parameters.AddWithValue("@I_AMT", I_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@I_INST_AMT", I_INST_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@I_INST_NO", I_INST_NO);
            sd.SelectCommand.Parameters.AddWithValue("@I_RATE", I_RATE);
            sd.SelectCommand.Parameters.AddWithValue("@I_REC", I_REC);
            sd.SelectCommand.Parameters.AddWithValue("@I_SDATE", I_SDATE);
            sd.SelectCommand.Parameters.AddWithValue("@L_AMT", L_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@L_INST_AMT", L_INST_AMT);
            sd.SelectCommand.Parameters.AddWithValue("@L_INST_NO", L_INST_NO);
            sd.SelectCommand.Parameters.AddWithValue("@L_REC", L_REC);
            sd.SelectCommand.Parameters.AddWithValue("@L_SDATE", L_SDATE);
            sd.SelectCommand.Parameters.AddWithValue("@Inst_Type", Inst_Type);
            sd.SelectCommand.Parameters.AddWithValue("@L_REFNO", L_REFNO);
            sd.SelectCommand.Parameters.AddWithValue("@OPENING_RECV_INS", OPENING_RECV_INS);
            sd.SelectCommand.Parameters.AddWithValue("@OPENING_RECV_AMT", OPENING_RECV_AMT);
            sd.Fill(ds);

        }
        public void Insert_INVESTMENTS(string Fiscal_Year, int EMP_CODE, decimal US_10_HRA, decimal US_17_2, decimal US_17_3, decimal US_10, decimal US_10_14, decimal HBA_INT, decimal OTH_INCOME, decimal OTH_INV, decimal ENT_ALLOW, decimal EMP_TAX, decimal US_80C_LIC, decimal US_80C_HB_A, decimal US_80CCC, decimal US_80DDD,decimal US_80D,decimal US_80DD, decimal US_80E, decimal US_80GG, decimal US_80U, decimal US_80G)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter sd = new SqlDataAdapter("INSERT_INVESTMENTS", con);
            sd.SelectCommand.CommandType = CommandType.StoredProcedure;
            sd.SelectCommand.Parameters.AddWithValue("@Fiscal_Year", Fiscal_Year);
            sd.SelectCommand.Parameters.AddWithValue("@EMP_CODE", EMP_CODE);
            sd.SelectCommand.Parameters.AddWithValue("@US_10_HRA", US_10_HRA);
            sd.SelectCommand.Parameters.AddWithValue("@US_17_2", US_17_2);
            sd.SelectCommand.Parameters.AddWithValue("@US_17_3", US_17_3);
            sd.SelectCommand.Parameters.AddWithValue("@US_10", US_10);
            sd.SelectCommand.Parameters.AddWithValue("@US_10_14", US_10_14);
            sd.SelectCommand.Parameters.AddWithValue("@HBA_INT", HBA_INT);
            sd.SelectCommand.Parameters.AddWithValue("@OTH_INCOME", OTH_INCOME);
            sd.SelectCommand.Parameters.AddWithValue("@OTH_INV", OTH_INV);
            sd.SelectCommand.Parameters.AddWithValue("@ENT_ALLOW", ENT_ALLOW);
            sd.SelectCommand.Parameters.AddWithValue("@EMP_TAX", EMP_TAX);
            sd.SelectCommand.Parameters.AddWithValue("@US_80C_LIC", US_80C_LIC);
            sd.SelectCommand.Parameters.AddWithValue("@US_80C_HB_A", US_80C_HB_A);
            sd.SelectCommand.Parameters.AddWithValue("@US_80CCC", US_80CCC);
            sd.SelectCommand.Parameters.AddWithValue("@US_80DDD", US_80DDD);
            sd.SelectCommand.Parameters.AddWithValue("@US_80D", US_80D);
            sd.SelectCommand.Parameters.AddWithValue("@US_80DD", US_80DD);
            sd.SelectCommand.Parameters.AddWithValue("@US_80E", US_80E);
            sd.SelectCommand.Parameters.AddWithValue("@US_80GG", US_80GG);
            sd.SelectCommand.Parameters.AddWithValue("@US_80U", US_80U);
            sd.SelectCommand.Parameters.AddWithValue("@US_80G", US_80G);
            sd.Fill(ds);
        }
        public void QualificationInsert(string EmpCode, string Qual_Name, string Univ_Name, string College, string Place, string Passing_Year, string Percentage, string Div_Grade, string Subject)
        {
            SqlDataAdapter da = new SqlDataAdapter("Qualification", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Qual_Name", Qual_Name);
            da.SelectCommand.Parameters.AddWithValue("@Univ_Name", Univ_Name);
            da.SelectCommand.Parameters.AddWithValue("@College", College);
            da.SelectCommand.Parameters.AddWithValue("@Place", Place);
            da.SelectCommand.Parameters.AddWithValue("@Passing_Year", Passing_Year);
            da.SelectCommand.Parameters.AddWithValue("@Percentage", Percentage);
            da.SelectCommand.Parameters.AddWithValue("@Div_Grade", Div_Grade);
            da.SelectCommand.Parameters.AddWithValue("@Subject", Subject);
            DataSet ds = new DataSet();
            da.Fill(ds);
        }
        public void ExperienceInsert(string EmpCode, string Org_Name, string Exp_From, string Exp_To, string Exp_Year, string Exp_Salary, string Job_Profile, string Leave_Reason, string Dsg_Name)
        {
            SqlDataAdapter da = new SqlDataAdapter("InsertExp", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@EmpCode", EmpCode);
            da.SelectCommand.Parameters.AddWithValue("@Org_Name", Org_Name);
            da.SelectCommand.Parameters.AddWithValue("@Exp_From", Exp_From);
            da.SelectCommand.Parameters.AddWithValue("@Exp_To", Exp_To);
            da.SelectCommand.Parameters.AddWithValue("@Exp_Year", Exp_Year);
            da.SelectCommand.Parameters.AddWithValue("@Exp_Salary", Exp_Salary);
            da.SelectCommand.Parameters.AddWithValue("@Job_Profile", Job_Profile);
            da.SelectCommand.Parameters.AddWithValue("@Leave_Reason", Leave_Reason);
            da.SelectCommand.Parameters.AddWithValue("@Dsg_Name", Dsg_Name);
            DataSet ds = new DataSet();
            da.Fill(ds);

        }
        public void DA_ArrearsInsert(string Refno, string Emp_code, DateTime Paydate, DateTime DA_OF_MONTH, int OLD_DA, int NEW_DA, int DEDUCT, int DA_ARREAR_AMT)
        {
            SqlDataAdapter da = new SqlDataAdapter("InsertDA_Arrears", con);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Refno", Refno);
            da.SelectCommand.Parameters.AddWithValue("@Emp_code", Emp_code);
            da.SelectCommand.Parameters.AddWithValue("@Paydate", Paydate);
            da.SelectCommand.Parameters.AddWithValue("@DA_OF_MONTH", DA_OF_MONTH);
            da.SelectCommand.Parameters.AddWithValue("@OLD_DA", OLD_DA);
            da.SelectCommand.Parameters.AddWithValue("@NEW_DA", NEW_DA);
            da.SelectCommand.Parameters.AddWithValue("@DEDUCT", DEDUCT);
            da.SelectCommand.Parameters.AddWithValue("@DA_ARREAR_AMT", DA_ARREAR_AMT);
           
            

            DataSet ds = new DataSet();
            da.Fill(ds);
        }
  public void DA_TRAN_Insert(string RefNo, string Emp_Code, string Emp_Name, int Ern_Basic, int Ern_GP, int DEDUCT, int DDA, int DA_Per, int T_A)
  {
      SqlDataAdapter da = new SqlDataAdapter("Da_Arrears_TranInsert", con);
      da.SelectCommand.CommandType = CommandType.StoredProcedure;
      da.SelectCommand.Parameters.AddWithValue("@RefNo", RefNo);
      da.SelectCommand.Parameters.AddWithValue("@EmpCode", Emp_Code);
      da.SelectCommand.Parameters.AddWithValue("@Emp_Name",Emp_Name);
      da.SelectCommand.Parameters.AddWithValue("@Ern_Basic",Ern_Basic);
      da.SelectCommand.Parameters.AddWithValue("@Ern_GP",Ern_GP);
      da.SelectCommand.Parameters.AddWithValue("@DEDUCT", DEDUCT);
      da.SelectCommand.Parameters.AddWithValue("@DDA",DDA);
      da.SelectCommand.Parameters.AddWithValue("@DA_Per",DA_Per);
      da.SelectCommand.Parameters.AddWithValue("@T_A ", T_A);
      DataSet ds = new DataSet();
      da.Fill(ds);
       }
  public void INSERT_Misc_Hist(string Fiscal_Year, int Emp_Code, DateTime Date_Pay, decimal telp_Exp, decimal ATTD_Allow, decimal Tution_Fee, decimal NP_Exp, decimal OT_Allow, decimal Bonus_Allow, decimal ExG_Allow, decimal Pay_Arr, decimal DA_Arr, decimal Med_Exp, decimal LTC_Exp, decimal Gratuity, decimal Leave, decimal Leave_Sal, decimal CPF_Contribution, decimal CPF_Subs, decimal Honoraria, decimal TDS)
  {
      SqlDataAdapter da = new SqlDataAdapter("Insert_Misc_Hist", con);
      da.SelectCommand.CommandType = CommandType.StoredProcedure;
      da.SelectCommand.Parameters.AddWithValue("@Fiscal_Year", Fiscal_Year);
      da.SelectCommand.Parameters.AddWithValue("@Emp_Code", Emp_Code);
      da.SelectCommand.Parameters.AddWithValue("@Date_Pay", Date_Pay);
      da.SelectCommand.Parameters.AddWithValue("@telp_Exp", telp_Exp);
      da.SelectCommand.Parameters.AddWithValue("@ATTD_Allow", ATTD_Allow);
      da.SelectCommand.Parameters.AddWithValue("@Tution_Fee", Tution_Fee);
      da.SelectCommand.Parameters.AddWithValue("@NP_Exp", NP_Exp);
      da.SelectCommand.Parameters.AddWithValue("@OT_Allow", OT_Allow);
      da.SelectCommand.Parameters.AddWithValue("@Bonus_Allow", Bonus_Allow);
      da.SelectCommand.Parameters.AddWithValue("@ExG_Allow", ExG_Allow);
      da.SelectCommand.Parameters.AddWithValue("@Pay_Arr", Pay_Arr);
      da.SelectCommand.Parameters.AddWithValue("@DA_Arr", DA_Arr);
      da.SelectCommand.Parameters.AddWithValue("@Med_Exp", Med_Exp);
      da.SelectCommand.Parameters.AddWithValue("@LTC_Exp", LTC_Exp);
      da.SelectCommand.Parameters.AddWithValue("@Gratuity", Gratuity);
      da.SelectCommand.Parameters.AddWithValue("@Leave", Leave);
      da.SelectCommand.Parameters.AddWithValue("@Leave_Sal", Leave_Sal);
      da.SelectCommand.Parameters.AddWithValue("@CPF_Contribution", CPF_Contribution);
      da.SelectCommand.Parameters.AddWithValue("@CPF_Subs", CPF_Subs);
      da.SelectCommand.Parameters.AddWithValue("@Honoraria", Honoraria);
      da.SelectCommand.Parameters.AddWithValue("@TDS", TDS);
      DataSet ds = new DataSet();
      da.Fill(ds);
  }
  public void INSERT_User_Login(string User_Type,string User_Name,string Password)
  {
      SqlDataAdapter da = new SqlDataAdapter("Insert_Login", con);
      da.SelectCommand.CommandType = CommandType.StoredProcedure;
      da.SelectCommand.Parameters.AddWithValue("@User_Type", User_Type);
      da.SelectCommand.Parameters.AddWithValue("@User_Name", User_Name);
      da.SelectCommand.Parameters.AddWithValue("@Password", Password);
      DataSet ds = new DataSet();
      da.Fill(ds);

  }
  public DataSet SELECT_User_Login(string User_Name, string Password)
  {
      SqlDataAdapter da = new SqlDataAdapter("Select_Login", con);
      da.SelectCommand.CommandType = CommandType.StoredProcedure;
      da.SelectCommand.Parameters.AddWithValue("@User_Name", User_Name);
      da.SelectCommand.Parameters.AddWithValue("@Password", Password);
      DataSet ds = new DataSet();
      da.Fill(ds);
      return ds;
  }
  public void Update_User_Login(string User_Name, string Password)
  {
      SqlDataAdapter da = new SqlDataAdapter("UpdateUser_Login", con);
      da.SelectCommand.CommandType = CommandType.StoredProcedure;
      da.SelectCommand.Parameters.AddWithValue("@User_Name", User_Name);
      da.SelectCommand.Parameters.AddWithValue("@Password", Password);
      DataSet ds = new DataSet();
      da.Fill(ds);
  }
    }
}