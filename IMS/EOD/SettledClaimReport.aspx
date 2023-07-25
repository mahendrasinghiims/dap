<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SettledClaimReport.aspx.cs" Inherits="IMS.EOD.SettledClaimReport" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Shortag Claimed Settlement List</h3>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">From date</span>
                                        <asp:TextBox ID="txtFromDate" runat="server" class="form-control pull-right" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">To Date</span>
                                        <asp:TextBox ID="txtTodate" runat="server" class="form-control pull-right" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <asp:Button ID="btnInvAttach" runat="server" Text="Search" class="btn btn-info" OnClick="btnInvAttach_Click" />
                                </div>
                            </div>
                            <div class="row"></div>
                            <br />
                            <div class="col-md-12">
                                <asp:GridView ID="gvReturnInventory" Height="100%" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" AllowPaging="True" OnPageIndexChanging="gvReturnInventory_PageIndexChanging" PageSize="20">
                                    <EmptyDataTemplate>
                                        <div class="text-center">No record found</div>
                                    </EmptyDataTemplate>
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Receipt Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReceiptDate" runat="server" Text='<%# Eval("StrReceiptDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvoiceNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%# Eval("InvoiceDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Shortage Amount" DataField="ShortageAmount" />
                                        <asp:BoundField HeaderText="Item Name" DataField="Item" />
                                        <asp:BoundField HeaderText="Ordered Qty" DataField="OrderedQuantity" />
                                        <asp:BoundField HeaderText="Recieved Qty" DataField="RecievedQty" />
                                        <asp:BoundField HeaderText="Claim Qty" DataField="ClaimQty" />
                                        <asp:BoundField HeaderText="Claim No" DataField="ClaimNo" />
                                        <asp:BoundField HeaderText="Claim Date" DataField="ClaimDate" />
                                        <asp:BoundField HeaderText="Paid Claim Amount" DataField="PaidClaimAmount" />
                                        <asp:BoundField HeaderText="Claim InvoiceNo" DataField="ClaimInvoiceNo" />
                                        <asp:BoundField HeaderText="Claim InvoiceDate" DataField="ClaimInvoiceDate" />
                                        <asp:BoundField HeaderText="Status" DataField="Status" />
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <asp:Label ID="lblSalePhyName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label></a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <FooterStyle BackColor="White" ForeColor="#000066" />
                                    <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                    <PagerStyle HorizontalAlign = "Right" CssClass = "GridPager" />
                                    <RowStyle ForeColor="#000066" />
                                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                    <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                    <SortedDescendingHeaderStyle BackColor="#00547E" />
                                </asp:GridView>
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtFromDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtTodate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
