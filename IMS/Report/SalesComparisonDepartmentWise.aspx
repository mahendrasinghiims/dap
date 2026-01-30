<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Controls/IMS.Master" CodeBehind="SalesComparisonDepartmentWise.aspx.cs" Inherits="IMS.Report.SalesComparisonDepartmentWise" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>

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
        .tb_DiffCol {
           background-color:#f95738;
        }
        .tb_Col {
            background-color: #F4D35E;
            text-align: center;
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
                <li class="active">Departmentwise Sales Comparison Report</li>
            </ol>
        </section>
        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-primary">
                        <div class="box-header with-border">
                            <div class="row">
                                <div class="col-sm-4">
                                    <h3 class="box-title" style="padding: 4%;">Departmentwise Sales Comparison Report</h3>
                                </div>
                            </div>
                        </div>
                        <div class="box-body">
                            <div class="col-md-12">

                                <div class="row mb-3">
                                    <br />
                                    <div class="row mb-3 col-sm-3">
                                        <label for="Site" title="Site" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Site</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlSite" onchange="bindTable()"></select>
                                        </div>
                                    </div>
                                    <%--<div class="row mb-3 col-sm-3">
                                        <label for="Month" title="Month" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">Month</label>
                                        <div class="col-sm-10">
                                            <select class="form-control" id="ddlMonth"></select>
                                        </div>
                                    </div>--%>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="From" title="From" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">From</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="fm_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-3">
                                        <label for="To" title="To" style="padding: 5px" class="col-sm-2 col-form-label col-form-label-sm">To</label>
                                        <div class="col-sm-10">
                                            <input type="text" autocomplete="off" class="form-control form-control-sm" id="to_Datepicker" />
                                        </div>
                                    </div>
                                    <div class="row mb-3 col-sm-1">
                                        <div class="col-sm-10">
                                            <input type="button" title="Search" id="btnSearch" onclick=" bindTable()" class="btn btn-primary" value="Search" />
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="div1 table-responsive">
                                    <table id="tblSalesComparisonReport" class="table table-striped table-hover table-bordered table1  table-bordered1 border-1 ">
                                        <thead>
                                            <tr>
                                                <th class="thead1" style="text-align: center;">#</th>
                                                <th class="thead1" style="text-align: center;">Year</th>
                                                <th class="thead1" style="text-align: center;">Site</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Tobacco Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Tobacco Sale</th>
                                                <th class="thead1" style="text-align: center;">Tobacco Sale Difference</th>
                                                <th class="thead1" style="text-align: center;">Tobacco Sale Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Cigarette Sales</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Cigarette Sales</th>
                                                <th class="thead1" style="text-align: center;">Cigarette Sales Difference</th>
                                                <th class="thead1" style="text-align: center;">Cigarette Sales Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Online Lotto Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Online Lotto Sale</th>
                                                <th class="thead1" style="text-align: center;">Online Lotto Sale Difference</th>
                                                <th class="thead1" style="text-align: center;">Online Lotto Sale Difference(In %)</th>

                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Lotto Scratch</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Lotto Scratch</th>
                                                <th class="thead1" style="text-align: center;">Lotto Scratch Difference</th>
                                                <th class="thead1" style="text-align: center;">Lotto Scratch Difference(In %)</th>
                                            
                                                <th class="thead1" style="text-align: center;">Sum Of Current Year Other Sale</th>
                                                <th class="thead1" style="text-align: center;">Sum Of Previous Year Other Sale</th>
                                                <th class="thead1" style="text-align: center;">Other Sale Difference</th>
                                                <th class="thead1" style="text-align: center;">Other Sale Difference(In %)</th>
                                            
                                            </tr>
                                        </thead>
                                        <tbody>
                                        </tbody>
                                        
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>

    <script type="text/javascript">
        const tbltblSalesComparisonReportBody = $('#tblSalesComparisonReport tbody');
        const tblSalesComparisonReport = $("#tblSalesComparisonReport");
        var sessionSiteCode = '<%= Session["SId"] %>';
        //var GlbReport = {
        //    CurrentYearTotal_CStoreSale: 0,
        //    PreviousYearTotal_CStoreSale: 0,
        //    YearlyDifference_CStoreSale: 0,

        //    CurrentYearTotal_FuelSale: 0,
        //    PreviousYearTotal_FuelSale: 0,
        //    YearlyDifference_FuelSale: 0,

        //    CurrentYearTotal_FuelCommission: 0,
        //    PreviousYearTotal_FuelCommission: 0,
        //    YearlyDifference_FuelCommission: 0,

        //    CurrentYearTotal_TotalFuelVolumeLiters: 0,
        //    PreviousYearTotal_TotalFuelVolumeLiters: 0,
        //    YearlyDifference_TotalFuelVolumeLiters: 0
        //};
        $(document).ready(function () {
            reset();
            getCurrentMonthDateRange();
            getSiteList();
            bindMonths();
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

        });
        function formatDate(date) {
            var year = date.getFullYear();
            var month = String(date.getMonth() + 1).padStart(2, '0');
            var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
            var day = String(date.getDate()).padStart(2, '0');
            return `${day}-${monthAbbreviation}-${year}`;
        }
        function bindTable() {
            reset();
            var siteId = $("#ddlSite").val() || "";
            var fromDate = $("#fm_Datepicker").val();
            var toDate = $("#to_Datepicker").val();
            var dataToSend = {
                siteCode: siteId,
                fromDate: fromDate,
                toDate: toDate
            };
            if (fromDate !== "" && toDate !== "") {
                $.ajax({
                    type: 'POST',
                    url: 'SalesComparisonDepartmentWise.aspx/GetDepartmentwiseSalesComparisonReport',
                    data: JSON.stringify(dataToSend),
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    async: true,
                    success: function (response) {
                        tbltblSalesComparisonReportBody.empty();
                        if (response != null && response.d != null) {
                            var data = response.d;
                            data = $.parseJSON(data);
                            if (data.length > 0) {
                                $.each(data, function (index, item) {
                                   
                                    var row = '<tr>' +
                                        '<td style="text-align: center;">' + (index + 1) + '</td>' +
                                        '<td style="text-align: center;">' + item.CurrentYear + '</td>' +
                                        '<td style="text-align: center;">' + item.SiteName + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_TobaccoSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_TobaccoSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_TobaccoSale).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyTobaccoSaleDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_CigaretteSales).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_CigaretteSales).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_CigaretteSales).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyCigaretteSalesDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_OnlineLottoSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_OnlineLottoSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_OnlineLottoSale).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyOnlineLottoSaleDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_ScratchandWin).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_ScratchandWin).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_ScratchandWin).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyScratchandWinDifferenceInPercent + '</td>' +

                                        '<td class="tableAmount">' + parseFloat(item.CurrentYearTotal_OtherSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount">' + parseFloat(item.PreviousYearTotal_OtherSale).toFixed(2) + '</td>' +
                                        '<td class="tableAmount tb_DiffCol report-diff">' + parseFloat(item.YearlyDifference_OtherSale).toFixed(2) + '</td>' +
                                        '<td class="tb_Col report-diff">' + item.YearlyOtherSaleDifferenceInPercent + '</td>' +

                                        '</tr>';
                                    tbltblSalesComparisonReportBody.append(row);
                                });
                            }
                            else {
                                reset();
                                var row = '<tr>' +
                                    '<td colspan="15" class="text-center"> NO RECORDS FOUND </td>' +
                                    '</tr>';
                                tbltblSalesComparisonReportBody.append(row);
                            }
                        }
                    },
                    error: function (error) {
                        console.log('Error:', error);
                    }
                });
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
            //$("#lbl_CurrentYearTotal_CStoreSale").text('');
            //$("#lbl_PreviousYearTotal_CStoreSale").text('');
            //$("#lbl_YearlyDifference_CStoreSale").text('');

            //$("#lbl_CurrentYearTotal_FuelSale").text('');
            //$("#lbl_PreviousYearTotal_FuelSale").text('');
            //$("#lbl_YearlyDifference_FuelSale").text('');

            //$("#lbl_CurrentYearTotal_FuelCommission").text('');
            //$("#lbl_PreviousYearTotal_FuelCommission").text('');
            //$("#lbl_YearlyDifference_FuelCommission").text('');

            //$("#lbl_CurrentYearTotal_TotalFuelVolumeLiters").text('');
            //$("#lbl_PreviousYearTotal_TotalFuelVolumeLiters").text('');
            //$("#lbl_YearlyDifference_TotalFuelVolumeLiters").text('');

            //GlbReport = {
            //    CurrentYearTotal_CStoreSale: 0,
            //    PreviousYearTotal_CStoreSale: 0,
            //    YearlyDifference_CStoreSale: 0,

            //    CurrentYearTotal_FuelSale: 0,
            //    PreviousYearTotal_FuelSale: 0,
            //    YearlyDifference_FuelSale: 0,

            //    CurrentYearTotal_FuelCommission: 0,
            //    PreviousYearTotal_FuelCommission: 0,
            //    YearlyDifference_FuelCommission: 0,

            //    CurrentYearTotal_TotalFuelVolumeLiters: 0,
            //    PreviousYearTotal_TotalFuelVolumeLiters: 0,
            //    YearlyDifference_TotalFuelVolumeLiters: 0
            //};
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
    </script>
</asp:Content>

