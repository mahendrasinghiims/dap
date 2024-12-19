<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" EnableEventValidation="false" Inherits="IMS._Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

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
body
{
    background-image:url(images/1.jpg);
    background-repeat:no-repeat;
    background-size:100%;
    
}
</style>
<style type="text/css">
        .style1 {
	font-size: 16px;
	font-weight: bold;
	color: #FFFFFF;
}
.style7
    {
        height: 35px;
        color:#CEF3FF;
        font-size: 20px;
	font-weight: bold;
	font-family:Arial;
	color:#CEF3FF; 
    }
    .modelbackground
    {
        background-color:Black;
        filter:alpha(opacity=60);
        opacity:0.9;
    }
    .modelpopup
    {background-color:#FFFFFF;
     width:300px;
     border: 3px solid #0DA9D0;
     border-radius: 12px;
     padding:0
    }
    .modelpopup .header
    {background-color:#2FBDF1;
     height: 30px;
     color:White;
     line-height:30px;
     text-align:center;
     font-weight:bold;
     border-top-left-radius:6px;
     border-top-right-radius:6px;
    }
    .modelpopup .body
    {
        font-family:Arial;
        min-height: 50px;
     line-height: 30px;
     text-align:center;
     font-weight:bold;
    }
    </style>
    <script type="text/javascript">
        function validate() {
            var opas = document.getElementById("txtOldPwd").value;
            var npas = document.getElementById("txtNewPwd").value;
            var cpas = document.getElementById("txtConfPwd").value;
            if (npas == "" && cpas == "") {
                alert("Please Enter New Password And Confirm New Password...!");
                return false;
            }
            if (opas != npas) {
                if (npas != cpas) {
                    alert("Password Do Not Match...!");
                    return false;
                }
                return true;
            }
            else {
                alert("This Password Is Already Exist, Please Enter New Password.");
                return false;
            }
        }
    </script>
</head>
<body style="background-image:url(dist/img/credit/chevron.jpg")">
    <form id="form1" runat="server" method="post">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="login-box">
  <div class="login-logo">
   <div style="font-size:14px; padding:20px; line-height:5px;"><i><font size="10px;" color="#DD4B39"; "><b>Retail ERP</b></font></i><font size="5px;"><b></b></font>
       </div>
   
  </div>
  <!-- /.login-logo -->
  <div class="login-box-body">
  <div style="background-color:#367FA9;color:White;font-weight:bold; font-size:16px; text-align:center;line-height:30px;">Sign in to start your session</div>
  
  
 <%-- <div style="text-align:center;font-size:16px; padding:5px;">
    <asp:RadioButton ID="rbV" runat="server" AutoPostBack="True" 
                                                    GroupName="Catagory" Text=" Branch" Checked="true" 
                                                    oncheckedchanged="rbV_CheckedChanged"/>&nbsp;&nbsp;
                                                 
                                                <asp:RadioButton ID="rbNO" runat="server" AutoPostBack="True" 
                                                    GroupName="Catagory" Text=" Others" 
                                                    oncheckedchanged="rbNO_CheckedChanged" /></div>--%>

                                                   <div class="col-xs-4" style="text-align: right; width:30px; padding:5px;">
                                                    <asp:Label ID="lblUnit" runat="server" Text="Unit" style="display:none;font-weight:bold;font-size:16px; text-align:right; padding-right:5px; "></asp:Label>
                                                    </div><div  class="col-xs-4" >
                                                    <asp:DropDownList ID="CmbUnit" runat="server" CssClass="form-control" Width="290px"
                                                        TabIndex="1"  Font-Bold="True" meta:resourcekey="CmbUnitResource1" 
                                                        Font-Names="Tahoma" Font-Size="8pt" style="display:none; "></asp:DropDownList>
                                                        </div>
                                        
    <br />

    <form action="../../index2.html" method="post">
   <div style=" font-size:16px; color:Red; font-weight:bold; text-align:center; padding:5px;">
    <asp:Label ID="lblInvalidUser" CssClass="Red" runat="server"></asp:Label><br />
    </div>

      <div class="form-group has-feedback" style="padding:5px">
      <asp:TextBox ID="txtUserId" CssClass="form-control"
                        runat="server" placeholder="User ID"></asp:TextBox>
        <%--<input type="email" class="form-control" placeholder="Email">--%>
        <span class="glyphicon glyphicon-envelope form-control-feedback"></span>
      </div>
      <div class="form-group has-feedback"  style="padding:5px">
        <asp:TextBox ID="txtPassword" CssClass="form-control"
                        TextMode="Password" runat="server" placeholder="Password"></asp:TextBox>
        <%--<input type="password" class="form-control" placeholder="Password">--%>
        <span class="glyphicon glyphicon-lock form-control-feedback"></span>
      </div>
      <div class="row">
        <div class="col-xs-8">
          <div class="checkbox icheck">
            <%--<label>
              <input type="checkbox"> Remember Me
            </label>--%>
          </div>
        </div>
        <!-- /.col -->
        <div class="col-xs-4">
        <asp:Button ID="btnEnter" runat="server" Text="Login" Width="80px"  OnClick="btnEnter_Click" CssClass="btn btn-primary btn-block btn-flat"/>
          <%--<button type="submit" class="btn btn-primary btn-block btn-flat">Sign In</button>--%>
        </div>
        <!-- /.col -->
      </div>
    </form>

  </div>
  <!-- /.login-box-body -->

     
    <br />
    <br />
    <br />
    <br />
        <asp:Panel ID="pnlChangePwd" runat="server" style="width:500px;height:200px;display:none;" CssClass="modelpopup">
        <div class="header">CHANGE YOUR PASSWORD</div><div class="body">
        <table>
        <tr>
                <td colspan="3" class="tablepadding" align="center"><asp:Label ID="lblChangeMsg" CssClass="Red" runat="server"></asp:Label></td>
              </tr>
              <tr>
                <td width="50%" style="padding-left:25px;font-size:12px;">Old Password</td>
                <td width="5%">&nbsp;</td>
                <td width="45%" class="tablepadding"><asp:TextBox ID="txtOldPwd" Width="180px"  CssClass="input"
                        TextMode="Password" runat="server" BackColor="#E3E3E3" ForeColor="#000000"></asp:TextBox>
                     <asp:TextBox ID="txtOldPwd1" Width="180px"  CssClass="input" style="display:none;" Enabled="false"
                         runat="server" BackColor="#E3E3E3" ForeColor="#000000"></asp:TextBox></td>
              </tr>
              <tr>
                <td width="50%" style="padding-left:25px;font-size:12px;">New Password</td>
                <td width="5%">&nbsp;</td>
                <td width="45%" class="tablepadding">
                      <asp:TextBox ID="txtNewPwd" Width="180px"  CssClass="input"
                        TextMode="Password" runat="server" BackColor="#E3E3E3" ForeColor="#000000"></asp:TextBox></td>
              </tr>
              <tr class="tablepadding">
                <td  style="padding-left:25px;font-size:12px;">Confirm New Password</td>
                <td>&nbsp;</td>
                <td class="tablepadding">
                    <asp:TextBox ID="txtConfPwd" Width="180px"  CssClass="input"
                        TextMode="Password" runat="server" BackColor="#E3E3E3" ForeColor="#000000"></asp:TextBox></td>
              </tr>
              <tr class="tablepadding">
                <td class="tablepadding" colspan="3"><div style="text-align:right;">
                    <asp:Button ID="btnChange" runat="server" Text="Change Password" Width="140px" 
                        onclick="btnChange_Click" CssClass="btn btn-primary" OnClientClick="return validate()"/>
                </div>
                </td>
              </tr>
        </table>
        </div>        
        </asp:Panel>
        <asp:HiddenField ID="hfChange" runat="server" />
        <asp:ModalPopupExtender ID="mpeChange" runat="server" TargetControlID="hfChange" PopupControlID="pnlChangePwd" BackgroundCssClass="modelbackground">
        </asp:ModalPopupExtender>
        
</div>
        <div align="center">Powered by <a href="http://www.unilinkindia.com" target="_blank" > <font color="navy"> <b>Unilink Software Pvt. Ltd.</b></font></a></div>
<!-- jQuery 2.2.3 -->
    <script src="plugins/jQuery/jquery-2.2.3.min.js" type="text/javascript"></script>
<!-- Bootstrap 3.3.6 -->
    <script src="bootstrap/js/bootstrap.min.js" type="text/javascript"></script>
<!-- iCheck -->
    <script src="plugins/iCheck/icheck.min.js" type="text/javascript"></script>
<%--<script>
    $(function () {
        $('input').iCheck({
            checkboxClass: 'icheckbox_square-blue',
            radioClass: 'iradio_square-blue',
            increaseArea: '20%' // optional
        });
    });
</script>--%>
</form>
    </body>
</html>
