<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="SmokeMargin.aspx.cs" Inherits="IMS.EOD.SmokeMargin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <script type="text/javascript" src="../Scripts/smokeMargin.js"></script>
    <%------------------- Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css"
        rel="stylesheet">
    <script type="text/javascript"
        src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%------------------- Toggle Reports-----------------%>

    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js" integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM=" crossorigin="anonymous"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            $(".select2").select2();
            $('#txtDate').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <style type="text/css">
        .toggle.ios,
        .toggle-on.ios,
        .toggle-off.ios {
            border-radius: 20px;
        }

            .toggle.ios .toggle-handle {
                border-radius: 20px;
            }

        table > thead:first-child > tr:first-child > th {
            border-top: 2px solid #000000 !important;
            border-top: 0px !important;
        }

        .div1 {
            height: 450px;
            overflow: auto
        }

        table th {
            position: -webkit-sticky;
            position: sticky;
            top: 0;
        }

        .thead1 {
            border-top: 2px solid #000000 !important;
            background-color: #3c8dbc !important;
            color: #fff !important;
            text-align: center
        }

        .table-bordered1 thead tr th,
        .table-bordered1 tbody tr th,
        .table-bordered1 tfoot tr th,
        .table-bordered1 thead tr td,
        .table-bordered1 tbody tr td,
        .table-bordered1 tfoot tr td {
            border: 2px solid #000000 !important;
        }

        .tableAmount {
            text-align: right;
            /* Set the alignment to right */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-wrapper" style="min-height: 560px;">
        <section class="content-header">
            <h1>
                <a href="Dashboard.aspx">Welcome To Retail ERP</a>
            </h1>
            <ol class="breadcrumb">
                <li><a href="../Common/Dashboard.aspx"><i class="fa fa-home"></i>Home</a></li>
                <li class="active">Smoke Margin</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">Smoke Margin</h3>
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Category" title="Category" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Category</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCategory">
                                                <option value="0">Select</option>
                                                <option value="7">E-Cigarette</option>
                                                <option value="3">Milk</option>
                                                <option value="4">Tobacco</option>
                                                <option value="6">WWF</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4" style="display:none">
                                        <label for="Item" title="Item" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Item</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlItem">
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Date" title="Date" style="padding: 5px"
                                            class="col-sm-2 col-form-label col-form-label-sm">
                                            Date</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off"
                                                class="form-control form-control-sm" id="txtDate" onchange="getRecord()" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive tbl_Timesheet" style="height:350px;">
                                    <table id="tbl_SmokeMargin"
                                        class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead style="background:#3c8dbc">
                                            <tr style="background:#3c8dbc">
                                                <th style="background:#3c8dbc">#</th>
                                                <th style="background:#3c8dbc">Category</th>
                                                <th style="background:#3c8dbc">Item</th>
                                                <th style="background:#3c8dbc">Pack Size</th>
                                                <th style="background:#3c8dbc">Buying Price</th>
                                                <th style="background:#3c8dbc">Mark UP</th>
                                                <th style="background:#3c8dbc">S.P. 1Pk</th>
                                                <th style="background:#3c8dbc">Margin 1Pk</th>
                                                <th style="background:#3c8dbc">Margin 1Pk Deal</th>
                                                <th style="background:#3c8dbc">S.P. 1Pk Deal</th>
                                                <th style="background:#3c8dbc">S.P. 2Pk</th>
                                                <th style="background:#3c8dbc">Margin 2Pk</th>
                                                <th style="background:#3c8dbc">Margin 2Pk Deal</th>
                                                <th style="background:#3c8dbc">S.P. 2Pk Deal</th>
                                                <th style="background:#3c8dbc">Regular Carton</th>
                                                <th style="background:#3c8dbc">Margin Regular Carton</th>
                                                <th style="background:#3c8dbc">Discounted Carton</th>
                                                <th style="background:#3c8dbc">Margin Discounted Carton</th>
                                            </tr>
                                        </thead>
                                        <tbody id="tbd_SmokeMargin">
                                        </tbody>
                                    </table>
                                </div>
                                <div class="row mb-3 col-sm-4">
                                        <div class="col-sm-10">
                                            <input type="button" title="Submit" id="btnSubmit"
                                                 class="btn btn-primary" value="Submit" />
                                        </div>
                                    </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <script type="text/javascript">

        var sessionSiteCode = '<%= Session["SId"] %>';
        var sessionDate = '<%= Session["DEODt"] %>';
        var empId = '<%= Session["EId"]%>'

    </script>
</asp:Content>
