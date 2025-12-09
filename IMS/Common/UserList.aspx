<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="UserList.aspx.cs" Inherits="IMS.Common.UserList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="col-md-12">
                            <div class="box-body">
                                <asp:GridView ID="gdvuserlist" runat="server" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:BoundField DataField="UserId" HeaderText="UserId" />
                                        <asp:BoundField DataField="UserPwd" HeaderText="UserPwd" />
                                        <asp:BoundField DataField="SiteId" HeaderText="SiteId" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
