<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditeCigaretteSale.aspx.cs" Inherits="IMS.Audit.AuditeCigaretteSale" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .table {
            border: 1px solid #ccc;
            border-collapse: collapse;
            width: 100px;
        }

            .table th {
                background-color: #F7F7F7;
                color: #333;
                font-weight: bold;
            }

            .table th, .table td {
                padding: 2px;
                border: 1px solid #ccc;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.txtVolume').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var rate = Number($row.find('.lblValueSold').val());
                var qty = Number($(this).val());
                var stockInHand = Number($row.find('.txtStockInhand').val());
                var balanceQty = stockInHand - qty;
                var total = rate / qty;
                $row.find('.lblSellPrice').text(total.toFixed(3));
                $row.find('.txtBalanceStock').val(balanceQty.toFixed(3));
                var Ftotal = 0.00; var Ftotalbalanceqty = 0.00;
                $('.txtVolume').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtBalanceStock').each(function () {
                    Ftotalbalanceqty = Number($(this).val()) + Ftotalbalanceqty;
                });
                $('.txtFVolume').val(Ftotal.toFixed(3));
                $('.txtFBalanceStock').val(Ftotalbalanceqty.toFixed(3));
            });
            $('.lblValueSold').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var qty = Number($row.find('.txtVolume').val());
                var rate = Number($(this).val());
                var total = rate / qty;
                $row.find('.lblSellPrice').text(total.toFixed(3));
                var Ftotal2 = 0;
                $('.lblValueSold').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.lblFValueSold').val(Ftotal2.toFixed(3));
            });


        });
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
                <a href="DEOAudit.aspx">e-Cigarette Sale</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active"></li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Cigarette Sales</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow:auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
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
                                <div class="col-md-4">
                                    <asp:Label ID="lblDocNo" runat="server" Text="Sales Doc Id : "></asp:Label>
                                    <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                </div>
                                <div class="col-md-4" style="pointer-events: none">
                                    <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>

                                    <div class="input-group date">
                                        <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" OnTextChanged="txtDate_TextChanged"></asp:TextBox>

                                        <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                    </div>
                                </div>
                                <div class="col-md-4" style="pointer-events: none">
                                    <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                    <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <asp:Label ID="lblSubCat" runat="server" Text="Sub Category : "></asp:Label>
                                <asp:DropDownList ID="ddlSubCat" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                </asp:DropDownList>
                                <%--<asp:Label ID="lblCat" runat="server" Text="Category : "></asp:Label>
            <asp:DropDownList ID="ddlCat" runat="server" class="select2 form-control custom-select"></asp:DropDownList>--%>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblSubSubCat" runat="server" Text="Sub Sub Category : "></asp:Label>
                                <asp:DropDownList ID="ddlSubSubCat" runat="server" class="select2 form-control custom-select"
                                    OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblBrand" runat="server" Text="Brand : "></asp:Label>
                                <asp:DropDownList ID="ddlBrand" runat="server" class="select2 form-control custom-select"></asp:DropDownList>
                            </div>


                            <asp:GridView ID="gvTobacco" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                            <asp:Label ID="lblFuelGrade" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFT" runat="server" Text="Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Service Method" Visible="false">
            <ItemTemplate>
            <asp:Label ID="lblServiceMathod" runat="server" Text='<%# Eval("ServiceMehod") %>'></asp:Label>
            </ItemTemplate>
            </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Stock In hand">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtStockInhand" CssClass="txtStockInhand" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("StockInHand") %>' ReadOnly="true"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteStockInhand" runat="server" TargetControlID="txtStockInhand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFStockInhand" runat="server" CssClass="txtFStockInhand" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sold Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVolume" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="txtVolume" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtVolume" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFVolume" runat="server" CssClass="txtFVolume" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Balance Stock" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtBalanceStock" CssClass="txtBalanceStock" runat="server" Style="text-align: right; padding-right: 5px;" ReadOnly="true" Text='<%# Eval("BalanceQuantity") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteBalanceStock" runat="server" TargetControlID="txtBalanceStock" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFBalanceStock" runat="server" CssClass="txtFBalanceStock" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sold Amnt." Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtValueSold" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="lblValueSold" Text='<%# Eval("VoucherNetAmount") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtValueSold" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFValueSold" runat="server" CssClass="lblFValueSold" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Avg. Price" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSellPrice" runat="server" Text='<%# Eval("VoucherUnitPrice") %>' CssClass="lblSellPrice"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div>
                                        <asp:FileUpload ID="flUploadImage" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;"></asp:FileUpload>
                                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click"></asp:Button>
                                    </div>
                                    <div id="dvApp" runat="server">
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="DEO"></asp:Label><br />
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="Audit"></asp:Label><br />
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label>
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="box-body table-responsive no-padding">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="File Name">
                                                    <ItemTemplate>
                                                        <a id="fulink" href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                            <asp:Label ID="lblFileName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label></a>
                                                        <asp:HiddenField ID="hfUpload" runat="server" Value='<%# Eval("SaleLink") %>'></asp:HiddenField>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkRemove" runat="server"
                                                            OnClientClick="return confirm('Do you want to delete?')"
                                                            Text="Delete" OnClick="DeleteCustomer" CommandName='<%# Eval("SaleLink")%>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="box-header with-border" style="color: #00C0EF">
                                <h3 class="box-title">Conversation On E-Cigarette Sales</h3>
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
                    <div class="box-footer">
                        <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                            Text="Re Submit" OnClick="btnSubmit_Click"></asp:Button>
                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                            Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click"></asp:Button>&nbsp;&nbsp;
                    <asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger"
                        Text="Forward To Management" OnClick="btnForwardToManagement_Click"></asp:Button>
                        <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                    </div>
                </div>

            </div>
    </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>
</asp:Content>
