<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="IMS.Mobile.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Login </title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="container py-4">
        <div class="card shadow-lg p-4 rounded-3">
            <h3 class="text-center mb-4 text-primary">Login Details</h3>
            <div class="row g-3">
                <div class="col-md-4">
                    <label for="txtVoucherNo" class="form-label">User ID</label>
                    <asp:TextBox ID="txtUserId" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label for="txtVoucherDate" class="form-label">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control"  />
                </div>
                <div class="col-12 text-center mt-4">
                    <asp:Button ID="btnSave" runat="server" Text="Login" CssClass="btn btn-primary px-4" OnClick="btnSave_Click" />
                </div>
                <div  class="col-md-4">
                    <asp:Label ID="lblInvalidUser" runat="server" ForeColor="Red"></asp:Label>
                </div>
            </div>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
