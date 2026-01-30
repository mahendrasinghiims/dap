<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="EODReport.aspx.cs" Inherits="IMS.Report.EODReport" %>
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
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <%--<li><a href="#">Forms</a></li>--%>
        <li class="active">EOD Report</li>
      </ol>
    </section>
    <section class="content">
    <div class="row">
      <div class="col-md-12">
       <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">EOD Report</h3>
            </div>
           <!-- /.box-header -->
           <div class="box-body">
           <div class="col-md-5">
           <asp:Panel ID="pnlPopUp" runat="server" class="form-control" Style="height: 35px;width:360px;">
            <asp:RadioButton ID="rbLotto" runat="server" AutoPostBack="true" 
                    oncheckedchanged="rbLotto_CheckedChanged" Text="&nbsp;Lotto" Checked="true" 
                    GroupName="EOD"></asp:RadioButton>&nbsp;&nbsp;
            <asp:RadioButton ID="rbTobacco" runat="server" AutoPostBack="true" 
                    oncheckedchanged="rbTobacco_CheckedChanged" Text="&nbsp;Tobacco" 
                    GroupName="EOD"></asp:RadioButton>&nbsp;&nbsp;
            <asp:RadioButton ID="rbFuel" runat="server" AutoPostBack="true" 
                    oncheckedchanged="rbFuel_CheckedChanged" Text="&nbsp;Fuel" GroupName="EOD"></asp:RadioButton>&nbsp;&nbsp;
            <asp:RadioButton ID="rbMilk" runat="server" AutoPostBack="true" 
                    oncheckedchanged="rbMilk_CheckedChanged" Text="&nbsp;Milk" GroupName="EOD"></asp:RadioButton>&nbsp;&nbsp;
            <asp:RadioButton ID="rbOther" runat="server" AutoPostBack="true" 
                    oncheckedchanged="rbOther_CheckedChanged" Text="&nbsp;Other" GroupName="EOD"></asp:RadioButton>
                    </asp:Panel>
           </div>
            <div class="col-md-3">
              <div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>              
            </div>
            </div>
            <div class="col-md-3">
              <div class="input-group date">
                <span class="input-group-addon">Date</span>
              <asp:TextBox ID="txtReceiptDate" runat="server" class="form-control pull-right" 
                      ClientIDMode="Static"></asp:TextBox>
              
            </div>
            </div>
            <div class="col-md-1">
              <div class="input-group">
                <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-primary" 
                      onclick="btnView_Click"></asp:Button>
            </div>
            </div>
            <br />
            <br /><br />
            <div id="dvPrint">
                        <div class="col-md-2">
                        <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width:230px;height:40px;">
                        </div>
                        <div class="col-md-9" style="text-align:center">
                        <div class="col-md-12">
                        <span style="font-size:18px;"><b>EOD REPORT</b></span>
                        </div>
                        <div class="col-md-12" style="text-align:center">
                        <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
                        </div>
                        <div class="col-md-12" style="text-align:center">
                        <asp:Label ID="lblCategory" runat="server" Text="Category : "></asp:Label>
                        </div>
                        </div>
                        <div class="col-md-1" style="text-align:center">
                        <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width:40px;height:40px;">
                        </div>
                        
                        
                        <div class="col-md-6">
                        <asp:Label ID="lblMonth" runat="server" Text="EOD Date : "></asp:Label>
                        </div>
                        <div class="col-md-6" style="text-align:right">
                        <asp:Label ID="lblDate" runat="server" Text="Date : " ></asp:Label>
                        </div>
            <div class="col-md-12">
            <asp:GridView ID="gvLotto" runat="server" CssClass="table table-bordered" ShowFooter="true">
            </asp:GridView>
            </div>
            <div class="col-md-12">
            <asp:GridView ID="gvEOD" runat="server" CssClass="table table-bordered">
            </asp:GridView>
            </div>

                <div class="col-md-12" style="overflow: scroll; height: 400px;">
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
                                    <HeaderStyle BackColor="#DEB886" />
                                    <Columns>
                                        
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Open">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOpeningQuantity" runat="server" Text='<%# Eval("OpeningQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Actual">
                                            <ItemTemplate>
                                                <asp:Label ID="lblActualQuantity" runat="server" Text='<%# Eval("ActualQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="OpeningDifference">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOpeningDifference" runat="server" CssClass="report-diff" Text='<%# Eval("OpeningDifference") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Purchased Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQuantity" runat="server" Text='<%# Eval("PurchasedQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sub Total">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSubTotalQuantity" runat="server" Text='<%# Eval("SubTotalQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sales Quntity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSalesQuntity" runat="server" Text='<%# Eval("SalesQuntity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sold Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNetAmount" runat="server" Text='<%# Eval("NetAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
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
                format: 'dd-M-yyyy'
            });
        });
</script>
</asp:Content>
