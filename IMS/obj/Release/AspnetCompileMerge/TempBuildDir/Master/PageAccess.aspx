<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="PageAccess.aspx.cs" Inherits="IMS.Master.PageAccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
            <li class="active">User Access</li>
        </ol>
        </section>
    <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            User Access</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <span class="input-group-addon">Select Menu:</span>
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
                                    <span class="input-group-addon">*Menu:</span>
                                    <asp:DropDownList ID="cmbMenu" runat="server" CssClass="select2 form-control custom-select"
                                        AutoPostBack="True" OnSelectedIndexChanged="cmbMenu_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <asp:CheckBox ID="chkAccess" runat="server" Checked="True" Text="Access" AutoPostBack="True"
                                        Enabled="False" />
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <asp:Label ID="Label1" runat="server" Text="Village" Font-Bold="True" Style="display: none;"></asp:Label>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <span class="input-group-addon">*Designation</span>
                                    <asp:DropDownList ID="cmbUser" runat="server" CssClass="select2 form-control custom-select"
                                        AutoPostBack="True" OnSelectedIndexChanged="cmbUser_SelectedIndexChanged">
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
                            <div class="col-sm-6">
                                <div class="input-group">
                                    <span class="input-group-addon">Select Sub Menu:</span>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="input-group">
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-sm-12">
                                <div class="input-group">
                                    <asp:Panel ID="panelgrid" Direction="LeftToRight" runat="server" class="form-control"
                                        ScrollBars="Both" Height="350px" Width="540px">
                                        <asp:DataGrid ID="grdSelect" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                                            BorderStyle="Solid" BorderColor="#999999" GridLines="Vertical" PageSize="100"
                                            CellPadding="3" DataKeyField="component_id" BorderWidth="1px" CssClass="table table-bordered table-striped"
                                            SelectedItemStyle-Font-Italic="false" Visible="False">
                                            <Columns>
                                                <asp:TemplateColumn>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_dept" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="False">
                                                    <HeaderTemplate>
                                                        Component ID
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="StoreID" Text='<%# DataBinder.Eval (Container.DataItem, "component_id") %>'
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:BoundColumn DataField="component_Name" HeaderText="Component Name"></asp:BoundColumn>
                                                <asp:TemplateColumn HeaderText="Read">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Read" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="false" HeaderText="Add">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Add" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="false" HeaderText="Modify">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Modify" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="false" HeaderText="Delete">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Delete" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="false" HeaderText="Export">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Export" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn Visible="false" HeaderText="Print">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Print" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                            </Columns>
                                            <PagerStyle VerticalAlign="Top" NextPageText="Next" Font-Bold="True" Visible="False"
                                                PrevPageText="Prev" HorizontalAlign="Left" Mode="NumericPages"></PagerStyle>
                                            <SelectedItemStyle Font-Italic="False" />
                                        </asp:DataGrid>
                                    </asp:Panel>
                                </div>
                            </div>
                            <br />
                            <br />
                            <div class="col-sm-4">
                                <div class="input-group">
                                    <asp:Label ID="Label7" runat="server" ForeColor="Red" Width="382px"></asp:Label>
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
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" Width="63px"
                                        OnClick="btnSave_Click" />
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
