<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="DoordashSale.aspx.cs" Inherits="IMS.EOD.DoordashSale" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Doordash Sale List</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Doordash Sale List</h3>
                        </div>
                        <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow:auto;">
                            <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                <ItemTemplate>
                                    <table class="table">
                                        <tr>
                                            <td colspan="2">
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </asp:DataList>
                        </asp:Panel>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b8" runat="server" style="color: red; font-size: 14px">*</b> Doordash Sale</span>
                                        <asp:TextBox ID="txtDoordashSale" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtSkipSale_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b9" runat="server" style="color: red; font-size: 14px">*</b>Bottle Deposit</span>
                                        <asp:TextBox ID="txtBottleDeposit" Text="0" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtBottleDeposit_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b2" runat="server" style="color: red; font-size: 14px">*</b>Total</span>
                                        <asp:TextBox ID="txtTotal" Text="0" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Refund
                                        </span>
                                        <asp:TextBox ID="txtTotalRefund" Text="0" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtTotalRefund_TextChanged"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b5" runat="server" style="color: red; font-size: 14px">*</b>Difference</span>
                                        <asp:TextBox ID="txtDifference" runat="server" Text="0" class="form-control pull-right" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b> Entry Date</span>
                                        <asp:TextBox ID="txtEntryDate" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="clearfix">&nbsp;</div>

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Save" OnClick="btnSubmit_Click" ValidationGroup="save"></asp:Button>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtEntryDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
