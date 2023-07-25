<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="SettlementVoucher.aspx.cs" Inherits="IMS.EOD.SettlementVoucher" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .btnStyle{
            width:160px;
        }
    </style>
     <style type="text/css">  
            .scrolling {  
                position: absolute;  
            }  
              
            .gvWidthHight {  
                overflow: scroll;  
                height: 300px;
            }  
        </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
      <h1>
        <a href="Dashboard.aspx"> Welcome To Retail ERP</a>
        <%--<small>Preview</small>--%>
      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Settlement Advice</li>
      </ol>
    </section>
        <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Settlement Advice</h3>
            </div>
           <!-- /.box-header -->

            <div class="box-body">
            <div class="col-md-12">
            <div class="col-md-4">
            <div class="input-group">
                                    <span class="input-group-addon"><i>Settlement Advice Id</i></span>
                                    <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
            </div>
            <div class="col-md-4">            
              <div class="input-group date">
              <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date</i></span>
              
              <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="true" OnTextChanged="txtDate_TextChanged" 
                      ClientIDMode="Static"></asp:TextBox>
              
            </div>
            </div>
                <div class="col-md-4">
            <div class="input-group">
            <span class="input-group-addon"><i>Site</i></span>
            <asp:DropDownList ID="ddlSite" runat="server" CssClass="form-control"></asp:DropDownList>
            </div></div>
            </div>
                <div class="clearfix">&nbsp;</div>
          <div class="col-md-12">
            <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Store Rent(1)</i></span>
            <asp:TextBox ID="txtSA1" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtSA1_TextChanged"
                style="text-align:right;"></asp:TextBox>
            </div></div>
          
          <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Actual Commission (2)</i></span>
            <asp:TextBox ID="txtSA2" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtSA2_TextChanged"
                style="text-align:right;"></asp:TextBox>
            </div></div>
            
          <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Reimbursement (3)</i></span>
            <asp:TextBox ID="txtSA3" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtSA3_TextChanged"
                style="text-align:right;"></asp:TextBox>
            </div></div>

          <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Settlement (4)</i></span>
            <asp:TextBox ID="txtSA4" runat="server" CssClass="form-control" style="text-align:right;"></asp:TextBox>
            </div></div>
      </div>
             <div class="clearfix">&nbsp;</div>
                
                <div class="col-md-12">
            <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Fair Share (5)</i></span>
            <asp:TextBox ID="txtSA5" runat="server"
                CssClass="form-control" style="text-align:right;"></asp:TextBox>
            </div></div>
            <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Other Charges (6)</i></span>
            <asp:TextBox ID="txtOtherCharges" runat="server"
                CssClass="form-control" style="text-align:right;"></asp:TextBox>
            </div></div>
            <div class="col-md-3">
            <div class="input-group">
            <span class="input-group-addon"><i>Food/Other Credits (7)</i></span>
            <asp:TextBox ID="txtFoodorOtherCredits" runat="server" 
                CssClass="form-control" style="text-align:right;"></asp:TextBox>
            </div></div>
                <div class="col-md-3">
      <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" Text="Add" class="btn btn-primary btnStyle" ></asp:Button>
      </div>
      </div>

                <div class="clearfix">&nbsp;</div>
                <div class="col-md-12">
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="text-align:right;">
                GST Paid on Rent</i></span>
            <asp:TextBox ID="txtGSTPaidonRent" runat="server" CssClass="form-control" 
                    style="text-align:right;"  ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:0;">Net Rent</i></span>
            <asp:TextBox ID="txtNetRent" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i>Fuel Commisssion Excl GST</i></span>
            <asp:TextBox ID="txtFuelCommision" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i>GST Recieved on Fuel</i></span>
            <asp:TextBox ID="txtGSTRecOnFuel" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:0px;text-align:right;">Total Fuel Commission</i></span>
            <asp:TextBox ID="txtTotalFuelCommission" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:0px;">Diff in Fuel Commission </i></span>
            <asp:TextBox ID="txtDiffFuelComm" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                </div>
                <div class="clearfix">&nbsp;</div>
                <div class="col-md-12">
                 <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:65px;">Debit</i></span>
            <asp:TextBox ID="txtDebit" runat="server" CssClass="form-control" 
                    style="text-align:right;" AutoPostBack="True" 
                    ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                 <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:13px;">Credit</i></span>
            <asp:TextBox ID="txtCredit" runat="server" CssClass="form-control" style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                 <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:80px;">Total (Dr+Cr)</i></span>
            <asp:TextBox ID="txtCrDr" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                 <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:10px;">Difference( in Dr Cr)</i></span>
            <asp:TextBox ID="txtDifferenceOfCrandDr" runat="server" CssClass="form-control" 
                    style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:35px;">Total Settlement</i></span>
            <asp:TextBox ID="txtTotSettlement" runat="server" CssClass="form-control" style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                    <div class="col-md-2">
            <div class="input-group">
            <span class="input-group-addon"><i style="padding-left:37px;">Final Settlement</i></span>
            <asp:TextBox ID="txtFinalSettlement" runat="server" CssClass="form-control" style="text-align:right;" ReadOnly="true" Text="0.000"></asp:TextBox>
            </div></div>
                </div>
                <div class="clearfix">&nbsp;</div>
                <div class="col-md-12 gvWidthHight">
                    <asp:GridView ID="grdSettlementDetail" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                    <Columns>
          <asp:TemplateField HeaderText="SNo.">
      <ItemTemplate>
      <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>   
          <asp:TemplateField HeaderText="Site Name">
      <ItemTemplate>
      <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>' Width="90px"></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Date">
      <ItemTemplate>
      <asp:Label ID="lblStrDate" runat="server" Text='<%# Eval("StrDate") %>' Width="90px"></asp:Label>
        
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Rent Including GST(1)">
      <ItemTemplate>
      <asp:Label ID="lblDailyRent" runat="server" Text='<%# Eval("DailyStoreRentIncludingGST") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Actual Commission(2)">
      <ItemTemplate>
      <asp:Label ID="lblActualCommission" runat="server" Text='<%# Eval("ActualCommision") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Reimbursement(3)">
      <ItemTemplate>
      <asp:Label ID="lblCardReimbursement" runat="server" Text='<%# Eval("CardsReimbursement") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Actual Settlement(4)">
      <ItemTemplate>
      <asp:Label ID="lblAtualSettlement" runat="server" Text='<%# Eval("ActualSettlement") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Fair Share(5)">
      <ItemTemplate>
      <asp:Label ID="lblFairShare" runat="server" Text='<%# Eval("FairShare") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Other Charges(6)">
      <ItemTemplate>
      <asp:Label ID="lblOtherCharges" runat="server" Text='<%# Eval("OtherCharges") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Food/Other Credits(7)">
      <ItemTemplate>
      <asp:Label ID="lblOtherFoodCredits" runat="server" Text='<%# Eval("FoodOtherCredits") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="GST on Rent">
      <ItemTemplate>
      <asp:Label ID="lblGSTPaidonRent" runat="server" Text='<%# Eval("GSTPaidOnRent") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Net Rent">
      <ItemTemplate>
      <asp:Label ID="lblNetRent" runat="server" Text='<%# Eval("NetRent") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Fuel Commisssion Excl GST">
      <ItemTemplate>
      <asp:Label ID="lblFuelCommisssionExclGST" runat="server" Text='<%# Eval("FuelComExcludingGST") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>            
          <asp:TemplateField HeaderText="GST on Fuel">
      <ItemTemplate>
      <asp:Label ID="lblRecGSTOnFuel" runat="server" Text='<%# Eval("RecGSTOnFuel") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Total Fuel Commission" >
      <ItemTemplate>
      <asp:Label ID="lblTotalFuelCommission" runat="server" Text='<%# Eval("TotalFuelCommission") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Diff in Fuel Commission">
      <ItemTemplate>
      <asp:Label ID="lblCommisionDiff" runat="server" Text='<%# Eval("CommisionDiff") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Debit">
      <ItemTemplate>
      <asp:Label ID="lblDebit" runat="server" Text='<%# Eval("Debit") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Credit">
      <ItemTemplate>
      <asp:Label ID="lblCredit" runat="server" Text='<%# Eval("Credit") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Dr+Cr">
      <ItemTemplate>
      <asp:Label ID="lblTotalCrDr" runat="server" Text='<%# Eval("TotalCrDr") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Difference( in Dr Cr)">
      <ItemTemplate>
      <asp:Label ID="lblDiffCrDr" runat="server" Text='<%# Eval("DiffCrDr") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Total Settlement">
      <ItemTemplate>
      <asp:Label ID="lblTotalSettlement" runat="server" Text='<%# Eval("TotalSettlement") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
          <asp:TemplateField HeaderText="Final Settlement" >
      <ItemTemplate>
      <asp:Label ID="lblFinalSettlement" runat="server" Text='<%# Eval("FinalSettlement") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
      </Columns>
                  </asp:GridView>
                </div>
                
               
                <div class="clearfix">&nbsp;</div>
               <div class="col-md-12" >
          <div class="col-md-6">
      <asp:Button ID="btnSaveUpdate" runat="server" Text="Save/Update" class="btn btn-primary btnStyle" ></asp:Button>
      </div>
      </div>
               <div class="col-md-12">
       <div class="col-md-6">
            <div id="dvAppInit" runat="server" style="display:none;">
            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
            <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:775px"></asp:TextBox>
                </div>
                <div id="dvApp1" runat="server" style="display:none;">
                  <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
            <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:550px"></asp:TextBox>
                </div>
                <div id="dvApp2" runat="server" style="display:none;">
                  <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
            <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:550px"></asp:TextBox>
                </div>
                <div id="dvApp3" runat="server" style="display:none;">
                  <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
            <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" style="width:550px"></asp:TextBox>
                </div>
                </div>
      </div>
                <div class="clearfix">&nbsp;</div>
       <div class="box-footer"><div class="col-md-12">
            <div class="col-md-6" style="text-align:left;">
                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle" 
                        Text="Submit"  style="display:none;"></asp:Button>
                        <asp:Button ID="btnReSubmit" runat="server" class="btn btn-primary" 
                        Text="Re-Submit" style="display:none;"></asp:Button>
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning" 
                        Text="Approved" style="display:none;" ></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" 
                        Text="Return" style="display:none;"></asp:Button>
                        </div>
                        </div><div class="col-md-6"><asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label></div>
              </div>
           <div class="clearfix">&nbsp;</div>
              
      <div class="col-md-12" >
      <asp:GridView ID="gvDetail" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
      <Columns>
      <asp:TemplateField HeaderText="SNo.">
      <ItemTemplate>
      <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
      <asp:HiddenField ID="hfSNo" runat="server" Value='<%# Eval("SNo") %>'></asp:HiddenField>
      </ItemTemplate>
      </asp:TemplateField>      
      <asp:TemplateField HeaderText="Sites">
      <ItemTemplate>
      <asp:Label ID="lblSite" runat="server" Text='<%# Eval("SiteNm") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
      <asp:TemplateField HeaderText="Total Settlement">
      <ItemTemplate>
      <asp:Label ID="lblSiteTotalSettlement" runat="server" Text='<%# Eval("TotalSettlement") %>'></asp:Label>
      </ItemTemplate>
      </asp:TemplateField>
      </Columns>
      </asp:GridView>
      </div>

                </div>

                 </div>

      </div>
      </div>
      </section>

    </div>
    <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtSA1" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtSA2" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtSA3" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtSA4" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte5" runat="server" TargetControlID="txtSA5" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>

    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
