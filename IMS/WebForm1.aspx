<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="IMS.WebForm1" %>

<!DOCTYPE html>
<!DOCTYPE html>
<html>

<head>
    <title>How to detect browser or tab closing
    </title>
    <style>
        .myGrid {
            background-color: #fff;
            margin: 5px 0 10px 0;
            border: solid 1px #525252;
            border-collapse: collapse;
        }

            .myGrid td {
                padding: 2px;
                border: solid 1px #c1c1c1;
                color: #717171;
            }

            .myGrid th {
                padding: 4px 2px;
                color: #fff;
                background-color: #424242;
                border-left: solid 1px #525252;
                font-size: 0.9em;
            }

            .myGrid .alt {
                background-color: #EFEFEF;
            }
    </style>

    <script src="js/gridviewScroll.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=GridView1.ClientID%>').gridviewScroll({
                      width: 500,
                      height: 500,
                      freezesize: 1,
                      arrowsize: 30,
                      varrowtopimg: "images/arrowvt.png",
                      varrowbottomimg: "images/arrowvb.png",
                      harrowleftimg: "images/arrowhl.png",
                      harrowrightimg: "images/arrowhr.png"
                  });
              });
    </script>


</head>

<body>
    <form id="frm" runat="server">
        <h2>Session Cleared</h2>
        <div style="display:none;">
        <h1 style="color: green">GeeksforGeeks
        </h1>

        <b>Detect browser or tab closing</b>

        <h3>Freeze gridview column using jquery in asp.net</h3>
        <br />
        <div id="gridContainer">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CellPadding="5"
                CssClass="myGrid" AlternatingRowStyle-CssClass="alt">
                <Columns>
                    <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-Width="120px" />
                    <asp:BoundField DataField="UOMName" HeaderText="UOMName" ItemStyle-Width="200px" />
                    <asp:BoundField DataField="CompoundUOMName" HeaderText="CompoundUOMName" ItemStyle-Width="200px" />
                    <asp:BoundField DataField="CombinedUOMName" HeaderText="CombinedUOMName" ItemStyle-Width="200px" />
                </Columns>
            </asp:GridView>
        </div>
            </div>
    </form>

</body>

</html>

