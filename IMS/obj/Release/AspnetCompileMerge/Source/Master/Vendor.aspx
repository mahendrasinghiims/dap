<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Vendor.aspx.cs" Inherits="IMS.Master.Vendor" %>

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
            <li class="active">Vendor</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Vendor Details</h3>
                    </div>
                    <form class="form-horizontal">
                    <div class="box-body">
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Site Name</span>
                                <asp:DropDownList ID="ddlSite" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Vendor Id</span>
                                <asp:TextBox ID="txtVendorId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Vendor Name</span>
                                <asp:TextBox ID="txtVendorName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Account No</span>
                                <asp:TextBox ID="txtAccountNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Mode Of Payment</span>
                                <asp:DropDownList ID="ddlModeOfPayment" runat="server" class="select2 form-control custom-select">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Address</span>
                                <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Country</span>
                                <asp:DropDownList ID="ddlCountry" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">State</span>
                                <asp:DropDownList ID="ddlState" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">City</span>
                                <asp:DropDownList ID="ddlCity" runat="server" class="select2 form-control custom-select">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Postal Code</span>
                                <asp:TextBox ID="txtPin" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Contact No 1</span>
                                <asp:TextBox ID="txtContactNo1" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-phone"></i></span>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Contact No 2</span>
                                <asp:TextBox ID="txtContactNo2" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-phone"></i></span>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Email Id</span>
                                <asp:TextBox ID="txtEmail" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Website</span>
                                <asp:TextBox ID="txtWebsite" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-laptop"></i></span>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">User Id</span>
                                <asp:TextBox ID="txtUserId" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Sales Rep</span>
                                <asp:TextBox ID="txtSalesRep" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Sales Rep Contact No</span>
                                <asp:TextBox ID="txtSaleRepContNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Password</span>
                                <asp:TextBox ID="txtPass" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="box-footer">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary" OnClick="btnAdd_Click">
                        </asp:Button>
                         <asp:Button ID="btnCopy" runat="server" Text="Duplicate" class="btn btn-primary" OnClick="btnCopy_Click">
                        </asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"
                            Style="display: none;"></asp:Button>
                        <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                            OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')">
                        </asp:Button>&nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                        <br />
                        
                        <asp:GridView ID="gvVendor"  runat="server" AutoGenerateColumns="false" class="table table-bordered"
                            OnRowCommand="gvVendor_RowCommand">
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
                                <asp:TemplateField HeaderText="Site Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>                                        
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Site Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSiteId" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                        <asp:HiddenField ID="hfSiteId" runat="server" Value='<%# Eval("SiteId") %>'></asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVendorName" runat="server" Text='<%# Eval("VendorName") %>'></asp:Label>
                                           <asp:HiddenField ID="hfVendorId" runat="server" Value='<%# Eval("VendorId") %>'> </asp:HiddenField>
                                        <asp:HiddenField ID="hfMOPId" runat="server" Value='<%# Eval("MOPId") %>'> </asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Address">
                                    <ItemTemplate>
                                        <asp:Label ID="lblVendorAdd" runat="server" Text='<%# Eval("VendorAdd") %>'></asp:Label>
                                        <asp:HiddenField ID="hfVendorCode" runat="server" Value='<%# Eval("VendorCode") %>'></asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Country">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("Country") %>'></asp:Label>
                                        <asp:HiddenField ID="hfCountry" runat="server" Value='<%# Eval("Country") %>'></asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="State">
                                    <ItemTemplate>
                                        <asp:Label ID="lblState" runat="server" Text='<%# Eval("State") %>'></asp:Label>
                                        <asp:HiddenField ID="hfState" runat="server" Value='<%# Eval("State") %>'></asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="City">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCity" runat="server" Text='<%# Eval("City") %>'></asp:Label>
                                        <asp:HiddenField ID="hfCity" runat="server" Value='<%# Eval("City") %>'></asp:HiddenField>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Zip">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPin" runat="server" Text='<%# Eval("Pin") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contact No. 1">
                                    <ItemTemplate>
                                        <asp:Label ID="lblContact1" runat="server" Text='<%# Eval("ContactNo1") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contact No. 2">
                                    <ItemTemplate>
                                        <asp:Label ID="lblContact2" runat="server" Text='<%# Eval("ContactNo2") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email Id">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmailId" runat="server" Text='<%# Eval("EmailId") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Website">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWebsite" runat="server" Text='<%# Eval("Website") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAcNo" runat="server" Text='<%# Eval("AccountNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sales Rep">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSalesRep" runat="server" Text='<%# Eval("SalesRep") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sales Rep Contact No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSaleRepContNo" runat="server" Text='<%# Eval("SalesRepContNo") %>'></asp:Label>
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
                            </Columns>
                        </asp:GridView>
                    </div>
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
