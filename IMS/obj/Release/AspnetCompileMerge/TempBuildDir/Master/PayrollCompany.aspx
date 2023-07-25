<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="PayrollCompany.aspx.cs" Inherits="IMS.Master.PayrollCompany" EnableEventValidation="false" %>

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
                <li class="active">Brand</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">REGISTRY</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4" style="display: none;">
                                    <div class="input-group">
                                        <span class="input-group-addon">Company Id</span>
                                        <asp:TextBox ID="txtPayrollCompanyId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Company Name</span>
                                        <asp:TextBox ID="txtPayrollCompanyName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">GST Number</span>
                                        <asp:TextBox ID="txtGstNumber" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">PST Number</span>
                                        <asp:TextBox ID="txtpstNumber" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>
                                <br />
                                <br />

                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Address</span>
                                        <asp:TextBox ID="txtAddress" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">City</span>
                                        <asp:DropDownList ID="ddlCity" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Province Name</span>
                                        <asp:TextBox ID="txtProvinceName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Postal Code</span>
                                        <asp:TextBox ID="txtPostalCode" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Phone No</span>
                                        <asp:TextBox ID="txtPhoneNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">E-Mail</span>
                                        <asp:TextBox ID="txtEmail" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Password</span>
                                        <asp:TextBox ID="txtEmailPassword" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Province Registred Prime</span>
                                        <asp:TextBox ID="txtProvinceRegistredPrime" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">WCB Account Prime</span>
                                        <asp:TextBox ID="txtWebAccountPrime" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Register Online User Name</span>
                                        <asp:TextBox ID="txtRegistrOnlineUserName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Register Online Password</span>
                                        <asp:TextBox ID="txtRegistrOnlinePassword" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4" style="display: none;">
                                    <div class="input-group">
                                        <span class="input-group-addon">Register Online Account</span>
                                        <asp:TextBox ID="txtRegistrOnlineAccount" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Payroll Number</span>
                                        <asp:TextBox ID="txtPayrollNo" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Type Of Company</span>
                                        <asp:TextBox ID="txtTypeCompany" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Corporate Business Number</span>
                                        <asp:TextBox ID="txtCorporateBusNo" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Registration Date</span>
                                        <asp:TextBox ID="txtRegistrationDate" runat="server" autocomplete="off" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">Extra Provincial Registerd</span>
                                        <asp:RadioButtonList ID="rbExtraProv" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbExtraProv_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem> Yes </asp:ListItem>
                                            <asp:ListItem> NO </asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-12" id="extra" runat="server" style="display: none; border: 1px solid black; border-radius: 25px;">
                                    <h3 class="box-title">Extra Provincial Details</h3>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Province Name</span>
                                            <asp:TextBox ID="txtExtraProvinceName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">GST Number</span>
                                            <asp:TextBox ID="txtExtraGSTNumber" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">PST Number</span>
                                            <asp:TextBox ID="txtExtraPSTNumber" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Web Account Number</span>
                                            <asp:TextBox ID="txtWebAccountNumber" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Registration Number</span>
                                            <asp:TextBox ID="txtRegistrationNumber" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Registration Date</span>
                                            <asp:TextBox ID="txtExtraRegistrationDate" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Address</span>
                                            <asp:TextBox ID="txtExtraAddress" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">City</span>
                                            <asp:DropDownList ID="ddlExtraCity" runat="server" class="select2 form-control custom-select">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Province</span>
                                            <asp:TextBox ID="txtExtraProvince" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Postal Code</span>
                                            <asp:TextBox ID="ExtraPostalCode" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Register Online User Name</span>
                                            <asp:TextBox ID="txtExtraRegistrOnlineUserName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Register Online Password</span>
                                            <asp:TextBox ID="txtExtraRegistrOnlinePassword" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-lg-12">
                                         <asp:Button ID="btnExtarDelete" runat="server" Text="Delete" class="btn btn-danger  pull-right" Style="display: none;"
                                        OnClick="btnExtarDelete_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit"
                                        class="btn btn-primary pull-right" OnClick="btnSubmit_Click"></asp:Button>
                                    </div>                                   
                                    <br />
                                    <br />
                                    <div>
                                        <asp:GridView ID="gvCompanyDetails" runat="server" AutoGenerateColumns="false"
                                            class="table table-bordered table-striped" OnRowCommand="gvCompanyDetails_RowCommand">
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
                                                <asp:TemplateField HeaderText="Payroll Company Detail ID" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPayrollCompanyId" runat="server" Text='<%# Eval("PayrollCompanyDetailID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Province Name" DataField="ProvinceName" />
                                                <asp:BoundField HeaderText="GST Number" DataField="GSTNumber" />
                                                <asp:BoundField HeaderText="PST Number" DataField="PSTNumber" />
                                                <asp:BoundField HeaderText="Web Account Number" DataField="WebAccountNumber" />
                                                <asp:BoundField HeaderText="Registration Number" DataField="RegistrationNumber" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <br />
                                <br />

                                <div class="col-sm-12">
                                    <asp:GridView ID="gvPayrollCompany" runat="server" AutoGenerateColumns="false"
                                        class="table table-bordered table-striped" OnRowCommand="gvPayrollCompany_RowCommand">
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
                                            <asp:TemplateField HeaderText="Payroll Company Id" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPayrollCompanyId" runat="server" Text='<%# Eval("PayrollCompanyId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Payroll Company Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPayrollCompanyName" runat="server" Text='<%# Eval("PayrollCompanyName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="GST Number">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblGSTNumber" runat="server" Text='<%# Eval("GSTNumber") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="PayrollNumber">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPayrollNumber" runat="server" Text='<%# Eval("PayrollNumber") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Corporate Business Number">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCorporateBusinessNumber" runat="server" Text='<%# Eval("CorporateBusinessNumber") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="TypeOfCompany">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTypeOfCompany" runat="server" Text='<%# Eval("TypeOfCompany") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%-- <asp:TemplateField HeaderText="Extra Provincial Registered">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblExtraProvincialRegistered" runat="server" Text='<%# Eval("ExtraProvincialRegistered") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="ProvinceName">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProvinceName" runat="server" Text='<%# Eval("ProvinceName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="PSTNumber">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPSTNumber" runat="server" Text='<%# Eval("PSTNumber") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="col-sm-12">
                                    <asp:Button ID="btnAdd" runat="server" Text="Add Company"
                                        class="btn btn-primary pull-left" OnClick="btnAdd_Click"></asp:Button>
                                    <asp:Button ID="btnUpdate" runat="server" Text="Update Company" class="btn btn-info"
                                        OnClick="btnUpdate_Click" Style="display: none;"></asp:Button>
                                    <asp:Button ID="btnDel" runat="server" Text="Delete Company" class="btn btn-danger" Style="display: none;"
                                        OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                    &nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" Visible="false" Style="color: Red; font-weight: bold;"></asp:Label>
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">
        $(function () {
            $(".select2").select2();
            //Date picker
            $('#txtRegistrationDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtExtraRegistrationDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>

