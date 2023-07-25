<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AuditPhoneCard.aspx.cs" Inherits="IMS.Audit.AuditPhoneCard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Phone Card Item Master</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Phone Card Item Master</h3>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="boldItem" runat="server" style="color: red; font-size: 14px">*</b> Item Name</span>
                                        <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b1" runat="server" style="color: red; font-size: 14px">*</b>Item Rate</span>
                                        <asp:TextBox ID="txtItemRate" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="clearfix">&nbsp;</div>
                            <div class="col-md-12">
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon"><b id="b2" runat="server" style="color: red; font-size: 14px">*</b>Activation Fee</span>
                                        <asp:TextBox ID="txtActivationFee" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b id="b3" runat="server" style="color: red; font-size: 14px">*</b>GST

                                        </span>
                                        <asp:TextBox ID="txtGST" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="clearfix">&nbsp;</div>

                            <div class="col-md-12">
                                <div class="col-md-3">

                                    <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" class="btn btn-primary btn-block" Font-Size="Large" Text="Save"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                        Style="display: none;"></asp:Button>
                                    <asp:Button ID="btnDel" runat="server" Text="Delete" OnClick="btnDel_Click" class="btn btn-danger" Style="display: none;"
                                        OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                </div>

                            </div>
                            <div class="col-md-12">
                                <asp:GridView ID="grdItem" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                    OnRowCommand="grdItem_RowCommand">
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
                                        <asp:TemplateField HeaderText="PhoneCard">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPhoneCard" runat="server" Text='<%# Eval("PhoneCard") %>'></asp:Label>
                                                <asp:HiddenField ID="PK_PhoneCardId" runat="server" Value='<%# Eval("PK_PhoneCardId") %>'></asp:HiddenField>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Price">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Price") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ActivationFee">
                                            <ItemTemplate>
                                                <asp:Label ID="lblActivationFee" runat="server" Text='<%# Eval("ActivationFee") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="GST">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGST" runat="server" Text='<%# Eval("GST") %>'></asp:Label>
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
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
        });
    </script>
</asp:Content>
