<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" ViewStateMode="Enabled"
    AutoEventWireup="true" CodeBehind="SettlementAdvice.aspx.cs" Inherits="IMS.EOD.SettlementAdvice" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .btnStyle {
            width: 160px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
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
                <li class="active">Settlement Advice</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Settlement Advice</h3>
                        </div>
                        <!-- /.box-header -->

                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Settlement Advice Id</i></span>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Date</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control" AutoCompleteType="Disabled" autocomplete="off"
                                            ClientIDMode="Static" AutoPostBack="True" OnTextChanged="txtDate_TextChanged"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Site</i></span>
                                        <asp:DropDownList ID="ddlSite" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Daily Rent including Gst(1)</i></span>
                                        <asp:TextBox ID="txtSA1" runat="server" CssClass="form-control" OnTextChanged="txtSA1_TextChanged" AutoPostBack="true" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 85px; text-align: right;">GST Paid on Rent</i></span>
                                        <asp:TextBox ID="txtGSTPaidonRent" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 69px;">Net Rent</i></span>
                                        <asp:TextBox ID="txtNetRent" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Actual Commission (2)</i></span>
                                        <asp:TextBox ID="txtSA2" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtSA2_TextChanged"
                                            Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Fuel Commisssion Excluding GST</i></span>
                                        <asp:TextBox ID="txtFuelCommision" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>GST Recieved on Fuel</i></span>
                                        <asp:TextBox ID="txtGSTRecOnFuel" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                </div>

                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 55px; text-align: right;">Total Fuel Commission</i></span>
                                        <asp:TextBox ID="txtTotalFuelCommission" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 65px;">Difference </i></span>
                                        <asp:TextBox ID="txtDiffFuelComm" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                            </div>

                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Cards Reimbursements (3)</i></span>
                                        <asp:TextBox ID="txtSA3" runat="server" CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 155px;">Debit</i></span>
                                        <asp:TextBox ID="txtDebit" runat="server" CssClass="form-control"
                                            Style="text-align: right;" AutoPostBack="True"
                                            ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 90px;">Credit</i></span>
                                        <asp:TextBox ID="txtCredit" runat="server" CssClass="form-control" Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">&nbsp;</div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 115px;">Total (Dr+Cr)</i></span>
                                        <asp:TextBox ID="txtCrDr" runat="server" CssClass="form-control"
                                            Style="text-align: right;" AutoPostBack="True"
                                            OnTextChanged="txtCrDr_TextChanged" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 85px;">Difference</i></span>
                                        <asp:TextBox ID="txtDifferenceOfCrandDr" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Actual Settlement (4)</i></span>
                                        <asp:TextBox ID="txtSA4" runat="server" CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 95px;">Total Settlement</i></span>
                                        <asp:TextBox ID="txtTotSettlement" runat="server" CssClass="form-control" Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Final Settlement</i></span>
                                        <asp:TextBox ID="txtFinalSettlement" runat="server" CssClass="form-control" Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6" style="display: none">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Air Miles</i></span>
                                        <asp:TextBox ID="txtAirMiles" runat="server" CssClass="form-control"
                                            Style="text-align: right;" AutoPostBack="True"
                                            OnTextChanged="txtAirMiles_TextChanged" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">&nbsp;</div>
                                <div class="col-md-3">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i style="padding-left: 130px;">Difference</i></span>
                                        <asp:TextBox ID="txtDiffinSettlement" runat="server" CssClass="form-control"
                                            Style="text-align: right;" ReadOnly="true" Text="0.000"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fair Share (5)</i></span>
                                        <asp:TextBox ID="txtSA5" runat="server" AutoPostBack="true" OnTextChanged="txtSA5_TextChanged"
                                            CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Other Charges (6)</i></span>
                                        <asp:TextBox ID="txtOtherCharges" runat="server" AutoPostBack="true" OnTextChanged="txtOtherCharges_TextChanged"
                                            CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Food/Other Credits (7)</i></span>
                                        <asp:TextBox ID="txtFoodorOtherCredits" runat="server" AutoPostBack="true" OnTextChanged="txtFoodorOtherCredits_TextChanged"
                                            CssClass="form-control" Style="text-align: right;"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <asp:Button ID="btnAdd" runat="server" Text="Save/Update" OnClick="btnAdd_Click" class="btn btn-primary btnStyle"></asp:Button>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvAppInit" runat="server" style="display: none;">
                                        <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                        <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 775px"></asp:TextBox>
                                    </div>
                                    <div id="dvApp1" runat="server" style="display: none;">
                                        <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                        <asp:TextBox ID="txtApp1" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 550px"></asp:TextBox>
                                    </div>
                                    <div id="dvApp2" runat="server" style="display: none;">
                                        <asp:Label ID="lblApp2" runat="server" Text="Audit"></asp:Label>
                                        <asp:TextBox ID="txtApp2" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 550px"></asp:TextBox>
                                    </div>
                                    <div id="dvApp3" runat="server" style="display: none;">
                                        <asp:Label ID="lblApp3" runat="server" Text="Management"></asp:Label>
                                        <asp:TextBox ID="txtApp3" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 550px"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="box-footer">
                                <div class="col-md-12">
                                    <div class="col-md-6" style="text-align: left;">
                                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle"
                                            Text="Submit" OnClick="btnSubmit_Click" Style="display: none;"></asp:Button>
                                        <asp:Button ID="btnReSubmit" runat="server" class="btn btn-primary"
                                            Text="Re-Submit" OnClick="btnReSubmit_Click" Style="display: none;"></asp:Button>
                                        <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                            Text="Approved" Style="display: none;" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                       
                                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                                            Text="Return" Style="display: none;" OnClick="btnReturn_Click"></asp:Button>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label></div>
                            </div>
                            <div class="clearfix">&nbsp;</div>

                            <div class="col-md-12">
                                <asp:GridView ID="gvDetail" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo.">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                <asp:HiddenField ID="hfSNo" runat="server" Value='<%# Eval("SNo") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sites">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSite" runat="server" Text='<%# Eval("SiteNm") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Settlement">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteTotalSettlement" runat="server" Text='<%# Eval("TotalSettlement") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>

                        </div>

                    </div>

                </div>
            </div>
        </section>

    </div>
    <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtSA1" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtSA2" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte3" runat="server" TargetControlID="txtSA3" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte4" runat="server" TargetControlID="txtSA4" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte5" runat="server" TargetControlID="txtSA5" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>

    <asp:FilteredTextBoxExtender ID="fte6" runat="server" TargetControlID="txtCrDr" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte7" runat="server" TargetControlID="txtDebit" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte8" runat="server" TargetControlID="txtCredit" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte9" runat="server" TargetControlID="txtAirMiles" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <asp:FilteredTextBoxExtender ID="fte10" runat="server" TargetControlID="txtTotSettlement" FilterMode="ValidChars" FilterType="Custom" ValidChars="-0123456789.">
    </asp:FilteredTextBoxExtender>
    <script>
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>
