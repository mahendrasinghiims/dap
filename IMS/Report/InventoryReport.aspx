<%@ Page Language="C#" MasterPageFile="~/Controls/IMS.Master" AutoEventWireup="true" CodeBehind="InventoryReport.aspx.cs" Inherits="IMS.Report.InventoryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

    <%-------------------  Toggle Reports-----------------%>
    <link type="text/css" href="https://gitcdn.github.io/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" rel="stylesheet">
    <script type="text/javascript" src="https://gitcdn.github.io/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js"></script>
    <%-------------------  Toggle Reports-----------------%>

    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.3.js" integrity="sha256-nQLuAZGRRcILA+6dMBOvcRh5Pe310sBpanc6+QBmyVM=" crossorigin="anonymous"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/gh/linways/table-to-excel@v1.0.4/dist/tableToExcel.js"></script>
    <%-------------------  Export Reports-----------------%>
    <script type="text/javascript">
        $(function () {
            //Initialize Select2 Elements
            if (window.jQuery && $.fn && $.fn.select2) {
                $(".select2").select2();
            }
            $('#fm_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
            $('#to_Datepicker').datepicker({
                autoclose: true,
                format: 'dd-M-yyyy'
            });
        });
    </script>
    <style type="text/css">
        .toggle.ios, .toggle-on.ios, .toggle-off.ios {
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
            height: 600px;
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
            text-align: right; /* Set the alignment to right */
        }

        .vs-loading-overlay {
            position: fixed;
            inset: 0;
            background: rgba(255, 255, 255, .65);
            z-index: 9999;
            display: none;
            align-items: center;
            justify-content: center;
        }

        .vs-loading-overlay.is-active {
            display: flex;
        }

        .vs-loading-box {
            width: 420px;
            max-width: calc(100vw - 32px);
            background: #fff;
            border: 1px solid #ddd;
            border-radius: 8px;
            padding: 16px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, .12);
        }

        .vs-loading-title {
            font-weight: 700;
            margin-bottom: 10px;
        }

        .vs-progress {
            width: 100%;
            height: 10px;
            background: #e9ecef;
            border-radius: 999px;
            overflow: hidden;
        }

        .vs-progress > div {
            height: 100%;
            width: 40%;
            background: #3c8dbc;
            border-radius: 999px;
            animation: vs-indeterminate 1.1s infinite ease-in-out;
        }

        @keyframes vs-indeterminate {
            0% {
                transform: translateX(-120%);
            }

            100% {
                transform: translateX(280%);
            }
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
                <li class="active">Inventory Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-2">
                                    <h3 class="box-title" style="padding: 4%;">Inventory Report</h3>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-2">
                                    <select class="form-control" id="ddlType">
                                        <option value="3">Date</option>
                                        <option value="1">Month</option>
                                        <option value="2">Year</option>

                                    </select>
                                </div>
                                <div class="col-sm-2">
                                    <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Stock Point</label>
                                    <div class="col-sm-10">
                                        <select class="form-control" id="ddlStockPoint">                                            
                                            <option value="1">Back Office</option>
                                            <option value="2">Front Office</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Category</label>
                                    <div class="col-sm-10">
                                        <select class="form-control" id="ddlCategory">
                                            <option>Select Category</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Sub Category</label>
                                    <div class="col-sm-10">
                                        <select class="form-control" id="ddlSubCategory">
                                            <option value="0">Select Sub Category</option>
                                            <option value="23">Cigarette</option>
                                            <option value="26">Chewing Tobacco</option>
                                            <option value="27">Cigars</option>
                                            <option value="28">Singles</option>
                                        </select>
                                    </div>
                                </div>
                                <div class="col-sm-1" style="float: right">
                                    <i style="font-size: 24px; float: right; color: #1d6f42" class="fa" id="btnExport">&#xf1c3;</i>
                                    <span style="width: 5px; float: right">&nbsp; </span>
                                    <i style="font-size: 24px; float: right; color: red" class="fa" id="print" onclick="printContent()">&#xf1c1;</i>
                                </div>
                            </div>
                        </div>

                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-4" id="divCompany">
                                        <label for="Company" title="Company" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Company</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCompany"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4" id="divSite">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4" id="divMonth">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>

                                    <div class="row mb-3 col-sm-4" id="divYear">
                                        <label for="Yearly" title="Yearly" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Yearly</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="yearDropdown">
                                                <option>Select Year</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>


                                    <div class="row mb-3 col-sm-4">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">&nbsp;</label>

                                        <div class="col-sm-9">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive" id="div1">
                                    <div id="tbl_Month" class="tbl_Months">
                                        <table id="tblMonthly" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Item Category</th>
                                                    <th class="thead1">Stock Point Name</th>
                                                    <th class="thead1">Quantity</th>
                                                    <th class="thead1">Difference Quantity</th>
                                                    <th class="thead1">Return Quantity</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="4"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_M1"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_M2"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_M3"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Daily" class="tbl_Years">
                                        <table id="tblYearly" class="tableYearly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Year</th>
                                                    <th class="thead1">Month</th>
                                                    <th class="thead1">Item Category</th>
                                                    <th class="thead1">Stock Point Name</th>
                                                    <th class="thead1">Quantity</th>
                                                    <th class="thead1">Difference Quantity</th>
                                                    <th class="thead1">Return Quantity</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="5"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_Y1"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_Y2"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_Y3"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                    <div id="tbl_Dailly" class="tbl_Dailys">
                                        <table id="tblDaily" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                            <thead>
                                                <tr>
                                                    <th class="thead1">#</th>
                                                    <th class="thead1">Date</th>
                                                    <th class="thead1">Stock Point Name</th>
                                                    <th class="thead1">Item Category</th>
                                                    <th class="thead1">Item</th>
                                                    <th class="thead1">Quantity</th>
                                                    <th class="thead1">Difference Quantity</th>
                                                    <th class="thead1">Return Quantity</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                            </tbody>
                                            <tfoot>
                                                <tr>
                                                    <td colspan="5"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                    <td class="tableAmount">
                                                        <label id="lbl_D1"></label>
                                                    </td>
                                                    <td class="tableAmount report-diff">
                                                        <label id="lbl_D2"></label>
                                                    </td>
                                                    <td class="tableAmount">
                                                        <label id="lbl_D3"></label>
                                                    </td>
                                                </tr>
                                            </tfoot>
                                        </table>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
     <div id="vsLoading" class="vs-loading-overlay" aria-live="polite" aria-busy="true">
        <div class="vs-loading-box">
            <div class="vs-loading-title">Report Processing</div>
            <div class="vs-progress"><div></div></div>
            <div style="margin-top:10px; font-size:12px; color:#555;">Please wait while data is loading.</div>
        </div>
    </div>
    <script type="text/javascript">

        var count = 0;
        var tblMonthlyReportBody = $('#tblMonthly tbody');
        var tblMonthlyReport = $("#tblMonthly");
        var tblYearlyReportBody = $('#tblYearly tbody');
        var tblYearlyReport = $("#tblYearly");
        var tblDailyReportBody = $('#tblDaily tbody');
        var tblDailyReport = $("#tblDaily");

        var ddlMonth = $('#divMonth');
        var quarterSelector = $('#divQuarter');
        var sessionSiteCode = '<%= Session["SId"] %>';

        var GlbReport = {
            ReturnQuantity: 0,
            Quantity: 0,
            DifferenceQuantity: 0
        };
        $(document).ready(function () {
            $('#ddlMonth').prop("disabled", true);
            $('#yearDropdown').prop("disabled", true);
            $('#fm_Datepicker').prop("disabled", false);
            $('#to_Datepicker').prop("disabled", false);
            $('#ddlSubCategory').prop("disabled", true);
            bindYear();
            getCurrentMonthDateRange();
            reset();
            showHideTables(3);
            bindMonths();
            bindTable(3);
            getItemCategoryList();
            getCompantList();

            const role = '<%=Session["mRoleID"]%>';
            if (role === "2") {
                // Site users: keep session site filter and hide dropdowns to avoid confusion
                $('#divCompany').hide();
                $('#divSite').hide();
            }
            else {
                $('#ddlCompany').change(function () {
                    getSiteByCompany();
                });
            }
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                var currentYear = "";
                if ($('#yearDropdown').val() > 0) {
                    currentYear = $('#yearDropdown').val();
                }
                else {
                    currentYear = (new Date()).getFullYear();
                }
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                var firstDateString = formatDateString(firstDate);
                var lastDateString = formatDateString(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
                //bindTable();
            });
            $('#ddlType').change(function () {
                var selectedType = parseInt($("#ddlType").val()) || 0;
                showHideTables(selectedType);
                //bindTable(selectedType);
                if (selectedType === 1) {
                    if ($('#yearDropdown').val() != 'Select Year' && $("#ddlMonth").val() != '0') {
                        var selectedYear = $('#yearDropdown').val();
                        var firstDayOfYear = new Date(selectedYear, 0, 1);
                        var lastDayOfYear = new Date(selectedYear, 11, 31);
                        var dateFM = formatDateString(firstDayOfYear);
                        var tDate = formatDateString(lastDayOfYear);
                        $('#fm_Datepicker').val(dateFM);
                        $('#to_Datepicker').val(tDate);
                    }

                    $('#ddlMonth').prop("disabled", false);
                    $('#yearDropdown').prop("disabled", false);
                    $('#fm_Datepicker').prop("disabled", true);
                    $('#to_Datepicker').prop("disabled", true);
                    $('#yearDropdown').val("Select Year");
                    $("#ddlMonth").val("0");
                    reset()
                }
                if (selectedType === 2) {
                    $('#ddlMonth').prop("disabled", false);
                    $('#yearDropdown').prop("disabled", false);
                    $('#fm_Datepicker').prop("disabled", true);
                    $('#to_Datepicker').prop("disabled", true);
                    $('#yearDropdown').val("Select Year");
                    $("#ddlMonth").val("0");
                    reset()
                }
                if (selectedType === 3) {
                    $('#ddlMonth').prop("disabled", true);
                    $('#yearDropdown').prop("disabled", true);
                    $('#fm_Datepicker').prop("disabled", false);
                    $('#to_Datepicker').prop("disabled", false);
                    $('#yearDropdown').val("Select Year");
                    $("#ddlMonth").val("0");
                    reset()
                }
            });
            $('#yearDropdown').change(function () {
                debugger;
                var selectedType = parseInt($("#ddlType").val()) || 0;
                if (selectedType === 1) {
                    var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                    var currentYear = "";
                    if ($('#yearDropdown').val() > 0) {
                        currentYear = $('#yearDropdown').val();
                    }
                    else {
                        currentYear = (new Date()).getFullYear();
                    }
                    var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                    var lastDate = new Date(currentYear, selectedMonth, 0);
                    var firstDateString = formatDateString(firstDate);
                    var lastDateString = formatDateString(lastDate);
                    $("#fm_Datepicker").val(firstDateString);
                    $("#to_Datepicker").val(lastDateString);
                }
                else {
                    var selectedYear = $('#yearDropdown').val();
                    var firstDayOfYear = new Date(selectedYear, 0, 1);
                    var lastDayOfYear = new Date(selectedYear, 11, 31);
                    var dateFM = formatDateString(firstDayOfYear);
                    var tDate = formatDateString(lastDayOfYear);
                    $('#fm_Datepicker').val(dateFM);
                    $('#to_Datepicker').val(tDate);
                }
                //bindTable(2);
            })
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    let isChecked = $('#ddlType').val();
                    if (isChecked == 1)
                        table = document.getElementsByClassName("tableMonthly");
                    else if (isChecked == 2)
                        table = document.getElementsByClassName("tableYearly");
                    else
                        table = document.getElementsByClassName("tableDaily");
                    if (count > 0 && isChecked == 1) {
                        TableToExcel.convert(table[0], {
                            name: `InventoryMonthlyReport.xlsx`,
                            sheet: {
                                name: 'Inventory Report'
                            }
                        });
                    }
                    else if (count > 0 && isChecked == 2) {
                        TableToExcel.convert(table[0], {
                            name: `InventoryYearlyReport.xlsx`,
                            sheet: {
                                name: 'Inventory Report'
                            }
                        });
                    }
                    else if (count > 0 && isChecked == 3) {
                        TableToExcel.convert(table[0], {
                            name: `InventoryDailyReport.xlsx`,
                            sheet: {
                                name: 'Inventory Report'
                            }
                        });
                    }
                    else {
                        alert("NO RECORDS FOUND!")
                    }
                }
                else {
                    return false;
                }
            });
            $('#ddlCategory').change(function () {
                if ($('#ddlCategory').val() == "4") {
                    $('#ddlSubCategory').prop("disabled", false);
                }
                else {
                    $('#ddlSubCategory').prop("disabled", true);
                }
            })
        });
        function printContent() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = "";
                var customHeading = "";
                var siteName = "";
                //if ($('#ddlSite option:selected').text() != "Select an option")
                //    siteName = $('#ddlSite option:selected').text();
                let isChecked = $('#ddlType').val();
                if (isChecked == 1) {
                    table = document.getElementsByClassName("tbl_Months")[0];
                    customHeading = siteName + ' Inventory Monthly Report';
                }
                else if (isChecked == 2) {
                    table = document.getElementsByClassName("tbl_Years")[0];
                    customHeading = siteName + 'Inventory Yearly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + 'Inventory Daily Report';
                }
                if (count > 0) {
                    var style = "<style>";
                    style = style + "table {width: 100%;font: 17px Calibri;}";
                    style = style + "table, th, td {border: solid 1px #DDD; border-collapse: collapse;";
                    style = style + "padding: 2px 3px;text-align: center;}";
                    style = style + "table, th {color: black}";
                    style = style + "</style>";
                    var win = window.open('', '', 'height=700,width=700');
                    win.document.write(style); //  add the style.
                    win.document.write(table.innerHTML);
                    win.document.close();
                    win.document.title = customHeading;
                    win.print();
                    win.close();
                }
                else {
                    alert("NO RECORDS FOUND!");
                }
            }
            else {
                return false;
            }
        }
        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var day = String(date.getDate()).padStart(2, '0');
            return `${year}-${month}-${day}`;
        }
        function bindTable(reportType) {
            reset();
            if (reportType === undefined)
                reportType = $('#ddlType').val();
            var fDate = $("#fm_Datepicker").val();
            var tDate = $("#to_Datepicker").val();
            var category = $("#ddlCategory").val();
            var subcategory = $("#ddlSubCategory").val();
            var stockpoint = $("#ddlStockPoint").val();
            var company = $("#ddlCompany").val();
            if (stockpoint == '') { stockpoint = 0; }
            if (category == '') { category = 0; }
            var role = '<%=Session["mRoleID"]%>';
            var siteId = "0";
            if (role == "2") {
                siteId = '<%= Session["SId"] %>';
            }
            else {
                siteId = ($("#ddlSite").val() || "0");
            }
            var dataToSend = {
                fromDate: fDate,
                toDate: tDate,
                siteId: siteId,
                type: reportType,
                ItemCategory: category,
                StockPointID: stockpoint,
                subcategory: subcategory,
                company: company
            };
            if (fDate !== "" && tDate !== "") {
                $("#vsLoading").addClass("is-active");
                if (reportType == 1) {
                    $.ajax({
                        type: 'POST',
                        url: 'InventoryReport.aspx/GetInventoryReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        complete: function () {
                            $("#vsLoading").removeClass("is-active");
                        },
                        success: function (response) {
                            tblMonthlyReportBody.empty();
                            reset();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.Quantity = parseFloat(GlbReport.Quantity || 0) + parseFloat(item.Quantity);
                                        GlbReport.DifferenceQuantity = parseFloat(GlbReport.DifferenceQuantity || 0) + parseFloat(item.DifferenceQuantity);
                                        GlbReport.ReturnQuantity = parseFloat(GlbReport.ReturnQuantity || 0) + parseFloat(item.ReturnQuantity);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.ItemCategoryName + '</td>' +
                                            '<td>' + item.StockPointName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Quantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.DifferenceQuantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ReturnQuantity).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_M1").text(formatAmount(GlbReport.Quantity.toFixed(2)));
                                    $("#lbl_M2").text(formatAmount(GlbReport.DifferenceQuantity.toFixed(2)));
                                    $("#lbl_M3").text(formatAmount(GlbReport.ReturnQuantity.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    $("#div1").removeClass("div1");
                                    var row = '<tr>' +
                                        '<td colspan="7" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblMonthlyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
                else if (reportType == 2) {
                    $.ajax({
                        type: 'POST',
                        url: 'InventoryReport.aspx/GetInventoryReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        complete: function () {
                            $("#vsLoading").removeClass("is-active");
                        },
                        success: function (response) {
                            reset();
                            tblYearlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.Quantity = parseFloat(GlbReport.Quantity || 0) + parseFloat(item.Quantity);
                                        GlbReport.DifferenceQuantity = parseFloat(GlbReport.DifferenceQuantity || 0) + parseFloat(item.DifferenceQuantity);
                                        GlbReport.ReturnQuantity = parseFloat(GlbReport.ReturnQuantity || 0) + parseFloat(item.ReturnQuantity);
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td>' + item.YearNumber + '</td>' +
                                            '<td>' + item.MonthName + '</td>' +
                                            '<td>' + item.ItemCategoryName + '</td>' +
                                            '<td>' + item.StockPointName + '</td>' +

                                            '<td class="tableAmount">' + parseFloat(item.Quantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.DifferenceQuantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ReturnQuantity).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblYearlyReportBody.append(row);
                                    });
                                    $("#lbl_Y1").text(formatAmount(GlbReport.Quantity.toFixed(2)));
                                    $("#lbl_Y2").text(formatAmount(GlbReport.DifferenceQuantity.toFixed(2)));
                                    $("#lbl_Y3").text(formatAmount(GlbReport.ReturnQuantity.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    $("#div1").removeClass("div1");
                                    var row = '<tr>' +
                                        '<td colspan="9" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblYearlyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
                else {
                    $.ajax({
                        type: 'POST',
                        url: 'InventoryReport.aspx/GetInventoryReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        complete: function () {
                            $("#vsLoading").removeClass("is-active");
                        },
                        success: function (response) {
                            reset();
                            tblDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.Quantity = parseFloat(GlbReport.Quantity || 0) + parseFloat(item.Quantity);
                                        GlbReport.DifferenceQuantity = parseFloat(GlbReport.DifferenceQuantity || 0) + parseFloat(item.DifferenceQuantity);
                                        GlbReport.ReturnQuantity = parseFloat(GlbReport.ReturnQuantity || 0) + parseFloat(item.ReturnQuantity);
                                        var url = "";
                                        if (item.ItemCategoryName == "Lotto") {
                                            if (item.StockPointName == "Back Office") {
                                                url = "../PhysInventory/LottoBack_OffPhysicalInventory.aspx";
                                            }
                                            else if (item.StockPointName == "Front Office") {
                                                url = "../PhysInventory/LottoFront_OffPhysicalInventory.aspx";
                                            }
                                        }
                                        else if (item.ItemCategoryName == "Tobacco") {
                                            if (item.StockPointName == "Back Office") {
                                                url = "../PhysInventory/Physinventory_Tobacco_Backoff.aspx";
                                            }
                                            else if (item.StockPointName == "Front Office") {
                                                url = "../PhysInventory/Physinventory_Tobacco_FontOffice.aspx";
                                            }
                                        }
                                        else if (item.ItemCategoryName == "E-Cigarette") {
                                            if (item.StockPointName == "Back Office") {
                                                url = "../PhysInventory/E_CigBack_OffInventory.aspx";
                                            }
                                            else if (item.StockPointName == "Front Office") {
                                                url = "../PhysInventory/E_CigFront_OffInventory.aspx";
                                            }
                                        }
                                        else if (item.ItemCategoryName == "WWF") {
                                            url = "../PhysInventory/PhyInvWWF.aspx";
                                        }
                                        else if (item.ItemCategoryName == "Milk") {
                                            url = "../PhysInventory/PhyInvMilk.aspx";
                                        }
                                        var linkSiteId = item.SiteId || (siteId && siteId !== '0' ? siteId : '');
                                        var row = '<tr>' +
                                            '<td>' + (index + 1) + '</td>' +
                                            '<td><a id="aid" href="' + url + '?EODDt=' + encodeURIComponent(item.StrTransactionDate || '') + '&SiteId=' + encodeURIComponent(linkSiteId) + '&sid=' + encodeURIComponent(linkSiteId) + '" target="_blank">' + item.StrTransactionDate + '</a></td>' +
                                            '<td>' + item.StockPointName + '</td>' +
                                            '<td>' + item.ItemCategoryName + '</td>' +
                                            '<td>' + item.Item + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Quantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount report-diff">' + parseFloat(item.DifferenceQuantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ReturnQuantity).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblDailyReportBody.append(row);
                                    });
                                    //$("#lbl_D1").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
                                    //$("#lbl_D2").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
                                    //$("#lbl_D3").text(formatAmount(GlbReport.TotalGSTPayable.toFixed(2)));

                                    $("#lbl_D1").text(formatAmount(GlbReport.Quantity.toFixed(2)));
                                    $("#lbl_D2").text(formatAmount(GlbReport.DifferenceQuantity.toFixed(2)));
                                    $("#lbl_D3").text(formatAmount(GlbReport.ReturnQuantity.toFixed(2)));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    $("#div1").removeClass("div1");
                                    var row = '<tr>' +
                                        '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
                                        '</tr>';
                                    tblDailyReportBody.append(row);
                                }
                            }
                        },
                        error: function (error) {
                            console.log('Error:', error);
                        }
                    });
                }
            }
        }
        function formatAmount(inputValue) {
            var cleanValue = inputValue.replace(/,/g, '');
            var formattedValue = cleanValue.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            return formattedValue;
        }
        function bindMonths() {
            var monthDropdown = $('#ddlMonth');
            var months = [
                "Select Month", "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            ];
            var option = "";
            for (var i = 0; i < months.length; i++) {
                option = $('<option>', {
                    value: i,
                    text: months[i]
                });
                monthDropdown.append(option);
            }
        }
        function reset() {
            $("#lbl_M1").text("");
            $("#lbl_M2").text("");
            $("#lbl_M3").text("");
            $("#lbl_Y1").text("");
            $("#lbl_Y2").text("");
            $("#lbl_Y3").text("");
            $("#lbl_D1").text("");
            $("#lbl_D2").text("");
            $("#lbl_D3").text("");
            GlbReport = {
                ReturnQuantity: 0,
                Quantity: 0,
                DifferenceQuantity: 0
            };
        }
        function getCurrentMonthDateRange() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCurrentMonthDateRange',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: false,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        $("#fm_Datepicker").val(data.FirstDate);
                        $("#to_Datepicker").val(data.LastDate);
                        if (data.FirstDate !== "" && data.LastDate != "") {
                            /*bindTable();*/
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function showHideTables(type) {
            if (type === 1) {
                tblDailyReport.hide();
                tblMonthlyReport.show();
                tblYearlyReport.hide();
            }
            else if (type === 2) {
                tblDailyReport.hide();
                tblMonthlyReport.hide();
                tblYearlyReport.show();
            }
            else {
                tblDailyReport.show();
                tblMonthlyReport.hide();
                tblYearlyReport.hide();
            }
        }
        function formatDateString(dateString) {
            var date = new Date(dateString);
            var day = String(date.getDate()).padStart(2, '0');
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var year = date.getFullYear();
            var formattedDate = `${day}-${monthAbbreviation}-${year}`;
            return formattedDate;
        }

        function bindYear() {
            var currentYear = 2020;
            var endYear = 2050;
            var $yearDropdown = $('#yearDropdown');

            for (var year = currentYear; year <= endYear; year++) {
                $yearDropdown.append($('<option>', {
                    value: year,
                    text: year
                }));
            }
        }

        function getItemCategoryList() {
            $.ajax({
                type: 'POST',
                url: 'InventoryReport.aspx/GetItemCategory',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateItemCategoryDropdown(data);
                        }
                        else {
                        }
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }

        function getCompantList() {
            $.ajax({
                type: 'POST',
                url: 'InventoryReport.aspx/GetCompanyForDropdown',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        let data = $.parseJSON(response.d);
                        populateCompanyDropdown(data);
                    }
                }
            });
        }

        function populateCompanyDropdown(data) {
            const dropdown = $('#ddlCompany');
            dropdown.empty();
            dropdown.append($('<option>', { value: 0, text: 'Select an option' }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.PayrollCompanyId,
                    text: item.PayrollCompanyName
                }));
            });

            // Reset sites until a company is chosen
            populateSiteDropdown([]);
        }

        function getSiteByCompany() {
            const companyId = $('#ddlCompany option:selected').val() || 0;
            const dataToSend = { companyName: parseInt(companyId, 10) || 0 };
            $.ajax({
                type: 'POST',
                url: 'InventoryReport.aspx/GetSiteByCompanyNameForDropdown',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        let data = $.parseJSON(response.d);
                        populateSiteDropdown(data);
                    }
                }
            });
        }

        function populateSiteDropdown(data) {
            const dropdown = $('#ddlSite');
            dropdown.empty();
            dropdown.append($('<option>', { value: '0', text: 'All Sites' }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.SiteId != null ? item.SiteId : item.SiteCode,
                    text: item.SiteName
                }));
            });
        }
        function populateItemCategoryDropdown(data) {
            const dropdown = $('#ddlCategory');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.ItemCategoryId,
                    text: item.ItemCategoryName
                }));
            });
        }
    </script>
</asp:Content>
