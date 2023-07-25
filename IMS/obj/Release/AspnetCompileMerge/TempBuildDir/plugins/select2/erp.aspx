<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="erp.aspx.cs" Inherits="IMS.plugins.select2.erp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="btnNew" runat="server" Text="New" OnClick="btnNew_Click" />
            <asp:Button ID="btnOld" runat="server" Text="Old" OnClick="btnOld_Click" />
            <asp:Button ID="btnDrop" runat="server" Text="Drop" OnClick="btnDrop_Click" />
        </div>
        <div>
            <asp:TextBox ID="txt" runat="server"></asp:TextBox>
        </div>
        <div>
            <asp:GridView ID="grdview" runat="server">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
