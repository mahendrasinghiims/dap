<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditTender.aspx.cs" Inherits="IMS.Audit.AuditTender" %>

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
        function calculation() {
            var screenTotal = 0;
            var gridTotal = 0;
            var discount = 0;
            $.each($(".ttl"), function (index, element) {
                screenTotal = screenTotal + parseFloat(element.value);
            });
            $.each($(".ttl1"), function (index, element) {
                discount = parseFloat(element.value);
            });
            $.each($(".aspNetDisabled"), function (index, element) {
                gridTotal = gridTotal + parseFloat(element.value);
            });
            debugger;
            var total = (screenTotal - discount).toFixed(3);
            $("#ContentPlaceHolder1_txtTotalOfTopTextboxes").val(total);
            var shortage = ((screenTotal - gridTotal) - discount).toFixed(3);
            $("#ContentPlaceHolder1_txtOverShort").val(shortage);
        };
        $(document).ready(function () {
            calculation();
            $('.ttl').on('change', function (evt) {
                calculation();
            });
            $('.ttl1').on('change', function (evt) {
                calculation();
            });
            $('.txtVPayOut').on('change', function (evt) {
                var Ftotal = 0.00;
                $('.txtVPayOut').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtFVPayOut').val(Ftotal.toFixed(3));
                calculation();
            });
            $('.txtLPayout').on('change', function (evt) {
                var Ftotal2 = 0.00;
                $('.txtLPayout').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.txtFLPayout').val(Ftotal2.toFixed(3));
                calculation();
            });
            $('.txtSafeDrop').on('change', function (evt) {
                var Ftotal3 = 0.00;
                $('.txtSafeDrop').each(function () {
                    Ftotal3 = Number($(this).val()) + Ftotal3;
                });
                $('.txtFSafeDrop').val(Ftotal3.toFixed(3));
                calculation();
            });
        });
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
            <h1>
                <a href="DEOAudit.aspx">Tender Sale</a>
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
                            <h3 class="box-title">Tender Sales</h3>
                            <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px; overflow:auto;">
                                <asp:DataList ID="dlImg" runat="server" RepeatColumns="4" CellSpacing="2" RepeatLayout="Table">
                                    <ItemTemplate>
                                        <table class="table">
                                            <tr>
                                                <td colspan="2">
                                                    <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                        <%--<asp:Image ID="imgCashReceived" runat="server" ImageUrl="~/images/m.jpg"></asp:Image>--%>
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
                                <div class="col-md-6">
                                    <div class="">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>Total Merchandise Sale</i></span>
                                            <asp:TextBox ID="txtTotalMerchSale" runat="server" class="form-control ttl" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="">
                                        <div class="input-group">
                                            <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fuel
                                            Sale</i></span>
                                            <asp:TextBox ID="txtTotalFuelSale" runat="server" class="form-control ttl" ReadOnly="true"
                                                Text="0.000" Style="text-align: right;"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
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
                                            ClientIDMode="Static"
                                            OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                        <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                    </div>
                                </div>
                                <div class="col-md-4" style="pointer-events: none">
                                    <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                    <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
                                </div>

                                <div class="col-md-2">
                                    <asp:Label ID="lblDis" runat="server" Text="Discount : "></asp:Label>
                                    <asp:TextBox ID="txtDis" runat="server" class="form-control ttl1" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftet1" runat="server" TargetControlID="txtDis" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>

                                <div class="col-md-2">
                                    <asp:Label ID="lblGiftCard" runat="server" Text="GiftCard"></asp:Label>
                                    <asp:TextBox ID="txtGiftCard" Text="0" runat="server" class="form-control ttl" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteGiftCard" runat="server" TargetControlID="txtGiftCard" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>

                                <div class="col-md-2">
                                    <asp:Label ID="lblTax" runat="server" Text="Tax"></asp:Label>
                                    <asp:TextBox ID="txtTax" runat="server" class="form-control ttl" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftet2" runat="server" TargetControlID="txtTax" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                                <div class="col-md-2">
                                    <asp:Label ID="lblContDep" runat="server" Text="Container Deposite"></asp:Label>
                                    <asp:TextBox ID="txtContainer" runat="server" class="form-control ttl" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftet3" runat="server" TargetControlID="txtContainer" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>

                                <div class="col-md-2">
                                    <asp:Label ID="lblTotalOfTopTextboxes" runat="server" Text="Total:"></asp:Label>
                                    <asp:TextBox ID="txtTotalOfTopTextboxes" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftelblTotalOfTopTextboxes" runat="server" TargetControlID="txtTotalOfTopTextboxes" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                </div>
                            </div>

                            <asp:GridView ID="gvTender" runat="server" AutoGenerateColumns="false" class="table table-bordered" ShowFooter="true">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItem" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                                            <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("Pk_ItemId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblFT" runat="server" Text="Total"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Safe Drop">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSafeDrop" runat="server" Style="text-align: right;" CssClass="txtSafeDrop" Text='<%# Eval("VoucherSafeDrop") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtSafeDrop" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtFSafeDrop" runat="server" CssClass="txtFSafeDrop" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Lottery Payout">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtLPayout" runat="server" Style="text-align: right;" CssClass="txtLPayout" Text='<%# Eval("VoucherLotteryPayout") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtLPayout" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtFLPayout" runat="server" CssClass="txtFLPayout" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor Payout">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtVPayOut" runat="server" Style="text-align: right;" CssClass="txtVPayOut" Text='<%# Eval("VoucherVendorPayout") %>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtVPayOut" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtFVPayOut" runat="server" CssClass="txtFVPayOut" Text="0.00" Style="text-align: right;" Enabled="false"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>


                                </Columns>
                            </asp:GridView>
                            <div class="col-md-4">
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">

                                    <div class="input-group">
                                        <span class="input-group-addon">Over/Shortage</span>
                                        <asp:TextBox ID="txtOverShort" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteOS" runat="server" TargetControlID="txtOverShort" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                            </div>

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
                                    <div class="col-md-6">
                                        <div class="box-header with-border" style="color: #00C0EF">
                                            <h3 class="box-title">Conversation On Tender</h3>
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
                            </div>
                        </div>
                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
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
    </div>
    </div>
    </div>
    </div>
    </div>
</asp:Content>
