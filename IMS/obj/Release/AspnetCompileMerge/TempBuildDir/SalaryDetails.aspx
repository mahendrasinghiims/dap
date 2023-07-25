<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SalaryDetails.aspx.cs" Inherits="IMS.SalaryDetails" %>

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
            <div class="login-box-body" style="width: 400px">
                <table style="width: 100%">
                    <tr>
                        <td colspan="2" style="text-align: center; height: 50px;">Your Salary Details..</td>
                    </tr>
                    <tr>
                        <td>SiteName</td>
                        <td>
                            <asp:TextBox ID="lblSiteName" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Month</td>
                        <td>
                            <asp:TextBox ID="lblMonth" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Month Hours</td>
                        <td>
                            <asp:TextBox ID="lblMonthHrs" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Wage Rate</td>
                        <td>
                            <asp:TextBox ID="lblWageRate" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Incentives</td>
                        <td>
                            <asp:TextBox ID="txtIncentives" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Amount</td>
                        <td>
                            <asp:TextBox ID="lblTotal" runat="server" CssClass="lblTotal" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Payroll Hours</td>
                        <td>
                            <asp:TextBox ID="txtPayrollHours" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>OT Hours</td>
                        <td>
                            <asp:TextBox ID="txtOTHours" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Stat 1.5 Hours</td>
                        <td>
                            <asp:TextBox ID="txtStathrs1_5" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Stat Hours</td>
                        <td>
                            <asp:TextBox ID="txtStathrs" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Payroll</td>
                        <td>
                            <asp:TextBox ID="txtVacPay" runat="server" CssClass="txtVacPay" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Tax</td>
                        <td>
                            <asp:TextBox ID="txtTaxAmount" runat="server" CssClass="txtTaxAmount" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Personal Loan</td>
                        <td>
                            <asp:TextBox ID="txtPloan" runat="server" CssClass="txtPloan" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Advance</td>
                        <td>
                            <asp:TextBox ID="txtAdvance" runat="server" CssClass="txtAdvance" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Month Payable</td>
                        <td>
                            <asp:TextBox ID="lblMonthpayable" runat="server" CssClass="lblMonthpayable" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Difference
                        </td>
                        <td>
                            <asp:TextBox ID="lblStatAmtPay" runat="server" CssClass="lblStatAmtPay" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Final Adjustment</td>
                        <td>
                            <asp:TextBox ID="txtFinalAdjustment" runat="server" CssClass="txtFinalAdjustment" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Cash Rate
                        </td>
                        <td>
                            <asp:TextBox ID="txtCashRate" runat="server" CssClass="txtCashRate" Text=""></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>Cash Payment</td>
                        <td>
                            <asp:TextBox ID="txtCashPayment" runat="server" Text=""></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td style="height: 20px;"></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align:center;">
                            <asp:Button ID="btnAccept" runat="server" Text="Accept" CssClass="btn btn-primary btn-block" Width="100px" />
                            <asp:Button ID="btnReject" runat="server" Text="Discuss" CssClass="btn btn-primary btn-block" Width="100px" />
                        </td>
                    </tr>
                </table>
            </div>
            <!-- /.login-box-body -->
        </div>
    </form>
</body>
</html>

