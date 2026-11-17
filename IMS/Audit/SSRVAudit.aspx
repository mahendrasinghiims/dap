<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SSRVAudit.aspx.cs" Inherits="IMS.Audit.SSRVAudit" %>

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
                        <asp:Panel ID="pCS" runat="server" EnableViewState="false" class="form-control" Style="height: 1060px;">
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Cash Payout</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS3" runat="server" class="form-control" Style="height: 330px; overflow: auto;">
                                        <asp:GridView ID="gvCS3" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" Width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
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
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <a href='../Audit/CRPAudit.aspx?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>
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
                                    <span><b>Bank Drops Amount</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS2" runat="server" class="form-control" Style="height: 259px; width:100%; overflow: auto;">
                                        <asp:GridView ID="gvCS2" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm2" runat="server" Text='<%# Eval("TransactionDocDate") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName2" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <a href='../Audit/CRPAudit.aspx?vid=<%# Eval("TransID") %>&Date=<%# Eval("TransactionDocDate") %>&SiteId=<%# Eval("SiteId") %>'>
                                                            <asp:Label ID="lblDocFile2" runat="server" Text='<%# Eval("Status") %>' Style="padding-left: 5px; height: 20px;"></asp:Label></a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                                <br />
                                <br />
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Misc Document</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlMiscDocument" runat="server" class="form-control" Style="height: 200px; width:100%; overflow: auto;">
                                        <asp:GridView ID="gvMiscDocument" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <a href='<%#Eval("Url") %>?vid=0&Date=<%# Eval("TransactionDocDate") %>&Siteid=<%# Eval("Siteid") %>'>View Document</a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

                                    </asp:Panel>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Physical Inventory</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlPysicalInventory" runat="server" class="form-control" Style="height: 550px; width:100%; overflow: auto;">
                                        <asp:GridView ID="gvPhysicalInventory" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="90"> 
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Item Category" DataField="ItemCategoryName" ItemStyle-Width="100" />
                                                <asp:BoundField HeaderText="Stock Name" DataField="StockPointName" HeaderStyle-Width="100" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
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
                                    <span><b>Invoices</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlInvoiceList" runat="server" class="form-control" Style="height: 10px;width:100%; overflow: auto;">
                                        <asp:GridView ID="gvInvoiceList" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="200">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("ReceiptDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="InvoiceNo" DataField="InvoiceNo" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Invoice Amount" DataField="InvoiceTotalAmount" />
                                                <asp:BoundField HeaderText="Vendor Name" DataField="VendorName" />
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <a href='../Audit/AuditInvoice.aspx?vid=<%# Eval("InvoiceID") %>&Date=<%# Eval("ReceiptDate") %>&Siteid=<%# Eval("Siteid") %>'>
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
                                    <span><b>Other Inventory</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pnlOtherInventory" runat="server" class="form-control" Style="height: 10px;width:100%; overflow: auto;">
                                        <asp:GridView ID="gvOtherInventory" runat="server" AutoGenerateColumns="false" CssClass="table-bordered" width="100%" EmptyDataText="No records for this date range." ShowHeaderWhenEmpty="true">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("TransactionDocDate") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Site Name" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSiteName3" runat="server" Text='<%# Eval("SiteName") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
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


