<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EntryForm.aspx.cs" EnableEventValidation="false" Inherits="IMS.Audit.EntryForm" %>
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
<body></body>