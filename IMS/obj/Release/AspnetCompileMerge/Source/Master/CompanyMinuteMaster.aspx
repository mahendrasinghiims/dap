<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="CompanyMinuteMaster.aspx.cs" Inherits="IMS.Master.CompanyMinuteMaster" EnableEventValidation="false" %>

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
                <li class="active">Company Minute Book</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Director List</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4" style="display: none;">
                                    <div class="input-group">
                                        <span class="input-group-addon">Company Minute Book</span>
                                        <asp:TextBox ID="txtPayrollCompanyId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Frist Name</span>
                                        <asp:TextBox ID="txtFristName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Last Name</span>
                                        <asp:TextBox ID="txtLastName" runat="server" class="form-control"></asp:TextBox>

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
                                        <span class="input-group-addon">Date become director</span>
                                        <asp:TextBox ID="txtDatebecomedirector" runat="server" autocomplete="off" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Date regin director</span>
                                        <asp:TextBox ID="txtDateregindirector" runat="server" autocomplete="off" class="form-control pull-right"
                                            ClientIDMode="Static"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Status</span>
                                        <asp:TextBox ID="txtStatus" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <br />
                                <br />

                                <div class="col-sm-12">
                                    <asp:GridView ID="gvCompanyBook" runat="server" AutoGenerateColumns="false"
                                        class="table table-bordered table-striped" OnRowCommand="gvCompanyBook_RowCommand">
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
                                            <asp:TemplateField HeaderText="Company Book Id" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCompanyBookId" runat="server" Text='<%# Eval("PayrollCompanyId") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Frist Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFristName" runat="server" Text='<%# Eval("FristName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Last Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblLastName" runat="server" Text='<%# Eval("LastName") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="PhoneNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPhoneNo" runat="server" Text='<%# Eval("PhoneNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Province">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProvince" runat="server" Text='<%# Eval("Province") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                                <div class="box-header with-border">
                                    <h3 class="box-title">Shareholding List</h3>
                                </div>
                                <div class="col-sm-12" id="extra" runat="server" style="border: 1px solid black; border-radius: 25px;">
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Company Name</span>
                                            <asp:TextBox ID="txtCompanyName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">City</span>
                                            <asp:DropDownList ID="ddlSahreCity" runat="server" class="select2 form-control custom-select">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Address</span>
                                            <asp:TextBox ID="txtShareAddress" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Province</span>
                                            <asp:TextBox ID="txtShareProvinceName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Postal Code</span>
                                            <asp:TextBox ID="txtSharePostalCode" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Phone No</span>
                                            <asp:TextBox ID="txtSharePhoneNo" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">E-Mail</span>
                                            <asp:TextBox ID="txtShareEMail" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Postal Code</span>
                                            <asp:TextBox ID="txtShare2PostalCode" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Frist Name</span>
                                            <asp:TextBox ID="txtShareFristName" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Last Name</span>
                                            <asp:TextBox ID="txtShareLastName" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Shareholding Percentage </span>
                                            <asp:TextBox ID="txtShareholdingPercentage" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Effective Date</span>
                                            <asp:TextBox ID="txtEfectiveDate" runat="server" autocomplete="off" class="form-control pull-right"
                                                ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Change In Shareholding Percentage</span>
                                            <asp:TextBox ID="txtChangeInShareholdingPercentage" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Shareholding Percentage </span>
                                            <asp:TextBox ID="txtShareholdingPercentage2" runat="server" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Effective Date</span>
                                            <asp:TextBox ID="txtEffectiveDate2" runat="server" autocomplete="off" class="form-control pull-right"
                                                ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit"
                                        class="btn btn-primary pull-right" OnClick="btnSubmit_Click"></asp:Button>
                                    <div class="col-sm-12">
                                        <asp:GridView ID="gvShareHoldingList" runat="server" AutoGenerateColumns="false"
                                            class="table table-bordered table-striped" OnRowCommand="gvShareHoldingList_RowCommand">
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
                                                <asp:TemplateField HeaderText="Company Book Id" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCompanyBookId" runat="server" Text='<%# Eval("PayrollCompanyId") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Company Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCompanyName" runat="server" Text='<%# Eval("CompanyName") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Address">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAddress" runat="server" Text='<%# Eval("Address") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Province">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProvince" runat="server" Text='<%# Eval("Province") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-12">
                                <asp:Button ID="tblSaveCompanyBook" runat="server" Text="Save Book List"
                                    class="btn btn-primary pull-left" OnClick="tblSaveCompanyBook_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info"
                                    OnClick="btnUpdate_Click" Style="display: none;"></asp:Button>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" Style="display: none;"
                                    OnClick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                                &nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" Visible="false" Style="color: Red; font-weight: bold;"></asp:Label>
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
            $('#txtDatebecomedirector').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
            $('#txtDateregindirector').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });
        });
    </script>
</asp:Content>

