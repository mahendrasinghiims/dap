<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PhyInventoryTobaccoFrontOfficeReport.aspx.cs" Inherits="IMS.PhysInventory.PhyInventoryTobaccoFrontOfficeReport" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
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
                $('.txtFReturnQuantity').val(Ftotal.toFixed(3)););
        });
    </script>
    <script type = "text/javascript">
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


    <div class="content-wrapper">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Tobacco Front Physical Inventory Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Tobacco variance Report(<asp:Label ID="lblItemname" runat="server"></asp:Label>)                                                             
                            </h3>
                            <br />

                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site</span>
                                        <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                                    <asp:TextBox ID="txtDateFrom" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <asp:Label ID="Label1" runat="server" Text="To Date"></asp:Label>
                                    <asp:TextBox ID="txtToDate" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                </div>                                
                            </div><br />
                            <div class="col-md-12">
                                <div class="col-md-4"></div>
                                <div class="col-md-4">
                                    <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle"
                                        Text="Search" OnClick="btnSubmit_Click"></asp:Button>
                                </div>
                            </div>
                            <asp:GridView ID="gvFrontendTobaccoInventory" runat="server" AutoGenerateColumns="False" class="table table-bordered" ShowFooter="True" OnRowCommand="gvFrontendTobaccoInventory_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="TransactionDate" HeaderText="Transaction Date" />
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdfFrontOfficePhysicalInventoryID" runat="server" Value='<%# Eval("FrontOfficePhysicalInventoryID") %>'></asp:HiddenField>
                                            <asp:LinkButton ID="lnkStatus" runat="server" CommandName="Select" CommandArgument="<%#((GridViewRow)Container).RowIndex%>" Text='<%# Eval("SubCategory") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Last Day Physical Inventory(Pcs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTobaccoLastDayInventory" CssClass="lblTobaccoLastDayInventory" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFTobaccoLastDayInventory" runat="server" Text="0.00" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Add(pcs)Transfer B To F">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTransferredQuantity" CssClass="lblTransferredQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("TransferredQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFTransferredQuantity" runat="server" Text="0.00" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Count Sold">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSoldQuantity" CssClass="lblSoldQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("SoldQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFSoldQuantity" runat="server" Text="0.00" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Front Return Qty(pcs)">
                                        <ItemTemplate>
                                            <asp:Label ID="txtReturnQuantity" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtReturnQuantity" Text='<%# Eval("FrontReturnQuantity") %>' Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTReturnQty" runat="server" CssClass="txtFReturnQuantity" Text="" Style="text-align: right;" Enabled="false" Width="100px"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Back Return Qty(pcs)">
                                        <ItemTemplate>
                                            <asp:Label ID="txtbackReturnQuantity" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtReturnQuantity" Text='<%# Eval("BackReturnQuantity") %>' Width="100px"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblbackTReturnQty" runat="server" CssClass="txtFReturnQuantity" Text="" Style="text-align: right;" Enabled="false" Width="100px"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Balance Quantity(Pcs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBalanceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("BalanceQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFBalanceQuantity" runat="server" CssClass="txtFVolume" Text="" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Closing Count">
                                        <ItemTemplate>
                                            <asp:Label ID="txtVolume" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtVolume" Text='<%# Eval("VoucherQuantity") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFVolume" runat="server" CssClass="txtFVolume" Text="" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Difference Quantity(Pcs)">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTobaccoDifferenceQuantity" CssClass="lblTobaccoDifferenceQuantity" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("ItemDifferenceQuantityForDayBefore") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFTobaccoDifferenceQuantity" runat="server" CssClass="lblFTobaccoDifferenceQuantity" Text="0.00" Style="text-align: right;" Enabled="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                </Columns>
                            </asp:GridView>

                        </div>

                    </div>
                </div>

            </div>
        </section>
    </div>
    <div class="modal fade" id="myModal1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h4 class="modal-title">Conversation Status</h4>
                    <button type="button" class="close" data-dismiss="modal">×</button>

                    <asp:GridView ID="gvConversation" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                        class="table table-bordered" ShowHeader="true">
                        <Columns>
                            <asp:TemplateField HeaderText="SNo">
                                <ItemTemplate>
                                    <asp:Label ID="lblIconsno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Forwarded By" DataField="ForwardedBy" />
                            <asp:BoundField HeaderText="Forwarded To" DataField="ForwardedTo" />
                            <asp:BoundField HeaderText="Datetime" DataField="Datetime" />
                            <asp:BoundField HeaderText="Remarks" DataField="Remarks" />
                        </Columns>
                    </asp:GridView>

                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            $('#txtDateFrom').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });            
        })
    </script>
</asp:Content>


