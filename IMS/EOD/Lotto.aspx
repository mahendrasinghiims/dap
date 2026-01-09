<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Lotto.aspx.cs" Inherits="IMS.EOD.Lotto" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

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
            debugger
            //$('.txtSoldQty').on('change', function (evt) {
            //    var $row = $(this).parents('tr');
            //    //var rate = Number($row.find('.lblAvgPrice').text());
            //    var qty = Number($(this).val());
            //    //var stockInHand = Number($row.find('.txtStockInhand').val());
            //    //var balanceQty = stockInHand - qty;
            //    //var total = rate * qty;
            //    //$row.find('.Total').val(total.toFixed(3));
            //    //$row.find('.txtBalanceStock').val(balanceQty.toFixed(3));
            //    var Ftotal = 0.00;
            //    var Ftotalbalanceqty = 0.00;
            //    $('.txtSoldQty').each(function () {
            //        Ftotal = Number($(this).val()) + Ftotal;
            //    });
            //    $('.txtSoldQty').val(Ftotal.toFixed(3));
            //    //$('.txtBalanceStock').each(function () {
            //    //    Ftotalbalanceqty = Number($(this).val()) + Ftotalbalanceqty;
            //    //});
            //    //$('.txtSoldQty').val(Ftotal.toFixed(3));
            //    //var Ftotal2 = 0.00;
            //    //$('.Total').each(function () {
            //    //    Ftotal2 = Number($(this).val()) + Ftotal2;
            //    //});
            //    //$('.lblFSoldAmt').val(Ftotal2.toFixed(3));
            //    //$('.txtFBalanceStock').val(Ftotalbalanceqty.toFixed(3));
            //});

            //$('.txtQty').on('change', function (evt) {
            //    var $row = $(this).parents('tr');
            //    //var qty = Number($row.find('.txtVolume').val());
            //    //var rate = Number($(this).val());
            //    //var total = rate / qty;
            //    //$row.find('.lblSellPrice').text(total.toFixed(3));
            //    var Ftotal2 = 0;
            //    $('.txtQty').each(function () {
            //        Ftotal2 = Number($(this).val()) + Ftotal2;
            //    });
            //    $('.txtFSoldQty').val(Ftotal2.toFixed(3));
            //});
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
    <%--    <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>--%>
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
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
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Lotto Sales</h3>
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
                            <div class="col-md-3">
                                <asp:Label ID="lblTotalLotto" runat="server" Text="Total Lotto Sold : "></asp:Label>
                                <asp:TextBox ID="txtTotalLotto" runat="server" class="form-control pull-right" OnTextChanged="txtTotalLotto_TextChanged" AutoPostBack="true" BackColor="Yellow"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="flttxtTotalLotto" runat="server" TargetControlID="txtTotalLotto" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                            </div>
                            <asp:GridView ID="gvTLotto" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true">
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
                                            <asp:TextBox ID="txtStockInhand" CssClass="txtStockInhand" runat="server" Style="text-align: right; padding-right: 5px;" Text='<%# Eval("StockInHand") %>' ReadOnly="true" Enabled="false"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteStockInhand" runat="server" TargetControlID="txtStockInhand" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFStockInhand" runat="server" CssClass="txtFStockInhand" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Avg. Price" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSellPrice" runat="server" Text='<%# Eval("SalePricePerUOM") %>' CssClass="lblAvgPrice"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Pack Size">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPackSize" runat="server" Text='<%# Eval("PackSize") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField HeaderText="Sold Qty">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtSoldQty" runat="server" Style="text-align: right;" CssClass="txtQty" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtSoldQty" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtFSoldQty" runat="server" CssClass="txtFSoldQty" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                                </FooterTemplate>
                                            </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Sold Qty">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtValueSold" runat="server" Style="text-align: right; padding-right: 5px;" CssClass="lblValueSold" Text='<%# Eval("VoucherQuantity") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtValueSold" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFValueSold" runat="server" CssClass="lblFValueSold" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Balance Stock" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtBalanceStock" CssClass="txtBalanceStock" runat="server" Style="text-align: right; padding-right: 5px;" ReadOnly="true" Text='<%# Eval("BalanceQuantity") %>' Enabled="false"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteBalanceStock" runat="server" TargetControlID="txtBalanceStock" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFBalanceStock" runat="server" CssClass="txtFBalanceStock" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Sold Amt." Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblSoldAmt" runat="server" Style="text-align: right;" CssClass="Total" Text='<%# Eval("VoucherNetAmount") %>' Enabled="false"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="lblFSoldAmt" runat="server" CssClass="lblFSoldAmt" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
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
                                        <table class="table table-bordered">
                                            <tbody>
                                                <tr>
                                                    <th>Online</th>
                                                    <th>Sold</th>
                                                    <th>Payout</th>
                                                </tr>
                                                <tr>
                                                    <td>Lotto Report
                                    <asp:RequiredFieldValidator ID="rflottoreport" runat="server" ControlToValidate="txtLottoReport" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        <asp:RequiredFieldValidator ID="rftxtLottoReportPayout" runat="server" ControlToValidate="txtLottoReportPayout" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtLottoReport" runat="server" CssClass="form-control" OnTextChanged="txtLottoReport_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtLottoReportPayout" runat="server" CssClass="form-control" OnTextChanged="txtLottoReportPayout_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Back Office
                                    <asp:RequiredFieldValidator ID="rftxtBackOffice" runat="server" ControlToValidate="txtBackOffice" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        <asp:RequiredFieldValidator ID="rftxtBackOfficePayout" runat="server" ControlToValidate="txtBackOfficePayout" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtBackOffice" runat="server" CssClass="form-control" OnTextChanged="txtBackOffice_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtBackOfficePayout" runat="server" CssClass="form-control" OnTextChanged="txtBackOfficePayout_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Cancelled
                                    <asp:RequiredFieldValidator ID="rftxtCancelled" runat="server" ControlToValidate="txtCancelled" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        <asp:RequiredFieldValidator ID="rftxtCancelledPayout" runat="server" ControlToValidate="txtCancelledPayout" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>

                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtCancelled" runat="server" CssClass="form-control" OnTextChanged="txtCancelled_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtCancelledPayout" runat="server" CssClass="form-control" OnTextChanged="txtCancelledPayout_TextChanged" AutoPostBack="true">0.00</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Total Sold
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtTotalSold" runat="server" CssClass="form-control" Style="background-color: LawnGreen; font-size: 16px; color: black; font-weight: 700" Enabled="False">0.00</asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtTotalPayout" runat="server" CssClass="form-control" Style="background-color: LawnGreen; font-size: 16px; color: black; font-weight: 700" Enabled="False">0.00</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Shift Diff.
                                    <asp:HiddenField ID="HfOnlineLottoSaleID" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtShiftDiff" runat="server" CssClass="form-control" Style="background-color: red; font-size: 16px; color: black; font-weight: 700" Enabled="False">0.00</asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtShiftPayout" runat="server" CssClass="form-control" Style="background-color: red; font-size: 16px; color: black; font-weight: 700" Enabled="False">0.00</asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Scratch & Win.
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtScratchWin" runat="server" CssClass="form-control" Style="background-color: red; font-size: 16px; color: black; font-weight: 700" Enabled="False">0.00</asp:TextBox>
                                                        <%--<asp:FilteredTextBoxExtender ID="fteScratchWin" runat="server" TargetControlID="txtScratchWin" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>--%>
                                                    </td>
                                                    <td></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>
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

    <%-- </ContentTemplate>
    </asp:UpdatePanel>--%>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
    </script>    
    </div>
</asp:Content>
