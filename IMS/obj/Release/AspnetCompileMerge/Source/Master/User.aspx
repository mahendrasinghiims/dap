<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="User.aspx.cs" Inherits="IMS.Master.User" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function checkunchkall(item) {
            if (item.checked == true) {
                var dc = document.getElementById('dlSite');

                var oInput = dc.getElementsByTagName("input");
                for (var i = 0; i < oInput.length; i++) {
                    if (oInput[i].type.toLowerCase() == "checkbox") {
                        oInput[i].checked = true;
                    }
                }
            }
            else {
                var dc = document.getElementById('dlSite');

                var oInput = dc.getElementsByTagName("input");
                for (var i = 0; i < oInput.length; i++) {
                    if (oInput[i].type.toLowerCase() == "checkbox") {
                        oInput[i].checked = false;
                    }
                }
            }
        }
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">User</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Create User</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Brand Name</span>
                                        <asp:DropDownList ID="ddlVendorId" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlVendorId_SelectedIndexChanged">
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
                                        <span class="input-group-addon">Site Name</span>
                                        <asp:DropDownList ID="ddlSiteId" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlSiteId_SelectedIndexChanged">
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
                                        <span class="input-group-addon">Employee Name</span>
                                        <asp:DropDownList ID="ddlEmpName" runat="server" class="select2 form-control custom-select">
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
                                        <span class="input-group-addon">User Id</span>
                                        <asp:TextBox ID="txtUserId" runat="server" class="form-control"></asp:TextBox>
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
                                        <span class="input-group-addon">Password</span>
                                        <asp:TextBox ID="txtPwd" runat="server" class="form-control" Text="12345" ReadOnly="true"></asp:TextBox>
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
                                <div class="col-sm-12" >
                                    <asp:Panel ID="pnlSite" runat="server" CssClass="form-control" Style="min-height: 100px;">
                                        <asp:CheckBox ID="chkAll" runat="server" Text="All" Checked="true" onclick="checkunchkall(this);"></asp:CheckBox>
                                        <asp:DataList ID="dlSite" runat="server" RepeatColumns="8" RepeatLayout="Table" ClientIDMode="Static">
                                            <ItemTemplate>
                                                <table>
                                                    <tr>
                                                        <td style="padding-left: 5px; padding-right: 5px;">
                                                            <asp:CheckBox ID="cbSite" runat="server" Text='<%# Eval("SiteName") %>' Checked="true" CssClass="checkBoxClass"></asp:CheckBox>
                                                            <asp:HiddenField ID="hfSite" runat="server" Value='<%# Eval("SiteCode") %>'></asp:HiddenField>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </asp:Panel>
                                </div>

                                <br />
                            </div>
                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                                    Style="display: none;"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                                    OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>&nbsp;&nbsp;<asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                            </div>
                            <hr />
                            <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="false" class="table table-bordered"
                                OnRowDataBound="OnRowDataBound" OnRowCommand="gvUsers_RowCommand">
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
                                    <asp:TemplateField HeaderText="Brand Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblVendorNm" runat="server" Text='<%# Eval("VendorNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfVendorId" runat="server" Value='<%# Eval("CompId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Site Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteNm" runat="server" Text='<%# Eval("SiteNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfSiteId" runat="server" Value='<%# Eval("SiteId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Employee Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmpNm" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                                            <asp:HiddenField ID="hfEmpId" runat="server" Value='<%# Eval("EmpId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="User Id">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUId" runat="server" Text='<%# Eval("UserId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Password">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPwd" runat="server" Text='<%# Eval("UserPwd") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Decrypted Password" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDecrypt" runat="server" Text='<%# Eval("UserPwd") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Site Access">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteInfoNm" runat="server" Text='<%# Eval("SiteInfoNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfSiteInfo" runat="server" Value='<%# Eval("SiteInfo") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="VendorId" HeaderText="Vendor Id" />
        <asp:BoundField DataField="SiteId" HeaderText="Site Id" />
        <asp:BoundField DataField="EmpName" HeaderText="Employee Name" />
        <asp:BoundField DataField="UserId" HeaderText="User Id" />
        <asp:BoundField DataField="UserPwd" HeaderText="Password" />
        <asp:BoundField DataField="UserPwd" HeaderText="Desrypted Password" Visible="false"/>--%>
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
