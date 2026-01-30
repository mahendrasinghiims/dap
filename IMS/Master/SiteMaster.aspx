<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="SiteMaster.aspx.cs" Inherits="IMS.Master.SiteMaster" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode;

            // Allow only numbers (0-9)
            if (charCode < 48 || charCode > 57) {
                evt.preventDefault();
                return false;
            }
            return true;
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
                <li class="active">Site</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <h3 class="box-title">Site Details</h3>
                        </div>
                        <form class="form-horizontal">
                            <div class="box-body">
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Brand Name</span>
                                        <asp:DropDownList ID="ddlBrand" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <%--<div class="col-sm-6">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Site
                                    Code</span>
                                        <asp:TextBox ID="txtSiteCode" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />--%>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Code</span>
                                        <asp:TextBox ID="txtSiteCodeByVendor" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Name</span>
                                        <asp:TextBox ID="txtSiteName" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-12">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Address</span>
                                        <asp:TextBox ID="txtSiteAddress" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Country</span>
                                        <asp:DropDownList ID="ddlCountry" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="True" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;State</span>
                                        <asp:DropDownList ID="ddlState" runat="server" class="select2 form-control custom-select"
                                            AutoPostBack="True" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;City</span>
                                        <asp:DropDownList ID="ddlCity" runat="server" class="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Postal Code</span>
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
                                        <asp:TextBox ID="txtEmailId" runat="server" class="form-control"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Password</span>
                                        <asp:TextBox ID="txtPassword" runat="server" class="form-control"></asp:TextBox>

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Company Name</span>
                                        <asp:DropDownList ID="ddlCompany" runat="server" class="select2 form-control custom-select"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Opening Time</span>
                                        <asp:DropDownList ID="ddlOpenTime" runat="server" class="form-control">
                                            <asp:ListItem Value="12:00:00 AM" Text="12:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="12:30:00 AM" Text="12:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="01:00:00 AM" Text="01:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="01:30:00 AM" Text="01:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="02:00:00 AM" Text="02:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="02:30:00 AM" Text="02:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="03:00:00 AM" Text="03:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="03:30:00 AM" Text="03:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="04:00:00 AM" Text="04:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="04:30:00 AM" Text="04:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="05:00:00 AM" Text="05:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="05:30:00 AM" Text="05:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="06:00:00 AM" Text="06:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="06:30:00 AM" Text="06:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="07:00:00 AM" Text="07:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="07:30:00 AM" Text="07:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="08:00:00 AM" Text="08:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="08:30:00 AM" Text="08:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="09:00:00 AM" Text="09:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="09:30:00 AM" Text="09:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="10:00:00 AM" Text="10:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="10:30:00 AM" Text="10:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="11:00:00 AM" Text="11:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="11:30:00 AM" Text="11:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="12:00:00 PM" Text="12:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="12:30:00 PM" Text="12:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="01:00:00 PM" Text="01:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="01:30:00 PM" Text="01:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="02:00:00 PM" Text="02:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="02:30:00 PM" Text="02:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="03:00:00 PM" Text="03:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="03:30:00 PM" Text="03:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="04:00:00 PM" Text="04:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="04:30:00 PM" Text="04:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="05:00:00 PM" Text="05:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="05:30:00 PM" Text="05:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="06:00:00 PM" Text="06:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="06:30:00 PM" Text="06:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="07:00:00 PM" Text="07:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="07:30:00 PM" Text="07:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="08:00:00 PM" Text="08:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="08:30:00 PM" Text="08:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="09:00:00 PM" Text="09:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="09:30:00 PM" Text="09:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="10:00:00 PM" Text="10:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="10:30:00 PM" Text="10:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="11:00:00 PM" Text="11:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="11:30:00 PM" Text="11:30:00 PM"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Closing Time</span>
                                        <asp:DropDownList ID="ddlCloseTime" runat="server" class="form-control">
                                            <asp:ListItem Value="12:00:00 AM" Text="12:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="12:30:00 AM" Text="12:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="01:00:00 AM" Text="01:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="01:30:00 AM" Text="01:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="02:00:00 AM" Text="02:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="02:30:00 AM" Text="02:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="03:00:00 AM" Text="03:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="03:30:00 AM" Text="03:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="04:00:00 AM" Text="04:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="04:30:00 AM" Text="04:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="05:00:00 AM" Text="05:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="05:30:00 AM" Text="05:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="06:00:00 AM" Text="06:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="06:30:00 AM" Text="06:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="07:00:00 AM" Text="07:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="07:30:00 AM" Text="07:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="08:00:00 AM" Text="08:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="08:30:00 AM" Text="08:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="09:00:00 AM" Text="09:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="09:30:00 AM" Text="09:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="10:00:00 AM" Text="10:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="10:30:00 AM" Text="10:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="11:00:00 AM" Text="11:00:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="11:30:00 AM" Text="11:30:00 AM"></asp:ListItem>
                                            <asp:ListItem Value="12:00:00 PM" Text="12:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="12:30:00 PM" Text="12:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="01:00:00 PM" Text="01:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="01:30:00 PM" Text="01:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="02:00:00 PM" Text="02:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="02:30:00 PM" Text="02:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="03:00:00 PM" Text="03:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="03:30:00 PM" Text="03:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="04:00:00 PM" Text="04:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="04:30:00 PM" Text="04:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="05:00:00 PM" Text="05:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="05:30:00 PM" Text="05:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="06:00:00 PM" Text="06:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="06:30:00 PM" Text="06:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="07:00:00 PM" Text="07:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="07:30:00 PM" Text="07:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="08:00:00 PM" Text="08:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="08:30:00 PM" Text="08:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="09:00:00 PM" Text="09:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="09:30:00 PM" Text="09:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="10:00:00 PM" Text="10:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="10:30:00 PM" Text="10:30:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="11:00:00 PM" Text="11:00:00 PM"></asp:ListItem>
                                            <asp:ListItem Value="11:30:00 PM" Text="11:30:00 PM"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Supervisor 1</span>
                                        <asp:TextBox ID="txtSiteSup1" runat="server" class="form-control"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Contact number </span>
                                        <asp:TextBox ID="txtSiteCont1" runat="server" class="form-control" MaxLength="12"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Site Supervisor 2</span>
                                        <asp:TextBox ID="txtSiteSup2" runat="server" class="form-control"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">Contact number </span>
                                        <asp:TextBox ID="txtSiteCont2" runat="server" class="form-control" MaxLength="12"></asp:TextBox>
                                        <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Site Working Hours</span>
                                        <asp:TextBox ID="txtWorkingHours" runat="server" class="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="input-group">
                                        <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Site Status</span>
                                        <asp:DropDownList ID="ddlstatus" runat="server" class="form-control">
                                            <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="InActive" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="box box-warning">
                                    <div class="box-header with-border" style="color: #F39C12">
                                        <h3 class="box-title">
                                            <b>Site Documents</b></h3>
                                    </div>
                                    <asp:GridView ID="gvEmpDoc" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                        class="table table-bordered" ShowHeader="true"
                                        OnRowCommand="gvEmpDoc_RowCommand">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="File Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Physical File Name">
                                                <ItemTemplate>
                                                    <a href='../../SiteDoc/<%# Eval("SaleLink") %>' target="_blank">
                                                        <asp:Label ID="lblTPhyName" runat="server" Text='<%# Eval("DocPath") %>'></asp:Label></a>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:FileUpload ID="fuEmpDoc" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Doc Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTDesc" runat="server" Text='<%# Eval("DocName") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtTDesc" runat="server" class="form-control"></asp:TextBox>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnTDel" runat="server" Text="X" class="btn-danger" CommandName="TSSaleDelete" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete File?')" />
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Button ID="btnTAttach" runat="server" Text="Attach" class="btn btn-warning"
                                                        OnClick="btnTAttach_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="box-footer">
                                <asp:Button ID="btnAdd" runat="server" Text="Add" class="btn btn-primary" OnClick="btnAdd_Click"></asp:Button>
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" OnClick="btnUpdate_Click"></asp:Button>

                                &nbsp;&nbsp;
                       
                                <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                                <br />
                                <asp:GridView ID="gvSite" runat="server" AutoGenerateColumns="false" class="table table-bordered"
                                    OnRowCommand="gvSite_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%#Eval("SiteCode")%>' CommandName="Select">Select</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site Id">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteId" runat="server" Text='<%# Eval("SiteId") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site Code">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteCode" runat="server" Text='<%# Eval("SiteCode") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Site Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteName" runat="server" Text='<%# Eval("SiteName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Address">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAddress" runat="server" Text='<%# Eval("SiteAdd") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Country">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("CountryName") %>'></asp:Label>
                                                <asp:HiddenField ID="hfCountry" runat="server" Value='<%# Eval("SiteCountry") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="State">
                                            <ItemTemplate>
                                                <asp:Label ID="lblState" runat="server" Text='<%# Eval("StateName") %>'></asp:Label>
                                                <asp:HiddenField ID="hfState" runat="server" Value='<%# Eval("SiteState") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="City">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCity" runat="server" Text='<%# Eval("CityName") %>'></asp:Label>
                                                <asp:HiddenField ID="hfCity" runat="server" Value='<%# Eval("SiteCity") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Postal Code">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPin" runat="server" Text='<%# Eval("SitePin") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Company Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompany" runat="server" Text='<%# Eval("SiteCompanyName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="Site DEO">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSiteDeo" runat="server" Text='<%# Eval("DEONm") %>'></asp:Label>
                                                <asp:HiddenField ID="hfSiteDeo" runat="server" Value='<%# Eval("DEO") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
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

