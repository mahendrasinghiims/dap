<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="Compensation.aspx.cs" Inherits="IMS.Payroll.Compensation" %>

    <%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
            <li class="active">Compensation</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Compensation</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-3">
                            <table style="width: 100%">
                                <tr>
                                    <td style="width: 30%">
                                        <br />
                                    </td>
                                    <td style="width: 40%">
                                        <fieldset>
                                            <table cellpadding="0" cellspacing="0" style="font-family: 'trebuchet MS'; font-size: 9pt"
                                                width="100%">
                                                <tr>
                                                    <td colspan="3" align="center">
                                                        <asp:Panel ID="Panel1" runat="server">
                                                            <table align="center" cellpadding="0" cellspacing="0" style="font-family: 'trebuchet MS';
                                                                font-size: 9pt; background-color: #E6E6E6;" width="40%">
                                                                <tr>
                                                                    <td align="center">
                                                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                                            <tr>
                                                                                <td style="background-image: url('../images/l.jpg'); background-repeat: no-repeat" width="2%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td align="center" style="background-image: url('../images/m.jpg'); background-repeat: repeat-x;
                                                                                    font-family: 'trebuchet MS'; font-size: 13pt; color: #000000;" width="95%">
                                                                                    <b>Compensation</b>
                                                                                </td>
                                                                                <td style="background-image: url('../images/r.jpg'); background-repeat: no-repeat" width="3%">
                                                                                    &nbsp;
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <fieldset>
                                                                            <table style="font-family: 'trebuchet MS'; font-size: 9pt">
                                                                                <tr>
                                                                                    <td>
                                                                                        Employee&nbsp;Name
                                                                                    </td>
                                                                                    <td width="20px">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="dp_EmpCode" runat="server" AutoPostBack="True" Font-Names="Trebuchet MS"
                                                                                            Font-Size="9pt" Height="16px" OnSelectedIndexChanged="dp_EmpCode_SelectedIndexChanged"
                                                                                            Width="243px">
                                                                                        </asp:DropDownList>
                                                                                    </td>
                                                                                    <td width="20">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td width="200">
                                                                                        <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Size="10pt" ForeColor="#996633"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <table cellpadding="0" cellspacing="0">
                                                                            <tr>
                                                                                <td valign="bottom">
                                                                                    <table cellpadding="0" cellspacing="0">
                                                                                        <tr>
                                                                                            <td align="right">
                                                                                                <asp:ImageButton ID="ImageButton3" runat="server" Height="40px" ImageUrl="~/images/earnings.jpg"
                                                                                                    OnClick="ImageButton3_Click" Width="150px" ClientIDMode="Static" />
                                                                                            </td>
                                                                                            <td align="center">
                                                                                                <asp:ImageButton ID="ImageButton2" runat="server" Height="40px" ImageUrl="~/images/deductions.jpg"
                                                                                                    OnClick="ImageButton2_Click" Width="150px" />
                                                                                            </td>
                                                                                            <td align="left">
                                                                                                <asp:ImageButton ID="ImageButton6" runat="server" Height="40px" ImageUrl="~/images/others.jpg"
                                                                                                    OnClick="ImageButton6_Click" Width="150px" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:Panel ID="Panel2" runat="server">
                                                                            <fieldset>
                                                                                <table border="0" cellpadding="0" cellspacing="0" style="font-family: 'trebuchet MS';
                                                                                    font-size: 10pt" width="100%">
                                                                                    <tr style="color: #000000">
                                                                                        <td style="color: #000000; background-image: url('images/m.jpg'); background-repeat: repeat-x;
                                                                                            font-weight: bold;" align="left" width="50%">
                                                                                            &nbsp;Pay Head
                                                                                        </td>
                                                                                        <td align="left" style="color: #000000; background-image: url('images/m.jpg'); background-repeat: repeat-x;
                                                                                            font-weight: bold;" width="50%">
                                                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Amount (Rs.)
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <asp:Panel ID="Panel4" runat="server">
                                                                                                <table cellpadding="0" cellspacing="0" style="font-family: 'trebuchet MS'; font-size: 9pt"
                                                                                                    width="100%">
                                                                                                    <tr>
                                                                                                        <td width="200">
                                                                                                            &nbsp;Grade Pay
                                                                                                        </td>
                                                                                                        <td align="right" width="200" style="padding-left: 4px">
                                                                                                            <asp:TextBox ID="txt_GradePay" runat="server" ReadOnly="True" Width="156px">0</asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td width="200">
                                                                                                            &nbsp;Pay in Pay Band
                                                                                                        </td>
                                                                                                        <td align="right" width="200" style="padding-left: 4px">
                                                                                                            <asp:TextBox ID="txt_PayBand" runat="server" ReadOnly="True" Width="156px">0</asp:TextBox>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </asp:Panel>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <asp:Table ID="Table1" runat="server" Font-Names="Trebuchet MS" Font-Size="9pt" Width="100%">
                                                                                            </asp:Table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </fieldset>
                                                                        </asp:Panel>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:Panel ID="Panel3" runat="server">
                                                                            <fieldset>
                                                                                <table align="center" cellpadding="0" cellspacing="0" style="font-family: 'trebuchet MS';
                                                                                    font-size: 9pt; color: #CCCCCC;" width="100%" width="100%">
                                                                                    <tr>
                                                                                        <td align="center" style="background-image: url('images/m.jpg'); background-repeat: repeat-x;
                                                                                            font-family: 'trebuchet MS'; font-size: 10pt; color: #000000;" width="2%" colspan="2">
                                                                                            <b>Others</b>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="center" colspan="2" style="color: #333333">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" style="color: #333333" width="50%">
                                                                                            Official Accomodation Provided
                                                                                        </td>
                                                                                        <td align="center" style="color: #333333" width="50%">
                                                                                            <asp:CheckBox ID="chk_HRA" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" style="color: #333333">
                                                                                            Official Transport Provided
                                                                                        </td>
                                                                                        <td align="center" style="color: #333333">
                                                                                            <asp:CheckBox ID="chk_TA" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="left" style="color: #333333">
                                                                                            TDS
                                                                                        </td>
                                                                                        <td align="center" style="color: #333333">
                                                                                            <asp:CheckBox ID="chk_TDS" runat="server" />
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td align="center" colspan="2" style="color: #333333">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </fieldset>
                                                                        </asp:Panel>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center" width="50%">
                                                                        &nbsp;
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <fieldset>
                                                                            <table cellpadding="0" cellspacing="0">
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Save" Width="60px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Clear" Width="60px" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Button ID="btn_Close" runat="server" OnClick="btn_Close_Click" Text="Close" />
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </fieldset>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center">
                                                                        <asp:Panel ID="Panel5" runat="server">
                                                                            <fieldset>
                                                                                <table cellpadding="0" cellspacing="0" class="style1">
                                                                                    <tr align="center" style="font-family: 'trebuchet MS'; font-size: 10pt; background-color: #CCCCCC;
                                                                                        color: #007DFB;">
                                                                                        <td style="font-family: 'Trebuchet MS'; font-size: 10pt; font-weight: bold">
                                                                                            Earnings
                                                                                        </td>
                                                                                        <td style="font-family: 'Trebuchet MS'; font-size: 10pt; font-weight: bold">
                                                                                            Deductions
                                                                                        </td>
                                                                                        <td style="font-family: 'trebuchet MS'; font-size: 10pt; font-weight: bold">
                                                                                            Net Pay
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr align="center" style="font-family: 'trebuchet MS'; font-size: 9pt">
                                                                                        <td>
                                                                                            <asp:Label ID="Label1" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lbl_deduction" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:Label ID="lbl_NetPay" runat="server" Font-Bold="True" ForeColor="Black"></asp:Label>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </fieldset>
                                                                        </asp:Panel>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td align="center">
                                                        <asp:Label ID="Label2" runat="server" ForeColor="#CC3300"></asp:Label>
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center" colspan="3">
                                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                            <ContentTemplate>
                                                                <asp:Button ID="Button6" runat="server" Text="Button" Style="display: none" />
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </fieldset>
                                    </td>
                                    <td style="width: 30%">
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </section>
    </div>
</asp:Content>
