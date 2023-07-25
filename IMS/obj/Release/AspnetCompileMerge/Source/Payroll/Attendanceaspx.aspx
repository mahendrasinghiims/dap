<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Attendanceaspx.aspx.cs" Inherits="IMS.Payroll.Attendanceaspx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
   <div class="content-wrapper" style="min-height: 560px;">
         <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Attendance</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Attendance</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-4"><div class="input-group">
                <span class="input-group-addon">Site</span>
                <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select" 
                                ></asp:DropDownList>              
            </div>
                        </div>
                        <div class="col-md-4">
              <div class="form-group"><div class="input-group date">
                <span class="input-group-addon">Date</span>
                <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="True" 
                      ontextchanged="txtDate_TextChanged" ClientIDMode="Static"></asp:TextBox>
            </div>
                        </div></div>
                        
                    <div class="col-md-12">
                    <asp:GridView ID="gvAtten" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
                        <Columns>
                        <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                        <asp:Label ID="lblSno" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee">
                        <ItemTemplate>
                        <asp:Label ID="lblEmp" runat="server" Text='<%# Eval("EmpName") %>' CssClass="form-control"></asp:Label>
                        <asp:HiddenField ID="hfEmp" runat="server" Value='<%# Eval("EmpId") %>'></asp:HiddenField>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Shift Name">
                        <ItemTemplate>
                        <asp:Label ID="lblShiftNm" runat="server" Text='<%# Eval("ShiftName") %>' CssClass="form-control"></asp:Label>
                        <asp:HiddenField ID="hfShiftId" runat="server" Value='<%# Eval("ShiftId") %>'></asp:HiddenField>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Shift Time">
                        <ItemTemplate>
                        <asp:Label ID="lblShiftTime" runat="server" Text='<%# Eval("ShiftTime") %>' CssClass="form-control"></asp:Label>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="In Time">
                        <ItemTemplate>                        
                        <asp:TextBox ID="txtInTime" runat="server" Text='<%# Eval("InTime") %>' class="form-control timepicker" CssClass="form-control"></asp:TextBox>
                    <asp:MaskedEditExtender ID="mske1" runat="server" TargetControlID="txtInTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>                    
                    <asp:MaskedEditValidator ID="mev1" runat="server" ControlToValidate="txtInTime" ControlExtender="mske1" IsValidEmpty="false" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Out Time">
                        <ItemTemplate>
                    <asp:TextBox ID="txtOutTime" runat="server" Text='<%# Eval("OutTime") %>' class="form-control timepicker" CssClass="form-control"></asp:TextBox>
                    <asp:MaskedEditExtender ID="mske2" runat="server" TargetControlID="txtOutTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>                    
                    <asp:MaskedEditValidator ID="mev2" runat="server" ControlToValidate="txtOutTime" ControlExtender="mske2" IsValidEmpty="false" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Hours">
                        <ItemTemplate>
                        <asp:TextBox ID="txtHrs" runat="server" Text='<%# Eval("TotHrs") %>' Enabled="false" CssClass="form-control"></asp:TextBox>
                        </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>
                        </asp:GridView>
                    </div>


                    <div class="col-md-12" style="text-align:center;">
                        <asp:Button ID="btnSave" runat="server" Text="Save" 
                                CssClass="btn btn-primary" onclick="btnSave_Click"></asp:Button>
                        </div>




                    </div>
                    </div>
            </div>
        </div>
        </section>
    </div>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();

            //Date picker
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'd-M-yyyy'
            });

        });
</script>
</asp:Content>
