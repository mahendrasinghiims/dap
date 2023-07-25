<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ShiftMaster.aspx.cs" Inherits="IMS.Payroll.ShiftMaster" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
         <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Shift Master</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Shift Master</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body"> 
                        <div class="col-md-4">
                        <div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select" 
                                AutoPostBack="True" onselectedindexchanged="ddlSite_SelectedIndexChanged"></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-8">
                        </div> <br /><br />
                        <div class="col-md-12">
                        <asp:GridView ID="gvShift" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                        <Columns>
                        <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                        <asp:Label ID="lblSno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Shift">
                        <ItemTemplate>
                        <asp:Label ID="lblShift" runat="server" Text='<%# Eval("ShiftName") %>'></asp:Label>
                        <asp:HiddenField ID="hfShift" runat="server" Value='<%# Eval("ShiftId") %>'></asp:HiddenField>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Short Name">
                        <ItemTemplate>
                        <asp:Label ID="lblShortNm" runat="server" Text='<%# Eval("ShortName") %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Time From">
                        <ItemTemplate>                        
                        <div class="bootstrap-timepicker">
                <div class="form-group">
                  <div class="input-group"><div class="input-group-addon">
                      <i class="fa fa-clock-o"></i>
                    </div>
                    <asp:HiddenField ID="hfTimeFrom" runat="server" Value='<%# Eval("TimeFrom") %>'></asp:HiddenField>
                    <%--<asp:TextBox ID="txtTimeFrom" runat="server" Text='<%# Eval("TimeFrom") %>' class="form-control timepicker" ClientIDMode="Static"></asp:TextBox>--%>
                    <asp:DropDownList ID="ddlTimeFrom" runat="server" class="form-control">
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
                  <!-- /.input group -->
                </div>
                <!-- /.form group -->
              </div>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Time To">
                        <ItemTemplate>
                        <div class="bootstrap-timepicker">
                <div class="form-group">
                  <div class="input-group">
                  <div class="input-group-addon">
                      <i class="fa fa-clock-o"></i>
                    </div>
                    <asp:HiddenField ID="hfTimeTo" runat="server" Value='<%# Eval("TimeTo") %>'></asp:HiddenField>
                    <%--<asp:TextBox ID="txtTimeTo" runat="server" Text='<%# Eval("TimeTo") %>' class="form-control timepicker"></asp:TextBox>--%>
                    <asp:DropDownList ID="ddlTimeTo" runat="server" class="form-control">                    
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
                  <!-- /.input group -->
                </div>
                <!-- /.form group -->
              </div>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Hours">
                        <ItemTemplate>
                        <asp:TextBox ID="txtHrs" runat="server" Text='<%# Eval("TotHrs") %>' Enabled="false"></asp:TextBox>
                        </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>
                        </asp:GridView>
                        </div><br /><br />
                        <div class="col-md-12" style="text-align:center;">
                        <asp:Button ID="btnSave" runat="server" Text="Save/Update" 
                                CssClass="btn btn-primary" onclick="btnSave_Click"></asp:Button>
                        </div>
                    </div>
                    </div>
            </div>
        </div>
        </section>
    </div>

<!-- Page script -->
     <script>
         $(function () {
             //Date picker
             $('#txtDate').datepicker({
                 autoclose: true,
                 format: 'd-M-yyyy'
             });
             //Timepicker
             $(".timepicker").timepicker({
                 showInputs: false
             });
         });
</script>
</asp:Content>
