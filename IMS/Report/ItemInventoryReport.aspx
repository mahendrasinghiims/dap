<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ItemInventoryReport.aspx.cs" Inherits="IMS.Report.ItemInventoryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Item Inventory Report</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-body">
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Site</span>
                                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Category:</span>
                                <asp:DropDownList ID="ddlCategory" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Sub Category:</span>
                                <asp:DropDownList ID="ddlSubCategory" CssClass="form-control" runat="server" AutoPostBack="true"></asp:DropDownList>
                            </div>
                        </div>
                        <br />
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Item</span>
                                    <asp:DropDownList ID="ddlItem" runat="server" class="form-control pull-right"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Start Date</span>
                                    <asp:TextBox ID="txtStartDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">End Date</span>
                                    <asp:TextBox ID="txtEndtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-primary" OnClick="btnView_Click" />
                            </div>
                        </div>
                        <br />
                        <br />
                        <div id="dvPrint">
                            <div class="col-md-2">
                                <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width: 230px; height: 40px;" />
                            </div>
                            <div class="col-md-9" style="text-align: center">
                                <div class="col-md-12">
                                    <span style="font-size: 18px;"><b>ITEM INVENTORY REPORT</b></span>
                                </div>
                            </div>
                            <div class="col-md-1" style="text-align: center">
                                <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width: 40px; height: 40px;" />
                            </div>
                            <div class="col-md-12" style="overflow: scroll; height: 400px;">
                                <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
                                    <HeaderStyle BackColor="#DEB886" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransactionDate" runat="server" Text='<%# Eval("StrTransactionDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Particular">
                                            <ItemTemplate>
                                                <asp:Label ID="lblParticulars" runat="server" Text='<%# Eval("Particulars") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Voucher Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVoucherNo" runat="server" Text='<%# Eval("VoucherNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Voucher Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVoucherType" runat="server" Text='<%# Eval("VoucherType") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Inward Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInwardQunatity" runat="server" Text='<%# Eval("StrInwardQunatity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Outward Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOutwardQunatity" runat="server" Text='<%# Eval("StrOutwardQunatity") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Debit">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDebitAmount" runat="server" Text='<%# Eval("StrDebitAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Credit">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreditAmount" runat="server" Text='<%# Eval("StrCreditAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceAmount" runat="server" Text='<%# Eval("StrBalanceAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Text='<%# Eval("StrBalanceQuantity") %>'></asp:Label>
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
    </div>

    <script type="text/javascript">

        $(function () {
            //Date picker
            $('#txtStartDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

            $('#txtEndtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });

    </script>

</asp:Content>

