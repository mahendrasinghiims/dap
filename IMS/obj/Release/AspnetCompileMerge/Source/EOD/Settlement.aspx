<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master"
    CodeBehind="Settlement.aspx.cs" Inherits="IMS.EOD.Settlement" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .btnStyle {
            width: 160px;
        }
    </style>
    <style type="text/css">
        .scrolling {
            position: absolute;
        }

        .gvWidthHight {
            overflow: scroll;
            height: 300px;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <%-- <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>--%>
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
            <div class="row" id="form" runat="server">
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
                                        <span class="input-group-addon"><i>Site</i></span>
                                        <asp:DropDownList ID="ddlSite" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged" CssClass="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group date">
                                        <span class="input-group-addon"><i>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Date</i></span>

                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="true" OnTextChanged="txtDate_TextChanged"
                                            ClientIDMode="Static"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon"><i>Settlement Advice Id</i></span>
                                        <asp:TextBox ID="txtDocNo" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>

                            </div>
                            <div class="col-md-12">
                                <table class="table">
                                    <tbody>
                                        <tr>
                                            <th>S.A. Date</th>
                                            <th>Store Rent</th>
                                            <th>Act. Comm</th>
                                            <th>Reimbursement</th>
                                            <th>Settlement</th>
                                            <th>Fair  Share</th>
                                            <th>Other Charges</th>
                                            <th>Food/Other Credits</th>
                                            <th>Action</th>
                                        </tr>
                                        <tr id="tr1" runat="server">
                                            <td>
                                                <asp:TextBox ID="txtSADate1" Width="100px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtStoreRent1" Width="100px" runat="server" AutoPostBack="true" OnTextChanged="txtStoreRent1_TextChanged"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtActualCommm1" Width="100px" runat="server" AutoPostBack="true" OnTextChanged="txtActualCommm1_TextChanged"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtreim1" Width="100px" runat="server" AutoPostBack="true" OnTextChanged="txtreim1_TextChanged"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSettlement1" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFairShare1" Width="100px" runat="server" OnTextChanged="txtFairShare1_TextChanged"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOtherCharges1" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFoodOtherCredits1" Width="100px" runat="server" OnTextChanged="txtreim1_TextChanged"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAddRow1" Text="Add" CssClass="btn btn-primary" OnClick="btnAddRow1_Click"
                                                    runat="server" />
                                                <asp:Button ID="btnUpdate1" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate1_Click"
                                                    runat="server" />
                                                <asp:Button ID="btndelete1" Text="Delete" CssClass="btn btn-primary" OnClick="btndelete1_Click"
                                                    runat="server" />
                                                <asp:HiddenField ID="hdn1SettlementVoucherDetailID" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtSADate2" Width="100px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtStoreRent2" OnTextChanged="txtStoreRent2_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtActualCommm2" OnTextChanged="txtActualCommm2_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtreim2" OnTextChanged="txtreim2_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSettlement2" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFairShare2" Width="100px" runat="server" OnTextChanged="txtFairShare2_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOtherCharges2" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFoodOtherCredits2" Width="100px" runat="server" OnTextChanged="txtFoodOtherCredits2_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAddRow2" Text="Add" CssClass="btn btn-primary" runat="server" OnClick="btnAddRow2_Click" />
                                                <asp:Button ID="btnUpdate2" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate2_Click"
                                                    runat="server" />
                                                <asp:Button ID="btndelete2" Text="Delete" CssClass="btn btn-primary" OnClick="btndelete2_Click"
                                                    runat="server" />
                                                <asp:HiddenField ID="HiddenField2" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtSADate3" Width="100px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtStoreRent3" OnTextChanged="txtStoreRent3_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtActualCommm3" OnTextChanged="txtActualCommm3_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtreim3" OnTextChanged="txtreim3_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSettlement3" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFairShare3" Width="100px" runat="server" OnTextChanged="txtFairShare3_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOtherCharges3" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFoodOtherCredits3" Width="100px" runat="server" OnTextChanged="txtFoodOtherCredits3_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAddRow3" Text="Add" OnClick="btnAddRow3_Click" CssClass="btn btn-primary" runat="server" />
                                                <asp:Button ID="btnUpdate3" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate3_Click"
                                                    runat="server" />
                                                <asp:Button ID="btndelete3" Text="Delete" CssClass="btn btn-primary" OnClick="btndelete3_Click"
                                                    runat="server" />
                                                <asp:HiddenField ID="HiddenField3" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtSADate4" Width="100px" runat="server" ClientIDMode="Static" autocomplete="off"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtStoreRent4" OnTextChanged="txtStoreRent4_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtActualCommm4" OnTextChanged="txtActualCommm4_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtreim4" OnTextChanged="txtreim4_TextChanged" Width="100px" runat="server" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSettlement4" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFairShare4" Width="100px" runat="server" OnTextChanged="txtFairShare4_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtOtherCharges4" Width="100px" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtFoodOtherCredits4" Width="100px" runat="server" OnTextChanged="txtFoodOtherCredits4_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnAddRow4" Text="Add" OnClick="btnAddRow4_Click" CssClass="btn btn-primary" runat="server" />
                                                <asp:Button ID="btnUpdate4" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate4_Click"
                                                    runat="server" />
                                                <asp:Button ID="btndelete4" Text="Delete" CssClass="btn btn-primary" OnClick="btndelete4_Click"
                                                    runat="server" />
                                                <asp:HiddenField ID="HiddenField4" runat="server" Value="0" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="4">
                                                <asp:Panel ID="pnlImg" runat="server" class="form-control" Style="height: 50px;">
                                                    <asp:DataList ID="dlImg" runat="server" CellSpacing="2" RepeatColumns="4" RepeatLayout="Table">
                                                        <ItemTemplate>
                                                            <table class="table">
                                                                <tr>
                                                                    <td colspan="2"><a href='../../FileUpload/Settlement/<%# Eval("FileUrl") %>' target="_blank">
                                                                        <asp:Label ID="lblSaleLink" runat="server" Text='<%# Eval("FileUrl") %>'></asp:Label>
                                                                    </a></td>
                                                                </tr>
                                                            </table>
                                                        </ItemTemplate>
                                                    </asp:DataList>
                                                </asp:Panel>
                                                <a id="fileurl" runat="server" target="_blank"></a>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtTotalSettlement" Width="100px" runat="server" Enabled="false"></asp:TextBox>
                                            </td>
                                            <td>&nbsp;</td>
                                            <td>&nbsp;</td>
                                            <td>&nbsp;</td>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </tbody>
                                </table>
                                <div class="clearfix">
                                    <asp:FileUpload ID="flUploadImage" runat="server" />
                                </div>
                                <div class="clearfix">
                                    &nbsp;

                                </div>
                                <div class="col-md-12 gvWidthHight">
                                    <asp:GridView ID="grdSettlementCalculation" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" ShowFooter="true">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Site Name" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>' Width="90px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Voucher Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblVoucherDate" runat="server" Text='<%# Eval("VoucherDate") %>' Width="90px"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="S.A Date">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStrDate" runat="server" Text='<%# Eval("StrDate") %>' Width="90px"></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="GST on Rent">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGSTPaidonRent" runat="server" Text='<%# Eval("GSTPaidOnRent") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Net Rent">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblNetRent" runat="server" Text='<%# Eval("NetRent") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Fuel Commisssion Excl GST">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFuelCommisssionExclGST" runat="server" Text='<%# Eval("FuelComExcludingGST") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="GST on Fuel">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRecGSTOnFuel" runat="server" Text='<%# Eval("RecGSTOnFuel") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Fuel Commission">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalFuelCommission" runat="server" Text='<%# Eval("TotalFuelCommission") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Diff in Fuel Commission">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCommisionDiff" runat="server" Text='<%# Eval("CommisionDiff") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Debit">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDebit" runat="server" Text='<%# Eval("Debit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Credit">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCredit" runat="server" Text='<%# Eval("Credit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Dr+Cr">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalCrDr" runat="server" Text='<%# Eval("TotalCrDr") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Difference( in Dr Cr)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDiffCrDr" runat="server" Text='<%# Eval("DiffCrDr") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%-- <asp:TemplateField HeaderText="Total Settlement">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalSettlement" runat="server" Text='<%# Eval("TotalSettlement") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Final Settlement">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFinalSettlement" runat="server" Text='<%# Eval("FinalSettlement") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtTotalfinal" runat="server" class="form-control" Enabled="false"></asp:TextBox>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Running Diff In settlements">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblRunningDiff" runat="server" Text='<%# Eval("RunningDiff") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="clearfix">&nbsp;</div>
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <asp:Button ID="btnSaveUpdate" runat="server" Text="Save/Update" OnClick="btnSaveUpdate_Click"
                                            class="btn btn-primary btnStyle"></asp:Button>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <div id="dvAppInit" runat="server" style="display: none;">
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" ReadOnly="true" TextMode="MultiLine" Style="width: 775px"></asp:TextBox>
                                        </div>
                                        <div id="dvApp1" runat="server">
                                            <asp:Label ID="lblApp1" runat="server" Text="DEO"></asp:Label>
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 550px"></asp:TextBox>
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
                                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btnStyle" OnClick="btnSubmit_Click"
                                                Text="Submit" Visible="false"></asp:Button>
                                            <asp:Button ID="btnReSubmit" runat="server" class="btn btn-primary"
                                                Text="Re-Submit" Style="display: none;"></asp:Button>
                                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                                Text="Approved" Style="display: none;"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" Style="display: none;"></asp:Button>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>

                </div>
            </div>
        </section>

    </div>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>

    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtSADate1').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            $('#txtSADate2').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtSADate3').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#txtSADate4').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        })
    </script>
    <script>
        document.getElementById("btnAddRow1").onclick = function () {
            //disable
            this.disabled = true;

            //do some validation stuff
        }
    </script>
</asp:Content>

