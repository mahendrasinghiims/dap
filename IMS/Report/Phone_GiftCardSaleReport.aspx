<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="Phone_GiftCardSaleReport.aspx.cs" Inherits="IMS.Report.Phone_GiftCardSaleReport" %>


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
            $(".select2").select2();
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

        .tb_Col {
            background-color: #F4D35E;
        }

        .tb_ColDiff {
            background-color: #f95738;
        }

        .tb_ColFoot {
            background-color: #a8dadc;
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
                <li class="active">PhoneCard/GiftCard Sale Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-3">
                                    <h3 class="box-title" style="padding: 4%;">PhoneCard/GiftCard Sale Report</h3>
                                </div>
                                <div class="col-sm-1">
                                    <input id="chkToggle" checked onchange="toggle_Report()" type="checkbox" data-on="Month Wise" data-off="Day Wise" data-toggle="toggle" class="chkToggle" data-style="ios" />
                                </div><div class="col-sm-8" style="float: right">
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
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                     <div class="row mb-3 col-sm-4">
                                        <label for="Category" title="Category" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Category</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlCategory">
                                                <option value="0">Select Item Category</option>
                                                <option value="8">Phone Card</option>
                                                  <option value="9">Gift Card</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-4">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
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
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <div id="tbl_Month" class="tbl_Months">
                                    <table id="tblMonthlyReport" class="tableMonthly table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Year</th>
                                                <th class="thead1" style="text-align: center;">Month</th>

                                                <th class="thead1" style="text-align: center;">Site</th>
                                                <th class="thead1" style="text-align: center;">Category</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Activation Fee</th>
                                                <th class="thead1" style="text-align: center;">Sum Of GST</th>
                                                <th class="thead1" style="text-align: center;">Quantity</th>
                                                <th class="thead1" style="text-align: center;">Total</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="5" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MActivationFee"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MGST"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MQuantity"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_MTotal"></label>
                                                </td>
                                            </tr>
                                        </tfoot>
                                    </table>
                                     </div>
                                    <div id="tbl_Daily" class="tbl_Dailys">
                                        <table id="tblDailyReport" class="tableDaily table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Date</th>

                                                <th class="thead1" style="text-align: center;">Site</th>
                                                <th class="thead1" style="text-align: center;">Category</th>
                                                <th class="thead1" style="text-align: center;">ActivationFee</th>
                                                <th class="thead1" style="text-align: center;">GST</th>
                                                <th class="thead1" style="text-align: center;">Quantity</th>
                                                <th class="thead1" style="text-align: center;">Total</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <td colspan="4" class="tb_ColFoot"><strong style="font-size: 18px; font-weight: 700">Total:</strong>  </td>

                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_ActivationFee"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_GST"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_Quantity"></label>
                                                </td>
                                                <td class="tableAmount tb_ColFoot">
                                                    <label id="lbl_Total"></label>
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

    <script type="text/javascript">
        let count = 0;
        const tblMonthlyReportBody = $('#tblMonthlyReport tbody');
        const tblMonthlyReport = $("#tblMonthlyReport");

        const tblDailyReportBody = $('#tblDailyReport tbody');
        const tblDailyReport = $("#tblDailyReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        var GlbReport = {
            ActivationFee: 0,
            GST: 0,
            Quantity: 0,
            Total: 0
        };
        $(document).ready(function () {
            reset();
            showHideTables();
            getCurrentMonthDateRange();
            getSiteList();
            bindMonths();
            toggle_Report();
            $('#ddlMonth').change(function () {
                var selectedMonth = parseInt($("#ddlMonth").val(), 10);
                var currentYear = (new Date()).getFullYear();
                var firstDate = new Date(currentYear, selectedMonth - 1, 1);
                var lastDate = new Date(currentYear, selectedMonth, 0);
                var firstDateString = formatDate(firstDate);
                var lastDateString = formatDate(lastDate);
                $("#fm_Datepicker").val(firstDateString);
                $("#to_Datepicker").val(lastDateString);
                bindTable();
            });
            $('#ddlCategory').change(function () {
                bindTable();
            });
            $("#btnExport").click(function () {
                if (confirm("Are you sure you want to download this report?")) {
                    let table = "";
                    let isChecked = $("#chkToggle").is(':checked');
                    if (isChecked)
                        table = document.getElementsByClassName("tableMonthly");
                    else
                        table = document.getElementsByClassName("tableDaily");
                    if (count > 0) {
                        TableToExcel.convert(table[0], {
                            name: isChecked ? `PhoneCardGiftCardSaleMonthlyReport.xlsx` : `PhoneCardGiftCardSaleDailyReport.xlsx`,
                            sheet: {
                                name: 'PhoneCard/GiftCard Sale Report'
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
        });
        function printContent() {
            if (confirm("Are you sure you want to download this report?")) {
                let table = "";
                var customHeading = "";
                var siteName = "";
                if ($('#ddlSite option:selected').text() != "Select an option")
                    siteName = $('#ddlSite option:selected').text();
                let isChecked = $("#chkToggle").is(':checked');
                if (isChecked) {
                    table = document.getElementsByClassName("tbl_Months")[0];
                    customHeading = siteName + ' PhoneCard/GiftCard Monthly Report';
                }
                else {
                    table = document.getElementsByClassName("tbl_Dailys")[0];
                    customHeading = siteName + ' PhoneCard/GiftCard Daily Report';
                }
                if (count > 0) {
                    var style = "<style>";
                    style = style + "table {width: 100%;font: 14px Calibri;}";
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
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var day = String(date.getDate()).padStart(2, '0');
            return `${day}-${monthAbbreviation}-${year}`;
        }
        function bindTable() {
            let isChecked = $("#chkToggle").is(':checked');
            let catId = $("#ddlCategory").val()||0;
            reset();
            var siteId = $("#ddlSite").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                isMonthly: isChecked,
                categorId: parseInt(catId),
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                if (isChecked) {
                    $.ajax({
                        type: 'POST',
                        url: 'Phone_GiftCardSaleReport.aspx/GetPhoneCardGiftCardSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblMonthlyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.ActivationFee = parseFloat(GlbReport.ActivationFee || 0) + parseFloat(item.ActivationFee);
                                        GlbReport.GST = parseFloat(GlbReport.GST || 0) + parseFloat(item.GST);
                                        GlbReport.Quantity = parseFloat(GlbReport.Quantity || 0) + parseFloat(item.Quantity);
                                        GlbReport.Total = parseFloat(GlbReport.Total || 0) + parseFloat(item.Total);
                                        var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                            '<td style="text-align: center;">' + item.YearNumber + '</td>' +
                                            '<td style="text-align: center;">' + item.MonthName + '</td>' +
                                            '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                            '<td style="text-align: center;">' + item.ItemCategoryName + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.ActivationFee).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.GST).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Quantity).toFixed(2) + '</td>' +
                                            '<td class="tableAmount">' + parseFloat(item.Total).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblMonthlyReportBody.append(row);
                                    });
                                    $("#lbl_MActivationFee").text(GlbReport.ActivationFee.toFixed(2));
                                    $("#lbl_MGST").text(GlbReport.GST.toFixed(2));
                                    $("#lbl_MQuantity").text(GlbReport.Quantity.toFixed(2));
                                    $("#lbl_MTotal").text(GlbReport.Total.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
                                    var row = '<tr>' +
                                        '<td colspan="9" class="text-center"> NO RECORDS FOUND </td>' +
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
                else {
                    $.ajax({
                        type: 'POST',
                        url: 'Phone_GiftCardSaleReport.aspx/GetPhoneCardGiftCardSaleReport',
                        data: JSON.stringify(dataToSend),
                        contentType: 'application/json; charset=utf-8',
                        dataType: 'json',
                        async: true,
                        success: function (response) {
                            tblDailyReportBody.empty();
                            if (response != null && response.d != null) {
                                var data = response.d;
                                data = $.parseJSON(data);
                                if (data.length > 0) {
                                    count = data.length;
                                    $.each(data, function (index, item) {
                                        GlbReport.ActivationFee = parseFloat(GlbReport.ActivationFee || 0) + parseFloat(item.ActivationFee);
                                        GlbReport.GST = parseFloat(GlbReport.GST || 0) + parseFloat(item.GST);
                                        GlbReport.Quantity = parseFloat(GlbReport.Quantity || 0) + parseFloat(item.Quantity);
                                        GlbReport.Total = parseFloat(GlbReport.Total || 0) + parseFloat(item.Total);
                                         var row = '<tr>' +
                                            '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                             '<td style="text-align: center;">' + item.StrSessionDate + '</td>' +

                                             '<td style="text-align: center;">' + item.SiteName + '</td>' +
                                             '<td style="text-align: center;">' + item.ItemCategoryName + '</td>' +
                                             '<td class="tableAmount">' + parseFloat(item.ActivationFee).toFixed(2) + '</td>' +
                                             '<td class="tableAmount">' + parseFloat(item.GST).toFixed(2) + '</td>' +
                                             '<td class="tableAmount">' + parseFloat(item.Quantity).toFixed(2) + '</td>' +
                                             '<td class="tableAmount">' + parseFloat(item.Total).toFixed(2) + '</td>' +
                                            '</tr>';
                                        tblDailyReportBody.append(row);
                                    });

                                    $("#lbl_ActivationFee").text(GlbReport.ActivationFee.toFixed(2));
                                    $("#lbl_GST").text(GlbReport.GST.toFixed(2));
                                    $("#lbl_Quantity").text(GlbReport.Quantity.toFixed(2));
                                    $("#lbl_Total").text(GlbReport.Total.toFixed(2));
                                }
                                else {
                                    count = 0;
                                    reset();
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

            $("#lbl_UberSalefromReconcillation").text("");
            $("#lbl_UberSaleFromPortal").text("");
            $("#lbl_UberSaleDiff").text("");
            $("#lbl_UberSettlement").text("");
            $("#lbl_DiffSettlement").text("");

            $("#lbl_MActivationFee").text("");
            $("#lbl_MGST").text("");
            $("#lbl_MQuantity").text("");
            $("#lbl_MTotal").text("");
            GlbReport = {
                ActivationFee: 0,
                GST: 0,
                Quantity: 0,
                Total: 0
            };
        }
        function getSiteList() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetSite',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            populateDropdown(data);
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
        function populateDropdown(data) {
            const dropdown = $('#ddlSite');
            dropdown.empty();
            dropdown.append($('<option>', {
                value: '',
                text: 'Select an option'
            }));
            $.each(data, function (index, item) {
                dropdown.append($('<option>', {
                    value: item.SiteId,
                    text: item.SiteName
                }));
            });
        }
        function getCurrentMonthDateRange() {
            $.ajax({
                type: 'POST',
                url: 'CashSettlement.aspx/GetCurrentMonthDateRange',
                data: {},
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        $("#fm_Datepicker").val(data.FirstDate);
                        $("#to_Datepicker").val(data.LastDate);
                        bindTable();
                    }
                },
                error: function (error) {
                    console.log('Error:', error);
                }
            });
        }
        function toggle_Report() {
            tblMonthlyReportBody.empty();
            tblDailyReportBody.empty();
            reset();
            showHideTables()
            if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
                bindTable();
            }
        }

        function showHideTables() {

            let isChecked = $("#chkToggle").is(':checked');
            if (isChecked) {
                tblDailyReport.hide();
                tblMonthlyReport.show();
            } else {
                tblMonthlyReport.hide();
                tblDailyReport.show();
            }
        }
    </script>
</asp:Content>

