<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="CategoryLedgerMap.aspx.cs" Inherits="IMS.Master.CategoryLedgerMap" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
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
        <li class="active">Category Ledger Mapping </li>
      </ol>
    </section>
        <section class="content">
    <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Category Ledger Mapping</h3>
            </div>
           <!-- /.box-header -->
           <div class="box-body">
           <div class="col-md-4">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Item Category</span>
              <asp:DropDownList ID="ddlItemCategory" runat="server" class="form-control"></asp:DropDownList>
            </div>
            </div>
            <div class="col-md-4">
            <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Credit Ledger (Sales):</span>
              <asp:DropDownList ID="ddlInventoryLedger" runat="server" class="form-control"></asp:DropDownList>
            </div>
            </div>
            <div class="col-md-4">
            <div class="input-group">
                <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Debit Ledger (Purchase):</span>
              <asp:DropDownList ID="ddlSalesLedger" runat="server" class="form-control"></asp:DropDownList>
            </div>
            </div>
           <div class="clearfix"></div>
            </div>
            <br />
           <div class="box-body">
           <div class="col-md-12">
           <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"  OnClick="btnSubmit_Click"
                        Text="Save"></asp:Button>
                       
               <asp:Label ID="lblMsg" runat="server" style="font-weight:bold;color:green;"></asp:Label>
           </div>
           </div>
           <div class="box-body">
           <div class="col-md-12">
           <asp:GridView ID="gvInventory" runat="server" AutoGenerateColumns="false" 
                   CssClass="table table-bordered" >
           <Columns>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>            
            <asp:TemplateField HeaderText="Category Code">
            <ItemTemplate>
            <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("ItemCategoryCode") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item Category">
            <ItemTemplate>
            <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("ItemCategoryName") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sales Ledger">
            <ItemTemplate>
            <asp:Label ID="lblCategory" runat="server" Text='<%# Eval("InventoryLedgerName") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText=" Purchase Ledger">
            <ItemTemplate>
            <asp:Label ID="lblTotAmt" runat="server" Text='<%# Eval("SalesLedgerName") %>'></asp:Label>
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
