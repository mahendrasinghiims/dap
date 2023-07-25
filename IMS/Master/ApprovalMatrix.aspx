<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true"
    CodeBehind="ApprovalMatrix.aspx.cs" Inherits="IMS.Master.ApprovalMatrix" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <%-- <div class="box-header with-border">
            <h5 class="box-title">
                <a href="Dashboard.aspx">Welcome To Retail ERP</a></h5>
        </div>--%>
        <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            <%--<small>Preview</small>--%>
        </h1>
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <%--<li><a href="#">Forms</a></li>--%>
            <li class="active">Approval Matrix</li>
        </ol>
        </section>
    <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Approval Matrix</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <div class="col-md-12">
                            <table cellspacing="2" id="tblGrid" cellpadding="2" border="2" class="bgBoxInnerPages"
                                language="javascript" align="center" style="width: 100%">
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:Label ID="lblMasterLabel" runat="server" Text=" Approvals" Font-Bold="True"
                                            Font-Names="Verdana" Font-Size="Medium" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 90px; height: 26px">
                                        <asp:Label ID="Label12" runat="server" Text="*Menu" Height="16px"></asp:Label>
                                    </td>
                                    <td valign="top" colspan="3">
                                        <asp:DropDownList ID="drpfacilitytype" runat="server" Width="325px" CssClass="select2 form-control custom-select"
                                            AutoPostBack="True" OnSelectedIndexChanged="drpfacilitytype_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 90px; height: 26px">
                                        <asp:Label ID="Label3" runat="server" Text="*Sub Menu" Height="16px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="cmbMenu" runat="server" Width="325px" CssClass="select2 form-control custom-select" AutoPostBack="True"
                                            OnSelectedIndexChanged="cmbMenu_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label2" runat="server" Text="*Initiator" Style="margin-left: 31px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="cmbUser" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td class="style4">
                                        <asp:Label ID="Label1" runat="server" Text="*From Amount"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtfrom" runat="server" CssClass="input" Width="225px" Font-Bold="True"
                                            Text="0"></asp:TextBox>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label4" runat="server" Text="*To Amount" Style="margin-left: 31px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtto" runat="server" CssClass="input" Width="225px" Font-Bold="True"
                                            Text="0"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 90px; height: 26px">
                                        <asp:Label ID="Label10" runat="server" Text="*Approval 1"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval1" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label11" runat="server" Text="*Approval 2" Style="margin-left: 31px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval2" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 90px; height: 26px">
                                        <asp:Label ID="Label5" runat="server" Text="*Approval 3"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval3" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label6" runat="server" Text="*Approval 4" Style="margin-left: 31px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval4" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1">
                                        <asp:Label ID="Label7" runat="server" Text="*Approval 5"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval5" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label9" runat="server" Text="*Approval 6" Style="margin-left: 31px"
                                            Height="16px"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpapproval6" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="style1">
                                        <asp:Label ID="Label13" runat="server" Text="*Approval 7" Width="100px"></asp:Label>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="drpapproval7" runat="server" Width="325px" CssClass="select2 form-control custom-select">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="Label14" runat="server" Text="*Approval 8" CssClass="form-control"
                                            Style="display: none;"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpapproval8" runat="server" Width="325px" CssClass="select2 form-control custom-select"
                                            Font-Bold="True" Style="display: none;">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:Label ID="Label8" runat="server" Visible="False" Width="488px" Font-Bold="True"
                                            Font-Size="Medium" ForeColor="Red"></asp:Label>
                                        <asp:TextBox ID="txtid" runat="server" CssClass="input" Width="16px" Visible="False"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <asp:Button ID="btnsave" runat="server" CssClass="btn btn-primary" Font-Bold="True"
                                            Text="Save" Width="87px" OnClick="btnsave_Click" />
                                        <asp:Button ID="btnmodify" runat="server" CssClass="btn btn-warning" Font-Bold="True"
                                            Text="Modify" Width="107px" OnClick="btnmodify_Click" Visible="False" />
                                        <asp:Button ID="btndelete" runat="server" CssClass="btn btn-danger" Font-Bold="True"
                                            Text="Delete" Width="107px" OnClick="btndelete_Click" Visible="False" OnClientClick="return confirm('Are you sure you want to delete...!')" />
                                        <asp:Button ID="btnrefresh" runat="server" CssClass="btn btn-info" Font-Bold="True"
                                            Text="Refresh" Width="107px" OnClick="btnrefresh_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 16px" colspan="4">
                                        <asp:Panel ID="panelgrid" Direction="LeftToRight" runat="server" Width="100%" Height="350px"
                                            ScrollBars="Both">
                                            <asp:DataGrid ID="grdSelect" runat="server" AllowSorting="True" AllowPaging="True"
                                                AutoGenerateColumns="False" BorderStyle="Solid" BorderColor="#999999" GridLines="Vertical"
                                                PageSize="30" CellPadding="3" DataKeyField="SRNO" BorderWidth="1px" CssClass="table table-bordered"
                                                SelectedItemStyle-Font-Italic="false" OnItemCommand="grdSelect_ItemCommand" OnItemDataBound="grdSelect_ItemDataBound">
                                                <Columns>
                                                    <asp:TemplateColumn HeaderText="SELECT">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Select" CssClass="UnderLink"
                                                                Font-Bold="true" Font-Underline="true"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <HeaderStyle ForeColor="White" CssClass="tblHeadGrid"></HeaderStyle>
                                                    </asp:TemplateColumn>
                                                    <asp:BoundColumn DataField="RequestedIDNm" HeaderText="MENU" ItemStyle-Wrap="false">
                                                        <ItemStyle Wrap="False" />
                                                    </asp:BoundColumn>
                                                    <asp:BoundColumn DataField="FORM_NAME" HeaderText="SUB MENU" ItemStyle-Wrap="false">
                                                        <ItemStyle Wrap="False" />
                                                    </asp:BoundColumn>
                                                    <asp:BoundColumn DataField="FromAmount" HeaderText="FROM AMOUNT" Visible="false">
                                                        <ItemStyle Wrap="False" />
                                                    </asp:BoundColumn>
                                                    <asp:BoundColumn DataField="TOAmount" HeaderText="TO AMOUNT" Visible="false">
                                                        <ItemStyle Wrap="False" />
                                                    </asp:BoundColumn>
                                                    <asp:BoundColumn DataField="USERCODENm" HeaderText="INITIATOR"></asp:BoundColumn>
                                                    <asp:BoundColumn DataField="APP1Nm" HeaderText="APPROVAL1"></asp:BoundColumn>
                                                    <asp:BoundColumn DataField="APP2Nm" HeaderText="APPROVAL2"></asp:BoundColumn>
                                                    <asp:BoundColumn DataField="APP3Nm" HeaderText="APPROVAL3"></asp:BoundColumn>
                                                    <asp:BoundColumn DataField="APP4Nm" HeaderText="APPROVAL4"></asp:BoundColumn>
                                                    <%--<asp:BoundColumn DataField="APP5" HeaderText="APPROVAL5">
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="APP6" HeaderText="APPROVAL6">
                            </asp:BoundColumn>
                             <asp:BoundColumn DataField="APP7" HeaderText="APPROVAL7">
                            </asp:BoundColumn>
                             <asp:BoundColumn DataField="APP8" HeaderText="APPROVAL8">
                            </asp:BoundColumn>--%>
                                                </Columns>
                                                <PagerStyle VerticalAlign="Top" NextPageText="Next" Font-Bold="True" Visible="False"
                                                    PrevPageText="Prev" HorizontalAlign="Left" Mode="NumericPages"></PagerStyle>
                                                <SelectedItemStyle Font-Italic="False" />
                                            </asp:DataGrid>
                                        </asp:Panel>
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
    <!-- jQuery 2.2.3 -->
    <script src="../../plugins/jQuery/jquery-2.2.3.min.js"></script>
    <script>
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
        });
</script>
</asp:Content>
