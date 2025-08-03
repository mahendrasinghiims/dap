<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="PaperWorkStatus.aspx.cs" Inherits="IMS.Common.PaperWorkStatus" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
                <li class="active">Work Status</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Work Status</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div id="div2" runat="server" class="col-md-12">
                                <asp:Panel ID="Panel1" runat="server" class="form-control" GroupingText="Daily Transactions">
                                    <div class="row">
                                        <!-- /.box-header -->
                                        <div class="box-body">
                                            <div class="col-md-12">
                                                <div class="col-md-2">From Date</div>
                                                <div class="col-md-2">
                                                    <asp:TextBox ID="txtfromdate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                                        ClientIDMode="Static" Width="120px" Height="35px"></asp:TextBox>
                                                </div>
                                                <div class="col-md-2">To Date</div>
                                                <div class="col-md-2">
                                                    <asp:TextBox ID="txttodate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                                        ClientIDMode="Static" Width="120px" Height="35px"></asp:TextBox>
                                                </div>
                                                <div class="col-md-2">
                                                    <asp:Button ID="btnSearch" runat="server" class="btn btn-info"
                                                        Text="Search" OnClick="btnSearch_Click"></asp:Button>
                                                </div>
                                            </div>
                                            <%--<div class="table-responsive" style="height: 100%; overflow: scroll;">--%>
                                                <asp:GridView ID="gvPaperStatus" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SNo">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Transaction Date">
                                                            <ItemTemplate>
                                                                <%--<asp:Label ID="lblTransactionDate" runat="server" Text='<%# Eval("TransactionDate") %>'></asp:Label>--%>
                                                                <asp:LinkButton ID="lnkStatus" runat="server" Text='<%# Eval("TransactionDate") %>' OnCommand="lnkSelect" CommandArgument='<%#Eval("TransactionDate")%>'></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="SiteName">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="SSVR Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSSVRStatus" runat="server" Text='<%# Eval("SSVRStatus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="DEO Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDEOStatus" runat="server" Text='<%# Eval("DEOStatus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Audit Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblAuditStatus" runat="server" Text='<%# Eval("AuditStatus") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            <%--</div>--%>
                                            <!-- /.table-responsive -->
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </div>
    <div class="modal fade" id="myModal">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header" style="text-align: center;">
                    <h4 class="modal-title">Audit Approval Status</h4>
                    <button type="button" class="close" data-dismiss="modal">×</button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <h4 class="modal-title">SSVR Status</h4>
                            <div class="form-group">
                                <asp:GridView ID="gvEntryStatus" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Entry Form">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEntryForm" runat="server" Text='<%# Eval("FormName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSSVRStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <h4 class="modal-title">DEO STATUS </h4>
                        </div>
                        <div class="col-md-12">
                            <div class="form-group">
                                <asp:GridView ID="gvDeoEntryStatus" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Entry Form">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEntryForm" runat="server" Text='<%# Eval("FormName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSSVRStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtfromdate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

            $('#txttodate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
