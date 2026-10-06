<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Auditinvoice.aspx.cs" Inherits="IMS.Audit.Auditinvoice" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="#" id="link" runat="server">Audit Invoice</a>
            </h1>
            <ol class="breadcrumb">
                <ol class="breadcrumb">
                    <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
                </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Invoice</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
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
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;Receipt No</span>
                                    <asp:TextBox ID="txtReceiptNo" runat="server" class="form-control"></asp:TextBox>

                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group date">
                                    <span class="input-group-addon">Receipt Date</span>
                                    <asp:TextBox ID="txtReceiptDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" AutoPostBack="True"></asp:TextBox>

                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;Invoice No</span>
                                    <asp:TextBox ID="txtInvNo" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group date">
                                    <span class="input-group-addon">&nbsp;Invoice Date</span>
                                    <asp:TextBox ID="txtInvDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">Delivery Document No</span>
                                    <asp:TextBox ID="txtDlvDocNo" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group date">
                                    <span class="input-group-addon">Delivery Date</span>
                                    <asp:TextBox ID="txtDlvDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Vendor</span>
                                    <asp:DropDownList ID="ddlVendor" runat="server" AutoPostBack="True" class="form-control"
                                        OnSelectedIndexChanged="ddlVendor_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Invoices</span>
                                    <asp:DropDownList ID="ddlInvoices" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlInvoices_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-12">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Address</span>
                                    <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Invoice Amount</span>
                                    <asp:TextBox ID="txtInvAmt" runat="server" class="form-control"
                                        Style="text-align: right;" AutoPostBack="true"
                                        OnTextChanged="txtInvAmt_TextChanged" Enabled="false"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteInvAmt" runat="server" TargetControlID="txtInvAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Invoice GST Amount</span>
                                    <asp:TextBox ID="txtInvGSTAmt" runat="server" class="form-control"
                                        Style="text-align: right;" AutoPostBack="true"
                                        OnTextChanged="txtInvGSTAmt_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteGstAmt" runat="server" TargetControlID="txtInvGSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Invoice PST/LST Amount</span>
                                    <asp:TextBox ID="txtInvPSTAmt" runat="server" class="form-control"
                                        Style="text-align: right;" AutoPostBack="true"
                                        OnTextChanged="txtInvPSTAmt_TextChanged"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftePstAmt" runat="server" TargetControlID="txtInvPSTAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="input-group">
                                    <span class="input-group-addon">Total Invoice Amount</span>
                                    <asp:TextBox ID="txtTotalInvAmount" runat="server" AutoPostBack="true"
                                        OnTextChanged="txtTotalInvAmount_TextChanged" class="form-control" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteToTInvAmt" runat="server" TargetControlID="txtTotalInvAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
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
                            <asp:Panel ID="pnlCashPaid" runat="server">

                                <div class="col-md-5">
                                    <div class="input-group">
                                        <span class="input-group-addon">From Drawer</span>
                                        <asp:TextBox ID="txtDrawerAmount" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftDrawerAmount" runat="server" TargetControlID="txtDrawerAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                    </div>
                                </div>

                                <div class="col-md-5">
                                    <div class="input-group">
                                        <span class="input-group-addon">From Safe</span>
                                        <asp:TextBox ID="txtSafeAmount" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftSafeAmount" runat="server" TargetControlID="txtSafeAmount" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;Checked By</span>
                                    <asp:DropDownList ID="ddlCheckedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>

                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="input-group date">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Verified By</span>
                                    <asp:DropDownList ID="ddlVerifiedBy" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>

                                </div>
                            </div>

                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">Item Category</span>
                                    <asp:DropDownList ID="ddlItemCat" runat="server" AutoPostBack="True"
                                        class="form-control" OnSelectedIndexChanged="ddlItemCat_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>

                            </div>
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">Sub Category</span>
                                    <asp:DropDownList ID="ddlSubCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubCategory_SelectedIndexChanged"
                                        class="form-control">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="clearfix"></div>
                            <br />
                            <div class="col-md-12" id="Div1" runat="server">
                                <asp:Panel ID="Panel1" runat="server" class="form-control" Style="height: 210px; overflow-x: scroll;">
                                    <table cssclass="table table-bordered">

                                        <tr>
                                            <td style="width: 250px;"><span>Item</span></td>
                                            <td style="width: 220px;"><span>UOM</span></td>
                                            <td style="width: 220px;"><span></span></td>
                                            <td style="width: 100px;"><span>Ordered Qty</span></td>
                                            <td style="width: 100px;"><span>Recieved Qty</span></td>
                                            <td style="width: 100px;"><span>Rate</span></td>
                                            <td style="width: 100px;"><span>Amount</span></td>
                                            <td style="width: 100px;"><span>GST</span></td>
                                            <td style="width: 100px;"><span>Total Amount</span></td>
                                            <td style="width: 100px;"><span></span></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddInventoryItemList" runat="server" CssClass="select2 form-control custom-select" AutoPostBack="true"
                                                    OnSelectedIndexChanged="ddInventoryItemList_SelectedIndexChanged">
                                                </asp:DropDownList></td>
                                            <td>
                                                <asp:DropDownList ID="ddlUOM" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUOM_SelectedIndexChanged" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryUOM" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:Label ID="lblCompound" Visible="false" runat="server"></asp:Label>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txtOrderedQuantity" runat="server" CssClass="form-control"
                                                    Style="text-align: right;"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteOrderedQuantity" runat="server" TargetControlID="txtOrderedQuantity" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryIemQuantity" runat="server" CssClass="form-control"
                                                    Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtInventoryIemQuantity_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte11" runat="server" TargetControlID="txtInventoryIemQuantity" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryItemRate" runat="server" CssClass="form-control" Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtInventoryItemRate_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte22" runat="server" TargetControlID="txtInventoryItemRate" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryItemAmount" runat="server" CssClass="form-control" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fte33" runat="server" TargetControlID="txtInventoryItemAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryItemGST" runat="server" CssClass="form-control"
                                                    Style="text-align: right;" AutoPostBack="True"
                                                    OnTextChanged="txtInventoryItemGST_TextChanged"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtInventoryItemGST" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtInventoryTotalAmount" runat="server" CssClass="form-control" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" TargetControlID="txtInventoryTotalAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </td>

                                            <td>
                                                <asp:Button ID="btnAddInventoryItem" runat="server" Text="Add" CssClass="btn btn-primary"
                                                    OnClick="btnAddInventoryItem_Click"></asp:Button></td>

                                        </tr>
                                    </table>
                                    <br />
                                    <asp:GridView ID="gvInventoryItems" runat="server" AutoGenerateColumns="false" OnRowCommand="gvInventoryItems_RowCommand" ShowFooter="true">
                                        <Columns>
                                            <asp:BoundField DataField="ItemCategoryName" HeaderText="Item Category" ItemStyle-Width="200" />
                                            <asp:BoundField DataField="ItemName" HeaderText="Item" ItemStyle-Width="200" />
                                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-Width="150" />
                                            <%--<asp:BoundField DataField="UOMName" HeaderText="UOM" ItemStyle-Width="120"  />--%>
                                            <asp:TemplateField HeaderText="UOM Value" ItemStyle-Width="250">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInventoryCompound" Text='<%# Eval("UOMValue") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Ordered Qunatity" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOrderdQty" runat="server" Text='<%# Eval("OrderedQunatity") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalOrderdQty" runat="server" CssClass="lblFValueSold" Text="0.00" Style="background-color: aqua;"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Recieved Quantity" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRecievedQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalRecievedQuantity" runat="server" CssClass="lblFValueSold" Text="0.00" Style="background-color: aqua;"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Rate" HeaderText="Rate" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Amount" HeaderText="Amount" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="GST" HeaderText="GST" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Right" />
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Button ID="btnDelete" runat="server" Text="X" class="btn-danger" CommandArgument='<%# Container.DataItemIndex %>' CommandName="DeleteRow"
                                                        OnClientClick="return confirm('Are you sure! you want to delete this record?')" />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>

                            <div class="col-md-12">
                                <asp:Label ID="lblShortage" runat="server" data-toggle="modal" data-target="#myModal" Text="Invoice Shortage"></asp:Label>
                            </div>
                            <div class="col-md-12" id="dvItem" runat="server">
                                <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 210px; overflow-x: scroll;">
                                    <br />
                                    <asp:GridView ID="GVClaimedItems" runat="server" AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:BoundField DataField="ItemName" HeaderText="Item" ItemStyle-Width="250" />
                                            <asp:BoundField DataField="UOM" HeaderText="UOM" ItemStyle-Width="90" />
                                            <asp:TemplateField HeaderText="UOM Value" ItemStyle-Width="250">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInventoryCompound" Text='<%# Eval("UOMValue") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCompoundValue" runat="server" Text='<%# Eval("UOMCompoundValue") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="OrderedQunatity" HeaderText="Ordered Item Quantity" ItemStyle-Width="90" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Rate" HeaderText="Rate" ItemStyle-Width="90" ReadOnly="true" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Amount" HeaderText="Amount" ItemStyle-Width="90" ReadOnly="false" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="GST" HeaderText="GST" ItemStyle-Width="90" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" ItemStyle-Width="90" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="RecievedQty" HeaderText="Recieved Quantity" ItemStyle-Width="90" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="DifferenceQty" HeaderText="Difference" ItemStyle-Width="90" ItemStyle-HorizontalAlign="Right" ItemStyle-CssClass="diffQtyCell" />

                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="box-body" style="display: none;">
                            <div class="col-md-12">
                                <asp:GridView ID="gvInvoice" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    CssClass="table table-bordered" OnRowCommand="gvInvoice_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#">
                                            <ItemTemplate>
                                                <asp:LinkButton CssClass="UnderLink" ID="LinkButton1" Font-Bold="true" Font-Underline="true"
                                                    Text="Select" runat="server" CommandName="Select" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTot" runat="server" Text="Total" Style="font-weight: bold;"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvNo" runat="server" Text='<%# Eval("InvoiceNo") %>'></asp:Label>
                                                <asp:HiddenField ID="hfIvoiceId" runat="server" Value='<%# Eval("InvoiceId") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvDate" runat="server" Text='<%# Eval("StrInvoiceDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vendor">
                                            <ItemTemplate>
                                                <asp:Label ID="lblVendor" runat="server" Text='<%# Eval("Vendor") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvAmt" runat="server" Text='<%# Eval("InvoiceAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblInvAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice GST Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvGSTAmt" runat="server" Text='<%# Eval("InvoiceGstAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblInvGSTAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Invoice PST/LST Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvPSTAmt" runat="server" Text='<%# Eval("InvoicePstAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblInvPSTAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Invoice Amount">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotalInvAmt" runat="server" Text='<%# Eval("InvoiceTotalAmount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblTotalInvAmtF" runat="server" Style="font-weight: bold;"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div>
                                    <asp:Label ID="lblInit" runat="server" Text="Remark"></asp:Label>
                                    <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">Conversation On Invoice</h3>
                                </div>
                                <div style="height: 150px; width: 100%; overflow: scroll;">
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
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <div class="input-group">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Return/Forward To</span>
                                    <asp:DropDownList ID="ddlForwardTo" runat="server" class="form-control"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                    Text="Save And Update" OnClick="btnSubmit_Click"></asp:Button>
                                <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                    Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;                        
                    <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                        Text="Forward" OnClick="btnForwardToManagement_Click"></asp:Button>
                                <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>

    </div>
    <script type="text/javascript">
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtReceiptDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtPODate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtInvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtDlvDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtClaimDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
