<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="TenderLedgerMapping.aspx.cs" Inherits="IMS.Master.TenderLedgerMapping" EnableEventValidation="false" %>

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
                <li class="active">Tender Ledger Mapping</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Tender Ledger Mapping</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div lass="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td>Particular</td>
                                            <td>Debit Account</td>
                                            <td>Credit Account</td>
                                        </tr>
                                        <tr>
                                            <td>1</td>
                                            <td>
                                                <asp:Label ID="lblCstore" runat="server" Text="C-Store Sale"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLedgerD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLedgerStoreC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>2</td>
                                            <td>
                                                <asp:Label ID="lblOtherSale" runat="server" Text="Other Sale"></asp:Label></td>
                                            <td class="auto-style1">
                                                <asp:DropDownList ID="ddlLedgerOtherD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLedgerOtherC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>3</td>
                                            <td>
                                                <asp:Label ID="lblAirmileCash" runat="server" Text="Airmile Cash"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlAirmileCashD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlAirmileCashC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>4</td>
                                            <td>
                                                <asp:Label ID="lblAirMile" runat="server" Text="AirMiles Collector"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlAirMileD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlAirMileC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>5</td>
                                            <td>
                                                <asp:Label ID="lblDebit" runat="server" Text="Debit+Interac"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlDebitD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlDebitC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>6</td>
                                            <td>
                                                <asp:Label ID="lblCredit" runat="server" Text="Credit"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlCreditD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCreditC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>7</td>
                                            <td>
                                                <asp:Label ID="lblLottry" runat="server" Text="Lottery Winner"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlLottryD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLottryC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>8</td>
                                            <td>
                                                <asp:Label ID="lblUber" runat="server" Text="Uber Eats+Skip the Dishes+Doordash"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlUberD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlUberC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>9</td>
                                            <td>
                                                <asp:Label ID="lblContainerdeposits" runat="server" Text="Container Deposits"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlContainerdepositsD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ContainerdepositsC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>10</td>
                                            <td>
                                                <asp:Label ID="lblDiscounts" runat="server" Text="Discounts"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlDiscountsD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlDiscountsC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>11</td>
                                            <td>
                                                <asp:Label ID="lblTax" runat="server" Text="Tax"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlTaxD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlTaxC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>12</td>
                                            <td>
                                                <asp:Label ID="lblCash" runat="server" Text="Cash"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlCashD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlCashC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="col-sm-12" style="text-align: justify">
                                    <asp:Button ID="btnAdd" runat="server" Text="Add"
                                        class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                        OnClick="btnUpdate_Click"></asp:Button>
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
