<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="BackToFront.aspx.cs" Inherits="IMS.EOD.BackToFront" %>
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
        <a href="../Common/Dashboard.aspx"> Welcome To Retail ERP</a>
        <%--<small>Preview</small>--%>
      </h1>
      <ol class="breadcrumb">
        <li><a href="#"><i class="fa fa-dashboard"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">Back To Front</li>
      </ol>
    </section>
    <section class="content">
    <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Back To Front</h3>
            </div>
           <!-- /.box-header -->           
            <div class="box-body">
            <div class="col-md-6">
              <div class="input-group">
                <span class="input-group-addon">&nbsp;Category</span>
              <asp:DropDownList ID="ddlCat" runat="server" AutoPostBack="true"
                      class="select2 form-control custom-select" 
                      onselectedindexchanged="ddlCat_SelectedIndexChanged"></asp:DropDownList>
              
            </div>
            </div>
            <div class="col-md-6">
              <div class="input-group date">
                <span class="input-group-addon">Date</span>
              <asp:TextBox ID="txtReceiptDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static" AutoPostBack="True" 
                      ontextchanged="txtDate_TextChanged"></asp:TextBox>
              
            </div>
            </div>
            
            <div class="col-md-12">
            <asp:GridView ID="gvShift" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
            <Columns>
            <asp:TemplateField HeaderText="Item">
            <ItemTemplate>
            <asp:Label ID="Item" runat="server" Text='<%# Eval("Item") %>' CssClass="form-control"></asp:Label>
            <asp:HiddenField ID="hfItem" runat="server" Value='<%# Eval("ItemId") %>'></asp:HiddenField>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Balance Qty">
            <ItemTemplate>
            <asp:Label ID="lblBalInBack" runat="server" CssClass="form-control"></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Shift Qty">
            <ItemTemplate>
            <asp:TextBox ID="txtShiftQty" runat="server" CssClass="form-control"></asp:TextBox>
            </ItemTemplate>
            </asp:TemplateField>
            </Columns>
            </asp:GridView>
            </div>
            <div class="col-md-12" style="text-align:center;">
            <asp:Button ID="btnShift" runat="server" Text="Shift Item" onclick="btnShift_Click"></asp:Button>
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
            $('#txtPODate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtInvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtDlvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtClaimDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
