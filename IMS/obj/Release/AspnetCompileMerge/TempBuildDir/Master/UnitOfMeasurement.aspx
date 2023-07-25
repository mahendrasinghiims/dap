<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" EnableViewState="true"
    CodeBehind="UnitOfMeasurement.aspx.cs" Inherits="IMS.Master.UnitOfMeasurement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
        <h1>
            <a href="Dashboard.aspx">Welcome To Retail ERP</a>
        </h1>
        <ol class="breadcrumb">
            <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
            <li class="active">Unit of Measurement</li>
        </ol>
        </section>
        <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header with-border">
                        <h3 class="box-title">
                            Unit of Measurement</h3>
                    </div>
                    <form class="form-horizontal">
                    <div class="box-body">
                       
                        
                        <div class="col-sm-4">
                            <div class="input-group">
                                <asp:HiddenField ID="hdfPk_UOMId" runat="server" ></asp:HiddenField>
                                <span class="input-group-addon">*Unit Of Measurement:</span>
                                <asp:TextBox ID="txtUOMName" runat="server" OnTextChanged="txtUOMName_TextChanged" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        
                        <%--<div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">*Value:</span>
                                <asp:TextBox ID="txtValue" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>--%>
                        <br />
                    </div>
                        <div class="box-body">
                            <div class="col-sm-4">
                            <div class="input-group">
                                <span class="input-group-addon">Description:</span>
                                <asp:TextBox ID="txtUOMDescription" runat="server" TextMode="MultiLine" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                            <div class="clearfix">&nbsp; </div>
                            <br />
                           <div class="col-md-9">
                                <div class="col-sm-1">
                            <asp:CheckBox ID="isActiveBox" runat="server" AutoPostBack="true" Checked="true" OnCheckedChanged="chkIsActive_CheckedChanged"></asp:CheckBox>
                                <asp:Label ID="lblIsActiveStatus" Text="Active" runat="server"></asp:Label>
                        </div>
                            <div class="col-sm-2">
                            <asp:CheckBox ID="isCompound" OnCheckedChanged="isCompound_CheckedChanged" AutoPostBack="true" runat="server"></asp:CheckBox>
                                <asp:Label ID="lblCompound" Text="UOM Conversion" runat="server"></asp:Label>
                        </div>
                           </div>
                            
                        </div>
                        <div>
                            <table class="table-responsive">
                                <tr>
                                    <td>
                                <asp:Label ID="lblName" BorderStyle="None" runat="server" class="form-control"></asp:Label>
                            
                                    </td>
                                    <td>
                                <asp:TextBox ID="txtValue" Width="70px" runat="server" class="form-control"></asp:TextBox>
                               
                                    </td>
                                    <td>&nbsp; </td>
                                    <td>
                                        <asp:DropDownList ID="cmbUOM" Width="220" CssClass="form-control" runat="server"></asp:DropDownList>
                                   
                                
                                    </td>
                                </tr>
                            </table>
                        </div>
                    <div class="box-footer">
                        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" class="btn btn-primary pull-left"></asp:Button>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" 
                            Style="display: none;"></asp:Button>
                        <asp:Button ID="btnDel" runat="server" Text="Delete" OnClick="btnDel_Click" class="btn btn-danger">
                        </asp:Button>
                        &nbsp;&nbsp;
                        <asp:Label ID="lblMsg" runat="server" Style="color: Red; font-weight: bold;"></asp:Label>
                    </div>
                    <div class="box-body">
                        <hr />
                        <div class="row">
                            <%-- <div class="col-sm-4" style="float:right;">
                            <div class="input-group" >
                                   <span class="input-group-addon">Search:</span>
                                <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" class="form-control"></asp:TextBox>
                            </div>
                        </div>--%>
                        </div>
                        <div>
                            <asp:GridView ID="grdUOM" runat="server" OnRowCommand="grdUOM_RowCommand" AutoGenerateColumns="false" class="table table-bordered table-striped">
                                <Columns>
                                    <asp:TemplateField HeaderText="#" ItemStyle-Width="100">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SNo" ItemStyle-Width="100">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="UOM Id" Visible="false" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUOMId" runat="server"  Text='<%# Eval("UOMId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unit of Measurement" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUOMName" runat="server"  Text='<%# Eval("UOMName") %>'></asp:Label>
                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <%--<asp:TemplateField HeaderText="Type of Unit" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTypeOfUnit" runat="server" Text='<%# Eval("TypeOfUnit") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                        <%-- <asp:TemplateField HeaderText="Value" ItemStyle-Width="100">
                                        <ItemTemplate>
                                            <asp:Label ID="lblValue" runat="server" Text='<%# Eval("UOMValue") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <%--<asp:TemplateField HeaderText="Status" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("ActiveStatus") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                     <asp:TemplateField HeaderText="UOM Conversion" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUOMCompoundValue" runat="server" Text='<%# Eval("StrUOMCompoundValue") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <div class="col-sm-6">
                            <asp:Label ID="lblRecordCount" runat="server"></asp:Label>
                        </div>
                    </div>
                    </form>
                </div>
            </div>
        </div>
        </section>
    </div>
</asp:Content>
