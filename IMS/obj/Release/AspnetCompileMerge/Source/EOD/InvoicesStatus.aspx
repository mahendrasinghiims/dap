<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InvoicesStatus.aspx.cs" Inherits="IMS.EOD.InvoicesStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="content-wrapper" style="min-height: 560px;">
       
        <section class="content-header">
      <h1>
        <a href="Dashboard.aspx"> Welcome To Retail ERP</a>
      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <li class="active">Invoices</li>
      </ol>
    </section>    
    <section class="content">
      <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Invoices</h3>
            </div>
           <!-- /.box-header -->
           
            <div class="box-body">
            <div class="col-md-12">
            <asp:GridView ID="gvStatus" runat="server" AutoGenerateColumns="false" class="table table-bordered">
            <Columns>
            <asp:TemplateField HeaderText="SNo">
            <ItemTemplate>
            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Invoice Date">
            <ItemTemplate>
            <asp:Label ID="lblPendingSince" runat="server" Text='<%# Eval("StrInvoiceDate") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Invoice No">
            <ItemTemplate>
            <a id="alink" href='../EOD/Invoice.aspx?vid=<%# Eval("InvoiceId") %>'>
            <asp:Label ID="lblDocNo" runat="server" Text='<%# Eval("ReceiptNo") %>'></asp:Label></a>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Site">
            <ItemTemplate>
            <asp:Label ID="lblSite" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Vendor">
            <ItemTemplate>
            <asp:Label ID="lblVendorName" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Invoice Amount">
            <ItemTemplate>
            <asp:Label ID="lblInvoiceAmt" runat="server" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
                <asp:TemplateField HeaderText="Invoice Gst Amount">
            <ItemTemplate>
            <asp:Label ID="lblGSTAmt" runat="server" Text='<%# Eval("InvoiceGstAmount") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
                <asp:TemplateField HeaderText="Invoice Total Amount">
            <ItemTemplate>
            <asp:Label ID="lblInvoiceTotalAmount" runat="server" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("StrStatus") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Initiated By">
            <ItemTemplate>
            <asp:Label ID="lblInitBy" runat="server" Text='<%# Eval("InitiateBy") %>'></asp:Label>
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

</asp:Content>
