<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TenderDetails_Husky.aspx.cs" MasterPageFile="~/Controls/IMS.Master"
    Inherits="IMS.EOD.TenderDetails_Husky" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%-- <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function calculation() {
            var screenTotal = 0;
            var salesandtaxTotal = 0;
            var tenderTotal = 0;
            var cstoresale = 0, differenceSale = 0, shortage = 0;

            $(".ttl").each(function () {
                screenTotal += parseFloat(this.value);
                //$("#ContentPlaceHolder1_txtTotAllCat").val(screenTotal);
                $('#<%=txtTotAllCat.ClientID %>').val(screenTotal);
                cstoresale = $("#ContentPlaceHolder1_txtCStoreSale").val();
                if (cstoresale > 0) {
                    var otherSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_TextOtherSale").val(otherSale);
                }
                if (cstoresale > 0 && screenTotal > 0) {
                    differenceSale = (cstoresale - screenTotal).toFixed(3);
                    $("#ContentPlaceHolder1_txtDifference").val(differenceSale);
                }
            });

            $(".ttl1").each(function () {
                salesandtaxTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txtSalesTaxTotal").val(salesandtaxTotal);
                //shortage = Math.abs(salesandtaxTotal - tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
            $(".ttltender").each(function () {
                tenderTotal += parseFloat(this.value);
                $("#ContentPlaceHolder1_txttotalTender").val(tenderTotal);
                shortage = (tenderTotal - salesandtaxTotal).toFixed(2);
                $("#ContentPlaceHolder1_txtOverShort").val(shortage);
            });
        };
        $(document).ready(function () {
            calculation();
            $('.ttl').on('change', function (evt) {
                calculation();
            });
            $('.ttl1').on('change', function (evt) {
                calculation();
            });
            $('.ttl2').on('change', function (evt) {
                calculation();
            });
            $('.ttltender').on('change', function (evt) {
                calculation();
            });

        });
    </script>--%>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Consolidate Sale</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
                        <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                            <ItemTemplate>
                                <table class="table">
                                    <tr>
                                        <td colspan="2">
                                            <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                            </a>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:DataList>
                    </asp:Panel>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <br />
                            <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 500px;">
                                <div class="col-md-5">
                                    <div class="col-md-6">
                                        <asp:Label ID="Label2" runat="server" Text="Sales Doc Id : "></asp:Label>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-6" style="pointer-events: none">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Total
                                            Sale</b></i></span>
                                            <asp:TextBox ID="txtTotalSale" runat="server" class="form-control ttl2"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>Code 100 Motor Fuel
                                            Sale ($)</b></i></span>
                                            <asp:TextBox ID="txtMotorFuelSaleDollar" runat="server" class="form-control ttl2"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;C Store
                                            Sale</i></span>
                                            <asp:TextBox ID="txtCstoreSale" runat="server" class="form-control ttl "
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 2 Cigarette 
                                            Sale</i></span>
                                            <asp:TextBox ID="txtCigarette" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 3 Tobacco
                                            Sale</i></span>
                                            <asp:TextBox ID="txtTobacco" runat="server" class="form-control ttl"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 27
                                            Lotto Sale</i></span>
                                            <asp:TextBox ID="txtLottoSale" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 32 Phone
                                            Prepaid Cards</i></span>
                                            <asp:TextBox ID="txtPrepaidCards" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <%--<div class="input-group">
                                    <span class="input-group-addon"><i>Deposite & Levies</i></span>
                                    <asp:TextBox ID="txtDNL" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>--%>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 34 Financial
                                            Cards</i></span>
                                            <asp:TextBox ID="txtFinancialCards" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Code 89 Deposit
                                            Environment</i></span>
                                            <asp:TextBox ID="txtDepositEnvironment" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GST
                                            Collected</i></span>
                                            <asp:TextBox ID="txtGSTCollected" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GST on
                                            Vape</i></span>
                                            <asp:TextBox ID="txtGSTVape" runat="server" class="form-control" Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;PST
                                            Collected</i></span>
                                            <asp:TextBox ID="txtPSTCollected" runat="server" class="form-control" Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Vape
                                            PST</i></span>
                                            <asp:TextBox ID="txtVapePST" runat="server" class="form-control" Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;GST/ HST
                                            Fuel</i></span>
                                            <asp:TextBox ID="txtGSTHSTFuel" runat="server" class="form-control" Text="0.000" Style="text-align: right; pointer-events: none"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-7">
                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="input-group">
                                                    <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;-----EOD
                                            REPORT-----</i></span>
                                                </div>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fuel Volume
                                            Litres</i></span>
                                                    <asp:TextBox ID="txtFuelVolumeLtrs" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                                </div>
                                                <div class="input-group">
                                                    <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Credit Payment
                                            Type Total</i></span>
                                                    <asp:TextBox ID="txtCreditPayment" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                                </div>
                                                 <div class="input-group">
                                                    <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Husky
                                            Rewards</i></span>
                                                    <asp:TextBox ID="txtHuskyRewards" runat="server" class="form-control ttl" Text="0.000"  Style="text-align: right;"></asp:TextBox>
                                                </div>
                                                 <div class="input-group">
                                                    <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Total
                                            POS</i></span>
                                                    <asp:TextBox ID="txtTotalPOS" runat="server" class="form-control ttl" Text="0.000" Style="text-align: right;"></asp:TextBox>
                                                </div>
                                        </div>

                                </div>
                        </div>
                        <div class="col-md-5">
                        </div>
                        <div class="col-md-7">
                        </div>
                        </asp:Panel>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Comment"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine"
                                                Style="width: 450px"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                                <div class="clearfix"></div>
                                <br />
                            </div>
                        <div class="clearfix"></div>
                        <div class="col-md-4" style="margin-left: 1%">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click" Text="Submit"></asp:Button>
                        </div>
                        <div class="col-md-4">
                            <asp:Label ID="lblMsg" runat="server"></asp:Label>
                        </div>
                        <div class="clearfix"></div>
                        <br />
                    </div>
                    <br />
                    <br />
                </div>
            </div>
        </div>
    </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>

