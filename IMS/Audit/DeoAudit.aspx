<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="DeoAudit.aspx.cs" Inherits="IMS.Audit.DeoAudit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">CRP Audit</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12" style="margin-bottom: 12px;">
                            <div class="col-md-3">
                                <asp:Label ID="lblDateFrom" runat="server" Text="Date From"></asp:Label>
                                <asp:TextBox ID="txtDateFrom" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off" placeholder="dd-MMM-yyyy"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblDateTo" runat="server" Text="Date To"></asp:Label>
                                <asp:TextBox ID="txtToDate" Width="200px" runat="server" ClientIDMode="Static" autocomplete="off" placeholder="dd-MMM-yyyy"></asp:TextBox>
                            </div>
                            <div class="col-md-4" style="padding-top: 18px;">
                                <asp:Button ID="btnApply" runat="server" CssClass="btn btn-primary" Text="Apply" CausesValidation="false" OnClick="btnApply_Click" />
                                <asp:Button ID="btnReset" runat="server" CssClass="btn btn-default" Text="Reset" CausesValidation="false" OnClick="btnReset_Click" Style="margin-left: 8px;" />
                            </div>
                            <div class="col-md-12">
                                <asp:Label ID="lblFilterMsg" runat="server" Font-Bold="true"></asp:Label>
                            </div>
                        </div>
                        <div class="clearfix"></div>
                        <asp:Panel ID="pCS" runat="server" EnableViewState="false" class="form-control" Style="height: 1400px;">
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>DEO Sales Audit</b>&nbsp;&nbsp;</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS3" runat="server" class="form-control" Style="height: 330px; overflow: auto;">
                                        <asp:GridView ID="gvCS3" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Other Sales Audit</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS2" runat="server" class="form-control" Style="height: 259px; overflow: auto;">
                                        <asp:GridView ID="gvOtherSales" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />

                            </div>

                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>DEO Tender Audit</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlPysicalInventory" runat="server" class="form-control" Style="height: 330px; overflow: auto">
                                        <asp:GridView ID="gvTender" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>DEO Settlement Advice Audit</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlOtherInventory" runat="server" class="form-control" Style="height: 259px; overflow: auto;">
                                        <asp:GridView ID="gvsattlement" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Invoice</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlInvoice" runat="server" class="form-control" Style="height: 259px; overflow: auto">
                                        <asp:GridView ID="gvInvoice" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="InvoiceNo" DataField="InvoiceNo" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Amount" DataField="InvoiceTotalAmount" />
                                                <asp:TemplateField HeaderText="Vendor Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("VendorName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Fuel Invoice</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlFuelInvoice" runat="server" class="form-control" Style="height: 259px; overflow: auto">
                                        <asp:GridView ID="gvFuelInvoice" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Amount" DataField="InvoiceTotalAmount" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <%-----------Return/Credit Invoice-----------%>
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Credit Invoice</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="Panel1" runat="server" class="form-control" Style="height: 259px; overflow: auto">
                                        <asp:GridView ID="gvReturnInvoice" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Paid Claim Amount" DataField="PaidClaimAmount" />
                                               <%-- <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:GridView ID="gvOtherCreditinvoice" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Invoice Total Amount" DataField="InvoiceTotalAmount" />
                                               <%-- <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemCategoryName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Return Invoice</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="Panel2" runat="server" class="form-control" Style="height: 259px; overflow: auto">
                                        <asp:GridView ID="gvCreditInvoice" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true" width="100%">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Invoice Amount" DataField="InvoiceAmount" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Item Name" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblItem" runat="server" Text='<%# Eval("ItemDescript") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="150">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>'>
                                                            <asp:Label ID="lblDocFile3" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                        </a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                            </div>
                        </asp:Panel>
                        <div class="col-md-12">
                            <br />
                        </div>
                        <br />
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>


