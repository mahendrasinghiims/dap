<%@ Page Title="" Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="ChatServer.aspx.cs" Inherits="IMS.Common.ChatServer" %>
<%@ Import Namespace="System.Data" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../bootstrap/css/style.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper">
        <div class="dashboard-content-container" data-simplebar>
            <div class="dashboard-content-inner">

                <div class="messages-container margin-top-0">

                    <div class="messages-container-inner">

                        <!-- Messages -->
                        <div class="messages-inbox">
                            <div class="messages-content">
                                <div class="messages-headline">
                                    <span>List Of Users</span>
                                    <%--<input id="autocomplete-input" type="text" placeholder="Search">
									<i class="icon-material-outline-search"></i>--%>
                                </div>
                            </div>
                            <asp:Panel ID="Panel1" runat="server" Style="width: 100%; height: 515px; overflow: scroll">
                                <ul>
                                    <%
                                        if (ViewState["usrInfo"] != null)
                                        {
                                            DataTable dt = (DataTable)ViewState["usrInfo"];
                                            foreach (DataRow rw in dt.Rows)
                                            {
                                    %>
                                    <li>                                        
                                        <div class="message-by">
                                            <div class="message-by-headline">
                                                <a href="#">
                                                    <h4 onclick="abc('<% Response.Write(rw["EmpId"].ToString().Trim()); %>','<% Response.Write(rw["EmpName"].ToString().Trim()); %>','<% Response.Write(Session["EId"].ToString().Trim()); %>');"><% Response.Write(rw["EmpName"].ToString()); %>(<% Response.Write(rw["MessageCnt"].ToString()); %>)</h4>
                                                </a>
                                            </div>
                                        </div>
                                    </li>
                                    <% }
                                        }
                                    %>

                                    <%--<li class="active-message">
									<a href="#">
										<div class="message-avatar"><i class="status-icon status-offline"></i><img src="images/user-avatar-small-02.jpg" alt="" /></div>

										<div class="message-by">
											<div class="message-by-headline">
												<h5>Sindy Forest</h5>
												<span>Yesterday</span>
											</div>
											<p>Hi Tom! Hate to break it to you but I'm actually on vacation</p>
										</div>
									</a>
								</li>--%>
                                </ul>
                            </asp:Panel>
                        </div>
                        <!-- Messages / End -->

                        <!-- Message Content -->
                        <div class="message-content">

                            <div class="messages-headline">
                                <h4>Conversation With <span id="UName" style="color: #1D95D8;"></span></h4>
                                <asp:HiddenField ID="hfName" runat="server" />
                                <%--<a href="#" class="message-action"><i class="icon-feather-trash-2"></i> Delete Conversation</a>--%>
                            </div>

                            <!-- Message Content Inner -->
                            <div class="message-content-inner">
                                <asp:Panel ID="pnl" runat="server" Style="width: 100%; height: 400px; overflow: scroll">
                                    <div id="output"></div>
                                </asp:Panel>
                                <!-- Reply Area -->
                                <div class="message-reply">
                                    <asp:TextBox ID="txtMsg" runat="server" placeholder="Your Message" data-autoresize></asp:TextBox>
                                    <asp:Button ID="btnSend" runat="server" Text="Send" class="button ripple-effect" OnClick="btnSend_Click" OnClientClick="return abcSet('1')" />
                                    <%--<asp:Button ID="btnSend" runat="server" Text="Send" class="button ripple-effect" OnClick="btnSend_Click"/>--%>
                                    &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btnClose" runat="server" Text="Close" class="btn btn-danger" OnClick="btnClose_Click"/>
                                </div>

                            </div>
                            <!-- Message Content -->

                        </div>
                    </div>
                    <!-- Messages Container / End -->




                    <!-- Footer -->
                    <div class="dashboard-footer-spacer"></div>
                    <div class="small-footer margin-top-5">
                        <div class="clearfix"></div>
                    </div>
                    <!-- Footer / End -->

                </div>
            </div>
        </div>
    </div>
    <script src="../Scripts/jquery.min2.1.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function abc(data1, dataName, currName) {
            $("#UName").html(dataName);
            $("#ContentPlaceHolder1_hfName").val(data1);
            $.ajax({
                type: "POST",
                url: '/Park/Common/ChatServer.aspx/GetEmpList',
                data: '{"name":"' + data1 + '","currname":"' + currName + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                //beforeSend: function () {
                //    Show(); // Show loader icon  
                //},
                success: function (response) {
                    var data = JSON.parse(response.d);
                    $('#output').empty();
                    for (var key in data) {
                        $('#output').append('<div class="message-time-sign"><span>' + data[key].MessageDate + '</span></div>');
                        if (data[key].UserFrom == data[key].SS) {
                            $('#output').append('<div class="message-bubble me"><div class="message-bubble-inner"><div class="message-avatar"><img src="/images/user-avatar-small-01.jpg" alt="" /></div><div class="message-text"><p>' + data[key].Message + '</p></div></div><div class="clearfix"></div></div>');
                        }
                        else {
                            $('#output').append('<div class="message-bubble"><div class="message-bubble-inner"><div class="message-avatar"><img src="/images/user-avatar-small-02.jpg" alt="" /></div><div class="message-text"><p>' + data[key].Message + '</p></div></div><div class="clearfix"></div></div>');
                        }
                        //alert(data[key].UserFrom);
                        //alert(data[key].SNo);
                        //row1 = "<tr>";
                        //for (var k in data[key]) {
                        //    //row1 = row1 + '</td><td>' + data[key][k] + '</td>';
                        //    alert(data[key][k]);

                        //}
                        //$('#tbl_rpt tbody').append(row1 + '</tr>');
                    }
                    // Looping over emloyee list and display it  

                    //              var i = 0;
                    //              $.each(response, function (index, emp) {
                    //emp.
                    //                  alert(emp[i].UserFrom);
                    //                  alert(emp[i].Messages);
                    //                  i = i + 1;
                    //                  //$('#output').append('<div class="message-time-sign"><span>' + emp[0].MessageDate + '</span></div>');
                    //                  //if (emp.UserFrom.ToString() == Session["EId"].ToString()) {
                    //                  //    $('#output').append('<div class="message-bubble me"><div class="message-bubble-inner"><div class="message-avatar"><img src="images/user-avatar-small-01.jpg" alt="" /></div><div class="message-text"><p>' + emp.Message + '</p></div></div><div class="clearfix"></div></div>');
                    //                  //}
                    //                  //else {
                    //                  //    $('#output').append('<div class="message-bubble"><div class="message-bubble-inner"><div class="message-avatar"><img src="images/user-avatar-small-02.jpg" alt="" /></div><div class="message-text"><p>' + emp.Message +'</p></div></div><div class="clearfix"></div></div>');
                    //                  //}
                    //                  //$('#output').append('<p>Id: ' + emp.ID + '</p>' +
                    //                  //    '<p>Id: ' + emp.Name + '</p>');
                    //              });
                },
                complete: function () {
                    //Hide(); // Hide loader icon  
                },
                failure: function (jqXHR, textStatus, errorThrown) {
                    alert("HTTP Status: " + jqXHR.status + "; Error Text: " + jqXHR.responseText); // Display error message  
                }
            });
        }
        $(document).ready(function () {
            setInterval(function () {
                abcSet('2');
            }, 10000);
            var data = getUrlVars();
            if (data == '1' || data == '1#') {
                $("#Lheader").hide();
            }
            else {
                $("#ContentPlaceHolder1_btnClose").hide();
            }
        });
        function abcSet(data1) {
            var _hfName = $("#ContentPlaceHolder1_hfName").val();
            var _txtMsg = $("#ContentPlaceHolder1_txtMsg").val();
            $.ajax({
                type: "POST",
                url: '/Park/Common/ChatServer.aspx/SetEmpList',
                data: '{"name":"' + _hfName + '","currMsg":"' + _txtMsg + '","currStatus":"' + data1 + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                //beforeSend: function () {
                //    Show(); // Show loader icon  
                //},
                success: function (response) {
                    var data = JSON.parse(response.d);
                    $('#output').empty();
                    for (var key in data) {
                        $('#output').append('<div class="message-time-sign"><span>' + data[key].MessageDate + '</span></div>');
                        if (data[key].UserFrom == data[key].SS) {
                            $('#output').append('<div class="message-bubble me"><div class="message-bubble-inner"><div class="message-avatar"><img src="/images/user-avatar-small-01.jpg" alt="" /></div><div class="message-text"><p>' + data[key].Message + '</p></div></div><div class="clearfix"></div></div>');
                        }
                        else {
                            $('#output').append('<div class="message-bubble"><div class="message-bubble-inner"><div class="message-avatar"><img src="/images/user-avatar-small-02.jpg" alt="" /></div><div class="message-text"><p>' + data[key].Message + '</p></div></div><div class="clearfix"></div></div>');
                        }                        
                    }
                    if (data1 == "1") {
                        $("#ContentPlaceHolder1_txtMsg").val("");
                    }                    
                    return false;
                },
                complete: function () {
                    return false;
                    //Hide(); // Hide loader icon  
                },
                failure: function (jqXHR, textStatus, errorThrown) {
                    alert("HTTP Status: " + jqXHR.status + "; Error Text: " + jqXHR.responseText); // Display error message 
                    return false;
                }
            });
            return false;
        }
        function getUrlVars() {           
            var vars, hash;
            var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
            for (var i = 0; i < hashes.length; i++) {
                hash = hashes[i].split('=');
                //svars.push(hash[0]);
                vars= hash[1];
            }
            return vars;
        }
    </script>
</asp:Content>
