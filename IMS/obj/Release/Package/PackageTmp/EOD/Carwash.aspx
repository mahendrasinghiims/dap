<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Carwash.aspx.cs" Inherits="IMS.EOD.Carwash" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Car Wash</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Car Wash</h3>
                        </div>
                        <div class="box-body" style="height: 600px;">
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Date</span>
                                        <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Item Sale Pos:</span>
                                        <asp:TextBox ID="txtItemSalePos" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtItemSalePos_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">GST Collected:</span>
                                        <asp:TextBox ID="txtGSTCollected" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtGSTCollected_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Sale Pos:</span>
                                        <asp:TextBox ID="txtTotalSalePos" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Pos::</span>
                                        <asp:TextBox ID="txtTotalPos" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtTotalPos_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Tap Wash Payment:</span>
                                        <asp:TextBox ID="txtTapWashPayment" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtTapWashPayment_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Canadian Cash:</span>
                                        <asp:TextBox ID="txtCanadianCash" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtCanadianCash_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Diff:</span>
                                        <asp:TextBox ID="txtDiff" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Automative Prod Other:</span>
                                        <asp:TextBox ID="txtAutomativeProdOther" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtAutomativeProdOther_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">GST On Automative:</span>
                                        <asp:TextBox ID="txtGSTOnAutomative" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtGSTOnAutomative_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Tap Wash:</span>
                                        <asp:TextBox ID="txtTapWash" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtTapWash_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">One Min Car Wash:</span>
                                        <asp:TextBox ID="txtOneMinCarWash" runat="server" class="form-control" AutoPostBack="True" OnTextChanged="txtOneMinCarWash_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">GST On 1 Min Car Wash:</span>
                                        <asp:TextBox ID="txtGSTOnOneMinCarWash" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtGSTOnOneMinCarWash_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total:</span>
                                        <asp:TextBox ID="txtTotal" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Sale Diff:</span>
                                        <asp:TextBox ID="txtSaleDiff" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Dummy Coin Sold:</span>
                                        <asp:TextBox ID="txtDummyCoinSold" class="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <br />
                            <br />
                            <div class="col-md-12">
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Car Wash Money Coins::</span>
                                        <asp:TextBox ID="txtCarWashMoneyCoins" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtCarWashMoneyCoins_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Dummy Coins:</span>
                                        <asp:TextBox ID="txtDummyCoins" class="form-control" runat="server" AutoPostBack="True" OnTextChanged="txtDummyCoins_TextChanged"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Total Coins:</span>
                                        <asp:TextBox ID="txtTotalCoins" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon">Cash Diff:</span>
                                        <asp:TextBox ID="txtCashDiff" class="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                    Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    <!-- jQuery 2.2.3 -->
            <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
            <script type="text/javascript">
                $(function () {
                    //Initialize Select2 Elements
                    $(".select2").select2();
                    $('#txtDate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });
                });
            </script>
    </div>
</asp:Content>
