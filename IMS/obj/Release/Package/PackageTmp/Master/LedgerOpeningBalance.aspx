<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="LedgerOpeningBalance.aspx.cs" Inherits="IMS.Master.LedgerOpeningBalance" %>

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
            <li class="active">Ledger Opening Balance</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Ledger Opening Balance</h3>
                    </div>
                    <form class="form-horizontal">
                        <center>
                                <div style="width:30%;">
                                      <div class="input-group">
                                         <span class="input-group-addon">As On:</span>
                                          <asp:TextBox ID="txtAsOnDate" runat="server" class="form-control" ClientIDMode="Static"></asp:TextBox>
                                      </div>
                                  </div>
                            </center>
                        <hr />
                  
                    <div class="box-body">
                        <div class="col-sm-4" >
                            <div class="input-group">
                                <span class="input-group-addon">Account Group:</span>
                                <asp:DropDownList ID="ddlAccountGroup" CssClass="form-control" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlAccountGroup_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                        </div>
                        <br />
                    </div>
                             
                    <div class="box-footer">
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="btn btn-primary pull-left" ></asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: green; font-weight: bold;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <hr />
                        <div class="row">
                             <div class="col-sm-4" style="float:right;">
                            <div class="input-group" >
                                   <span class="input-group-addon">Search:</span>
                                <asp:TextBox ID="txtSearch" runat="server" class="form-control" AutoPostBack="true"></asp:TextBox>
                            </div>
                        </div>
                        </div>
                        <div>
                            <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>
                                    <asp:TemplateField HeaderText="SNo">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Hidden Fields" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLedgerId" runat="server"  Text='<%# Eval("LedgerId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Item Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLedgerAccountName" runat="server"  Text='<%# Eval("LedgerAccountName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                         <asp:TemplateField HeaderText="Debit Amount">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblLedgerDebitOpeningAmount" runat="server" class="form-control" Text='<%# Eval("LedgerDebitOpeningAmount") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                       <asp:TemplateField HeaderText="Credit Amount">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblLedgerCreditOpeningAmount" runat="server" class="form-control" Text='<%# Eval("LedgerCreditOpeningAmount") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-sm-6">
                        </div>
                    </div>
                    </form>
                </div>
            </div>
        </div>
        </section>
    </div>
    <script>
        $(function () {
            //Date picker
            $('#txtAsOnDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
</asp:Content>
