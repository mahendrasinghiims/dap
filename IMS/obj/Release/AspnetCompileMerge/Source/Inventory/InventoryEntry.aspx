<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InventoryEntry.aspx.cs" Inherits="IMS.Inventory.InventoryEntry" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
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
        <li><a href="#"><i class="fa fa-dashboard"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Invoice</li>
      </ol>
    </section>
    <section class="content">
    <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Inventory Entry</h3>
            </div>
           <!-- /.box-header -->
           <div class="box-body">
           <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Vendor</span>
              <asp:DropDownList ID="ddlVendor" runat="server" AutoPostBack="True" class="form-control"
                      onselectedindexchanged="ddlVendor_SelectedIndexChanged"></asp:DropDownList>
            </div>
            </div>
            <div class="col-md-3">
            <div class="input-group date">
                <span class="input-group-addon">Entry Date</span>
              <asp:TextBox ID="txtEntryDate" runat="server" class="form-control pull-right" 
                      ReadOnly="true" ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
            <%--<div class="col-md-3">
              <div class="input-group">
                <span class="input-group-addon" style="display:none;">Total Amount</span>
              <asp:TextBox ID="txtTotInvAmt" runat="server" class="form-control" 
                      style="display:none;text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteTotInvAmt" runat="server" TargetControlID="txtTotInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>--%>
            <div class="col-md-12">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Address</span>
              <asp:TextBox ID="txtAddress" runat="server" class="form-control" ></asp:TextBox>              
            </div>
            </div>
            
            <div class="col-md-6">
            <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;Invoice No</span>
                <asp:DropDownList ID="ddlInvNo" runat="server" AutoPostBack="true" class="form-control"
                    onselectedindexchanged="ddlInvNo_SelectedIndexChanged"></asp:DropDownList>
            </div>
            </div>
            <div class="col-md-6">
            <div class="input-group date">
                <span class="input-group-addon">&nbsp;Invoice Date</span>
              <asp:TextBox ID="txtInvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
            <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;Receipt No</span>
              <asp:TextBox ID="txtReceiptNo" runat="server" class="form-control"></asp:TextBox>
              
            </div>
            </div>
            <div class="col-md-6">
              <div class="input-group date">
                <span class="input-group-addon">Receipt Date</span>
              <asp:TextBox ID="txtReceiptDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>
              
            </div>
            </div>
            
            <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">Delivery Document No</span>
              <asp:TextBox ID="txtDlvDocNo" runat="server" class="form-control"></asp:TextBox>              
            </div>              
            </div>
            <div class="col-md-6">
            <div class="input-group date">
                <span class="input-group-addon">Delivery Date</span>
              <asp:TextBox ID="txtDlvDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>              
            </div>
            </div>
                        
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Invoice Amount</span>
              <asp:TextBox ID="txtInvAmt" runat="server" class="form-control" 
                      style="text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteInvAmt" runat="server" TargetControlID="txtInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Invioce GST Amount</span>
              <asp:TextBox ID="txtInvGSTAmt" runat="server" class="form-control" 
                      style="text-align:right;" ></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="fteGstAmt" runat="server" TargetControlID="txtInvGSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
            <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">Total Invoice Amount</span>
              <asp:TextBox ID="txtTotalInvAmount" runat="server" class="form-control" style="text-align:right;"></asp:TextBox>
              <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtTotalInvAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
            </div>
            </div>
           <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">Item Category</span>
              <asp:DropDownList ID="ddlItemCat" runat="server" AutoPostBack="True"
                      class="form-control" onselectedindexchanged="ddlItemCat_SelectedIndexChanged"></asp:DropDownList>
            </div>
            </div>
            
            
            <br /><br /><br /><br /><br />
            
            <div class="col-md-12" id="dvItem" runat="server">
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 140px;">
                            <table CssClass="table table-bordered">
                            
                                    <tr>
                                    <td style="width:250px;"><span>Item</span></td>
                                    <td style="width:100px;"><span>Qty</span></td>
                                    <td style="width:100px;"><span>Rate</span></td>
                                    <td style="width:100px;"><span>Amount</span></td>
                                    <td style="width:100px;"><span>GST</span></td>
                                    <td style="width:100px;"><span>Total Amount</span></td>
                                    <td style="width:100px;"><span></span></td>
                                    </tr>
                            <tr>
                            <td><asp:DropDownList ID="ddlItem" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList></td>
                            <td><asp:TextBox ID="txtQtyOrder" runat="server" CssClass="form-control" 
                                    style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtQtyOrder_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtQtyOrder" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtRate" runat="server" CssClass="form-control" style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtRate_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtRate" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" style="text-align:right;" Enabled="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtGST" runat="server" CssClass="form-control" 
                                    style="text-align:right;" AutoPostBack="True" 
                                    ontextchanged="txtGST_TextChanged"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtGST" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            <td><asp:TextBox ID="txtTotAmt" runat="server" CssClass="form-control" style="text-align:right;" Enabled="false"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTotAmt" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender></td>
                            
                            <td><asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary" 
                                    onclick="btnAdd_Click"></asp:Button></td>
                            
                            </tr>
                            </table>
                            </asp:Panel>
            </div>
            <div class="col-md-12">
            <asp:GridView ID="gvReceipt" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
            <Columns>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item">
            <ItemTemplate>
            <asp:Label ID="lblItemg" runat="server" Text='<%# Eval("ItemNm") %>'></asp:Label>
            <asp:HiddenField ID="hfItem" runat="server" Value='<%# Eval("Item") %>'></asp:HiddenField>
            <asp:HiddenField ID="hfItemCat" runat="server" Value='<%# Eval("ItemCat") %>'></asp:HiddenField>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblItemgF" runat="server" Text="Total"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty">
            <ItemTemplate>
            <asp:Label ID="lblQtyg" runat="server" Text='<%# Eval("Qty") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblQtygF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Rate">
            <ItemTemplate>
            <asp:Label ID="lblRateg" runat="server" Text='<%# Eval("Rate") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblRategF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Amount">
            <ItemTemplate>
            <asp:Label ID="lblAmountg" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblAmountgF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="GST">
            <ItemTemplate>
            <asp:Label ID="lblGSTg" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblGSTgF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total Amount">
            <ItemTemplate>
            <asp:Label ID="lblTotAmtg" runat="server" Text='<%# Eval("TotAmount") %>'></asp:Label>
            </ItemTemplate>
            <FooterTemplate>
            <asp:Label ID="lblTotAmtgF" runat="server"></asp:Label>
            </FooterTemplate>
            </asp:TemplateField>
            </Columns>
            
            </asp:GridView>
            </div>

            </div>
            
           <div class="box-body">
           <div class="col-md-12">
           <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" 
                        Text="Save" onclick="btnSubmit_Click" style="display:none;"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" class="btn btn-info" 
                        Text="Update" onclick="btnUpdate_Click" style="display:none;"></asp:Button>
                        <%--<asp:Button ID="btnApproved" runat="server" class="btn btn-warning" 
                        Text="Approved" style="display:none;" onclick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" 
                        Text="Return" style="display:none;" onclick="btnReturn_Click"></asp:Button>--%>&nbsp;&nbsp; <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:Red;"></asp:Label>
           </div>
           </div>
           <div class="box-body">
           <div class="col-md-12">
           <asp:GridView ID="gvInventory" runat="server" AutoGenerateColumns="false" 
                   CssClass="table table-bordered" onrowcommand="gvInventory_RowCommand">
           <Columns>
              
                                    <asp:TemplateField HeaderText="#">
                                        <ItemTemplate>
                                            <asp:LinkButton CssClass="UnderLink" ID="LinkButton1" Font-Bold="true" Font-Underline="true"
                                                Text="Select" runat="server" CommandName="Select" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>            
            <asp:TemplateField HeaderText="Invoice No">
            <ItemTemplate>
            <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvNo") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Invoice Date">
            <ItemTemplate>
            <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("InvDate") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Category">
            <ItemTemplate>
            <asp:Label ID="lblCategory" runat="server" Text='<%# Eval("ItemCatNm") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total Amount">
            <ItemTemplate>
            <asp:Label ID="lblTotAmt" runat="server" Text='<%# Eval("InvAmt") %>'></asp:Label>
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
    <script>
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtReceiptDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtInvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
