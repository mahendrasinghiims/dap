<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="LottoBack_OffPhysicalInventory.aspx.cs" Inherits="IMS.PhysInventory.LottoBack_OffPhysicalInventory" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
            .gridview-table th:nth-child(4), .gridview-table td:nth-child(4), /* Activated Lottery Quantity */
            .gridview-table th:nth-child(6), .gridview-table td:nth-child(6), /* Received Quantity */
            .gridview-table th:nth-child(7), .gridview-table td:nth-child(7) /* Return Quantity */ {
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

                .gridview-table th:nth-child(3), .gridview-table td:nth-child(3) /* Last Day Physical Inventory */ {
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script>
        $(document).ready(function () {
            CalculateDiff();
            $('.txtVolume').on('change', function (evt) {
                debugger;
                var balanceQty = 0.00;
                var Ftotal = 0.00; var physicalQty = 0.00; var differenceQty = 0.00;
                var fDiff = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                var currow = $(this).closest('tr');
                balanceQty = Number(currow.find('td:eq(7)').text());
                physicalQty = Number($(this).val());
                differenceQty = physicalQty - balanceQty;
                $('.txtFVolume').val(Ftotal.toFixed(3));
                $('#lblDifferenceQuantity').val(differenceQty.toFixed(3));
                $(currow.find('td:eq(9)').html(differenceQty));

                var sumOfColumn8 = 0;
                $('table tr').each(function () {
                    var value = parseFloat($(this).find('td:eq(9)').text());
                    if (!isNaN(value)) {
                        sumOfColumn8 += value;
                    }
                });
                $('.lblFDifferenceQuantity').val(sumOfColumn8.toFixed(3));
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

            // Align headers on load and zoom
            function alignGridHeaders() {
                var $table = $('.gridview-table');
                var $headers = $table.find('th');
                var $firstRowCells = $table.find('tbody tr:first td');
                $headers.each(function (index) {
                    var headerWidth = $(this).outerWidth();
                    var cellWidth = $firstRowCells.eq(index).outerWidth();
                    var maxWidth = Math.max(headerWidth, cellWidth);
                    $(this).css('width', maxWidth + 'px');
                    $firstRowCells.eq(index).css('width', maxWidth + 'px');
                });
            }

            alignGridHeaders();
            $(window).on('resize', alignGridHeaders);
            // Detect zoom changes via device pixel ratio
            window.addEventListener('resize', function () {
                if (window.devicePixelRatio !== window.initialPixelRatio) {
                    alignGridHeaders();
                    window.initialPixelRatio = window.devicePixelRatio;
                }
            });
        });
        function CalculateDiff() {
            var sumOfColumn8 = 0, sumOfColumn2 = 0, sumOfColumn3 = 0, sumOfColumn4 = 0, sumOfColumn6 = 0, sumOfColumn7 = 0; var Ftotal = 0; var totalReturn = 0;
            var $table = $("#<%= gvFuel.ClientID %>");
            $table.find('tbody tr').each(function () {
                var value = parseFloat($(this).find('td:eq(9)').text());
                if (!isNaN(value)) {
                    sumOfColumn8 += value;
                }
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
                var value = parseFloat($(this).find('td:eq(7)').text());
                if (!isNaN(value)) {
                    sumOfColumn7 += value;
                }
            });
            $('.lblFDifferenceQuantity').val(sumOfColumn8.toFixed(3));
            $('.lblLastDayInventory').val(sumOfColumn2.toFixed(3));
            $('.lblActivatedLotteryInventory').val(sumOfColumn3.toFixed(3));
            $('.lblSoldQuantity').val(sumOfColumn4.toFixed(3));
            $('.lblBalanceQuantity').val(sumOfColumn7.toFixed(3));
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
        function highlightRow(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.style.backgroundColor = "#ffcccc";
            } else {
                row.style.backgroundColor = "";
            }
        }
        function highlightRowReturn(element) {
            var row = element.closest('tr');
            if (element.value.trim() !== "") {
                row.style.backgroundColor = "#8bc992";
            } else {
                row.style.backgroundColor = "";
            }
        }
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Lotto Backend Physical Inventory</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Backend Physical Inventory</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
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
                                            <asp:TextBox ID="txtDate" runat="server" class="form-control"
                                                AutoCompleteType="Disabled" autocomplete="off" ClientIDMode="Static" aria-describedby="dateHelp"></asp:TextBox>
                                            <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <hr />
                            <div class="clearfix"></div>
                            <div class="table-responsive" role="grid" aria-label="Physical Inventory Grid">
                                <asp:GridView ID="gvFuel" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered gridview-table table-hover" ShowFooter="true" OnRowCommand="gvFuel_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo" AccessibleHeaderText="Serial Number">
                                            <ItemTemplate>
                                                <asp:Label ID="Label1" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                                <asp:Label ID="lblFuelGrade" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblFT" runat="server" Text="Running variance"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Last Day Physical Inventory">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastDayInventory" CssClass="lblLastDayInventory" runat="server" Text='<%# Eval("ItemPhysicalQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFLastDayInventory" runat="server" CssClass="lblLastDayInventory form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Activated Lottery Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblActivatedLotteryInventory" runat="server" Text='<%# Eval("ActivatedLotteryQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFActivatedLotteryInventory" runat="server" CssClass="lblActivatedLotteryInventory form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Addition(Purchased Qty)" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPurchasedQuantity" CssClass="lblPurchasedQuantity" runat="server" Text='<%# Eval("PurchasedQuantity") %>' Visible="false"></asp:Label>
                                                <asp:LinkButton ID="lnkInvoice" runat="server" CommandName="Invoice" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("PurchasedQuantity") %>' CssClass="btn btn-link btn-sm"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFPurchasedQuantity" runat="server" CssClass="lblPurchasedQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Transferred Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFSoldQuantity" runat="server" CssClass="lblSoldQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Received Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReceivedQuantity" CssClass="lblReceivedQuantity" runat="server" Text='<%# Eval("ReceivedStock") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFReceivedQuantity" runat="server" CssClass="lblReceivedQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Return Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReturnQuantity" runat="server" oninput="highlightRowReturn(this)" CssClass="txtReturnQuantity form-control" Text='<%# Eval("ReturnQuantity") %>' type="number" step="0.001" aria-label="Return Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Balance Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBalanceQuantity" runat="server" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFBalanceQuantity" runat="server" CssClass="lblBalanceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVolume" runat="server" oninput="highlightRow(this)" CssClass="txtVolume form-control" Text='<%# Eval("VoucherQuantity") %>' type="number" step="0.001" aria-label="Quantity"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Difference Quantity">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDifferenceQuantity" CssClass="lblDifferenceQuantity" runat="server" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblFTotalDiff" runat="server" CssClass="lblFDifferenceQuantity form-control" Text="0.00" Enabled="false" aria-readonly="true"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOMId" runat="server" Text='<%# Eval("UOMId") %>'></asp:Label>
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
                            </div>
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" OnClick="btnSubmit_Click"
                                Text="Save" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                Text="Update" Style="display: none; width: 200px;" OnClick="btnSubmit_Click"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" Style="display: none; width: 200px;"></asp:Button>
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                Text="Return" Style="display: none; width: 200px;"></asp:Button>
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


