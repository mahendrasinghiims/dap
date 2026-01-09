<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="Physinventory_Tobacco_FontOffice.aspx.cs" Inherits="IMS.PhysInventory.Physinventory_Tobacco_FontOffice" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <style>
        .table-responsive {
            overflow-x: auto;
            -webkit-overflow-scrolling: touch;
        }

        .gridview-table {
            font-size: 1.5rem;
            width: 100%;
            border-collapse: collapse;
        }

            .gridview-table th, .gridview-table td {
                padding: 0.5rem;
                white-space: nowrap;
                vertical-align: middle;
                text-align: right;
                border: 1px solid #dee2e6;
            }

            .gridview-table th {
                background-color: #f8f9fa;
                position: sticky;
                top: 0;
                z-index: 10;
                font-weight: 600;
            }

                .gridview-table td:first-child, .gridview-table td:nth-child(2),
                .gridview-table th:first-child, .gridview-table th:nth-child(2) {
                    text-align: left; /* Align SNo and Item left */
                }

            .gridview-table .form-control {
                font-size: 1.5rem;
                height: calc(1.5em + 0.75rem);
                padding: 0.25rem;
                width: 100%;
                max-width: 100px;
                box-sizing: border-box;
            }
            /* Ensure headers align with zoom */
            .gridview-table th, .gridview-table td {
                min-width: 80px; /* Minimum width for alignment */
                box-sizing: border-box;
            }
        /* Hide non-essential columns on smaller screens */
        @media (max-width: 992px) {
            .gridview-table th:nth-child(3), .gridview-table td:nth-child(3), /* Last Day Physical Inventory */
            .gridview-table th:nth-child(4), .gridview-table td:nth-child(4), /* Stock Transferred */
            .gridview-table th:nth-child(6), .gridview-table td:nth-child(6) /* Return Quantity */ {
                display: none;
            }

            .gridview-table .form-control {
                max-width: 80px;
            }
        }

        @media (max-width: 768px) {
            .gridview-table {
                font-size: 0.8rem;
            }

                .gridview-table th, .gridview-table td {
                    padding: 0.4rem;
                    min-width: 60px;
                }

                .gridview-table .form-control {
                    font-size: 0.8rem;
                    max-width: 70px;
                }
        }

        @media (max-width: 576px) {
            .gridview-table {
                font-size: 0.75rem;
            }

                .gridview-table th, .gridview-table td {
                    padding: 0.3rem;
                    min-width: 50px;
                }

                .gridview-table .form-control {
                    font-size: 0.75rem;
                    max-width: 60px;
                }

                .gridview-table th:nth-child(5), .gridview-table td:nth-child(5) /* Sold Quantity */ {
                    display: none;
                }
        }
        /* Accessibility */
        .gridview-table th:focus, .gridview-table td:focus {
            outline: 2px solid #007bff;
            outline-offset: 2px;
        }
        /* Handle zoom scaling */
        @media (min-resolution: 2dppx) {
            .gridview-table th, .gridview-table td {
                padding: calc(0.5rem * 0.8);
            }

            .gridview-table .form-control {
                font-size: calc(0.9rem * 0.9);
            }
        }
        /* Footer textbox styles */
        .gridview-table tr:last-child .form-control {
            background-color: #f8f9fa;
            font-weight: bold;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            CalculateDiff();
            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00; var physicalQty = 0.00; var differenceQty = 0.00;
                var FtotalDifferenceQty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(6)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));

                $('#lblTobaccoDifferenceQuantity').val(differenceQty.toFixed(3));
                $(currow.find('td:eq(8) span').html(differenceQty));
                $('.lblTobaccoDifferenceQuantity').each(function (index, element) {
                    FtotalDifferenceQty = Number(element.innerHTML) + FtotalDifferenceQty;
                });
                $('.lblFTobaccoDifferenceQuantity').val(FtotalDifferenceQty.toFixed(2));
            });
            $('.txtReturnQuantity').on('change', function (evt) {
                debugger;
                var Ftotal = 0.00;
                $('.txtReturnQuantity').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3));
            });
        });
        function CalculateDiff() {
            var Ftotal = 0; var totalReturn = 0;
            var sumOfColumn12 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0;
            var $table = $("#<%= gvFrontendTobaccoInventory.ClientID %>");
            $table.find('tbody tr').each(function () {
                var value = parseFloat($(this).find('td:eq(2)').text());
                if (!isNaN(value)) {
                    sumOfColumn2 += value;
                }
                var value = parseFloat($(this).find('td:eq(3)').text());
                if (!isNaN(value)) {
                    sumOfColumn3 += value;
                }
                var value = parseFloat($(this).find('td:eq(4)').text());
                if (!isNaN(value)) {
                    sumOfColumn4 += value;
                }
                var value = parseFloat($(this).find('td:eq(6)').text());
                if (!isNaN(value)) {
                    sumOfColumn6 += value;
                }
            });
            //$('.lblTobaccoLastDayInventory').val(sumOfColumn2.toFixed(3));
            //$('.lblTransferredQuantity').val(sumOfColumn3.toFixed(3));
            //$('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
            $('.lblBalanceQuantity').val(sumOfColumn6.toFixed(3));

            var FtotalDifferenceQty = 0; var Ftotal = 0; var totalReturn = 0;
            $('.lblTobaccoDifferenceQuantity').each(function (index, element) {
                FtotalDifferenceQty = Number(element.innerHTML) + FtotalDifferenceQty;
            });
            $('.lblFTobaccoDifferenceQuantity').val(FtotalDifferenceQty.toFixed(2));

            $('.txtVolume').each(function () {
                Ftotal = Number($(this).val()) + Ftotal;
            });
            $('.txtFVolume').val(Ftotal.toFixed(3));

            $('.txtReturnQuantity').each(function () {
                totalReturn = Number($(this).val()) + totalReturn;
            });
            $('.txtFReturnQuantity').val(totalReturn.toFixed(3));


        }
    </script>
    <script type="text/javascript">
        var GridId = "<%=gvFrontendTobaccoInventory.ClientID %>";
        var ScrollHeight = 300;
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
    <script type="text/javascript">
        function highlightRow(element) {
            // Get the parent row of the textbox
            var row = element.closest('tr');
            // Check if the value is not empty
            if (element.value.trim() !== "") {
                // Change the background color of the row
                row.style.backgroundColor = "#ffcccc"; // Light red
            } else {
                // Reset the background color if empty
                row.style.backgroundColor = "";
            }
        }
        function highlightRowReturn(element) {
            // Get the parent row of the textbox
            var row = element.closest('tr');
            // Check if the value is not empty
            if (element.value.trim() !== "") {
                // Change the background color of the row
                row.style.backgroundColor = "#8bc992"; // Light red
            } else {
                // Reset the background color if empty
                row.style.backgroundColor = "";
            }
        }
</script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>


    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Tobacco Front Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Tobacco Front Physical Inventory</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </asp:Panel>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">

                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:Label ID="lblDocNo" runat="server" Text="Physical Inventory Doc Id : "></asp:Label>
                                    <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>

                                        <div class="input-group date">
                                            <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                            <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" ReadOnly="true" runat="server" class="form-control pull-right" AutoPostBack="True"
                                                ClientIDMode="Static">
                                            </asp:TextBox>

                                            <asp:HiddenField ID="pk_PhysicalInventoryDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <br />
                            <div class="clearfix">&nbsp; </div>

                             <div class="table-responsive" role="grid" aria-label="Tobacco Physical Inventory Grid">
                                <asp:GridView ID="gvFrontendTobaccoInventory" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered gridview-table table-hover" OnRowCommand="gvStockTransferredItemDetails_RowCommand" ShowFooter="true">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo" AccessibleHeaderText="Serial Number">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdfItemSubCategoryId" runat="server" Value='<%# Eval("SubCategoryId") %>'></asp:HiddenField>
                                                <asp:LinkButton ID="lnkStatus" runat="server" CommandName="Select" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("SubCategory") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblFT1" runat="server" Text="Running variance"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day Physical Inventory (Pcs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoLastDayInventory" CssClass="lblTobaccoLastDayInventory" runat="server" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFTobaccoLastDayInventory" runat="server" CssClass="lblTobaccoLastDayInventory form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Stock Transferred (Pcs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTransferredQuantity" CssClass="lblTransferredQuantity" runat="server" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFTransferredQuantity" runat="server" CssClass="lblTransferredQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sold Quantity (Pcs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Text='<%# Eval("SoldQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFSoldQuantity" runat="server" CssClass="lblSoldQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Return Quantity (Pcs)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" CssClass="txtReturnQuantity form-control" Text='<%# Eval("ReturnQuantity") %>' type="number" step="0.001" aria-label="Return Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance Quantity (Pcs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFBalanceQuantity" runat="server" CssClass="lblBalanceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical Quantity (Pcs)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" CssClass="txtVolume form-control" Text='<%# Eval("VoucherQuantity") %>' type="number" step="0.001" aria-label="Physical Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference Quantity (Pcs)">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoDifferenceQuantity" CssClass="lblTobaccoDifferenceQuantity" runat="server" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFTobaccoDifferenceQuantity" runat="server" CssClass="lblFTobaccoDifferenceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day Difference Quantity (Pcs)" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoDifferenceQuantityForFirstDat" CssClass="lblTobaccoDifferenceQuantityForFirstDat" runat="server" Text='<%# Eval("Difference1") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="The Day Before Difference Quantity (Pcs)" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTobaccoDifferenceQuantityTheDayBefore" CssClass="lblTobaccoDifferenceQuantityTheDayBefore" runat="server" Text='<%# Eval("Difference2") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                            <div class="col-md-12">
                                <div class="col-md-6">

                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <br />
                                    <div class="box-body table-responsive no-padding" style="float: right; width: 80%; border-top: solid; border-top-width: 1px">
                                        <asp:GridView ID="gvStockTransferredItemDetails" runat="server" AutoGenerateColumns="false" OnRowDataBound="OnRowDataBound"
                                            class="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label3" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Addition">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("ItemName") %>'></asp:Label>
                                                        </a>                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTransferredQty" runat="server" Text='<%# Eval("ItemQuantity") %>'></asp:Label>
                                                        </a>                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PackSize">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPackSize" runat="server" Text='<%# Eval("PackSize") %>'></asp:Label>
                                                        </a>                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Eval("Total") %>'></asp:Label>
                                                        </a>                                       
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save" OnClick="btnSubmit_Click" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                Text="Update" OnClick="btnSubmit_Click" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" Style="display: none; width: 200px;"></asp:Button>
                            &nbsp;&nbsp;
                       
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                Text="Return" Style="display: none; width: 200px;"></asp:Button>
                            &nbsp;&nbsp;
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>
                </div>

            </div>
        </section>
    </div>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDate').txtDate({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>

