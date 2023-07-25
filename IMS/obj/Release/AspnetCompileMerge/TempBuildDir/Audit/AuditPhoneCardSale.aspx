<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditPhoneCardSale.aspx.cs" Inherits="IMS.Audit.AuditPhoneCardSale" EnableEventValidation="false" %>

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
            debugger;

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
                <a href="DEOAudit.aspx">Phone Card Sales</a>
                <%--<small>Preview</small>--%>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <%--<li><a href="#">Forms</a></li>--%>
                
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Phone Card Sales</h3>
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
                                            ClientIDMode="Static"> </asp:TextBox>

                                        <asp:HiddenField ID="pk_SalesDocId" runat="server"></asp:HiddenField>
                                    </div>
                                </div>
                                <div class="col-md-4" style="pointer-events: none">
                                    <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                    <asp:DropDownList ID="ddlSite" runat="server" class="form-control"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-12" style="height: 20px;">
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Phone/Gift Card</span>
                                        <asp:DropDownList ID="ddlItem" runat="server" class="form-control pull-right" Style="width: 100%; height: 36px;">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <asp:Button ID="Button1" runat="server" Text="Add Item to Sale" CssClass="btn btn-success" OnClick="Button1_Click"></asp:Button>
                                </div>
                                <div class="col-md-4" style="display: none;" id="dvBack" runat="server">
                                    <asp:Button ID="btnBack" runat="server" Text="Back to Consolidate" CssClass="btn btn-success" OnClick="btnBack_Click"></asp:Button>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="gvPhoneCardSale" runat="server" AutoGenerateColumns="false" class="table table-bordered tbl" ShowFooter="true" OnRowCommand="gvPhoneCardSale_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Items">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdfItemId" runat="server" Value='<%# Eval("PK_PhoneCardId") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hfSnoDetail" runat="server" Value='<%# Eval("PhoneCardSaleVoucherDetailID") %>'></asp:HiddenField>
                                                <asp:Label ID="lblPhoneCard" runat="server" Text='<%# Eval("Item") %>' Width="200px"></asp:Label><%--PhoneCard--%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label ID="lblFT" runat="server" Text="Total"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="UPC">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUPC" runat="server" Text='<%# Eval("ItemId") %>' Width="120px"></asp:Label><%--PhoneCard--%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Price">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblPrice" runat="server" CssClass="lblPrice" Style="text-align: right; padding-right: 5px; width: 80px;" Text='<%# Eval("Price") %>' Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTotalPrice" runat="server" CssClass="lblTotalPrice" Text="0.00" Style="text-align: right; width: 80px;" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Activation Fee">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblActivationFees" runat="server" Style="text-align: right; padding-right: 5px; width: 80px;" CssClass="lblActivationFee" Text='<%# Eval("ActivationFee") %>' AutoPostBack="true" OnTextChanged="lblActivationFees_TextChanged"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTotalActivationFee" runat="server" CssClass="txtFVolume" Text="0.00" Style="text-align: right; width: 80px;" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="GST">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblGST" runat="server" Style="text-align: right; padding-right: 5px; width: 80px;" CssClass="lblGST" Text='<%# Eval("GST") %>' AutoPostBack="true" OnTextChanged="lblActivationFees_TextChanged"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTotalGST" runat="server" CssClass="lblFValueSold" Text="0.00" Style="text-align: right; width: 80px;" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Quantity">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtQuantity" CssClass="txtQuantity" runat="server" Style="text-align: right; padding-right: 5px; width: 50px;" Text='<%# Eval("Quantity") %>' Enabled="false"></asp:TextBox><%-- AutoPostBack="True" OnTextChanged="txtQuantity_TextChanged"--%>
                                                <asp:FilteredTextBoxExtender ID="fteBalanceStock" runat="server" TargetControlID="txtQuantity" FilterMode="ValidChars" FilterType="Custom" ValidChars="0123456789."></asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTotalQuantity" runat="server" CssClass="txtFBalanceStock" Text="0.00" Style="text-align: right; width: 50px;" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Price">
                                            <ItemTemplate>
                                                <asp:TextBox ID="lblTotallPrice" CssClass="lblTotallPrice" runat="server" Text='<%# Eval("Total") %>' Style="text-align: right; width: 80px;" Enabled="false"></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="lblTotal" runat="server" CssClass="lblFValueSold" Text="0.00" Style="text-align: right; width: 80px;" Enabled="false"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btngvUpdate" runat="server" CommandArgument='<%#Container.DataItemIndex %>' CommandName="gvupdate" CssClass="fa fa-edit btn btn-success" OnClientClick="return confirm('Are You Sure Want to Update.');"></asp:LinkButton>
                                                <asp:LinkButton ID="btngvDel" runat="server" CommandArgument='<%#Container.DataItemIndex %>' CommandName="gvdelete" CssClass="fa fa-trash-o btn btn-danger" OnClientClick="return confirm('Are You Sure Want to Delete.');"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div id="dvApp" runat="server">
                                        <%--<div>
                                            <asp:Label ID="lblInit" runat="server" Text="Store Supervisor"></asp:Label>
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>--%>
                                        <div>
                                            <asp:Label ID="lblInit" runat="server" Text="DEO"></asp:Label><br />
                                            <asp:TextBox ID="txtInit" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp1" runat="server" Text="Audit"></asp:Label><br />
                                            <asp:TextBox ID="txtApp1" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                        <div>
                                            <asp:Label ID="lblApp2" runat="server" Text="Management"></asp:Label><br />
                                            <asp:TextBox ID="txtApp2" runat="server" class="form-control" TextMode="MultiLine" Style="width: 450px"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                        <div class="col-md-12">

                            <div class="col-md-6">
                                <div class="box-header with-border" style="color: #00C0EF">
                                    <h3 class="box-title">Conversation On Settlement </h3>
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

                            <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                Text="Re Submit" OnClick="btnSubmit_Click"></asp:Button>
                            <asp:Button ID="btnApproved" runat="server" class="btn btn-warning"
                                Text="Approved" OnClick="btnApproved_Click"></asp:Button>&nbsp;&nbsp;
                        <asp:Button ID="btnReturn" runat="server" class="btn btn-danger"
                            Text="Return" OnClick="btnReturn_Click"></asp:Button>
                            &nbsp;<asp:Button ID="btnForwardToManagement" runat="server" class="btn btn-danger" OnClick="btnForwardToManagement_Click" Text="Forward To Management"></asp:Button>
                            <asp:Label ID="lblMsg" runat="server" Style="font-weight: bold; color: Red;"></asp:Label>
                        </div>
                    </div>

                </div>
            </div>
        </section>

    </div>
    <script type="text/javascript" src="../assets/js/phoneCard.js"></script>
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

