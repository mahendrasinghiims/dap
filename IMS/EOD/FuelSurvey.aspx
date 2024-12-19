<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="FuelSurvey.aspx.cs" Inherits="IMS.EOD.FuelSurvey" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            // Attach keydown event listener to the GridView
            document.getElementById('<%= gvFuelSurvey.ClientID %>').addEventListener('keydown', function (e) {
            // Check if the key pressed is Enter
            if (e.key === 'Enter' || e.keyCode === 13) {
                // Get the target element of the event
                var target = e.target;

                // Prevent the default behavior for Enter, except for buttons
                if (target.tagName !== 'BUTTON' && target.type !== 'submit') {
                    e.preventDefault();
                }
            }
        });
    });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="content-wrapper" style="min-height: 560px;" id="form" runat="server">
        <section class="content-header">
        <h1>
            <a href="../Common/Dashboard.aspx">Welcome To Retail ERP</a>
        </h1>
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Fuel Survey</li>
        </ol></section>
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">Fuel Survey</h3>
                    </div>
                    <!-- /.box-header -->

                    <div class="box-body">
                        <div class="col-md-12">
                            <div class="col-md-3">
                                <div class="input-group date">
                                    <span class="input-group-addon">&nbsp;&nbsp;&nbsp;&nbsp;Date&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                    <asp:TextBox ID="txtDate" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control pull-right"
                                        ClientIDMode="Static" AutoPostBack="True" OnTextChanged="txtDate_TextChanged"></asp:TextBox>
                                </div>
                            </div>


                            <div class="col-md-9">
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="col-md-12">
                            <div class="box box-danger">
                                <div class="box-header with-border" style="color: #DD4B39">
                                    <h3 class="box-title">
                                        <b>Fuel Survey</b></h3>
                                    &nbsp;&nbsp;<asp:CheckBox ID="cbFSurvey" runat="server" Text="&nbsp;SURVEY MISSING"></asp:CheckBox>
                                </div>
                                <asp:GridView ID="gvFuelSurvey" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                    class="table table-bordered" ShowHeader="true"
                                    OnRowCommand="gvFuelSurvey_RowCommand">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNo">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                <%--<asp:HiddenField ID="hfOurFuelPrice" runat="server" Value='<%# Eval("OurFuelPrice") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hfCompetitorPrice" runat="server" Value='<%# Eval("CompetitorPrice") %>'></asp:HiddenField>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Shift" >
                                            <ItemTemplate>
                                                <asp:Label ID="lblSurveyShift" runat="server" Text='<%# Eval("SurveyShift") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlSurvey" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Morning" Value="Morning"></asp:ListItem>
                                                    <asp:ListItem Text="Evening" Value="Evening"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fuel Type">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfueltype" runat="server" Text='<%# Eval("SaleType") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlFuelType" runat="server" CssClass="form-control">
                                                    <asp:ListItem Text="Select" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Diesel" Value="Diesel"></asp:ListItem>
                                                    <asp:ListItem Text="Gas" Value="Gas"></asp:ListItem>
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Our Fuel Price">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOurFuelPrice" runat="server" Text='<%# Eval("OurFuelPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtOurFuelPrice" runat="server" class="form-control" Width="80px"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Competitor Price">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCompetitorPrice" runat="server" Text='<%# Eval("CompetitorPrice") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtCompetitorPrice" runat="server" class="form-control" Width="80px"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="EOD File Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelSFName" runat="server" Text='<%# Eval("SaleLink") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:CheckBox ID="chksame" runat="server" Text="Save Old Doc" Checked="true" Enabled="false" />
                                                <asp:CheckBox ID="chkreplace" runat="server" Text="New Doc" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Physical File Name">
                                            <ItemTemplate>
                                                <a href='../../FileUpload/<%# Eval("SaleLink") %>' target="_blank">
                                                    <asp:Label ID="lblFuelPhyName" runat="server" Text='<%# Eval("PhysicalName") %>'></asp:Label></a>
                                                <asp:Label ID="lblEODfileId" runat="server" Text='<%# Eval("EODFileID") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate >
                                                <asp:FileUpload ID="fuFuel" runat="server" class="form-control" Style="padding: 0px 0px 0px 0px;" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remarks">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSDesc" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtSDesc" runat="server" class="form-control" Width="80px"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnSDel" runat="server" Text="X" class="btn-danger" CommandName="FSSurveyDelete" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Button ID="btnAttachSurvey" runat="server" Text="Attach" class="btn btn-danger" OnClick="btnAttachSurvey_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle Width="200px" />
                                </asp:GridView>
                                <div style="margin-left:550px;color:red;">Please click Save Old Doc if you want to retain the selected file.</div>
                                <div class="clearfix">&nbsp;</div>
                                <div style="margin-left:50px;font-size:16px">
                                    <asp:Label ID="lbMessage" Font-Bold="true" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                    </div>



                </div>
            </div>
        </div>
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
