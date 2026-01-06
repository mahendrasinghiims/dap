<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="MiscDoc.aspx.cs" Inherits="IMS.EOD.MiscDoc" %>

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
                var total = rate * qty;
                $row.find('.Total').val(total.toFixed(3));
                $row.find('.txtBalanceStock').val(balanceQty.toFixed(3));
                var Ftotal = 0.00; var Ftotalbalanceqty = 0.00;
                $('.txtQty').each(function () {
                    Ftotal = Number($(this).val()) + Ftotal;
                });
                $('.txtBalanceStock').each(function () {
                    Ftotalbalanceqty = Number($(this).val()) + Ftotalbalanceqty;
                });
                $('.txtFQty').val(Ftotal.toFixed(3));
                $('.txtFBalanceStock').val(Ftotalbalanceqty.toFixed(3));
                var Ftotal2 = 0.00;
                $('.Total').each(function () {
                    Ftotal2 = Number($(this).val()) + Ftotal2;
                });
                $('.lblFSoldAmt').val(Ftotal2.toFixed(3));
            });
        });
    </script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Miscellaneous Documents </li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Miscellaneous Documents</h3>

                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">

                                <asp:GridView ID="gvMisc" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblMiscPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </div>
                        </div>
                        <!-- /.box-header -->
                    </div>

                </div>

            </div>

        </section>
    </div>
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

