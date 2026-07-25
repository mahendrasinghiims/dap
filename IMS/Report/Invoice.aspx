<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Invoice.aspx.cs" Inherits="IMS.Report.Invoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var GridId = "<%=GridView1.ClientID %>";
        var ScrollHeight = 700;
        window.onload = function () {
            var grid = document.getElementById(GridId);
            var gridWidth = grid.offsetWidth;
            var gridHeight = grid.offsetHeight;
            var headerCellWidths = new Array();
            for (var i = 0; i < grid.getElementsByTagName("TH").length; i++) {
                headerCellWidths[i] = grid.getElementsByTagName("TH")[i].offsetWidth;
            }
            grid.parentNode.appendChild(document.createElement("div"));
            var parentDiv = grid.parentNode;

            var table = document.createElement("table");
            for (i = 0; i < grid.attributes.length; i++) {
                if (grid.attributes[i].specified && grid.attributes[i].name != "id") {
                    table.setAttribute(grid.attributes[i].name, grid.attributes[i].value);
                }
            }
            table.style.cssText = grid.style.cssText;
            table.style.width = gridWidth + "px";
            table.appendChild(document.createElement("tbody"));
            table.getElementsByTagName("tbody")[0].appendChild(grid.getElementsByTagName("TR")[0]);
            var cells = table.getElementsByTagName("TH");

            var gridRow = grid.getElementsByTagName("TR")[0];
            for (var i = 0; i < cells.length; i++) {
                var width;
                if (headerCellWidths[i] > gridRow.getElementsByTagName("TD")[i].offsetWidth) {
                    width = headerCellWidths[i];
                }
                else {
                    width = gridRow.getElementsByTagName("TD")[i].offsetWidth;
                }
                cells[i].style.width = parseInt(width - 3) + "px";
                gridRow.getElementsByTagName("TD")[i].style.width = parseInt(width - 3) + "px";
            }
            parentDiv.removeChild(grid);

            var dummyHeader = document.createElement("div");
            dummyHeader.appendChild(table);
            parentDiv.appendChild(dummyHeader);
            var scrollableDiv = document.createElement("div");
            if (parseInt(gridHeight) > ScrollHeight) {
                gridWidth = parseInt(gridWidth) + 17;
            }
            scrollableDiv.style.cssText = "overflow:auto;height:" + ScrollHeight + "px;width:" + gridWidth + "px";
            scrollableDiv.appendChild(grid);
            parentDiv.appendChild(scrollableDiv);
        }
    </script>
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
                            <div class="col-md-8">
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
                    <asp:GridView ID="GridView1" Width="1200px" Height="10px" ShowHeader="true" ShowFooter="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                        <EmptyDataTemplate>
                            <div class="text-center">No record found</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="SNo">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Width="50px" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mode Of Payment">
                                <ItemTemplate>
                                    <asp:Label ID="lblMOP" runat="server" Width="150px" Text='<%# Eval("ModeOfPaymentName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="File">
                                <ItemTemplate>
                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank"><%# Eval("InvoiceFileName") %></a>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Invoice No" DataField="InvoiceNo" />
                            <asp:BoundField HeaderText="Invoice Date" DataField="InvoiceDate" />
                            <asp:BoundField HeaderText="Receipt No" DataField="ReceiptNo" />
                            <asp:BoundField HeaderText="Receipt Date" DataField="ReceiptDate" />
                            <asp:BoundField HeaderText="Vendor Name" DataField="VendorId" />
                            <asp:TemplateField HeaderText="Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvInvAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvInvAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GST Amount">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvGSTAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceGSTAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvGSTAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Amount" HeaderStyle-Width="120px">
                                <ItemTemplate>
                                    <asp:Label ID="lblgvTotAmt" runat="server" CssClass="report-diff" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblgvTotAmtF" runat="server" CssClass="report-diff" Text=""></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="GST Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblGstPaidStatus" runat="server" Text='<%# Eval("GstPaidStatus") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                    </asp:GridView>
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
