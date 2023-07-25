<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SettlementLedgerMapping.aspx.cs" Inherits="IMS.Master.SettlementLedgerMapping" %>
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
                <li class="active">Settlement Advice Ledger Mapping</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Settlement Advice Ledger Mapping</h3>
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
                                                <asp:Label ID="lblStoreRent" runat="server" Text="Store Rent"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlStoreRentD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlStoreRentC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>2</td>
                                            <td>
                                                <asp:Label ID="lblActComm" runat="server" Text="ActComm"></asp:Label></td>
                                            <td class="auto-style1">
                                                <asp:DropDownList ID="ddlActCommD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlActCommC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>3</td>
                                            <td>
                                                <asp:Label ID="lblReimbursement" runat="server" Text="Reimbursement"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlReimbursementD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlReimbursementC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>4</td>
                                            <td>
                                                <asp:Label ID="lblSettlement" runat="server" Text="Settlement"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlSettlementD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlSettlementC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>5</td>
                                            <td>
                                                <asp:Label ID="lblFairShare" runat="server" Text="Fair Share"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlFairShareD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlFairShareC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>6</td>
                                            <td>
                                                <asp:Label ID="lblOtherCharges" runat="server" Text="Other Charges"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlOtherChargesD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlOtherChargesC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>7</td>
                                            <td>
                                                <asp:Label ID="lblFoodOtherCredits" runat="server" Text="Food/Other Credits"></asp:Label></td>
                                            <td>
                                                <asp:DropDownList ID="ddlFoodOtherCreditsD" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlFoodOtherCreditsC" runat="server" class="select2 form-control custom-select" Style="height: 35px; width: 100%">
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
