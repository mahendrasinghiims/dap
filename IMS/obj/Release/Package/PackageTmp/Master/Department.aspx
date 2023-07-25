<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="Department.aspx.cs" Inherits="IMS.Master.Department" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
      <h1>
        <a href="Dashboard.aspx"> Welcome To Retail ERP</a>
      </h1>
      <ol class="breadcrumb">
        <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i> Home</a></li>
        <li class="active">Department</li>
      </ol>
    </section>
        <section class="content">
        <div class="row">
      <div class="col-md-12">
      <div class="box box-primary">
            <div class="box-header with-border">
              <h3 class="box-title">Department Master</h3>
            </div>            
            <form class="form-horizontal">
            <div class="box-body">
              <div class="col-sm-4">
                  <div class="input-group" >
                  <span class="input-group-addon">Department Id</span>
                     <asp:TextBox ID="txtDeptId" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                  </div>
                  </div>
                  <div class="col-sm-4">
                  <div class="input-group" >
                  </div>
                  </div>
                  <div class="col-sm-4">
                  <div class="input-group" >
                  </div>
                  </div>
                  <br /><br />
              <div class="col-sm-4">
                  <div class="input-group" >
                  <span class="input-group-addon">Department Name</span>
                     <asp:TextBox ID="txtDeptNm" runat="server" class="form-control"></asp:TextBox>
                  </div>
                  </div>
                  <div class="col-sm-4">
                  <div class="input-group" >
                  </div>
                  </div>
                  <div class="col-sm-4">
                  <div class="input-group" >
                  </div>
                  </div>
                  <br />

                </div>

            <div class="box-footer">
              <asp:Button ID="btnAdd" runat="server" Text="Add" 
                    class="btn btn-primary pull-left" onclick="btnAdd_Click"></asp:Button>
                      <asp:Button ID="btnUpdate" runat="server" Text="Update" class="btn btn-info" 
                      onclick="btnUpdate_Click" style="display:none;"></asp:Button>
                      <asp:Button ID="btnDel" runat="server" Text="Delete" class="btn btn-danger" style="display:none;"
                      onclick="btnDel_Click" OnClientClick="return confirm('Are you sure you want to delete...!')"></asp:Button>
                    &nbsp;&nbsp; <asp:Label ID="lblMsg" runat="server" style="color:Red;font-weight:bold;"></asp:Label>
              </div>

              <asp:GridView ID="gvDept" runat="server" AutoGenerateColumns="false"  
                class="table table-bordered table-striped" onrowcommand="gvDept_RowCommand"
              >
    <Columns>
    <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbSelect" runat="server" CommandArgument='<%# Container.DataItemIndex %>'>Select</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SNo">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department Id">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDeptId" runat="server" Text='<%# Eval("DepartmentId") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDeptNm" runat="server" Text='<%# Eval("DepartmentName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
    </Columns>
</asp:GridView>
            </form>
            </div>
      </div>
      </div>
        </section>
    </div>
</asp:Content>
