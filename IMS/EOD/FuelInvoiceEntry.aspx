<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="FuelInvoiceEntry.aspx.cs" Inherits="IMS.EOD.FuelInvoiceEntry" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="~/Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Fuel Invoice Entry</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h1 class="box-title">Fuel Invoice Entry</h1>
                        </div>
                        <div class="col-md-8">
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 70px; overflow: auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:DataList>
                            </asp:Panel>
                        </div>
                        <div class="col-md-2" style="pointer-events: none">
                            <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>
                            <div class="input-group date">
                                <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                    ClientIDMode="Static"></asp:TextBox>

                            </div>
                        </div>
                        <div class="col-md-2" style="pointer-events: none">
                            <asp:Label ID="Label1" runat="server" Text="Entry No : "></asp:Label>
                            <div class="input-group date">
                                <asp:TextBox ID="txtEntryNo" runat="server" class="form-control pull-right"
                                    ClientIDMode="Static" ReadOnly="true"></asp:TextBox>

                            </div>
                        </div>
                        <div class="box-body text-center">
                            <asp:GridView ID="gvFuelInvoiceItemList" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" AutoGenerateColumns="false" Width="100%" OnRowCommand="gvFuelInvoiceItemList_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("PkItem") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item Name">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("TransID")+","+Eval("PkItem")%>' CommandName="select" Text='<%#Eval("ItemCategoryName") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="InvoiceTotalAmount" HeaderText="Invoice Total Amount" />
                                </Columns>
                                <FooterStyle BackColor="White" ForeColor="#000066" />
                                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                <RowStyle ForeColor="#000066" HorizontalAlign="Left" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />
                            </asp:GridView>
                        </div>
                        <div class="box-body">
                            <table class="table table-bordered">
                                <thead class="thead-dark">
                                    <tr>
                                        <th></th>
                                        <th scope="col">DESCRIPTION</th>
                                        <th scope="col">GROSS VOLUME</th>
                                        <th scope="col">NET VOLUME</th>
                                        <th scope="col">PRICE/RATES</th>
                                        <th scope="col">AMOUNT</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf1" runat="server" />
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlFuel" CssClass="form-control" runat="server"></asp:DropDownList></td>
                                        <td>
                                            <asp:TextBox ID="txtFuelGrossVolume" runat="server" class="form-control" Text="0"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtFuelGrossVolume" runat="server" TargetControlID="txtFuelGrossVolume" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNetVolume" runat="server" class="form-control" Text="0" AutoPostBack="True" OnTextChanged="txtNetVolume_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtNetVolume" runat="server" TargetControlID="txtNetVolume" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPrice_Rate" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtPrice_Rate_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtPrice_Rate" runat="server" TargetControlID="txtPrice_Rate" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAmount" runat="server" Text="0" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtAmount" runat="server" TargetControlID="txtAmount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf2" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFreight" runat="server" Text="Freight"></asp:Label>
                                        </td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtFreight_Rate" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtFreight_Rate_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtFreight_Rate" runat="server" TargetControlID="txtFreight_Rate" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFreight_Rate_Amount" Text="0" runat="server" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtFreight_Rate_Amount" runat="server" TargetControlID="txtFreight_Rate_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">
                                            <asp:HiddenField ID="hf3" runat="server" />
                                        </th>
                                        <th scope="col">
                                            <asp:Label ID="lblSubTotalPrice" runat="server" Text="Sub Total Price (ex tax)"></asp:Label>
                                        </th>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtSub_Total_Price" Text="0" runat="server" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtSub_Total_Price" runat="server" TargetControlID="txtSub_Total_Price" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSub_Total_PriceRate_Amount" Text="0" runat="server" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtSub_Total_PriceRate_Amount" runat="server" TargetControlID="txtSub_Total_PriceRate_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf4" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPROVINCIALFUELTAX" runat="server" Text="PROVINCIAL FUEL TAX"></asp:Label>
                                        </td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txt_PROVINCIAL_FUEL_TAX" Text="0" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txt_PROVINCIAL_FUEL_TAX_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_PROVINCIAL_FUEL_TAX" runat="server" TargetControlID="txt_PROVINCIAL_FUEL_TAX" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_PROVINCIAL_FUEL_TAX_Amount" Text="0" runat="server" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_PROVINCIAL_FUEL_TAX_Amount" runat="server" TargetControlID="txt_PROVINCIAL_FUEL_TAX_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf5" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFEDERALEXCISETAX" runat="server" Text="FEDERAL EXCISE TAX"></asp:Label>
                                        </td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txt_FEDERAL_EXCISE_TAX" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txt_FEDERAL_EXCISE_TAX_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_FEDERAL_EXCISE_TAX" runat="server" TargetControlID="txt_FEDERAL_EXCISE_TAX" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_FEDERAL_EXCISE_TAX_Amount" Text="0" runat="server" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_FEDERAL_EXCISE_TAX_Amount" runat="server" TargetControlID="txt_FEDERAL_EXCISE_TAX_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf6" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblCARBONTAX_LEVY" runat="server" Text="CARBON TAX/LEVY"></asp:Label>
                                        </td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txt_CARBON_Tax" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txt_CARBON_Tax_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_CARBON_Tax" runat="server" TargetControlID="txt_CARBON_Tax" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_CARBON_Tax_Amount" runat="server" Text="0" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_CARBON_Tax_Amount" runat="server" TargetControlID="txt_CARBON_Tax_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">
                                            <asp:HiddenField ID="hf7" runat="server" />
                                        </th>
                                        <th scope="col">
                                            <asp:Label ID="lblSubTotalGST" runat="server" Text="Sub Total (ex GST/HST/QST )"></asp:Label>
                                        </th>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txt_Sub_Total_Gst_Price" Text="0" runat="server" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_Sub_Total_Gst_Price" runat="server" TargetControlID="txt_Sub_Total_Gst_Price" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txt_Sub_Total_Gst_Amount" Text="0" runat="server" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxt_Sub_Total_Gst_Amount" runat="server" TargetControlID="txt_Sub_Total_Gst_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hf8" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblGST_HST" runat="server" Text="GST/HST"></asp:Label>
                                        </td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtGST_HST_Price" runat="server" Text="0" class="form-control" AutoPostBack="True" OnTextChanged="txtGST_HST_TextChanged"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtGST_HST_Price" runat="server" TargetControlID="txtGST_HST_Price" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtGST_HST_Amount" runat="server" Text="0" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtGST_HST_Amount" runat="server" TargetControlID="txtGST_HST_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">
                                            <asp:HiddenField ID="hf9" runat="server" />
                                        </th>
                                        <th scope="col">
                                            <asp:Label ID="lblProductTotal" runat="server" Text="Product Total"></asp:Label>
                                        </th>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtProduct_Total_Price" runat="server" Text="0" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtProduct_Total_Price" runat="server" TargetControlID="txtProduct_Total_Price" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtProduct_Total_Amount" runat="server" Text="0" class="form-control" ReadOnly="True"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtProduct_Total_Amount" runat="server" TargetControlID="txtProduct_Total_Amount" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">
                                            <asp:HiddenField ID="hf10" runat="server" />
                                        </th>
                                        <th scope="col">
                                            <asp:Label ID="lblTotalGST_HST" runat="server" Text="Total GST/HST "></asp:Label>
                                        </th>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtTotal_GST_HST" runat="server" Text="0" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtTotal_GST_HST" runat="server" TargetControlID="txtTotal_GST_HST" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">
                                            <asp:HiddenField ID="hf11" runat="server" />
                                        </th>
                                        <th scope="col">
                                            <asp:Label ID="lblInvoiceTotal" runat="server" Text="Invoice Total"></asp:Label>
                                        </th>
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtInvoice_Total" Text="0" runat="server" class="form-control"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fltxtInvoice_Total" runat="server" TargetControlID="txtInvoice_Total" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <th scope="col">&nbsp;</th>
                                        <th scope="col">Fuel Invoice</th>
                                        <td>&nbsp;</td>
                                         <td>&nbsp;</td>
                                        <td colspan="2">
                                            <asp:DropDownList ID="ddlFuelinvoice" CssClass="form-control" runat="server"></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" style="text-align: right;">
                                            <asp:Button ID="btnAdd" runat="server" class="btn btn-info"
                                                Text="ADD" OnClick="btnAdd_Click"></asp:Button></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <div class="box-body text-center">

                            <asp:GridView ID="gvInvoiceEntryList" runat="server" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" AutoGenerateColumns="False" Width="100%" Height="173px" ShowFooter="true">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("PkItem") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFT" runat="server" Text="Grand Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ItemDesc" HeaderText="ItemDesc" />
                                    <asp:BoundField DataField="GrossVolume" HeaderText="GrossVolume" />
                                    <asp:BoundField DataField="NetVolume" HeaderText="NetVolume" />
                                    <asp:BoundField DataField="Price" HeaderText="Price" />
                                    <%--<asp:BoundField DataField="Amount" HeaderText="Amount" />--%>
                                    <asp:TemplateField HeaderText="Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotallPrice" CssClass="totalPrice" runat="server" Text='<%# Eval("Amount") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblTotal" runat="server" CssClass="lblFValueSold" Text="0.00" Style="background-color: aqua;"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FuelInvoiceID" HeaderText="FuelInvoiceID" />
                                </Columns>
                                <FooterStyle BackColor="White" ForeColor="#000066" />
                                <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
                                <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                                <RowStyle ForeColor="#000066" HorizontalAlign="Left" />
                                <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                <SortedAscendingHeaderStyle BackColor="#007DBB" />
                                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                <SortedDescendingHeaderStyle BackColor="#00547E" />
                            </asp:GridView>
                        </div>
                        <div class="box-body text-center">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save" OnClick="btnSubmit_Click" Visible="False"></asp:Button>
                            <asp:Button ID="btnResemit" runat="server" class="btn btn-primary"
                                Text="Update" Visible="false" OnClick="btnResemit_Click"></asp:Button>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <!-- jQuery 2.2.3 -->
    <script type="text/javascript" src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script type="text/javascript">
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
