<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CashPayoutStatus.aspx.cs" Inherits="IMS.EOD.CashPayoutStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">

        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Cash Payout Status</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Cash Payout Status</h3>
                        </div>
                        <!-- /.box-header -->

                        <div class="box-body">
                            <div class="col-md-12">
                                <asp:GridView ID="gvStatus" runat="server" AutoGenerateColumns="false" class="table table-bordered">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pending Since">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPendingSince" runat="server" Text='<%# Eval("StrTransactionDocDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sales Doc No">
                                            <ItemTemplate>
                                                <a id="alink" href='../EOD/CashPayout.aspx?vid=<%# Eval("EODCashpayoutId") %>'>
                                                    <asp:Label ID="lblDocNo" runat="server" Text='<%# Eval("TransactionDocId") %>'></asp:Label></a>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSite" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Cash Recieved">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotQty" runat="server" Text='<%# Eval("CashRecieved") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pay Out">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTotAmt" runat="server" Text='<%# Eval("TotalPayout") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Status">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("StrStatus") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Initiated By">
                                            <ItemTemplate>
                                                <asp:Label ID="lblInitBy" runat="server" Text='<%# Eval("InitiateBy") %>'></asp:Label>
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
</asp:Content>
