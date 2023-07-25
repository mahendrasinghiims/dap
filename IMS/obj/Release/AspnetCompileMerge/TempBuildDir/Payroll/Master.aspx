<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Master.aspx.cs" Inherits="IMS.Payroll.Master" %>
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
            <li class="active">Category</li>
        </ol>
        </section>
<asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
                   <table style="width:100%">
                        <tr>
                        <td style="width:33%"></td>
                            <td style="width:34%" align="center">
                                <fieldset>
                                <table id="MyTable" style="background-color: #e6e6e6">
                                    <tr>
                                        <td style=" background-image: url('NewFolder1/untitled1.JPG'); text-align: center;">
                                            <table cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="background-image: url('images/l.jpg'); background-repeat: no-repeat">
                                                        &nbsp;</td>
                                                    <td align="center" 
                                                        style="background-image: url('images/m.jpg'); background-repeat: repeat-x; color: #999999;" 
                                                        width="95%">
                                            <asp:Label ID="Label1" runat="server" Text="Label" ForeColor="#333333" 
                                                Font-Names="Trebuchet MS" Font-Size="12pt" Font-Bold="True"></asp:Label>
                                                    </td>
                                                    <td style="background-image: url('images/r.jpg'); background-repeat: no-repeat">
                                                        &nbsp;</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style=" text-align: left; ">
                                            <asp:Table ID="Table1" runat="server" Font-Names="Trebuchet MS" 
                                                Font-Size="9pt" >
                                            </asp:Table>
                                        </td>
                                    </tr>
                                    <tr align="center" valign="middle">
                                    
                                        <td align="center">
                                            <table cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="Button2" runat="server" onclick="Button2_Click" Text="New" 
                                                            Width="49px" />
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="Button1" runat="server" onclick="Button1_Click" Text="Save" 
                                                            Width="49px" />
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Close" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td  style=" text-align: right;">
                                            <asp:LinkButton ID="LinkButton1" runat="server" Font-Underline="True" 
                        ForeColor="#0066FF" onclick="LinkButton1_Click" Font-Names="Trebuchet MS" Font-Size="9pt" >Display Records</asp:LinkButton>
                                            
                                                <asp:GridView ID="GridView1" runat="server" Width="100%"
                           onselectedindexchanged="GridView1_SelectedIndexChanged" Font-Names="Trebuchet MS" Font-Size="9pt" 
                                                    AllowPaging="True" ForeColor="#0000CC" 
                                                    onpageindexchanging="GridView1_PageIndexChanging" >
                                                    <PagerSettings Position="Top" />
                                                    <RowStyle ForeColor="Black" HorizontalAlign="Left" />
                                                    <Columns>
                                                        <asp:CommandField HeaderText="Action" SelectText="Edit" 
                                ShowSelectButton="True" >
                                                            <HeaderStyle BackColor="#CCCCCC" Font-Names="Trebuchet MS" Font-Size="9pt" 
                                                                ForeColor="#0000CC" HorizontalAlign="Center" />
                                                            <ItemStyle ForeColor="Black" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        </asp:CommandField>
                                                    </Columns>
                                                    <HeaderStyle BackColor="#CCCCCC" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            
                                            
                                        </td>
                                    </tr>
                                    
                                    <tr>
                                        <td >
                                        </td>
                                    </tr>
                                </table>
                                </fieldset>
                            </td>
                            <td style="width:33%"></td>
                        </tr>
                    </table>
</ContentTemplate>
</asp:UpdatePanel>
</div>
</asp:Content>
