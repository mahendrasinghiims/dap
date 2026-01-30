<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="MiscDocument.aspx.cs" Inherits="IMS.EOD.MiscDocument" Async="true" %>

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
    <iframe width="174" height="189" name="gToday:normal:agenda.js" id="gToday:normal:agenda.js"
        src="../CalenderDate/ipopeng.htm" scrolling="no" frameborder="0" style="visibility: visible; z-index: 999; position: absolute; top: -500px; left: -500px;"></iframe>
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
                                    <div class="input-group date" style="left: 0px; top: 1px">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right"
                                            ClientIDMode="Static" AutoPostBack="true" OnTextChanged="txtDate_TextChanged" ></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="input-group date">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Type&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <asp:DropDownList ID="ddlType" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlType_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvMisc" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true" OnRowCommand="gvMisc_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                <asp:HiddenField ID="hdneodid" runat="server" Value='<%# Eval("EODFileID") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMiscFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <%-- <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">                                                   

                                                </a>--%>
                                                <a href='<%# IMS.OneDriveApiUploader.GetDownloadUrl(Eval("SaleLink").ToString()) %>' target="_blank">
                                                    <asp:Label ID="lblMiscPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label>
                                                </a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSaleDel" runat="server" Text="X" class="btn-danger" CommandName="CMDSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                            </div>
                            <div class="col-md-12">
                                <asp:FileUpload ID="fileupload" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                            </div>
                            <div class="col-md-12" id="pnl1" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlSale" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSale_SelectedIndexChanged" CssClass="form-control">
                                        <asp:ListItem Text="Shift Report" Value="Shift Report"></asp:ListItem>
                                        <asp:ListItem Text="Merchandise Sales Pdf" Value="Merchandise Sales"></asp:ListItem>
                                        <asp:ListItem Text="Merchandise Sales Excel" Value="Merchandise Sales"></asp:ListItem>
                                        <asp:ListItem Text="Day sheet report" Value="Day Sheet Report"></asp:ListItem>
                                        <asp:ListItem Text="End Of Day Report" Value="End Of Day Report"></asp:ListItem>
                                        <asp:ListItem Text="CarWash" Value="CarWash"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnSaleAttach" runat="server" Text="Attach" class="btn btn-success" CommandName="CMDSaleAttach"
                                        OnClick="btnSaleAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl2" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlFSale" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Veeder Root Report" Value="Veeder Root Report"></asp:ListItem>
                                        <asp:ListItem Text="PDI - Fuel Tank Reading" Value="PDI - Fuel Tank Reading"></asp:ListItem>
                                        <asp:ListItem Text="Fuel Delivery" Value="Fuel Delivery"></asp:ListItem>
                                        <asp:ListItem Text="Fuel Sale Report" Value="Fuel Sale Report"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnAttach" runat="server" Text="Attach" class="btn btn-primary" OnClick="btnAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl3" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlLSale" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Online Lotto Report" Value="Online Lotto Report"></asp:ListItem>
                                        <asp:ListItem Text="Weekly Lotto Report" Value="Weekly Lotto Report"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnLottoAttach" runat="server" Text="Attach" class="btn btn-info"
                                        OnClick="btnLottoAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl4" runat="server" visible="false">
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnGCAttach" runat="server" Text="Attach" class="btn btn-warning"
                                        OnClick="btnGCAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl5" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlCreInvoiceType" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Credit Claim invoice" Value="CreditInvoice"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnCreditInvAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnCreditInvAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl6" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlInvoiceType" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Purchase/Invoice" Value="Purchase/Invoice"></asp:ListItem>
                                        <asp:ListItem Text="Return Credit Invoice" Value="ReturnInvoice"></asp:ListItem>
                                        <asp:ListItem Text="Other Credit/Return Non Claim Invoice" Value="OtherInvoice"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnInvAttach" runat="server" Text="Attach" class="btn btn-info" OnClick="btnInvAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl7" runat="server" visible="false">
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnBDAttach" runat="server" Text="Attach" class="btn btn-success"
                                        OnClick="btnBDAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl8" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlBulloachSale" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="PDI - Bulloach Components" Value="PDI - Bulloach Components"></asp:ListItem>
                                        <asp:ListItem Text="PDI - Bulloach Sales Summary" Value="PDI - Bulloach Sales Summary"></asp:ListItem>
                                        <asp:ListItem Text="PDI - Skip the Dishes" Value="PDI - Skip the Dishes"></asp:ListItem>
                                        <asp:ListItem Text="PDI – Calculations" Value="PDI – Calculations"></asp:ListItem>
                                        <asp:ListItem Text="PDI – Other" Value="PDI – Other"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnBullaochAttach" runat="server" Text="Attach" class="btn btn-warning"
                                        OnClick="btnBullaochAttach_Click" />
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl9" runat="server" visible="false">
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                </div>
                            </div>
                            <div class="col-md-12" id="pnl10" runat="server" visible="false">
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlShift" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Shift 1" Value="Shift1"></asp:ListItem>
                                        <asp:ListItem Text="Shift 2" Value="Shift2"></asp:ListItem>
                                        <asp:ListItem Text="Shift 3" Value="Shift3"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnPhysiaclCounting" runat="server" Text="Attach" class="btn btn-info" OnClick="btnPhysiaclCounting_Click" />
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                </div>
                                <div class="col-md-3">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="btn btn-info" OnClick="btnSubmit_Click" />
                                </div>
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
