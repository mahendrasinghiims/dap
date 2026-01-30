<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SalesReport.aspx.cs" Inherits="IMS.Report.SalesReport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Sales Report</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                    <div class="col-md-9">
                     <div class="col-md-3">
              <div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>              
            </div>
            </div>
            <div class="col-md-3">
            <div class="input-group">
                <span class="input-group-addon">From</span>
                <%--<asp:DropDownList ID="ddlYear" runat="server" class="form-control" >
                </asp:DropDownList>--%>
                <asp:TextBox ID="txtStartDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                     Height="35px"></asp:TextBox>
              </div>
            </div>
            <div class="col-md-3">
            <div class="input-group">
                <span class="input-group-addon">To</span>
                <%--<asp:DropDownList ID="ddlMonth" runat="server" class="form-control" >
                <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                <asp:ListItem Text="May" Value="5"></asp:ListItem>
                <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                </asp:DropDownList>--%>
                <asp:TextBox ID="txtEndDate" runat="server" class="form-control pull-right"
                                    ClientIDMode="Static" Height="35px"></asp:TextBox>
              </div>
            </div>
            <div class="col-md-3">
                <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-primary" 
                    onclick="btnView_Click"/>
            </div>
            </div>
            <br /><br />
            <div id="dvPrint">
                        <div class="col-md-2">
                        <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width:230px;height:40px;">
                        </div>
                        <div class="col-md-9" style="text-align:center">
                        <div class="col-md-12">
                        <span style="font-size:18px;"><b>SALES REPORT</b></span>
                        </div>
                        <div class="col-md-12" style="text-align:center">
                        <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
                        </div>
                        </div>
                        <div class="col-md-1" style="text-align:center">
                        <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width:40px;height:40px;">
                        </div>
                        
                        
                        <div class="col-md-6">
                        <asp:Label ID="lblMonth" runat="server" Text="Month : "></asp:Label>
                        </div>
                        <div class="col-md-6" style="text-align:right">
                        <asp:Label ID="lblDate" runat="server" Text="Date : " ></asp:Label>
                        </div>
                    <div class="col-md-12" style="overflow:scroll;height:400px;">
                        <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
                        <HeaderStyle BackColor="#DEB886"/>
                        <Columns>
                        <%--<asp:TemplateField HeaderText="Month">
                        <ItemTemplate>
                            <asp:Label ID="lblMonth" runat="server" Text='<%# Eval("Month") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Date">
                        <ItemTemplate>
                            <asp:Label ID="lblDate" runat="server" Text='<%# Eval("Date") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="C-Store Sale">
                        <ItemTemplate>
                            <asp:Label ID="lblCSoreSale" runat="server" Text='<%# Eval("CStoreSale") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Discounts (-ve)">
                        <ItemTemplate>
                            <asp:Label ID="lblDiscounts" runat="server" Text='<%# Eval("Discounts") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Fuel">
                        <ItemTemplate>
                            <asp:Label ID="lblFuel" runat="server" Text='<%# Eval("FuelSaleAmount") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Gst">
                        <ItemTemplate>
                            <asp:Label ID="lblGst" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Deposit & Levy">
                        <ItemTemplate>
                            <asp:Label ID="lblDepositLevy" runat="server" Text='<%# Eval("DepositLevy") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total">
                        <ItemTemplate>
                            <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("TotalAmount") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Air Miles Cash">
                        <ItemTemplate>
                            <asp:Label ID="lblAirMilesCash" runat="server" Text='<%# Eval("AirMilesCash") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash for Bank Deposit">
                        <ItemTemplate>
                            <asp:Label ID="lblCashforBankDeposit" runat="server" Text='<%# Eval("CashforBankDeposit") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Drive Away">
                        <ItemTemplate>
                            <asp:Label ID="lblCashDriveAway" runat="server" Text='<%# Eval("CashDriveAway") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Debit/Credit">
                        <ItemTemplate>
                            <asp:Label ID="lblDebitCredit" runat="server" Text='<%# Eval("DebitCredit") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Lotto Winner Gift Card">
                        <ItemTemplate>
                            <asp:Label ID="lblLottoWinnerGiftCard" runat="server" Text='<%# Eval("LottoWinnerGiftCard") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total">
                        <ItemTemplate>
                            <asp:Label ID="lblTotal2" runat="server" Text='<%# Eval("TotalAmount2") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Diff">
                        <ItemTemplate>
                            <asp:Label ID="lblDiff" runat="server" CssClass="report-diff" Text='<%# Eval("DifferenceSale") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actual Short">
                        <ItemTemplate>
                            <asp:Label ID="lblActualShort" runat="server" Text='<%# Eval("ActualShort") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Payout for Store Purchases">
                        <ItemTemplate>
                            <asp:Label ID="lblCashPayoutforStorePurchases" runat="server" Text='<%# Eval("CashPayoutforStorePurchases") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Lotto Payout">
                        <ItemTemplate>
                            <asp:Label ID="lblCashLottoPayout" runat="server" Text='<%# Eval("CashLottoPayout") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Paid for Store Purchases">
                        <ItemTemplate>
                            <asp:Label ID="lblCashPaidforStorePurchases" runat="server" Text='<%# Eval("CashPaidforStorePurchases") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Paid to third parties/employee">
                        <ItemTemplate>
                            <asp:Label ID="lblCashPaidtothirdpartiesemployee" runat="server" Text='<%# Eval("CashPaidtothirdpartiesemployee") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Paid to Mgt (Deepak Ricky)">
                        <ItemTemplate>
                            <asp:Label ID="lblCashPaidtoMgtDeepakRicky" runat="server" Text='<%# Eval("CashPaidtoMgtDeepakRicky") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Short added to Change">
                        <ItemTemplate>
                            <asp:Label ID="lblCashShortaddedtoChange" runat="server" Text='<%# Eval("CashShortaddedtoChange") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Gift Certificate/USdollar">
                        <ItemTemplate>
                            <asp:Label ID="lblGiftCertificateUSdollar" runat="server" Text='<%# Eval("GiftCertificateUSdollar") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Received">
                        <ItemTemplate>
                            <asp:Label ID="lblCashReceived" runat="server" Text='<%# Eval("CashReceived") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Lotto payout">
                        <ItemTemplate>
                            <asp:Label ID="lblTotalLottopayout" runat="server" Text='<%# Eval("TotalLottopayout") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Balance left for Bank Deposit">
                        <ItemTemplate>
                            <asp:Label ID="lblBalanceleftforBankDeposit" runat="server" Text='<%# Eval("BalanceleftforBankDeposit") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actual Bank Deposit">
                        <ItemTemplate>
                            <asp:Label ID="lblActualBankDeposit" runat="server" Text='<%# Eval("ActualBankDeposit") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Difference">
                        <ItemTemplate>
                            <asp:Label ID="lblDifference" runat="server" Text='<%# Eval("Difference") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remarks">
                        <ItemTemplate>
                            <asp:Label ID="lblRemarks" runat="server" Text='<%# Eval("Remarks") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>--%>
                        </Columns>
                        </asp:GridView>
                    </div>
                    </div>


                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtStartDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
             $('#txtEndDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
</script>
</asp:Content>
