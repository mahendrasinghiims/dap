<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Formula.aspx.cs" Inherits="IMS.Payroll.Formula" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
   <div class="content-wrapper" style="min-height: 560px;">
   <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Formula Setup</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Formula Setup</h3>
                    </div>
                    <!-- /.box-header -->

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        
                    <div class="box-body">
                    <div class="col-md-4"></div>
                    <div class="col-md-4">

         <asp:RadioButtonList ID="rdl_selectpayhead" runat="server" AutoPostBack="True" 
                            Font-Size="9pt" ForeColor="#990000" 
                            onselectedindexchanged="rdl_selectpayhead_SelectedIndexChanged" 
                            RepeatDirection="Horizontal">
                            <asp:ListItem>Earnings</asp:ListItem>
                            <asp:ListItem>Deduction</asp:ListItem>
                            <asp:ListItem>Others</asp:ListItem>
                        </asp:RadioButtonList>
                        
                        </div>
                        <div class="col-md-4"></div>
                        <hr />
                       
                    <div class="col-md-12">
                        <div class="col-md-2"></div>
                        <div class="col-md-8">
                    <table>
                   
                <tr>
                    <td style="width: 143px; " 
                        width="20%">
                        Formula For</td>
                    <td width="40%">
                        <asp:DropDownList ID="DropDownList7" runat="server" Width="180px" 
                            Font-Names="Trebuchet MS" Font-Size="9pt">
                        </asp:DropDownList>
                    </td>
                    <td style="border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #3399FF" 
        valign="bottom" width="40%" height="100%" rowspan="3">
                        <asp:TextBox ID="txt_FormulaShow" runat="server" Height="100%" ReadOnly="True" 
                            TextMode="MultiLine" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 143px" width="20%">
                        Operator</td>
                    <td align="left" width="40%">
                        <table cellpadding="0" cellspacing="0">
                            <tr>
                                <td>
                                    <asp:Button ID="Button5" runat="server" onclick="Button5_Click" Text="[" 
                                        Width="30px" />
                                </td>
                                <td>
                                    <asp:Button ID="Button6" runat="server" onclick="Button6_Click" Text="]" 
                                        Width="30px" />
                                </td>
                                <td>
                                    <asp:Button ID="Button7" runat="server" onclick="Button7_Click" Text="*" 
                                        Width="30px" />
                                </td>
                                <td>
                                    <asp:Button ID="Button8" runat="server" onclick="Button8_Click" Text="/" 
                                        Width="30px" />
                                </td>
                                <td>
                                    <asp:Button ID="Button9" runat="server" onclick="Button9_Click" Text="+" 
                                        Width="30px" />
                                </td>
                                <td>
                                    <asp:Button ID="Button10" runat="server" onclick="Button10_Click" Text="-" 
                                        Width="30px" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="width: 143px">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" Font-Size="9pt" 
        RepeatDirection="Horizontal" AutoPostBack="True" 
        onselectedindexchanged="RadioButtonList1_SelectedIndexChanged">
                            <asp:ListItem>Value</asp:ListItem>
                            <asp:ListItem>PayHead</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td align="left">
                        <asp:DropDownList ID="dp_PayHead2" runat="server" Width="180px" 
            AutoPostBack="True" 
            onselectedindexchanged="dp_PayHead2_SelectedIndexChanged" Font-Names="Trebuchet MS" 
                            Font-Size="9pt">
                        </asp:DropDownList>
                        <asp:TextBox ID="txt_value" runat="server" Width="180px" AutoPostBack="True" 
            ontextchanged="txt_value_TextChanged"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 143px">
                        Condition (if any)</td>
                    <td align="left">
                        <asp:CheckBox ID="chk_Condition" runat="server" AutoPostBack="True" 
        ForeColor="#993300" oncheckedchanged="CheckBox2_CheckedChanged" Text="Click" />
                    </td>
                    <td align="right">
                        <asp:Button ID="Button2" runat="server" Text="Clear" onclick="Button2_Click" />
                    </td>
                </tr>
                    </table>
                    </div>                        
                        <div class="col-md-2"></div>
                    </div>
                    <div class="col-md-12">
                        <div class="col-md-2"></div>
                        <div class="col-md-8">
                     <asp:Panel ID="Panel2" runat="server">
                            <table cellpadding="0" cellspacing="0" 
            style="font-family: 'trebuchet MS'; font-size: 9pt" width="100%">
                                <tr>
                                    <td align="center" colspan="3" 
                                        
                                        
                                        style="background-image: url('file:///C:/Documents%20and%20Settings/Administrator/Desktop/VBCI(29-01-2009)/images/m.jpg'); background-repeat: repeat-x;" 
                                        class="style1">
                                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                                            <tr>
                                                <td style="background-image: url('images/l.jpg'); background-repeat: no-repeat" 
                                                    width="2%">
                                                    &nbsp;</td>
                                                <td align="center" 
                                                    style="font-family: 'trebuchet MS'; font-size: 10pt; color: #000000; background-image: url('images/m.jpg'); background-repeat: repeat-x" 
                                                    width="95%">
                                                    <b>Condition</b></td>
                                                <td style="background-image: url('images/r.jpg'); background-repeat: no-repeat">
                                                    &nbsp;</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="20%">
                                        &nbsp;</td>
                                    <td align="right">
                                        <asp:Label ID="Label2" runat="server" ForeColor="#CC3300"></asp:Label>
                                    </td>
                                    <td align="right" height="100%" rowspan="3">
                                        <asp:TextBox ID="txt_CONDShow" runat="server" Height="100%" ReadOnly="True" 
                                            TextMode="MultiLine" Width="100%"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Operator</td>
                                    <td width="40%">
                                        <table cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="Button11" runat="server" onclick="Button11_Click" Text="&lt;" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button12" runat="server" onclick="Button12_Click" Text="&gt;" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button13" runat="server" onclick="Button13_Click" Text="==" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button14" runat="server" onclick="Button14_Click" Text="&lt;=" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button15" runat="server" onclick="Button15_Click" Text="&gt;=" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button16" runat="server" onclick="Button16_Click" Text="!=" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button17" runat="server" onclick="Button17_Click" Text="OR" 
                                                        Width="30px" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="Button18" runat="server" onclick="Button18_Click" Text="AND" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" AutoPostBack="True" 
                        Font-Size="9pt" onselectedindexchanged="RadioButtonList2_SelectedIndexChanged" 
                        RepeatDirection="Horizontal">
                                            <asp:ListItem>Value</asp:ListItem>
                                            <asp:ListItem>PayHead</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="dp_PayHead3" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="dp_PayHead3_SelectedIndexChanged" Width="180px" 
                                            Font-Names="Trebuchet MS" Font-Size="9pt">
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txt_value0" runat="server" AutoPostBack="True" 
                        ontextchanged="txt_value0_TextChanged" Width="180px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #3399FF">
                                        &nbsp;</td>
                                    <td style="border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #3399FF">
                                        &nbsp;</td>
                                    <td style="border-bottom-style: solid; border-bottom-width: 1px; border-bottom-color: #3399FF" 
                                        align="right">
                                        <asp:Button ID="Button4" runat="server" onclick="Button4_Click" Text="Clear" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>                        
                        <div class="col-md-2"></div>
                    </div>
        <table style="width:100%" cellpadding="0" cellspacing="0">
        <tr>
        <td style="width:10%"></td>
        <td style="width:80%">
        <fieldset><table style="font-family: 'Trebuchet MS'; font-size: 9pt; background-color: #E6E6E6;" 
                width="100%">
               <%-- <tr>
                    <td align="center" 
        colspan="2" style="color: #FFFFFF">
                        <table cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td style="background-image: url('images/l.jpg'); background-repeat: no-repeat" 
                                    width="2%">
                                    &nbsp;</td>
                                <td align="center" 
                                    style="font-family: 'trebuchet MS'; font-size: 12pt; color: #000000; background-image: url('images/m.jpg'); background-repeat: repeat-x" 
                                    width="95%">
                                    <b>Formula Setup</b></td>
                                <td style="background-image: url('images/r.jpg'); background-repeat: no-repeat">
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>--%>
                <tr>
                    <td style="border-bottom: 1px solid #3399FF;" 
        colspan="2">
                        <asp:Panel ID="Panel3" runat="server">
                            <table cellpadding="0" cellspacing="0" 
                                style="font-family: 'trebuchet MS'; font-size: 9pt" width="100%">
                                <tr>
                    <td colspan="3" style="border-bottom: 1px solid #3399FF;">
                       
                    </td>
                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                
                <tr>
                    <td colspan="2">
                       
                    </td>
                </tr>
                
                <tr>
                    <td 
        
        
                        style="border-bottom-style: solid; border-bottom-width: 2px; border-bottom-color: #3399FF;" 
                        align="center">
                        <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Save" />&nbsp;&nbsp;
                        <asp:Label ID="Label1" runat="server" ForeColor="#CC3300"></asp:Label>
                    </td>
                    <td align="right" 
                        style="border-bottom-style: solid; border-bottom-width: 2px; border-bottom-color: #3399FF;">
                        <asp:CheckBox ID="CheckBox2" runat="server" AutoPostBack="True" 
                            oncheckedchanged="CheckBox2_CheckedChanged1" Text="To View Formula" />
                    </td>
                </tr>
                <tr>
                    <td style="height: 100%;" 
                        align="center" width="65%">
                        <div style="height:100%; overflow:auto">
                            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
                                CellPadding="4" ForeColor="#333333" GridLines="None" 
                                onselectedindexchanged="GridView1_SelectedIndexChanged" Width="100%" 
                                Visible="False">
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <RowStyle BackColor="#EFF3FB" />
                                <Columns>
                                    <asp:BoundField DataField="FormulaID" HeaderText="ID">
                                        <ItemStyle Width="10%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="PayHeads">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click" 
                                                Text='<%# Bind("FormulaPayHead") %>'></asp:LinkButton>
                                            <br />
                                        </ItemTemplate>
                                        <HeaderStyle Width="30%" />
                                        <ItemStyle Font-Size="9pt" Width="30%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="FormulaDate" HeaderText="Date">
                                        <HeaderStyle Width="50%" />
                                        <ItemStyle Font-Size="9pt" HorizontalAlign="Center" Width="50%" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Active">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" Font-Size="10pt" 
                                    ForeColor="White" />
                                <EditRowStyle BackColor="#2461BF" />
                                <AlternatingRowStyle BackColor="White" />
                            </asp:GridView>
                        </div>
                    </td>
                    <td valign="top" width="35%">
                        <asp:Panel ID="Panel4" runat="server" Visible="False">
                            <table cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="center">
                                        <asp:Label ID="Label3" runat="server" Font-Size="9pt" Text="Formula"></asp:Label>
                                    </td>
                                    <td align="right" width="65%">
                                        <asp:TextBox ID="TextBox1" runat="server" Height="50px" ReadOnly="True" 
                                            TextMode="MultiLine" Width="300px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Label ID="Label4" runat="server" Font-Size="9pt" Text="Condition "></asp:Label>
                                    </td>
                                    <td align="right">
                                        <asp:TextBox ID="TextBox2" runat="server" Height="50px" ReadOnly="True" 
                                            TextMode="MultiLine" Width="300px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td align="right">
                                        <asp:Button ID="Button19" runat="server" onclick="Button19_Click" Text="Save" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table></fieldset>
        </td>
        <td style="width:10%"></td>
        </tr>
        </table>

                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    </div>
    </div>
    </div>
    </section>
    </div>
</asp:Content>
