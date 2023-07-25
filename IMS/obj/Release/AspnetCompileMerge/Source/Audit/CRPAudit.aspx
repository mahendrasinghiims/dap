<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="CRPAudit.aspx.cs" Inherits="IMS.Audit.CRPAudit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br />
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper">
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">CRP Audit</li>
        </ol>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <a href="SSRVAudit.aspx">
                            <h3 class="box-title">CRP Audit</h3>
                        </a>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-6">
                                <asp:Label ID="lblDate" runat="server" Text="Date : "></asp:Label>

                                <div class="input-group date">
                                    <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                    <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="true"
                                        OnTextChanged="txtDate_TextChanged"
                                        ClientIDMode="Static"></asp:TextBox>
                                    <asp:TextBox ID="txtReceiptDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" AutoPostBack="True"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <asp:Label ID="Label2" runat="server" Text="Site : "></asp:Label>
                                <asp:DropDownList ID="ddlSite" AutoPostBack="true" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged"
                                    runat="server" class="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <br />
                        <br />
                        <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 660px;">
                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Cash Payout</b>&nbsp;&nbsp;</span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS3" runat="server" class="form-control" Style="height: 330px;">
                                        <asp:GridView ID="gvCS3" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm3" runat="server" Text='<%# Eval("DocNmCash") %>' Style="padding-left: 5px;"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <a href='../Audit/NewAuditCashPayout.aspx?vid=<%# Eval("DocFileLink") %>'><%# Eval("DocFileCash") %></a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Bank Drops Amount</b></span>
                                </div>
                                <div class="col-md-12">
                                    <asp:Panel ID="pCS2" runat="server" class="form-control" Style="height: 259px;">
                                        <asp:GridView ID="gvCS2" runat="server" AutoGenerateColumns="false" CssClass="table-bordered">
                                            <RowStyle Height="35" />
                                            <HeaderStyle Height="40" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;EOD" HeaderStyle-Width="300">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocNm2" runat="server" Text='<%# Eval("DocNmSD") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="&nbsp;&nbsp;Status" HeaderStyle-Width="100">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDocFile2" runat="server" Text='<%# Eval("DocFileSD") %>' Style="padding-left: 5px; height: 20px;"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemTemplate>
                                                        <a href='../Audit/AuditBankDrops.aspx?vid=<%# Eval("BankDropId") %>'><%# Eval("DocFileSD") %></a>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </div>
                                <br />
                                <br />

                            </div>

                            <div class="col-md-6">
                                <div class="col-md-12" style="text-align: center;">
                                    <span><b>Status</b></span>
                                </div>

                                <div class="col-md-12">
                                    <asp:Panel ID="pCS1" runat="server" class="form-control" Style="height: 328px;">
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <label>Cash Payout Staus</label>
                                            </div>
                                            <div class="col-md-6">
                                                <asp:Label ID="cashPayoutStatus" runat="server" Text=""></asp:Label>
                                            </div>
                                        </div>
                                        <br />
                                        <div class="col-md-12">
                                            <div class="col-md-6">
                                                <label>Bankdrop Staus</label>
                                            </div>
                                            <div class="col-md-6">
                                                <asp:Label ID="bankDropStatus" runat="server" Text=""></asp:Label>
                                            </div>

                                        </div>
                                    </asp:Panel>
                                </div>

                            </div>

                            <div class="clearfix"></div>

                        </asp:Panel>








                        <div class="col-md-12">
                            <br />
                            <%-- <asp:Panel ID="pCS" runat="server" class="form-control" Style="height: 660px;">
                                
                                
                                
                                
                                
                                
                                
                            </asp:Panel>--%>
                        </div>
                        <br />
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>
</asp:Content>

