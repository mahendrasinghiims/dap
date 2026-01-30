<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="EODPreperation_Park.aspx.cs" Inherits="IMS.EOD.Park.EODPreperation_Park" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" Async="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">EOD Preparation</li>
            </ol>
        </section>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">EOD Preparation Park</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-3">
                                <div class="input-group date">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                    <asp:TextBox ID="txtDatePark" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" AutoPostBack="True" OnTextChanged="txtDatePark_TextChanged" ReadOnly="true">
                                    </asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-2" align="right">
                                <div class="input-group">
                                    <span class="form-control" style="border: 0px;">Total Sale :</span>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="input-group">
                                    <div class="input-group">
                                        <span class="input-group-addon">Merchandise/Item Sale <span style="color: red; font-weight: bold;">*</span> </span>
                                        <asp:TextBox ID="txtTotalSaleAmt" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte2" runat="server" TargetControlID="txtTotalSaleAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="input-group">
                                    <div class="input-group">
                                        <span class="input-group-addon">Fuel<span style="color: red; font-weight: bold;">*</span></span>
                                        <asp:TextBox ID="txtfuelAmt" runat="server" class="form-control" Style="text-align: right;"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fte1" runat="server" TargetControlID="txtfuelAmt" FilterType="Custom" FilterMode="ValidChars" ValidChars="0123456789.">
                                        </asp:FilteredTextBoxExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-md-12">
                            <div class="box box-success">
                                <div class="box-header with-border" style="color: #00A65A">
                                    <h3 class="box-title">
                                        <b>Shift Report/Merchandise Sales/Day Sheet Report/End of day Report/Car Wash Report </b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbNoSaleEOD" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvSale" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvSale_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaleSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaleFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlSale" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Shift Report" Value="Shift Report"></asp:ListItem>
                                                    <asp:ListItem Text="Merchandise Sales Pdf" Value="Merchandise Sales"></asp:ListItem>
                                                    <asp:ListItem Text="Merchandise Sales Excel" Value="Merchandise Sales"></asp:ListItem>
                                                    <asp:ListItem Text="Day sheet report" Value="Day Sheet Report"></asp:ListItem>
                                                    <asp:ListItem Text="End Of Day Report" Value="End Of Day Report"></asp:ListItem>
                                                    <asp:ListItem Text="CarWash" Value="CarWash"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblSalePhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuSale" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaleDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtSaleDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSaleDel" runat="server" Text="X" class="btn-danger" CommandName="CMDSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnSaleAttach" runat="server" Text="Attach" class="btn btn-success" CommandName="CMDSaleAttach"
                                                    OnClick="btnSaleAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none;">
                            <div class="box box-danger">
                                <div class="box-header with-border" style="color: #DD4B39">
                                    <h3 class="box-title">
                                        <b>Fuel Survey</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbFSurvey" runat="server" Text=" SURVEY MISSING"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvFuelSurvey" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvFuelSurvey_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Shift">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSurveyShift" runat="server" Text='<%# Eval("SurveyShift") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlSurvey" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Morning" Value="Morning"></asp:ListItem>
                                                    <asp:ListItem Text="Evening" Value="Evening"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelSFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblFuelPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuFuel" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtSDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSDel" runat="server" Text="X" class="btn-danger" CommandName="CMDSurveyDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnAttachSurvey" runat="server" Text="Attach" class="btn btn-danger" CommandName="CMDAttachSurvey" OnClick="btnAttachSurvey_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-primary">
                                <div class="box-header with-border" style="color: #3C8DBC">
                                    <h3 class="box-title">
                                        <b>Veeder root report/PDI - Fuel Tank Reading/Fuel Delivery/Fuel Sale Report </b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbFuel" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvFuelSale" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvFuelSale_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlFSale" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Veeder Root Report" Value="Veeder Root Report"></asp:ListItem>
                                                    <asp:ListItem Text="PDI - Fuel Tank Reading" Value="PDI - Fuel Tank Reading"></asp:ListItem>
                                                    <asp:ListItem Text="Fuel Delivery" Value="Fuel Delivery"></asp:ListItem>
                                                    <asp:ListItem Text="Fuel Sale Report" Value="Fuel Sale Report"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblFuelPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuFuel" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnDel" runat="server" Text="X" class="btn-danger" CommandName="FTDSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnAttach" runat="server" Text="Attach" class="btn btn-primary" OnClick="btnAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none;">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>Tobacco Sale</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbTSale" runat="server" Text=" No Sale" Checked="true"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvTobacco" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvTobacco_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblTPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuTobacco" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtTDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnTDel" runat="server" Text="X" class="btn-danger" CommandName="TSSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnTAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btnTAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-info">
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">
                                        <b>Lotto Sale</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbLottoSale" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvLotto" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvLotto_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLottoSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLotoFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlLSale" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Online Lotto Report" Value="Online Lotto Report"></asp:ListItem>
                                                    <%--<asp:ListItem Text="EOD" Value="EOD"></asp:ListItem>--%>
                                                    <asp:ListItem Text="Weekly Lotto Report" Value="Weekly Lotto Report"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblLotoPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuLotto" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLottoDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtLottoDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnLottoDel" runat="server" Text="X" class="btn-danger" CommandName="LSSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnLottoAttach" runat="server" Text="Attach" class="btn btn-info"
                                                    OnClick="btnLottoAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>



                        <div class="col-md-12" style="display: none;">
                            <div class="box box-success">
                                <div class="box-header with-border" style="color: #00A65A">
                                    <h3 class="box-title">
                                        <b>Milk Sale</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbMilkSale" runat="server" Text=" No Sale" Checked="true"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvMilk" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvMilk_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMilkSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMilkFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblMilkPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuMilk" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMilkDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtMilkDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMilkDel" runat="server" Text="X" class="btn-danger" CommandName="MSSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnMilkAttach" runat="server" Text="Attach" class="btn btn-success"
                                                    OnClick="btnMilkAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none;">
                            <div class="box box-danger">
                                <div class="box-header with-border" style="color: #DD4B39">
                                    <h3 class="box-title">
                                        <b>WWF</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbWWF" runat="server" Text=" No Sale" Checked="true"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvWWF" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvWWF_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWWFSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWWFFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblWWFPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuWWF" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblWWFDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtWWFDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnWWFDel" runat="server" Text="X" class="btn-danger" CommandName="WWFSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnWWFAttach" runat="server" Text="Attach" class="btn btn-danger"
                                                    OnClick="btnWWFAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>Phone Card/Gift Card</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbGCard" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvGiftCard" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvGiftCard_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGCSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGCFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblGCPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuGC" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGCDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtGCDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnGCDel" runat="server" Text="X" class="btn-danger" CommandName="GCSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnGCAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btnGCAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none">
                            <div class="box box-primary">
                                <div class="box-header with-border" style="color: #3C8DBC">
                                    <h3 class="box-title">
                                        <b>Phone Card</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbPCard" runat="server" Text=" No Sale" Checked="true"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvPhoneCard" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvPhoneCard_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPCSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPCFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblPCPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuPC" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPCDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtPCDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnPCDel" runat="server" Text="X" class="btn-danger" CommandName="PCSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnPCAttach" runat="server" Text="Attach" class="btn btn-primary"
                                                    OnClick="btnPCAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-default">
                                <div class="box-header with-border">
                                    <h3 class="box-title">
                                        <b>Credit Claim Invoices</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbCreditInv" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <div class="box-header with-border">
                                    <ul>
                                        <li style="color: #DD4B39">Credit claim invoice - Invoice required a claim number  </li>

                                    </ul>
                                    ClaimNo
                                    <asp:RadioButtonList ID="rbclaim" runat="server" Height="16px" RepeatDirection="Horizontal" Width="190px" AutoPostBack="True" OnSelectedIndexChanged="rbclaim_SelectedIndexChanged">
                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                        <asp:ListItem Value="2" Selected="True">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div id="invoice" runat="server">
                                    <asp:GridView ID="gvCreditInv" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                        class="table table-bordered" ShowHeader="true"
                                        OnRowCommand="gvCreditInv_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                    <asp:Label ID="lblEodfile" runat="server" Text='<%# Eval("EODFileID") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="EOD File Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:DropDownList ID="ddlInvoiceType" runat="server" CssClass="form-control">
                                                        <asp:ListItem Text="Credit Claim invoice" Value="CreditInvoice"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Physical File Name">
                                                <ItemTemplate>
                                                    <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                        <asp:Label ID="lblInvPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:FileUpload ID="fuCreInv" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="File Group">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFileGroup" runat="server" Text='<%# Eval("FileGroup") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtFileGroup" runat="server" class="form-control" Width="80px"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="fteFilegroup" runat="server" TargetControlID="txtFileGroup" FilterType="Custom" FilterMode="ValidChars" ValidChars="123456789">
                                                    </asp:FilteredTextBoxExtender>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remarks">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblInvDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtInvDesc" runat="server" class="form-control"></asp:TextBox>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnInvDel" runat="server" Text="X" class="btn-default" CommandName="CPISaleDelete" CommandArgument='<%# Container.DataItemIndex %>' />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Button ID="btnCreditInvAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnCreditInvAttach_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-default">
                                <div class="box-header with-border">
                                    <h3 class="box-title">
                                        <b>Purchases/Invoices</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbPurchInv" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <div class="box-header with-border">
                                    <ul>
                                        <li style="color: #00A65A">Purchase invoices - Regular store purchases invoices </li>
                                        <li style="color: #3C8DBC">Return Credit invoice - Non claimed return invoices only for example - Tobacco and lotto returns only  </li>
                                        <li style="color: #F39C12">Other credits/Return non claim invoices - Any return which does not required a claim or follow up for example - Old dutch, Redbull, Fritolay return invoices whose credits were issued at the same time   </li>
                                    </ul>
                                </div>
                                <asp:GridView ID="gvInv" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvInv_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                <asp:Label ID="lblEodfile" runat="server" Text='<%# Eval("EODFileID") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlInvoiceType" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Purchase/Invoice" Value="Purchase/Invoice"></asp:ListItem>
                                                    <asp:ListItem Text="Return Credit Invoice" Value="ReturnInvoice"></asp:ListItem>
                                                    <asp:ListItem Text="Other Credit/Return Non Claim Invoice" Value="OtherInvoice"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblInvPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuInv" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="File Group">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFileGroup" runat="server" Text='<%# Eval("FileGroup") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtFileGroup" runat="server" class="form-control" Width="80px"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteFilegroup" runat="server" TargetControlID="txtFileGroup" FilterType="Custom" FilterMode="ValidChars" ValidChars="123456789">
                                                </asp:FilteredTextBoxExtender>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInvDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtInvDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnInvDel" runat="server" Text="X" class="btn-default" CommandName="PISaleDelete" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnInvAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnInvAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-success">
                                <div class="box-header with-border" style="color: #00A65A">
                                    <h3 class="box-title">
                                        <b>Bank Drops</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbBankDrop" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvBankDrops" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvBankDrops_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBDSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBDFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblBDPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuBD" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBDDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtBDDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnBDDel" runat="server" Text="X" class="btn-danger" CommandName="BDSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnBDAttach" runat="server" Text="Attach" class="btn btn-success"
                                                    OnClick="btnBDAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>Bulloach Calculations</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="CheckBox1" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvBullaoch" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvBullaoch_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBullaochSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBullaochFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlBulloachSale" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="PDI - Bulloach Components" Value="PDI - Bulloach Components"></asp:ListItem>
                                                    <asp:ListItem Text="PDI - Bulloach Sales Summary" Value="PDI - Bulloach Sales Summary"></asp:ListItem>
                                                    <asp:ListItem Text="PDI - Skip the Dishes" Value="PDI - Skip the Dishes"></asp:ListItem>
                                                    <asp:ListItem Text="PDI – Calculations" Value="PDI – Calculations"></asp:ListItem>
                                                    <asp:ListItem Text="PDI – Other" Value="PDI – Other"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblBullaochPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuBullaoch" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBullaochDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtBullaochDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnBullaochDel" runat="server" Text="X" class="btn-danger" CommandName="MSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnBullaochAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btnBullaochAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12" style="display: none;">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>Skip/Uber and Doordash Sale Report </b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbSkipSale" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvSkipSale" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvSkipSale_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSkipSaleSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSkipSaleFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblSkipSalePhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuSkipSale" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSkipSaleDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtSkipSaleDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSkipSaleDel" runat="server" Text="X" class="btn-danger" CommandName="MSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnSkipSaleAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btnSkipSaleAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>Misc/Return Claim Under Process</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbMisc" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <div class="box-header with-border">
                                    <ul>
                                        <li style="color: #DD4B39">Return claim under process - Lotto and Tobacco return packing slips and delivery documents only  </li>

                                    </ul>
                                </div>
                                <asp:GridView ID="gvMisc" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvMisc_RowCommand">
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
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblMiscPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuMisc" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtMiscDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnMiscDel" runat="server" Text="X" class="btn-danger" CommandName="MSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnMiscAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btnMiscAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-warning">
                                <div class="box-header with-border" style="color: #F39C12">
                                    <h3 class="box-title">
                                        <b>EFT Notification</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbEFT" runat="server" Text=" No Sale"></asp:CheckBox>
                                    &nbsp;&nbsp;
                                    
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;EFT From Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:TextBox ID="txteftDate" runat="server" class="form-control pull-right" ClientIDMode="Static">
                                        </asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;EFT To Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:TextBox ID="txtToDate" runat="server" class="form-control pull-right" ClientIDMode="Static">
                                        </asp:TextBox>
                                    </div>
                                </div>
                                <asp:GridView ID="gvEFT" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true" OnRowCommand="gveft_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lbleftSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lbleftFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lbleftPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fueft" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lbleftDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txteftDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btneftDel" runat="server" Text="X" class="btn-danger" CommandName="MeftDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btneftAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                    OnClick="btneftAttach_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="box box-default">
                                <div class="box-header with-border">
                                    <h3 class="box-title">
                                        <b>Physical Counting Slips/Back Office Physical Count Slips</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="CheckBox2" runat="server" Text=" No Sale"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvPhysical" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvPhysical_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPhySNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                <asp:Label ID="lblPhyEodfile" runat="server" Text='<%# Eval("EODFileID") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPhyFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlShift" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Shift 1" Value="Shift1"></asp:ListItem>
                                                    <asp:ListItem Text="Shift 2" Value="Shift2"></asp:ListItem>
                                                    <asp:ListItem Text="Shift 3" Value="Shift3"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblInvPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuPhysical" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPhysiaclDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtPhysiaclDesc" runat="server" class="form-control"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnPhysiaclDesc" runat="server" Text="X" class="btn-danger" CommandName="PhyDelete" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnPhysiaclCounting" runat="server" Text="Attach" class="btn btn-info" OnClick="btnPhysiaclCounting_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <div class="col-md-2">
                                <asp:Label ID="lblcomment" runat="server" Text="General Comment"></asp:Label>
                            </div>
                            <div class="col-md-3">

                                <asp:TextBox ID="txtGeneralComment" runat="server" Width="600px" Height="30px" TextMode="MultiLine"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-12">
                            <hr />
                            <div class="form-group">
                                <asp:CheckBox ID="cbRemarks" runat="server" Text="&nbsp;I declare that all relevant documents have been scanned and placed on cloud for Data Entry of EOD."
                                    CssClass="minimal" />
                            </div>
                        </div>

                        <div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                            &nbsp;&nbsp;<asp:CheckBox ID="cbStuck" runat="server" Text="&nbsp;EOD Failure"
                                CssClass="minimal" />
                        </div>
                        <%--<div class="box-footer">
                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary" Text="Submit" OnClick="btnSubmit_Click"
                                Style="display: none;"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning" Text="Approved"
                                Style="display: none;"></asp:Button>&nbsp;&nbsp;
                            <asp:Button ID="btnReturn" runat="server" class="btn btn-danger" Text="Return" Style="display: none;">
                            </asp:Button>&nbsp;&nbsp;
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>--%>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtDatePark').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txteftDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtToDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>
