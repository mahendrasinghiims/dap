<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="AttendanceList.aspx.cs" Inherits="IMS.EOD.AttendanceList" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;" >
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Payroll Management System</a>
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
                            <h2 class="box-title">Attendance</h2>
                        </div>
                        <div class="box-header with-border">
                            <h3 class="box-title">Contact info of concerned peroson to be add on attdance section for changes and updates</h3>
                        </div>
                        <div class="col-md-12">
                            <asp:GridView ID="grdContactInfo" runat="server" AutoGenerateColumns="false"
                                CssClass="table table-bordered">
                                <Columns>
                                    <asp:BoundField HeaderText="Name" DataField="Name" />
                                    <asp:BoundField HeaderText="Mobile No" DataField="MobileNo" />
                                    <asp:BoundField HeaderText="Eail" DataField="Email" />
                                </Columns>
                            </asp:GridView>
                        </div>
                        <!-- /.box-header -->
                        <div class="box-body">
                            <div class="col-md-4">
                                <div class="input-group">
                                    <span class="input-group-addon">Site</span>
                                    <asp:DropDownList ID="ddlSite" runat="server" CssClass="select2 form-control custom-select"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddlSite_SelectedIndexChanged" Enabled="false">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <div class="input-group date">
                                        <span class="input-group-addon">Date</span>
                                        <asp:TextBox ID="txtDate" runat="server" class="form-control pull-right" AutoPostBack="True"
                                            OnTextChanged="txtDate_TextChanged" ClientIDMode="Static" AutoCompleteType="Disabled" autocomplete="off" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <asp:Button ID="btnView" runat="server" Text="View All" CssClass="btn btn-success" OnClick="btnView_Click" Visible="false"></asp:Button>
                            </div>

                            <div class="col-md-12">
                                <div class="h3">Saved User Attendance List</div>
                                <asp:GridView ID="gvAtten" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-bordered" OnRowCommand="gvAtten_RowCommand" EmptyDataText="Record Not Found">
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
                                                <asp:HiddenField ID="hdnsno" runat="server" Value='<%# Eval("sno") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hdnid" runat="server" Value='<%# Eval("ID") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldate" runat="server" Text='<%# Eval("AttendanceDate") %>' CssClass="form-control"></asp:Label>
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
                                                <asp:TextBox ID="txtInTime" runat="server" Text='<%# Eval("InTime") %>' class="form-control timepicker" AutoPostBack="true" OnTextChanged="txtInTime_TextChanged"></asp:TextBox>
                                                <asp:MaskedEditExtender ID="mske1" runat="server" TargetControlID="txtInTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>
                                                <asp:MaskedEditValidator ID="mev1" runat="server" ControlToValidate="txtInTime" ControlExtender="mske1" IsValidEmpty="true" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Out Time">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtOutTime" runat="server" Text='<%# Eval("OutTime") %>' AutoPostBack="true" OnTextChanged="txtOutTime_TextChanged" class="form-control timepicker" CssClass="form-control"></asp:TextBox>
                                                <asp:MaskedEditExtender ID="mske2" runat="server" TargetControlID="txtOutTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>
                                                <asp:MaskedEditValidator ID="mev2" runat="server" ControlToValidate="txtOutTime" ControlExtender="mske2" IsValidEmpty="true" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Worked Hours">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHrs" runat="server" Text='<%# Eval("TotHrs") %>' Enabled="false" CssClass="form-control"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemark" runat="server" Text='<%# Eval("Remark") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSaleDel" runat="server" Text="X" class="btn-danger" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete attendance?')" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-md-12" id="form" runat="server">
                                <div class="h3">New User List Via Update Duty Roster</div>
                                <%--------------------------------Updated From Update Rster- New user----------------%>
                                <asp:GridView ID="gvNewUser" runat="server" AutoGenerateColumns="false"
                                    CssClass="table table-bordered" OnRowCommand="gvNewUser_RowCommand" EmptyDataText="Record Not Found">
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
                                                <asp:HiddenField ID="hdnsno" runat="server" Value='<%# Eval("sno") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldate" runat="server" Text='<%# Eval("AttendanceDate") %>' CssClass="form-control"></asp:Label>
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
                                                <asp:TextBox ID="txtNewUserInTime" runat="server" Text='<%# Eval("InTime") %>' class="form-control timepicker" AutoPostBack="true" OnTextChanged="txtNewUserInTime_TextChanged"></asp:TextBox>
                                                <asp:MaskedEditExtender ID="mske1" runat="server" TargetControlID="txtNewUserInTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>
                                                <asp:MaskedEditValidator ID="mev1" runat="server" ControlToValidate="txtNewUserInTime" ControlExtender="mske1" IsValidEmpty="true" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Out Time">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNewUserOutTime" runat="server" Text='<%# Eval("OutTime") %>' AutoPostBack="true" OnTextChanged="txtNewUserOutTime_TextChanged" class="form-control timepicker" CssClass="form-control"></asp:TextBox>
                                                <asp:MaskedEditExtender ID="mske2" runat="server" TargetControlID="txtNewUserOutTime" AcceptAMPM="true" MaskType="Time" Mask="99:99" AutoComplete="true" ClearTextOnInvalid="true"></asp:MaskedEditExtender>
                                                <asp:MaskedEditValidator ID="mev2" runat="server" ControlToValidate="txtNewUserOutTime" ControlExtender="mske2" IsValidEmpty="true" EmptyValueMessage="Input time" InvalidValueMessage="inputted time not valid"></asp:MaskedEditValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Worked Hours">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHrs" runat="server" Text='<%# Eval("TotHrs") %>' Enabled="false" CssClass="form-control"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remark">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtRemark" runat="server" Text='<%# Eval("Remark") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSaleDel" runat="server" Text="X" class="btn-danger" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="return confirm('Are You Sure want to delete attendance?')" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="col-md-12" style="text-align: center;">
                                <asp:Button ID="btnSave" runat="server" Text="Save"
                                    CssClass="btn btn-primary" OnClick="btnSave_Click"></asp:Button>
                            </div>


                            <div class="col-md-12">
                                <asp:GridView ID="gvDetail" runat="server" CssClass="table table-bordered">
                                    <HeaderStyle BackColor="#3AC0F2" />
                                </asp:GridView>
                            </div>
                            <div class="col-md-12">
                                <asp:Button ID="btnduty" runat="server" Text="Update Duty Roster"
                                    CssClass="btn btn-warning" OnClick="btnduty_Click"></asp:Button>
                            </div>

                            <asp:Panel ID="pnlDuty" runat="server">
                                <div class="col-md-12">
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Employee</span>
                                            <asp:DropDownList ID="ddlEmp" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group date">
                                            <span class="input-group-addon">From Date </span>
                                            <asp:TextBox ID="txtfromdate" runat="server" CssClass="form-control pull-right" ClientIDMode="Static" autocomplete="off" Enabled="false"></asp:TextBox>
                                        </div>

                                    </div>
                                    <div class="col-md-4">
                                        <div class="input-group date">
                                            <span class="input-group-addon">To Date </span>
                                            <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control pull-right" ClientIDMode="Static" autocomplete="off" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="col-md-4">
                                        <div class="input-group">
                                            <span class="input-group-addon">Shift</span>
                                            <asp:DropDownList ID="ddlInsertShift" runat="server" CssClass="select2 form-control custom-select"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <asp:Button ID="btnAllote" runat="server" Text="Add Employee"
                                            CssClass="btn btn-primary" OnClick="btnAllote_Click"></asp:Button>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                $(function () {
                    //Initialize Select2 Elements
                    $(".select2").select2();

                    //Date picker
                    $('#txtDate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });

                    $('#txtfromdate').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });

                    $('#txtDateTo').datepicker({
                        autoclose: true,
                        format: 'd-M-yyyy'
                    });
                });
                $(document).ready(function () {
                    $("[id$='btnEnableDisable']").data('isenabled', true);//enabled assumption
                    $("[id$='btnEnableDisable']").click(function () {
                        var currentState = $(this).data('isenabled');
                        if (currentState) {
                            $("[id$='Panel1']").children().prop("disabled", "disabled");
                        } else {
                            $("[id$='Panel1']").children().removeProp("disabled");
                        }
                        $(this).data('isenabled', !currentState);
                    });
                });
            </script>
    </div>
    </div>
    </div>
    </div>
</asp:Content>
