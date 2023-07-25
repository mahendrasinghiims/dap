<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Site.aspx.cs" Inherits="IMS.Site" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Retail ERP</title>
    <%--<link rel="shortcut icon" href="images/expense-management.png" />--%>
    <!-- Bootstrap 3.3.6 -->
    <link rel="stylesheet" type="text/css" href="bootstrap/css/bootstrap.min.css" />
    <!-- Font Awesome -->
    <link href="Styles/font-awesome4.5.0.min.css" rel="stylesheet" type="text/css" />
    <!-- Ionicons -->
    <link href="Styles/ionicons2.0.1.min.css" rel="stylesheet" type="text/css" />
    <!-- Theme style -->
    <link href="dist/css/AdminLTE.min.css" rel="stylesheet" type="text/css" />
    <!-- iCheck -->
    <link href="plugins/iCheck/square/blue.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        body {
            background-image: url(images/1.jpg);
            background-repeat: no-repeat;
            background-size: 100%;
        }
    </style>
    <style type="text/css">
        .style1 {
            font-size: 16px;
            font-weight: bold;
            color: #FFFFFF;
        }

        .style7 {
            height: 35px;
            color: #CEF3FF;
            font-size: 20px;
            font-weight: bold;
            font-family: Arial;
            color: #CEF3FF;
        }

        .modelbackground {
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.9;
        }

        .modelpopup {
            background-color: #FFFFFF;
            width: 300px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0
        }

            .modelpopup .header {
                background-color: #2FBDF1;
                height: 30px;
                color: White;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
                border-top-left-radius: 6px;
                border-top-right-radius: 6px;
            }

            .modelpopup .body {
                font-family: Arial;
                min-height: 50px;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
            }
    </style>
</head>
<body style="background-image: url(dist/img/credit/ShellGS.jpeg)">
    <form id="form1" runat="server" method="post">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="login-box">
            <div class="login-logo">
                <div style="font-size: 14px; padding: 100px; line-height: 5px;">
                </div>
            </div>
            <!-- /.login-logo -->
            <div class="login-box-body">
                <div style="background-color: #367FA9; color: White; font-weight: bold; font-size: 16px; text-align: center; line-height: 30px;">Select Site Name</div>
                <br />
                <form action="../../index2.html" method="post">
                    <div class="form-group has-feedback" style="padding: 5px">
                        <asp:DropDownList ID="ddlSite" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="form-group has-feedback" style="padding: 5px">
                        <asp:DropDownList ID="ddlrole" runat="server" Visible="false" CssClass="form-control">
                            <asp:ListItem Value="2">SSVR</asp:ListItem>
                            <asp:ListItem Value="1">Deop</asp:ListItem>
                         </asp:DropDownList>
                    </div>
                    <div class="form-group has-feedback" style="padding: 5px; text-align: center;">
                        <asp:Button ID="btnContinue" runat="server" Text="Continue" CssClass="btn-facebook" OnClick="btnContinue_Click" />
                    </div>
                    <div class="row">
                        <!-- /.col -->
                        <!-- /.col -->
                    </div>
                </form>
            </div>
            <!-- /.login-box-body -->
        </div>
    </form>
</body>
</html>
