<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CreditCardUserMaster.aspx.cs" Inherits="IMS.Master.CreditCardUserMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            position: relative;
            display: table;
            border-collapse: separate;
            top: 1px;
            left: 0px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Credit Card User Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Credit Card User Master</h3>
                            <div class="box-body">
                                <div class="col-md-12" style="padding-top: 8px">
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">User Name</span>
                                            <asp:TextBox ID="txtUserName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Password</span>
                                            <asp:TextBox ID="txtPassword" runat="server" class="form-control" Text="12345"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12" style="padding-top: 4px">
                                    <div class="col-md-12">
                                        <div class="input-group">
                                            <span class="input-group-addon">Credit Card Name</span>
                                            <asp:CheckBoxList ID="chkCreditCardList" runat="server" CssClass="form-control" RepeatDirection="Vertical" RepeatColumns="1"></asp:CheckBoxList>

                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12" style="padding-top: 4px">
                                    <div class="col-md-4">
                                        <asp:HiddenField ID="hfSNo" runat="server"></asp:HiddenField>
                                        <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary"
                                            Text="Save" OnClick="btnSubmit_Click"></asp:Button>
                                        <asp:Button ID="btnUpdate" runat="server" Text="Update CreditCard" OnClick="btnUpdate_Click" CssClass="btn btn-success" Style="display: none;" />
                                        
                                    </div>
                                </div>
                                <div class="col-md-12" style="padding-top: 8px">
                                    <div style="width: 100%; overflow: scroll; max-height: 700px">
                                        <asp:GridView ID="gvUser" Width="100%" Height="200px" ShowHeader="true" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" OnRowCommand="gvUser_RowCommand">
                                            <EmptyDataTemplate>
                                                <div class="text-center">No record found</div>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="UserName" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUserName" runat="server" Text='<%# Eval("UserId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
        </section>
    </div>


    <script type="text/javascript">        
        $(function () {
            $('#txtEDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });

        });
    </script>

</asp:Content>
