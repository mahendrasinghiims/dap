<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Milk.aspx.cs" Inherits="IMS.EOD.Milk" EnableEventValidation="false" %>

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
            $('.txtQty').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var rate = Number($row.find('.lblAvgPrice').text());
                var qty = Number($(this).val());
                var stockInHand = Number($row.find('.txtStockInhand').val());
                var balanceQty = stockInHand - qty;
                //var total = rate * qty;
                //$row.find('.Total').val(total.toFixed(2));
                $row.find('.txtBalanceStock').val(balanceQty.toFixed(2));
                var Ftotal = 0.00; var Ftotalbalanceqty = 0.00;
                $('.txtQty').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtBalanceStock').each(function () {
                    Ftotalbalanceqty = Number($(this).val()) + Ftotalbalanceqty;
                });
                $('.txtFQty').val(Ftotal.toFixed(2));
                $('.txtFBalanceStock').val(Ftotalbalanceqty.toFixed(3));
                var Ftotal2 = 0.00;
                $('.Total').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.lblFSoldAmt').val(Ftotal2.toFixed(2));
            });
            $('.txtExpiredQty').on('change', function (evt) {
                debugger
                var $row = $(this).parents('tr');
                //var rate = Number($row.find('.lblAvgPrice').text());
                var qty = Number($(this).val());
                var stockInHand = Number($row.find('.txtStockInhand').val());
                //alert(stockInHand);
                var SoldQty = Number($row.find('.txtSoldQty').val());
                //alert(qty);
                var total = stockInHand + SoldQty;
                var balanceQty = total - qty;
                //alert(balanceQty);
                //var total = rate * qty;
                //$row.find('.Total').val(total.toFixed(2));
                $row.find('.txtBalanceStock').val(balanceQty.toFixed(2));
                var Ftotal = 0.00; var Ftotalbalanceqty = 0.00;
                $('.txtExpiredQty').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtBalanceStock').each(function () {
                    Ftotalbalanceqty = Number($(this).val()) + Ftotalbalanceqty;
                });
                $('.txtFExpiredQty').val(Ftotal.toFixed(2));
                $('.txtFBalanceStock').val(Ftotalbalanceqty.toFixed(3));
                var Ftotal2 = 0.00;
                $('.Total').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.lblFSoldAmt').val(Ftotal2.toFixed(2));
            });

            $('.txtSoldQty').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var Ftotal2 = 0.00;
                //Ftotal2 = Number($(this).val());
                $('.txtSoldQty').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.txtFSoldQty').val(Ftotal2.toFixed(3));
            });
            $('.lblSoldAmt').on('change', function (evt) {
                var $row = $(this).parents('tr');
                var SoldAmount = 0.00;
                //SoldAmount = Number($(this).val());
                $('.lblSoldAmt').each(function () {
                    SoldAmount = Number($(this).val()) + SoldAmount;
                });
                $('.lblFSoldAmt').val(SoldAmount.toFixed(3));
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
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                <li class="active">Milk Sale</li>
            </ol>
        </section>
        <section class="content">
            <div class="row" id="form" runat="server">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Milk Sales</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;overflow:auto;">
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
                                <%--<asp:Label ID="lblCat" runat="server" Text="Category : "></asp:Label>
            <asp:DropDownList ID="ddlCat" runat="server" class="select2 form-control custom-select"></asp:DropDownList>--%>
                                <asp:Label ID="lblSubCat" runat="server" Text="Sub Category : "></asp:Label>
                                <asp:DropDownList ID="ddlSubCat" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlSubCat_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblSubSubCat" runat="server" Text="Sub Sub Category : "></asp:Label>
                                <asp:DropDownList ID="ddlSubSubCat" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlSubSubCat_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3">
                                <asp:Label ID="lblBrand" runat="server" Text="Brand : "></asp:Label>
                                <asp:DropDownList ID="ddlBrand" runat="server" class="select2 form-control custom-select"></asp:DropDownList>
                            </div>
                            <asp:GridView ID="gvMilk" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFT" runat="server" Text="Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Stock In hand">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtStockInhand" CssClass="txtStockInhand" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("StockInHand") %>' ReadOnly="true" Width="100px" Enabled="false"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteStockInhand" runat="server" TargetControlID="txtStockInhand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFStockInhand" runat="server" CssClass="txtFStockInhand" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Pack Size">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPackSize" runat="server" Text='<%# Eval("PackSize") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sold Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSoldQty" runat="server" Style="text-align: right;" CssClass="txtSoldQty" Text='<%# Eval("VoucherQuantity") %>' Width="100px"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtSoldQty" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtFSoldQty" runat="server" CssClass="txtFSoldQty" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Expired Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtExpiredQty" runat="server" Style="text-align: right;" CssClass="txtExpiredQty" Text='<%# Eval("ExpiredQty") %>' Width="100px" Enabled="false" ></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteExpiredQty" runat="server" TargetControlID="txtExpiredQty" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtFExpiredQty" runat="server" CssClass="txtFExpiredQty" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Balance Stock">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtBalanceStock" CssClass="txtBalanceStock" runat="server" Style="text-align: right; padding-right: 5px;" ReadOnly="true" Text='<%# Eval("BalanceQuantity") %>' Width="100px" Enabled="false"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteBalanceStock" runat="server" TargetControlID="txtBalanceStock" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFBalanceStock" runat="server" CssClass="txtFBalanceStock" Text="0.00" Style="text-align: right;" Enabled="false" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sold Amt.">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblSoldAmt" runat="server" Style="text-align: right;" CssClass="lblSoldAmt" Text='<%# Eval("VoucherNetAmount") %>' Width="100px"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFSoldAmt" runat="server" CssClass="lblFSoldAmt" Text="0.00" Style="text-align: right;" Width="100px"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Net Sales" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblNetSale" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("VoucherNetAmount") %>'></asp:Label>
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
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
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
                                    <div class="box-body table-responsive no-padding">
                                        <asp:GridView ID="gvUpload" runat="server" AutoGenerateColumns="false" class="table table-hover">
                                            <Columns>
                                                <asp:TemplateField HeaderText="SNo.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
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
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Save" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                            <asp:Button ID="btnUpdate" runat="server" class="btn btn-info"
                                Text="Update" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" Style="display: none;" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                       
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                Text="Return" Style="display: none;" OnClick="btnReturn_Click"></asp:Button>&nbsp;&nbsp;
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>

                </div>

            </div>
    </div>
    </section> 
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
