<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ShortagClaimedList.aspx.cs" Inherits="IMS.EOD.ShortagClaimedList" EnableEventValidation="false" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Invoice Shortage List</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Invoice Shortage Claimed List</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <asp:GridView ID="grdShortageItem" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped" AllowPaging="True" OnPageIndexChanging="grdShortageItem_PageIndexChanging" OnRowDataBound="grdShortageItem_RowDataBound" OnRowCommand="grdShortageItem_RowCommand">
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
                                        <asp:BoundField HeaderText="Invoice Total Amount" DataField="InvoiceTotalAmount" />
                                        <asp:TemplateField HeaderText="Invoice Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvoiceDate" runat="server" Text='<%# Eval("InvoiceDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Item Name" DataField="Item" />
                                        <asp:BoundField HeaderText="Vendor Name" DataField="VendorName" />
                                        <asp:BoundField HeaderText="Ordered Qty" DataField="OrderedQty" />
                                        <asp:BoundField HeaderText="Recieved Qty" DataField="RecievedQty" />
                                        <%--<asp:BoundField HeaderText="Claim No" DataField="ClaimNo" />--%>
                                        <asp:TemplateField HeaderText="Claim No">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("InvoiceDetailTwoID")%>' CommandName="select" Text='<%#Eval("ClaimNo") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Claim Date" DataField="ClaimDate" />
                                        <asp:BoundField HeaderText="Claim Qty" DataField="ClaimQty" />
                                        <asp:BoundField HeaderText="Rate" DataField="Rate" />
                                        <asp:BoundField HeaderText="GST" DataField="GSt" />
                                        <asp:BoundField HeaderText="ClaimAmount" DataField="ClaimAmount" />
                                        <asp:BoundField HeaderText="group" DataField="ClaimGroup" />
                                    </Columns>
                                    <RowStyle ForeColor="White" />
                                    <PagerStyle HorizontalAlign = "Right" CssClass = "GridPager" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#txtClaimDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>

