<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="City.aspx.cs" Inherits="IMS.Master.City" %>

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
            <li class="active">City</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            City Master</h3>
                    </div>
                    <form class="form-horizontal">
                    <div class="box-body">
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Country Name</span>
                                <asp:DropDownList ID="ddlCountryId" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlCountryId_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">State Name</span>
                                <asp:DropDownList ID="ddlStateId" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlStateId_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4" style="display: none;">
                            <div class="input-group">
                                <span class="input-group-addon">City Id</span>
                                <asp:TextBox ID="txtCityId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4" style="display: none;">
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4" style="display: none;">
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">City Name</span>
                                <asp:TextBox ID="txtCityNm" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                            </div>
                        </div>
                        <br />
                    </div>
                    <div class="box-footer">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary" OnClick="btnAdd_Click">
                        </asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                            Style="display: none;"></asp:Button>
                        <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                            OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')">
                        </asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                    </div>
                    <asp:GridView ID="gvCity" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                        OnRowCommand="gvCity_RowCommand">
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
                            <asp:TemplateField HeaderText="Country Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblCountNm" runat="server" Text='<%# Eval("CountryNm") %>'></asp:Label>
                                    <asp:HiddenField ID="hfCountId" runat="server" Value='<%# Eval("CountryId") %>'>
                                    </asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="State Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNm" runat="server" Text='<%# Eval("StateNm") %>'></asp:Label>
                                    <asp:HiddenField ID="hfSId" runat="server" Value='<%# Eval("StateId") %>'></asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="City Id" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblCId" runat="server" Text='<%# Eval("CityId") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="City Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblCNm" runat="server" Text='<%# Eval("CityName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </form>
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
