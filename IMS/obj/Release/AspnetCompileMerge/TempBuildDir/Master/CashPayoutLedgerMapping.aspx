<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CashPayoutLedgerMapping.aspx.cs" Inherits="IMS.Master.CashPayoutLedgerMapping" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            margin-left: 40px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Cash Payout Ledger Mapping</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Cash Payout Ledger Mapping</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div lass="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td>SNO</td>
                                            <td>Particular</td>
                                            <td>Debit Account</td>
                                            <td>Credit Account</td>
                                        </tr>
                                        <tr>
                                            <td>1</td>
                                            <td>
                                                <asp:Label ID="lblEmployeeAdvance" runat="server" Text="Employee Advance"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlEmployeeAdvanceD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlEmployeeAdvanceC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>2</td>
                                            <td>
                                                <asp:Label ID="lblManagementAdvance" runat="server" Text="Management Advance"></asp:Label></td>
                                            <td class="auto-style1">
                                                <asp:DropDownList ID="ddlManagementAdvanceD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlManagementAdvanceC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>3</td>
                                            <td>
                                                <asp:Label ID="lblPaymentForGift" runat="server" Text="Payment For Gift Certificate"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlPaymentForGiftD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPaymentForGiftC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>                                       
                                        <tr>
                                            <td>4&nbsp;</td>
                                            <td>
                                                <asp:Label ID="lblPaymentForLotto" runat="server" Text="Payment For Lotto"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlPaymentForLottoD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlPaymentForLottoC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>5</td>
                                            <td>
                                                <asp:Label ID="lblCashSale" runat="server" Text="Cash Sale"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlCashSaleD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCashSaleC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>                                       
                                    </table>
                                </div>
                                <div class="col-sm-12" style="text-align: justify">
                                    <asp:Button ID="btnAdd" runat="server" Text="SAVE"
                                        class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                        OnClick="btnUpdate_Click" Visible="false"></asp:Button>
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script src="../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <!-- ChartJS 1.0.1 -->
    <script src="../plugins/chartjs/Chart.min.js"></script>
    <!-- FastClick -->
    <script src="../plugins/fastclick/fastclick.js"></script>
    <!-- AdminLTE App -->
    <script src="../dist/js/app.min.js"></script>
    <!-- AdminLTE for demo purposes -->
    <script src="../dist/js/demo.js"></script>
</asp:Content>
