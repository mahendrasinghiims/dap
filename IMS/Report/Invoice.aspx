<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="IMS.Report.Invoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .invoice-grid-scroll {
            max-height: 700px;
            overflow: auto;
            width: 100%;
        }

        .invoice-grid-scroll table {
            width: 100%;
            margin-bottom: 0;
            table-layout: fixed;
            border-collapse: collapse;
        }

        .invoice-grid-scroll table th {
            position: -webkit-sticky;
            position: sticky;
            top: 0;
            z-index: 2;
            background-color: #3c8dbc !important;
            color: #fff !important;
            white-space: nowrap;
            vertical-align: middle;
        }

        .invoice-grid-scroll table td {
            word-wrap: break-word;
            overflow-wrap: break-word;
            vertical-align: middle;
        }

        .invoice-grid-scroll table th,
        .invoice-grid-scroll table td {
            box-sizing: border-box;
        }

        .invoice-grid-scroll tr.credit-invoice-row td {
            background-color: #ff9999 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Invoice Report</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-4" id="company" runat="server">
                                <div class="input-group">
                                    <span class="input-group-addon">Company</span>
                                    <asp:DropDownList ID="ddlCompany" AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged" runat="server" class="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i><b>Site</b></i></span>
                                    <asp:DropDownList ID="ddlSite" runat="server" class="form-control" AutoPostBack="True" CssClass="form-control" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group date">
                                    <span class="input-group-addon">From Date</span>
                                    <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group date">
                                    <span class="input-group-addon">To Date</span>
                                    <asp:TextBox ID="txtToDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                            </div>

                        </div>
                        <div class="col-md-12" style="padding-top: 8px;">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Vendor</i></span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" class="form-control" CssClass="form-control"></asp:DropDownList>
                                </div>
                            </div>
                             <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Cash Vendor</i></span>
                                   <asp:CheckBox id="chkCash" runat="server"/>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon"><i>Invoice Type</i></span>
                                   <asp:CheckBoxList id="chkinvoice" runat="server" RepeatDirection="Horizontal">                                       
                                       <asp:ListItem Selected="True" Value="PurchaseInvoice">Purchase Invoice</asp:ListItem>
                                       <asp:ListItem Selected="True" Value="OtherInvoice">Credit Invoice</asp:ListItem>
                                    </asp:CheckBoxList>
                                    
                                </div>
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" CssClass="btn btn-primary" />
                            </div>

                        </div>
                    </div>
                </div>
                <div class="col-md-12" style="padding-top: 8px;">
                    <div class="col-md-4">
                        <img src="../dist/img/DAP_Group_Ltd.png" alt="Site Logo" style="width: 230px; height: 40px;">
                    </div>
                    <div class="col-md-4" style="text-align: center">
                        <span style="font-size: 18px;"><b>INVOICE REPORT</b></span>
                        <br />
                        <asp:Label ID="lblSite" runat="server" Text="Site : "></asp:Label>
                    </div>
                    <div class="col-md-4" style="text-align: right">
                        <img src="../dist/img/logosl.png" class="img-circle" alt="Site Logo" style="width: 40px; height: 40px;">
                    </div>
                    <%--<div class="col-md-6"></div>
                            <div class="col-md-6" style="text-align:right"><asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label></div>--%>
                </div>
                <div class="col-md-12" style="padding-top: 8px;">
                    <div class="col-md-8" style="padding-top: 8px;"></div>
                    <div class="col-md-4" style="padding-top: 8px;">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" OnClientClick="printGrid();" />
                        <asp:Button ID="btnExportToExcel" runat="server" Text="Export to Excel" OnClick="btnExportToExcel_Click" />
                    </div>
                </div>
                <div class="col-md-12" style="padding-top: 4px;">
                    <div class="invoice-grid-scroll">
                    <asp:GridView ID="GridView1" Width="100%" ShowHeader="true" ShowFooter="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                        <EmptyDataTemplate>
                            <div class="text-center">No record found</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="SNo" HeaderStyle-Width="50px" ItemStyle-Width="50px">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mode Of Payment" HeaderStyle-Width="120px" ItemStyle-Width="120px">
                                <ItemTemplate>
                                    <asp:Label ID="lblMOP" runat="server" Text='<%# Eval("ModeOfPaymentName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="File" HeaderStyle-Width="120px" ItemStyle-Width="120px">
                                <ItemTemplate>
                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank"><%# Eval("InvoiceFileName") %></a>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Invoice No" DataField="InvoiceNo" HeaderStyle-Width="100px" ItemStyle-Width="100px" />
                            <asp:BoundField HeaderText="Invoice Date" DataField="InvoiceDate" HeaderStyle-Width="100px" ItemStyle-Width="100px" />
                            <asp:BoundField HeaderText="Receipt No" DataField="ReceiptNo" HeaderStyle-Width="100px" ItemStyle-Width="100px" />
                            <asp:BoundField HeaderText="Receipt Date" DataField="ReceiptDate" HeaderStyle-Width="100px" ItemStyle-Width="100px" />
                            <asp:BoundField HeaderText="Vendor Name" DataField="VendorId" HeaderStyle-Width="140px" ItemStyle-Width="140px" />
                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="90px" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvInvAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvInvAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GST Amount" HeaderStyle-Width="90px" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvGSTAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceGSTAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvGSTAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PST Amount" HeaderStyle-Width="90px" ItemStyle-Width="90px" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvPSTAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoicePSTAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvPSTAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Amount" HeaderStyle-Width="100px" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvTotAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvTotAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cash Amount" HeaderStyle-Width="100px" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Label ID="lblcashAmt" runat="server" CssClass="report-diff" Text='<%# Eval("CashAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotcashAmt" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GST Status" HeaderStyle-Width="90px" ItemStyle-Width="90px">
                                <ItemTemplate>
                                    <asp:Label ID="lblGstPaidStatus" runat="server" Text='<%# Eval("GstPaidStatus") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Reconcile Status" DataField="RecStatus" HeaderStyle-Width="140px" ItemStyle-Width="140px" />
                            <asp:BoundField HeaderText="Invoice Type" DataField="InvType" HeaderStyle-Width="140px" ItemStyle-Width="140px" />
                        </Columns>

                    </asp:GridView>
                    </div>
                </div>
                <div class="col-md-12" style="padding-top: 4px;">
                    <div class="col-md-4" style="text-align: center">
                        <span style="font-size: 18px;"><b>PENDING INVOICE REPORT</b></span>

                    </div>
                </div>
                <div class="col-md-12" style="padding-top: 4px;">
                    <asp:GridView ID="gvpendingInvoiceList" Width="100%" Height="10px" ShowHeader="true" ShowFooter="true"
                        runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                        <EmptyDataTemplate>
                            <div class="text-center">No record found</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="SNo">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Width="50px"
                                        Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Date" DataField="initdate" />
                            <asp:BoundField HeaderText="PhysicalName" DataField="PhysicalName" />
                            <asp:TemplateField HeaderText="File">
                                <ItemTemplate>
                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>'
                                        target="_blank">
                                        <%# Eval("SaleLink") %>
                                    </a>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
        $(function () {
            //Date picker
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
    <script type="text/javascript">
        function printGrid() {
            var divToPrint = document.getElementById('<%= GridView1.ClientID %>');
            var newWin = window.open('', '_blank', 'width=800,height=600');
            newWin.document.write('<html><head><title>Print Grid</title></head><body>');
            newWin.document.write(divToPrint.outerHTML);
            newWin.document.write('</body></html>');
            newWin.document.close();
            newWin.print();
        }
    </script>
</asp:Content>
