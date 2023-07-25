<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="DutyRoster.aspx.cs" Inherits="IMS.Payroll.DutyRoster" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <div class="content-wrapper" style="min-height: 560px;">
         <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Duty Roster</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Duty Roster</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-4"><div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select" 
                                ></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-4"><div class="input-group">
                <span class="input-group-addon">Year</span>
                <asp:DropDownList ID="ddlYear" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-4"><div class="input-group">
                <span class="input-group-addon">Month</span>
                <asp:DropDownList ID="ddlMonth" runat="server" 
                                CssClass="select2 form-control custom-select" AutoPostBack="True" 
                                onselectedindexchanged="ddlMonth_SelectedIndexChanged">
                                <asp:ListItem Text="---Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                </asp:DropDownList>              
            </div>
                        </div>
                        
                        <div class="col-md-12">
                        <asp:GridView ID="gvRoster" runat="server" AutoGenerateColumns="false" 
                                CssClass="table table-bordered" onrowdatabound="gvRoster_RowDataBound">
                        <Columns>
                        <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                        <asp:Label ID="lblSno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee">
                        <ItemTemplate>
                        <asp:Label ID="lblEmp" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                        <asp:HiddenField ID="hfEmp" runat="server" Value='<%# Eval("EmpId") %>'></asp:HiddenField>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Wk 1">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk1" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Wk 2">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk2" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="WK 3">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk3" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="WK 4">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk4" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="WK 5">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk5" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="WK 6">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddlWk6" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>
                        </asp:GridView>
                        </div>
                        
                        <div class="col-md-12">
                        <div class="col-md-3">
                        <asp:Button ID="btnSave" runat="server" Text="Save" 
                                CssClass="btn btn-primary" onclick="btnSave_Click"></asp:Button>
                                </div>
                                <div class="col-md-9">
                                <div class="col-md-5"><div class="input-group">
                <span class="input-group-addon">Employee</span>
                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="select2 form-control custom-select" 
                                ></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-3"><div class="input-group date">
                <span class="input-group-addon">Date</span>
                <asp:TextBox ID="txtDate" runat="server" CssClass="form-control pull-right" ClientIDMode="Static"></asp:TextBox>
            </div>
                        </div>
                                <div class="col-md-2"><div class="input-group">
                <span class="input-group-addon">Shift</span>
                <asp:DropDownList ID="ddlEmpShift" runat="server" CssClass="select2 form-control custom-select" 
                                ></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-2">
                        <asp:Button ID="btnChange" runat="server" Text="Change" 
                                CssClass="btn btn-info" onclick="btnChange_Click"></asp:Button>             
            </div>
                        </div>
                                </div>

                        </div>
                        <div class="col-md-12">
                        <asp:GridView ID="gvDetail" runat="server"
                                CssClass="table table-bordered">
                        <%--<Columns>
                        <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                        <asp:Label ID="lblSno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee">
                        <ItemTemplate>
                        <asp:Label ID="lblEmp" runat="server" Text='<%# Eval("EmpName") %>'></asp:Label>
                        <asp:HiddenField ID="hfEmp" runat="server" Value='<%# Eval("EmpId") %>'></asp:HiddenField>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="1">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl1" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="2">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl2" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="3">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl3" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="4">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl4" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="5">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl5" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="6">
                        <ItemTemplate>
                        <asp:DropDownList ID="ddl6" runat="server" CssClass="form-control"></asp:DropDownList>
                        </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>--%>
                        </asp:GridView>
                        </div>



                    </div>
                    </div>
            </div>
        </div>
        </section>
    </div>
    
    <script>
        $(function () {
            
            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
