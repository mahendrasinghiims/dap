<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs" Inherits="IMS.Common.Dashboard" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .style1 {
            font-size: 16px;
            font-weight: bold;
            color: #FFFFFF;
        }

        .style7 {
            height: 35px;
            color: #CEF3FF;
            font-size: 20px;
            font-weight: bold;
            font-family: Arial;
            color: #CEF3FF;
        }

        .modelbackground {
            background-color: #65656e75;
            filter: alpha(opacity=60);
            opacity: 0.9;
        }

        .modelpopup {
            background-color: #FFFFFF;
            width: 300px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0
        }

            .modelpopup .header {
                background-color: #2FBDF1;
                height: 30px;
                color: White;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
                border-top-left-radius: 6px;
                border-top-right-radius: 6px;
            }

            .modelpopup .body {
                font-family: Arial;
                min-height: 50px;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnwork" runat="server" Value="0" />
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper" style="height: 2500px;">
        <div class="box-header with-border">
            <section class="content-header">
                <table>
                    <tr>
                        <td>
                            <a href="Dashboard.aspx">
                                <h5 class="box-title">
                                Welcome To Retail ERP</a></h5>
                        </td>
                        <td style="padding-left: 20px;">
                            <div class="form-group" id="dvEODLast" runat="server" style="display: none;">
                                <div class="input-group date">
                                    <span class="input-group-addon">Last Entry Date</span>
                                    <asp:TextBox ID="txtLastDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                        Width="120px" Height="35px" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </td>
                        <td style="padding-left: 10px;">
                            <div class="form-group" id="dvEOD" runat="server" style="display: none;">
                                <div class="input-group date">
                                    <span class="input-group-addon">Date of Entry</span>
                                    <asp:TextBox ID="txtdate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" AutoPostBack="True"
                                        ClientIDMode="Static" OnTextChanged="txtdate_TextChanged" Width="120px" Height="35px"></asp:TextBox>
                                </div>
                            </div>
                        </td>

                        <td style="padding-left: 20px;">
                            <div class="form-group" id="dvDEOLastSalesEntry" runat="server" style="display: none;">
                                <div class="input-group date">
                                    <span class="input-group-addon">Last Entry Date</span>
                                    <asp:TextBox ID="txtDEOLastEntryDate" runat="server" class="form-control pull-right" ClientIDMode="Static"
                                        Width="120px" Height="35px" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                        </td>
                        <td style="padding-left: 10px;">
                            <div class="form-group" id="dvDEOSalesEntry" runat="server" style="display: none;">
                                <div class="input-group date">
                                    <span class="input-group-addon">Date of Entry</span>
                                    <asp:TextBox ID="txtDEOEntryDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" AutoPostBack="True"
                                        ClientIDMode="Static" OnTextChanged="txtDEOEntryDate_TextChanged" Width="120px" Height="35px"></asp:TextBox>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
                <ol class="breadcrumb">
                    <li>
                        <table>
                            <tr>
                                <td style="padding-right: 10px;">
                                    <b>Emergency No :</b> 0123456789
                                </td>
                                <td>
                                    <b>Maintenance No :</b> 0123456789
                                </td>
                            </tr>
                        </table>
                    </li>
                </ol>
                <table style="width: 100%">
                    <tr>
                        <td colspan="5">
                            <marquee>
                                <asp:Label ID="lblgcomment" runat="server" Text="" Font-Bold="true" ForeColor="Red" Font-Size="Large"></asp:Label></marquee>


                        </td>
                    </tr>
                </table>
            </section>
        </div>
        <section class="content" style="min-height: 20px; padding: 5px;">
            <div class="row col-md-8" style="display: none;">
                <div class="row">
                    <div class="col-md-6 col-sm-4 col-xs-8" id="dvadjustment1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-aqua"><i class="fa fa-adjust"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/Fuel.aspx"><span class="info-box-text">Fuel Sale</span>
                                    <asp:Label ID="lblAdjustment1" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-md-6 col-sm-4 col-xs-8" id="dvTDSAdj1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-green"><i class="fa fa-hand-scissors-o"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/Milk.aspx"><span class="info-box-text">Milk Sale</span>
                                    <asp:Label ID="lblTDS1" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-md-6 col-sm-4 col-xs-8" id="dvEJ1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-yellow"><i class="fa fa-balance-scale"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/Sigrate.aspx"><span class="info-box-text">Sigrate Sale</span>
                                    <asp:Label ID="lblEJ1" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-md-6 col-sm-4 col-xs-8" id="dvSalary1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-red"><i class="fa fa-users"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/Cigar.aspx"><span class="info-box-text">Cigar's Sale</span>
                                    <asp:Label ID="lblSalary1" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-md-6 col-sm-4 col-xs-8" id="dvSalaryPay1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-aqua"><i class="fa  fa-envelope"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/Lotto.aspx"><span class="info-box-text">Lotto Sale</span>
                                    <asp:Label ID="lblPayable1" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-md-6 col-sm-4 col-xs-8" id="Div1" runat="server">
                        <div class="info-box">
                            <span class="info-box-icon bg-aqua"><i class="fa  fa-envelope"></i></span>
                            <div class="info-box-content">
                                <a href="../EOD/C-Store.aspx"><span class="info-box-text">C - Store</span>
                                    <asp:Label ID="Label20" runat="server" class="info-box-number"></asp:Label></a>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                </div>
            </div>
            <div class="row col-md-4" style="display: none;">
            </div>
            <div class="row col-md-8">
                <div id="div2" runat="server" class="col-md-12">
                    <asp:Panel ID="Panel1" runat="server" class="form-control" GroupingText="Daily Transactions">
                        <div class="row">
                            <!-- /.box-header -->
                            <div class="box-body">
                                <div class="table-responsive" style="height: 150px; overflow: scroll;">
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
                                            <%--<asp:TemplateField HeaderText="Audit Status">
                                                <ItemTemplate>                                                  
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:GridView ID="gvEodsAmount" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Doc Date">
                                                <ItemTemplate>
                                                    <a id="alink" href='../EOD/ConsolidateFile.aspx?vid=<%# Eval("ConsolidateFileId") %>'>
                                                        <asp:Label ID="lblDate7" runat="server" Text='<%# Eval("SaleDate") %>'></asp:Label>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Merchandise">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMerchandise" runat="server" Text='<%# Eval("MerchandiseAmount") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fuel Sale">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFuelSaleAmount" runat="server" Text='<%# Eval("FuelSaleAmount") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Cash Paid">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCashPaid" runat="server" Text='<%# Eval("CashPaid") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="BankDrop">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAvailBankDrop" runat="server" Text='<%# Eval("AvailBankDrop") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGrandTotal" runat="server" Text='<%# Eval("GrandTotal") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:GridView ID="gvAfter7Pending" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Doc Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDate7" runat="server" Text='<%# Eval("SaleDocDate") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Pending Since">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPendDate7" runat="server" Text='<%# Eval("PendingSince") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Site">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSite7" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Entry Type">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEOD7" runat="server" Text='<%# Eval("SaleType") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Pending At">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStatus7" runat="server" Text='<%# Eval("Status") %>' class="label label-danger"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRemarks7" runat="server" Text='<%# Eval("InitiateComment") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                </div>
                                <div class="col-md-12 text-right">
                                    <a href="PaperWorkStatus.aspx">Show All</a>
                                </div>
                                <!-- /.table-responsive -->
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlCreditStatus" runat="server" class="form-control" GroupingText="Credit Card Status">
                        <div class="row">
                            <!-- /.box-header -->
                            <div class="box-body">
                                <div class="table-responsive" style="height: 150px; overflow: scroll;">
                                    <asp:GridView ID="gvCreditCardStatus" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Credit Card">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblParticular" runat="server" Text='<%# Eval("Particular") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Year">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Month">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMonth" runat="server" Text='<%# Eval("MonthName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Entries">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalEntries" runat="server" Text='<%# Eval("TotalEntries") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reconciled Entries">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalEntries" runat="server" Text='<%# Eval("ReconciledEntries") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reconcile Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalEntries" runat="server" Text='<%# Eval("ReconcileStatus") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="col-md-12 text-right">
                                    <%--<a href="PaperWorkStatus.aspx">Show All</a>--%>
                                </div>
                                <!-- /.table-responsive -->
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlBankReconsile" runat="server" class="form-control" GroupingText="Bank Reconciliation Status">
                        <div class="row">
                            <!-- /.box-header -->
                            <div class="box-body">
                                <div class="table-responsive" style="height: 150px; overflow: scroll;">
                                    <asp:GridView ID="grvBankreconsile" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Site Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBank" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Bank Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBank" runat="server" Text='<%# Eval("Bank") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Year">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBYear" runat="server" Text='<%# Eval("Year") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Month">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBMonth" runat="server" Text='<%# Eval("MonthName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Entries">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalUploaded" runat="server" Text='<%# Eval("TotalUploaded") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reconciled Entries">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBTotalEntries" runat="server" Text='<%# Eval("ReconciledEntries") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reconcile Status">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBTotalEntries" runat="server" Text='<%# Eval("ReconcileStatus") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="col-md-12">
                    <asp:Panel ID="ssvrPanel" runat="server" GroupingText="Supervisor Entries" class="form-control" Style="min-height: 260px;">
                        <div class="small-box bg-green" style="height: 190px; overflow: scroll;">
                            <asp:GridView ID="gvDEAlert" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("Date") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Site">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Fuel">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAlertFuel" runat="server" Text='<%# Eval("FuelSale") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Merchandise">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAlertMerchand" runat="server" Text='<%# Eval("Merchandise") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("DataEntryStatus") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="auditorPanel" runat="server" GroupingText="Monthly Invoices" class="form-control" Style="height: 200px;">
                        <div class="row">
                            <div class="table-responsive" style="height: 150px; overflow: scroll;">
                                <asp:GridView ID="grdMonthlyInvoices" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Invoice No">
                                            <ItemTemplate>
                                                <a id="alink" href='../EOD/Invoice.aspx?vid=<%# Eval("InvoiceId") %>'>
                                                    <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInvoiceDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vendor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlertFuel" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlertMerchand" runat="server" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlertMerchand" runat="server" Text='<%# Eval("StrStatus") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pendingInvoices" runat="server" GroupingText="Pending Invoices" class="form-control" Style="height: 200px; display: none">
                        <div class="row">
                            <div class="table-responsive" style="height: 150px; overflow: scroll;">
                                <asp:GridView ID="grdPendingInvoices" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="File Name">
                                            <ItemTemplate>
                                                <a id="alink" href='../EOD/Invoice.aspx?date=<%# Eval("StrInitDate")%>&file=<%# Eval("PhysicalName")%>&EODFileID=<%# Eval("EODFileID")%>'>
                                                    <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAlertSite" runat="server" Text='<%# Eval("StrInitDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Status" DataField="Status" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="Panel6" runat="server" GroupingText="Variance Report" class="form-control">
                        <div class="col-md-3">
                            <asp:Panel ID="Panel2" runat="server" class="form-control" Style="min-height: 200px;"
                                GroupingText="Tobacco Front Varience Report ">
                                <div class="table-responsive">
                                    <table class="table no-margin">
                                        <tbody>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=23">Cigarette	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=26">Chewing Tobacco	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=27">Cigars		</a>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoFrontOfficeReport.aspx?CategoryId=4&SubCategortId=28">Singles	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;">
                                                    <a href="../PhysInventory/E-CigrateReport.aspx?CategoryId=7">E-Cigarette	</a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-md-3">
                            <asp:Panel ID="Panel4" runat="server" class="form-control" Style="min-height: 200px;"
                                GroupingText="Tobacco Back Varience Report ">
                                <div class="table-responsive">
                                    <table class="table no-margin">
                                        <tbody>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId=23">Cigarette	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId=26">Chewing Tobacco	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId=27">Cigars		</a>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=4&SubCategortId=28">Singles	</a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/PhyInventoryTobaccoBackOfficeReport.aspx?CategoryId=7&SubCategortId=0">E-Cigarette	</a>
                                                </td>
                                            </tr>
                                            <%-- <tr>
                                            <td style="text-align: left;">
                                                <a href="../PhysInventory/E-CigrateReport.aspx?CategoryId=7">E-Cigarette	</a>
                                            </td>
                                        </tr>--%>
                                        </tbody>
                                    </table>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-md-3">
                            <asp:Panel ID="Panel3" runat="server" class="form-control" Style="min-height: 200px;"
                                GroupingText="Lotto Front Varience Report ">
                                <div class="table-responsive">
                                    <table class="table no-margin">
                                        <tbody>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/LottoFrontReport.aspx">Lotto	</a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-md-3">
                            <asp:Panel ID="Panel5" runat="server" class="form-control" Style="min-height: 200px;"
                                GroupingText="Lotto Back Varience Report ">
                                <div class="table-responsive">
                                    <table class="table no-margin">
                                        <tbody>
                                            <tr>
                                                <td style="text-align: left;"><a href="../PhysInventory/LottoBackReport.aspx">Lotto	</a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </asp:Panel>
                        </div>
                    </asp:Panel>

                </div>

                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />



                <%--<div class="col-md-12">
                    <asp:Panel ID="pCSEx" runat="server" class="form-control" Style="min-height: 200px;"
                        GroupingText="Daily Sales">
                        <div class="row">
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-aqua" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/FuelStatus.aspx" class="small-box-footer">Fuel Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblFuelCount" runat="server" Text="(0)"></asp:Label>
                                    </a>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-green" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/TobaccoStatus.aspx" class="small-box-footer">Tobacco Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblTobaccoCount" runat="server" Text="(0)"></asp:Label></a>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-red" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/LottoStatus.aspx" class="small-box-footer">Lotto Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblLottoCount" runat="server" Text="(0)"></asp:Label></a>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-orange" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/MilkStatus.aspx" class="small-box-footer">Milk Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblMilkCount" runat="server" Text="(0)"></asp:Label></a>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-yellow" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/OtherStatus.aspx" class="small-box-footer">Other Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblOtherCount" runat="server" Text="(0)"></asp:Label></a>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-blue" style="text-align: center; height: 30px; width: 150px;">
                                    <a href="../EOD/TenderStatus.aspx" class="small-box-footer">Tender Sale &nbsp;&nbsp;<asp:Label
                                        ID="lblTenderCount" runat="server"></asp:Label></a>
                                </div>
                            </div>                            
                        </div>

                    </asp:Panel>
                </div>--%>
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                <div class="col-md-12">
                    <asp:GridView ID="gvAtten" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped">
                        <Columns>
                            <asp:TemplateField HeaderText="Employee">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmp" runat="server" Text='<%# Eval("Employee") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date">
                                <ItemTemplate>
                                    <asp:Label ID="lbldate" runat="server" Text='<%# Eval("AttendanceDate") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Shift Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblShiftNm" runat="server" Text='<%# Eval("Shift") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Shift Time">
                                <ItemTemplate>
                                    <asp:Label ID="lblShiftTime" runat="server" Text='<%# Eval("Shift Time") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="In Time">
                                <ItemTemplate>
                                    <asp:Label ID="txtInTime" runat="server" Text='<%# Eval("In Time") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Out Time">
                                <ItemTemplate>
                                    <asp:Label ID="txtLabel" runat="server" Text='<%# Eval("Out Time") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Worked Hours">
                                <ItemTemplate>
                                    <asp:Label ID="txtHrs" runat="server" Text='<%# Eval("Hours") %>' Enabled="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <%--<div class="col-md-12">
                    <asp:Panel ID="pnlToday" runat="server" class="form-control" Style="min-height: 440px;">
                        <div class="row">
                            <div class="col-md-6">
                                <strong style="font-size: 20px">Monthly Sale</strong>

                            </div>
                            <div class="col-md-6">
                                <strong style="font-size: 20px; float: right; color: Red;">
                                    <asp:Label ID="lblGrandTotalOfSale" runat="server"></asp:Label>
                                </strong>
                            </div>
                        </div>

                        <div class="row">
                            <div style="text-align: right;" class="col-lg-12 col-xs-6">
                                <asp:Label ID="lblTotalDonut" runat="server" Style="color: Red; font-size: 20px;"></asp:Label>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-aqua">
                                    <a href="#" class="small-box-footer">Fuel Sale </a>
                                    <div class="inner" style="height: 120px; width: 130px; overflow: auto">
                                       
                                        <center>
                                            <asp:Label ID="lblFuelSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>


                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-green">
                                    <a href="#" class="small-box-footer">Tobacco Sale </a>
                                    <div class="inner" style="text-align: center; height: 120px; width: 130px; overflow: auto">
                                       
                                        <center>
                                            <asp:Label ID="lblTobaccoSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>
                                    </div>
                                   
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-red">
                                    <a href="#" class="small-box-footer">Lotto Sale </a>
                                    <div class="inner" style="text-align: center; height: 120px; width: 130px; overflow: auto">
                                       
                                        <center>
                                            <asp:Label ID="lblLottoSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <div class="small-box bg-orange">
                                    <a href="#" class="small-box-footer">Milk Sale </a>
                                    <div class="inner" style="text-align: center; height: 120px; width: 130px; overflow: auto">
                                        
                                        <center>
                                            <asp:Label ID="lblMilkSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-yellow">
                                    <a href="#" class="small-box-footer">Other Sale </a>
                                    <div class="inner" style="text-align: center; height: 120px; width: 130px; overflow: auto">
                                      
                                        <center>
                                            <asp:Label ID="lblOtherSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-3 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-blue">
                                    <a href="#" class="small-box-footer">Tender Sale </a>
                                    <div class="inner" style="text-align: center; height: 120px; width: 130px; overflow: auto">
                                        
                                        <center>
                                            <asp:Label ID="lblTenderSaleAmount" runat="server" Style="font-size: 25px; font-weight: 600; margin-top: 50%"></asp:Label>
                                        </center>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6 col-xs-6">
                                <!-- small box -->
                                <div class="small-box bg-aqua">
                                    <div class="inner" style="text-align: center;">
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <h5>
                                                        <a href="../EOD/CashPayoutStatus.aspx" target="_blank" style="color: White;">
                                                            <asp:Label ID="Label27" runat="server" Text="Cash Payout"></asp:Label></a></h5>
                                                </td>
                                                <td>
                                                    <div class="form-group has-success" id="dvOk" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess">
                                                            <i class="fa fa-check" style="font-size: 20px;"></i>
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <h5>
                                                        <a href="../EOD/BankDropsStatus.aspx" target="_blank" style="color: White;">
                                                            <asp:Label ID="Label28" runat="server" Text="Bank Drops"></asp:Label></a></h5>
                                                </td>
                                                <td>
                                                    <div class="form-group has-success" id="dvOk2" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess">
                                                            <i class="fa fa-check" style="font-size: 20px;"></i>
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <a href="../EOD/SettlementAdviceStatus.aspx" target="_blank" style="color: White;">
                                                        <asp:Label ID="Label29" runat="server" Text="Settlement Advice"></asp:Label></a>
                                                </td>
                                                <td>
                                                    <div class="form-group has-success" id="dvOk3" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess">
                                                            <i class="fa fa-check" style="font-size: 20px;"></i>
                                                        </label>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>--%>
            </div>
            <div class="col-lg-4 col-xs-6">
                <div class="row">
                    <div class="col-md-12">
                        <div class="form-group">
                            <div class="input-group">
                                <span class="input-group-addon">Site</span>
                                <asp:DropDownList ID="ddlSite" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged" Style="height: 35px; width: 100%">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="form-group">
                            <a href="SaleDashboard.aspx" class="btn btn-success">Sales Dashbord</a>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-12 col-xs-12">
                        <!-- TABLE: LATEST ORDERS -->
                        <div class="box box-info">
                            <div class="box-header with-border">
                                <h5 class="box-title">Fuel Survey</h5>
                                <div class="box-tools pull-right">
                                    <asp:Label ID="lblFSDate" runat="server"></asp:Label>
                                </div>
                            </div>

                            <!-- /.box-header -->
                            <div class="box-body">
                                <div class="table-responsive">

                                    <table class="table no-margin">
                                        <thead>
                                            <tr>
                                                <th style="text-align: center;">Shift
                                                </th>
                                                <th style="text-align: center;">Fuel Type
                                                </th>
                                                <th style="text-align: center;">Status
                                                </th>
                                                <th style="text-align: center;">Our Fuel Price
                                                </th>
                                                <th style="text-align: center;">Competitor Price
                                                </th>
                                                <th style="text-align: center;">Uploaded File
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td style="text-align: left;">Morning
                                                </td>
                                                <td style="text-align: left;">Diesel
                                                </td>
                                                <td style="text-align: right;">
                                                    <div class="form-group has-success" id="dvOkFS" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                    </div>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblOurMorningFuelPriceMD" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblCompetitorMorningPriceMD" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right;">
                                                    <a id="aMor" runat="server" target="_blank">
                                                        <asp:Label ID="lblMorMD" runat="server"></asp:Label></a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;">Morning
                                                </td>
                                                <td style="text-align: left;">Gas
                                                </td>
                                                <td style="text-align: right;">
                                                    <div class="form-group has-success" id="dvOkMG" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                    </div>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblOurMorningFuelPriceMG" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblCompetitorMorningPriceMG" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right;">
                                                    <a id="a1" runat="server" target="_blank">
                                                        <asp:Label ID="lblMorMG" runat="server"></asp:Label></a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;">Evening
                                                </td>
                                                <td style="text-align: left;">Diesel
                                                </td>
                                                <td style="text-align: right;">
                                                    <div class="form-group has-success" id="dvOkFS2" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                    </div>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblOurEveningFuelPriceED" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblCompetitorEveningPriceED" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right;">
                                                    <a id="aEve" runat="server" target="_blank">
                                                        <asp:Label ID="lblEveED" runat="server"></asp:Label></a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left;">Evening
                                                </td>
                                                <td style="text-align: left;">Gas
                                                </td>
                                                <td style="text-align: right;">
                                                    <div class="form-group has-success" id="dvOkEG" runat="server" style="display: none;">
                                                        <label class="control-label" for="inputSuccess"><i class="fa fa-check"></i></label>
                                                    </div>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblOurEveningFuelPriceEG" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right">
                                                    <asp:Label ID="lblCompetitorEveningPriceEG" Text="0.00" runat="server"></asp:Label>
                                                </td>
                                                <td style="text-align: right;">
                                                    <a id="a2" runat="server" target="_blank">
                                                        <asp:Label ID="lblEveEG" runat="server"></asp:Label></a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>

                                    <div class="col-md-12" id="rcp" runat="server">
                                        <h4 class="box-title">Returned Cashpayout</h4>
                                        <asp:GridView ID="gvRejectedCashPayout" ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href="../Audit/NewAuditCashPayout.aspx?vid=<%# Eval("EODCashpayoutId") %>"><%# Eval("TransactionDocId") %></a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("StrTransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Amount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertAmount" runat="server" Text='<%# Eval("TotalPayout") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="rbp" runat="server">
                                        <h4 class="box-title">Returned BankDrop</h4>
                                        <asp:GridView ID="gvReturnedBankdrop" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href="../Audit/AuditBankDrops.aspx?vid=<%# Eval("BankDropId") %>"><%# Eval("SaleDocId") %></a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("StrSaleDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Amount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertAmount" runat="server" Text='<%# Eval("ActualBankDropAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="rpi" runat="server">
                                        <h4 class="box-title">Returned Physical Inventory</h4>
                                        <asp:GridView ID="gvReturnPhysicalInventory" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <%--<a href="../Audit/AuditBankDrops.aspx?vid=<%# Eval("PhysicalInventoryID") %>"><%# Eval("SaleDocId") %></a>--%>
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("PhysicalInventoryDocNo") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>

                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Amount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertAmount" runat="server" Text='<%# Eval("ItemCategoryName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="IV" runat="server">
                                        <h4 class="box-title">Returned Invoice Inventory</h4>
                                        <asp:GridView ID="gvInvoice" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>&vid=<%# Eval("InvoiceID") %>&Date=<%# Eval("StrTransactionDocDate") %>&Siteid=<%# Eval("SiteId") %>&EODFileID=<%# Eval("EODFileID") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("ReceiptNo") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("StrTransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Invoice Amount">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="ROI" runat="server">
                                        <h4 class="box-title">Returned Other Inventory</h4>
                                        <asp:GridView ID="gvReturnOtherInventory" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("SiteCode") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("TransID") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>

                                    <div class="col-md-12" id="Div3" runat="server">
                                        <h4 class="box-title">DEO Sales Return</h4>
                                        <asp:GridView ID="gvdeosalesreturn" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("SiteId") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("SaleDocNo") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Site Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="ItemCategoryName" DataField="ItemCategoryName" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="Div4" runat="server">
                                        <h4 class="box-title">DEO Credit Invoice</h4>
                                        <asp:GridView ID="gvReturnInvoice" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("SiteCode") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("TransID") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Site Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <div class="col-md-12" id="Div5" runat="server">
                                        <h4 class="box-title">DEO Return Invoice</h4>
                                        <asp:GridView ID="gvCreditInvoice" EmptyDataText="No record found." ShowHeaderWhenEmpty="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" BackColor="#ff9999">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <a class="no-date-check" href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("SiteCode") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("TransID") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAlertDate" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Site Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <!-- /.table-responsive -->
                            </div>
                            <!-- /.box-body -->
                            <!-- /.box-footer -->
                        </div>
                        <!-- /.box -->
                    </div>
                </div>
                <%-- <div class="row">
                    <div class="col-lg-12 col-xs-12">
                        <!-- TABLE: LATEST ORDERS -->
                        <div class="box box-info">
                            <div class="box-header with-border">
                                <h5 class="box-title">Weekly Sales</h5>
                                <div class="box-tools pull-right">                                   
                                </div>
                            </div>
                            <!-- /.box-header -->
                            <div class="box-body">
                                <div class="table-responsive">
                                    <table class="table no-margin">
                                        <thead>
                                            <tr>
                                                <th style="text-align: center;">Content
                                                </th>
                                                <th style="text-align: center;">Sales
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            
                <tr>
                    <td style="text-align: left;">Gross Fuel Sale ($)
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblGrossFuelDoll" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left;">Tobacco Gross Sale
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblTobaccoGross" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left;">Lotto Gross Sale
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblLottoGross" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left;">Milk Gross Sale
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblMilkGross" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: left;">Tender Gross Sale
                    </td>
                    <td style="text-align: right;">
                        <asp:Label ID="lblTendetGross" runat="server"></asp:Label>
                    </td>
                </tr>
                </tbody>
                                    </table>                                    
            </div>
            <!-- /.table-responsive -->
    </div>

    </div>
                        <!-- /.box -->
    </div>
                </div>
                <div class="box box-success">
                    <!-- /.box-header -->
                    <div class="box-header with-border">
                        <h3 class="box-title">Monthly Sale ( In % )</h3>
                        <asp:Label ID="lblTotalDonut1" runat="server" Style="color: Red; font-size: 20px; display: none;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <div class="row">
                            <div class="col-md-8">
                                <div class="chart-responsive">
                                    <canvas id="pieChart" height="200"></canvas>
                                </div>
                                <!-- ./chart-responsive -->
                            </div>
                            <!-- /.col -->
                            <div class="col-md-4">
                                <ul class="chart-legend clearfix">
                                    <li><i class="fa fa-circle-o text-aqua"></i>Fuel</li>
                                    <li><i class="fa fa-circle-o text-green"></i>Tobacco</li>
                                    <li><i class="fa fa-circle-o text-red"></i>Lotto</li>
                                    <li><i class="fa fa-circle-o text-orange"></i>Milk</li>
                                    <li><i class="fa fa-circle-o text-yellow"></i>C-Store</li>
                                </ul>
                            </div>
                            <!-- /.col -->

                        </div>
                        <!-- /.row -->
                    </div>
                    <!-- /.box-body -->
                </div>
                --%>
                <br />
                <br />


                <!-- /.box -->
                <!-- BAR CHART -->
                <%--<div class="box box-success" style="display: none;">
                    <div class="box-header with-border">
                        <h3 class="box-title">Bar Chart of Sales</h3>
                        <div class="box-tools pull-right">
                        </div>
                        <div class="box-tools pull-right">
                            <button type="button" class="btn btn-box-tool" data-widget="collapse">
                                <i class="fa fa-minus"></i>
                            </button>
                            <button type="button" class="btn btn-box-tool" data-widget="remove">
                                <i class="fa fa-times"></i>
                            </button>
                        </div>
                    </div>
                    <div class="box-body">
                        <div class="chart">
                            <canvas id="barChart" style="height: 230px"></canvas>
                        </div>
                    </div>
                    <!-- /.box-body -->
                </div>--%>
                <!-- /.box -->
            </div>
            <div class="row col-md-12" style="display: none;">
                <div class="col-lg-3 col-xs-6">
                    <!-- small box -->
                    <div class="small-box bg-aqua">
                        <div class="inner" style="text-align: center;">
                            <h5>
                                <a href="FuelSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="lblNoOfTotalPending" runat="server" Text="Smoke - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="MilkSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label1" runat="server" Text="Chew - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="SigrateSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label2" runat="server" Text="Cigar's - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="CigarSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label3" runat="server" Text="Vapor E-Cig's - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="LottoSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label4" runat="server" Text="Singles & Papers - 0"></asp:Label></a></h5>
                        </div>
                        <%--<div class="icon">
              <i class="ion ion-bag"></i>
            </div>--%>
                        <a href="#" class="small-box-footer" target="_blank">Pending At Store Manager</a>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-lg-3 col-xs-6">
                    <!-- small box -->
                    <div class="small-box bg-orange">
                        <div class="inner" style="text-align: center;">
                            <h5>
                                <a href="FuelSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label5" runat="server" Text="Fuel Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="MilkSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label6" runat="server" Text="Milk Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="SigrateSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label7" runat="server" Text="Sigrate Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="CigarSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label8" runat="server" Text="Cigar's Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="LottoSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label9" runat="server" Text="Lotto Sale - 0"></asp:Label></a></h5>
                        </div>
                        <%--<div class="icon">
              <i class="ion ion-stats-bars"></i>
            </div>--%>
                        <a href="#" class="small-box-footer" target="_blank">Pending At Superwiser</a>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-lg-3 col-xs-6">
                    <!-- small box -->
                    <div class="small-box bg-green">
                        <div class="inner" style="text-align: center;">
                            <h5>
                                <a href="FuelSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label10" runat="server" Text="Fuel Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="MilkSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label11" runat="server" Text="Milk Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="SigrateSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label12" runat="server" Text="Sigrate Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="CigarSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label13" runat="server" Text="Cigar's Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="LottoSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label14" runat="server" Text="Lotto Sale - 0"></asp:Label></a></h5>
                        </div>
                        <%--<div class="icon">
              <i class="ion ion-stats-bars"></i>
            </div>--%>
                        <a href="#" class="small-box-footer" target="_blank">Pending At Manager</a>
                    </div>
                </div>
                <!-- ./col -->
                <div class="col-lg-3 col-xs-6">
                    <!-- small box -->
                    <div class="small-box bg-red">
                        <div class="inner" style="text-align: center;">
                            <h5>
                                <a href="FuelSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label15" runat="server" Text="Fuel Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="MilkSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label16" runat="server" Text="Milk Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="SigrateSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label17" runat="server" Text="Sigrate Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="CigarSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label18" runat="server" Text="Cigar's Sale - 0"></asp:Label></a></h5>
                            <h5>
                                <a href="LottoSale.aspx" target="_blank" style="color: White;">
                                    <asp:Label ID="Label19" runat="server" Text="Lotto Sale - 0"></asp:Label></a></h5>
                        </div>
                        <%--<div class="icon">
              <i class="ion ion-person-add"></i>
            </div>--%>
                        <a href="#" class="small-box-footer" target="_blank">Returned Transaction</a>
                    </div>
                </div>
            </div>
            <div class="row col-md-8">
            </div>
            <div class="row col-md-4">
            </div>
        </section>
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
    </div>
    <!-- ChartJS 1.0.1 -->
    <!-- jQuery 2.2.3 -->
    <script src="../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <!-- ChartJS 1.0.1 -->
    <script src="../plugins/chartjs/Chart.min.js"></script>
    <!-- FastClick -->
    <script src="../plugins/fastclick/fastclick.js"></script>
    <!-- AdminLTE App -->
    <script src="../dist/js/app.min.js"></script>
    <!-- AdminLTE for demo purposes -->
    <script src="../dist/js/demo.js"></script>
    <!-- page script -->
    <%-- <script>
        $(function () {

            /* ChartJS
            * -------
            * Here we will create a few charts using ChartJS
            */

            //-------------
            //- PIE CHART -
            //-------------
            // Get context with jQuery - using jQuery's .get() method.
            var pieChartCanvas = $("#pieChart").get(0).getContext("2d");
            var pieChart = new Chart(pieChartCanvas);

            var PieData = [<% String[] abc = getChartData(); %>
                {
                    value: <%=  abc[0] %>,
                    color: "#00C0EF",
                    highlight: "#00C0EF",
                    label: "Fuel"//"Chrome"
                },
                {
                    value: <%=  abc[1] %>,//500,
                    color: "#00A65A",
                    highlight: "#00A65A",
                    label: "Tobacco"
                },
                {
                    value:  <%=  abc[2] %>,//400,
                    color: "#DD4B39",
                    highlight: "#DD4B39",
                    label: "Lotto"
                },
                {
                    value:  <%=  abc[3] %>,//600,
                    color: "#FF851B",
                    highlight: "#FF851B",
                    label: "Milk"
                },
                {
                    value:  <%=  abc[4] %>,//300,
                    color: "#F39C12",
                    highlight: "#F39C12",
                    label: "C-Store"
                }
            ];

            var pieOptions = {
                //Boolean - Whether we should show a stroke on each segment
                segmentShowStroke: true,
                //String - The colour of each segment stroke
                segmentStrokeColor: "#fff",
                //Number - The width of each segment stroke
                segmentStrokeWidth: 2,
                //Number - The percentage of the chart that we cut out of the middle
                percentageInnerCutout: 50, // This is 0 for Pie charts
                //Number - Amount of animation steps
                animationSteps: 100,
                //String - Animation easing effect
                animationEasing: "easeOutBounce",
                //Boolean - Whether we animate the rotation of the Doughnut
                animateRotate: true,
                //Boolean - Whether we animate scaling the Doughnut from the centre
                animateScale: false,
                //Boolean - whether to make the chart responsive to window resizing
                responsive: true,
                // Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container
                maintainAspectRatio: true,
                //String - A legend template

            };
            //Create pie or douhnut chart
            // You can switch between pie and douhnut using the method below.
            pieChart.Doughnut(PieData, pieOptions);


            //-------------
            //- BAR CHART -
            //-------------
            var areaChartData = {
                labels: ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
                datasets: [
                    {
                        label: "Electronics",
                        fillColor: "rgba(210, 214, 222, 1)",
                        strokeColor: "rgba(210, 214, 222, 1)",
                        pointColor: "rgba(210, 214, 222, 1)",
                        pointStrokeColor: "#c1c7d1",
                        pointHighlightFill: "#fff",
                        pointHighlightStroke: "rgba(220,220,220,1)",
                        data: [65, 59, 80, 81, 56, 55, 40]
                    },
                    {
                        label: "Digital Goods",
                        fillColor: "rgba(60,141,188,0.9)",
                        strokeColor: "rgba(60,141,188,0.8)",
                        pointColor: "#3b8bba",
                        pointStrokeColor: "rgba(60,141,188,1)",
                        pointHighlightFill: "#fff",
                        pointHighlightStroke: "rgba(60,141,188,1)",
                        data: [28, 48, 40, 19, 86, 27, 90]
                    }
                ]
            };
            var barChartCanvas = $("#barChart").get(0).getContext("2d");
            var barChart = new Chart(barChartCanvas);
            var barChartData = areaChartData;
            barChartData.datasets[1].fillColor = "#00a65a";
            barChartData.datasets[1].strokeColor = "#00a65a";
            barChartData.datasets[1].pointColor = "#00a65a";
            var barChartOptions = {
                //Boolean - Whether the scale should start at zero, or an order of magnitude down from the lowest value
                scaleBeginAtZero: true,
                //Boolean - Whether grid lines are shown across the chart
                scaleShowGridLines: true,
                //String - Colour of the grid lines
                scaleGridLineColor: "rgba(0,0,0,.05)",
                //Number - Width of the grid lines
                scaleGridLineWidth: 1,
                //Boolean - Whether to show horizontal lines (except X axis)
                scaleShowHorizontalLines: true,
                //Boolean - Whether to show vertical lines (except Y axis)
                scaleShowVerticalLines: true,
                //Boolean - If there is a stroke on each bar
                barShowStroke: true,
                //Number - Pixel width of the bar stroke
                barStrokeWidth: 2,
                //Number - Spacing between each of the X value sets
                barValueSpacing: 5,
                //Number - Spacing between data sets within X values
                barDatasetSpacing: 1,
                //String - A legend template

                //Boolean - whether to make the chart responsive
                responsive: true,
                maintainAspectRatio: true
            };

            barChartOptions.datasetFill = false;
            barChart.Bar(barChartData, barChartOptions);

        });
    </script>--%>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtdate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>

    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDEOEntryDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtEntDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
    <asp:Panel ID="pnlChangePwd" runat="server" Style="width: 300px; height: 100px; display: none;" CssClass="modelpopup">
        <div class="header">Entry Date</div>
        <div class="body">
            <table>
                <tr>
                    <td colspan="2" style="height: 10px;"></td>
                </tr>
                <tr>
                    <td width="50%" style="padding-left: 25px; font-size: 12px;">Date</td>
                    <td width="45%" class="tablepadding">
                        <asp:TextBox ID="txtEntDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" AutoPostBack="True"
                            ClientIDMode="Static" OnTextChanged="txtEntDate_TextChanged" Width="120px" Height="35px"></asp:TextBox>

                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <asp:HiddenField ID="hfChange" runat="server" />
    <asp:ModalPopupExtender ID="mpeChange" runat="server" TargetControlID="hfChange" PopupControlID="pnlChangePwd" BackgroundCssClass="modelbackground">
    </asp:ModalPopupExtender>
    <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var role = '<%= Session["mRoleID"].ToString() %>';

            function isValidDate(dateString) {
                const datePattern = /^\d{2}-[A-Za-z]{3}-\d{4}$/; // e.g. 30-Dec-2024
                if (datePattern.test(dateString)) {
                    const date = new Date(dateString);
                    return !isNaN(date.getTime());
                }

                const standardDatePattern = /^\d{4}-\d{2}-\d{2}$|^\d{2}\/\d{2}\/\d{4}$/;
                if (standardDatePattern.test(dateString)) {
                    const date = new Date(dateString);
                    return !isNaN(date.getTime());
                }

                return false;
            }

            function attachValidation(txtDateElement) {
                const clickableElements = document.querySelectorAll('a, button, input[type="button"], input[type="submit"]');

                clickableElements.forEach(function (element) {
                    // Skip validation for:
                    // - Links/buttons with class 'no-date-check'
                    // - Links/buttons inside the gridview
                    if (element.classList.contains('no-date-check') ||
                        element.closest('#<%= gvReturnPhysicalInventory.ClientID %>')) {
                    return;
                }

                element.addEventListener("click", function (event) {
                    const dateValue = txtDateElement.value.trim();

                    if (!dateValue) {
                        alert("Please enter a date before proceeding.");
                        event.preventDefault();
                        return false;
                    }

                    if (!isValidDate(dateValue)) {
                        alert("Please enter a valid date in the format DD-MMM-YYYY, YYYY-MM-DD, or MM/DD/YYYY.");
                        event.preventDefault();
                        return false;
                    }
                });
            });
            }

            function restrictForRole3() {
                const clickableElements = document.querySelectorAll('a, button, input[type="button"], input[type="submit"]');

                clickableElements.forEach(function (element) {
                    // Allow only elements with .no-date-check
                    if (!element.classList.contains('no-date-check')) {
                        if (($("#ContentPlaceHolder1_hdnwork").val()) != "0") {
                            element.addEventListener("click", function (event) {
                                event.preventDefault();
                                alert("Please clear the pending workflows and then process the data for the next date.");
                                return false;
                            });
                        }
                    }
                });
            }

            function parseEntryDate(value) {
                if (!value) return null;
                const parsed = new Date(value.trim());
                return isNaN(parsed.getTime()) ? null : parsed;
            }

            function restrictNextDateWhilePending(entryBox, lastBox) {
                if (!entryBox) return;
                const clickableElements = document.querySelectorAll('a, button, input[type="button"], input[type="submit"]');
                clickableElements.forEach(function (element) {
                    if (element.classList.contains('no-date-check') ||
                        element.closest('#<%= gvReturnPhysicalInventory.ClientID %>') ||
                        element.id === entryBox.id) {
                        return;
                    }
                    element.addEventListener("click", function (event) {
                        if (($("#ContentPlaceHolder1_hdnwork").val() || "0") === "0")
                            return;
                        const entered = parseEntryDate(entryBox.value);
                        const last = lastBox ? parseEntryDate(lastBox.value) : null;
                        if (entered && (!last || entered > last)) {
                            event.preventDefault();
                            alert("Please clear the pending workflows and then process the data for the next date.");
                            return false;
                        }
                    });
                });
            }

            if (role === "1") {
                const txtLastDate = document.getElementById('<%= txtDEOEntryDate.ClientID %>');
                attachValidation(txtLastDate);
                restrictNextDateWhilePending(txtLastDate, document.getElementById('<%= txtDEOLastEntryDate.ClientID %>'));
            }
        else if (role === "2") {
            const txtLastDate = document.getElementById('<%= txtdate.ClientID %>');
                attachValidation(txtLastDate);
            }
            else if (role === "3") {
                restrictForRole3();
            }
        });
    </script>

    <%--<script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var role = '<%= Session["mRoleID"].ToString() %>'
            if (role === "1") {
                const txtLastDate = document.getElementById('<%= txtDEOEntryDate.ClientID %>');

                function isValidDate(dateString) {
                    // Check for different valid date formats
                    const datePattern = /^\d{2}-[A-Za-z]{3}-\d{4}$/; // Example: 30-Dec-2024
                    if (datePattern.test(dateString)) {
                        // Parse the date using the specified format
                        const date = new Date(dateString);
                        return !isNaN(date.getTime());
                    }

                    // Additional validation for other formats like YYYY-MM-DD or MM/DD/YYYY
                    const standardDatePattern = /^\d{4}-\d{2}-\d{2}$|^\d{2}\/\d{2}\/\d{4}$/;
                    if (standardDatePattern.test(dateString)) {
                        const date = new Date(dateString);
                        return !isNaN(date.getTime());
                    }

                    // If none of the patterns match, return false
                    return false;
                }

                function validateDateInput(event) {
                    const dateValue = txtLastDate.value.trim();

                    if (!dateValue) {
                        alert("Please enter a date before proceeding.");
                        event.preventDefault(); // Prevent the default action
                        return false;
                    }

                    if (!isValidDate(dateValue)) {
                        alert("Please enter a valid date in the format DD-MMM-YYYY, YYYY-MM-DD, or MM/DD/YYYY.");
                        event.preventDefault(); // Prevent the default action
                        return false;
                    }

                    // If date is valid, allow the action
                    return true;
                }

                // Attach the validation to all buttons and links
                const clickableElements = document.querySelectorAll('a, button, input[type="button"], input[type="submit"]');
                clickableElements.forEach(function (element) {
                    element.addEventListener("click", validateDateInput);
                });
            }

            else if (role === "2") {
                const txtLastDate = document.getElementById('<%= txtdate.ClientID %>');
                function isValidDate(dateString) {
                    // Check for different valid date formats
                    const datePattern = /^\d{2}-[A-Za-z]{3}-\d{4}$/; // Example: 30-Dec-2024
                    if (datePattern.test(dateString)) {
                        // Parse the date using the specified format
                        const date = new Date(dateString);
                        return !isNaN(date.getTime());
                    }

                    // Additional validation for other formats like YYYY-MM-DD or MM/DD/YYYY
                    const standardDatePattern = /^\d{4}-\d{2}-\d{2}$|^\d{2}\/\d{2}\/\d{4}$/;
                    if (standardDatePattern.test(dateString)) {
                        const date = new Date(dateString);
                        return !isNaN(date.getTime());
                    }

                    // If none of the patterns match, return false
                    return false;
                }

                function validateDateInput(event) {
                    const dateValue = txtLastDate.value.trim();

                    if (!dateValue) {
                        alert("Please enter a date before proceeding.");
                        event.preventDefault(); // Prevent the default action
                        return false;
                    }

                    if (!isValidDate(dateValue)) {
                        alert("Please enter a valid date in the format DD-MMM-YYYY, YYYY-MM-DD, or MM/DD/YYYY.");
                        event.preventDefault(); // Prevent the default action
                        return false;
                    }

                    // If date is valid, allow the action
                    return true;
                }

                // Attach the validation to all buttons and links
                const clickableElements = document.querySelectorAll('a, button, input[type="button"], input[type="submit"]');
                clickableElements.forEach(function (element) {
                    element.addEventListener("click", validateDateInput);
                });
            }
            else { }
        });
    </script>--%>
</asp:Content>
