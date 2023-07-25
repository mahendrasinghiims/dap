<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Employee.aspx.cs" Inherits="IMS.Master.Employee" %>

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
            <li class="active">Employee</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Employee Details</h3>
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
                                <span class="input-group-addon">Site Name</span>
                                <asp:DropDownList ID="ddlSiteId" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlSiteId_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Employee Id</span>
                                <asp:TextBox ID="txtEmpId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Employee Name</span>
                                <asp:TextBox ID="txtEmpName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Last Name</span>
                                <asp:TextBox ID="txtEmpLastName" runat="server" class="form-control"></asp:TextBox>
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
                                <span class="input-group-addon">Contact No</span>
                                <asp:TextBox ID="txtContactNo" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-phone"></i></span>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Email Id</span>
                                <asp:TextBox ID="txtEmail" runat="server" class="form-control"></asp:TextBox>
                                <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Department</span>
                                <asp:DropDownList ID="ddlDepartment" runat="server" class="select2 form-control custom-select"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Designation</span>
                                <asp:DropDownList ID="ddlDesig" runat="server" class="select2 form-control custom-select">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Role</span>
                                <asp:DropDownList ID="ddlRole" runat="server" class="select2 form-control custom-select">
                                </asp:DropDownList>
                            </div>
                        </div>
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
                    <div class="box">
                        <div class="box-body">
                            <asp:GridView ID="gvEmp" runat="server" AutoGenerateColumns="false" class="table table-bordered table-striped"
                                OnRowCommand="gvEmp_RowCommand">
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
                                            <asp:HiddenField ID="hfVendorId" runat="server" Value='<%# Eval("VendorId") %>'>
                                            </asp:HiddenField>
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
                                            <asp:Label ID="lblEmpNm" runat="server" Text='<%# Eval("EmpNm")+ " " + Eval("EmpLastName")%>'></asp:Label>
                                            <asp:HiddenField ID="hfEmpId" runat="server" Value='<%# Eval("EmpId") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="hfEmpLastName" runat="server" Value='<%# Eval("EmpLastName") %>'></asp:HiddenField>
                                            <asp:HiddenField ID="hfEmpFirstName" runat="server" Value='<%# Eval("EmpNm") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Address">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAddress" runat="server" Text='<%# Eval("EmpAdd") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Country">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("CountryNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfCountry" runat="server" Value='<%# Eval("Country") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="State">
                                        <ItemTemplate>
                                            <asp:Label ID="lblState" runat="server" Text='<%# Eval("StateNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfState" runat="server" Value='<%# Eval("State") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="City">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCity" runat="server" Text='<%# Eval("CityNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfCity" runat="server" Value='<%# Eval("City") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Zip">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPin" runat="server" Text='<%# Eval("Pin") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Contact No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblContact" runat="server" Text='<%# Eval("ContactNo") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Email Id">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmailId" runat="server" Text='<%# Eval("EmailId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Department">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDept" runat="server" Text='<%# Eval("DepartmentNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfDept" runat="server" Value='<%# Eval("DepartmentId") %>'>
                                            </asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Designation">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDesig" runat="server" Text='<%# Eval("DesignationNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfDesig" runat="server" Value='<%# Eval("DesignationId") %>'>
                                            </asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Role">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRole" runat="server" Text='<%# Eval("RoleNm") %>'></asp:Label>
                                            <asp:HiddenField ID="hfRole" runat="server" Value='<%# Eval("RoleId") %>'></asp:HiddenField>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <!-- /.box-body -->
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
