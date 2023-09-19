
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
        var firstDateString = formatDateString(firstDate);
        var lastDateString = formatDateString(lastDate);
        $("#fm_Datepicker").val(firstDateString);
        $("#to_Datepicker").val(lastDateString);
        bindTable();
    });
    $("#quarterSelector").change(function () {
        var quarter = parseInt($("#quarterSelector").val());
        var currentDate = new Date();
        var currentYear = currentDate.getFullYear();
        var dateRange = getQuarterDateRange(quarter, currentYear);
        if (dateRange) {
            var startDate = formatDateString(dateRange.start.toLocaleDateString());
            var endDate = formatDateString(dateRange.end.toLocaleDateString());
            $("#fm_Datepicker").val(startDate);
            $("#to_Datepicker").val(endDate);
        }
    });
});
function formatDate(date) {
    var year = date.getFullYear();
    var month = String(date.getMonth() + 1).padStart(2, '0');
    var day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}
function bindTable() {
    let isChecked = $("#chkToggle").is(':checked');
    reset();
    var siteId = $("#ddlSite").val() || "";
    var empId = $("#ddlEmployee").val() || "";
    var fromDate = $("#fm_Datepicker").val();
    var toDate = $("#to_Datepicker").val();
    var dataToSend = {
        isMonthly: isChecked,
        siteCode: siteId,
        empId: empId,
        fromDate: fromDate,
        toDate: toDate
    };
    if (fromDate !== "" && toDate !== "") {
        if (isChecked) {
            $.ajax({
                type: 'POST',
                url: 'GSTPayableReport.aspx/GetGSTPayableReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    tblFuelCommissionMontlyReportBody.empty();
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $("#div1").addClass("div1");
                            $.each(data, function (index, item) {
                                GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
                                GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
                                GlbReport.TotalGSTPayable = parseFloat(GlbReport.TotalGSTPayable) + parseFloat(item.TotalGSTPayable);
                                GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
                                GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.MonthName + '</td>' +
                                    '<td>' + item.SiteName + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPayable).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + '<input type="text" class="form-control" value="0.00" style="text-align: right" id="exampleFormControlFile1" />' + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
                                    '</tr>';
                                tblFuelCommissionMontlyReportBody.append(row);
                            });
                            $("#lbl_MTotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
                            $("#lbl_MTotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
                            $("#lbl_MTotalGSTPayable").text(formatAmount(GlbReport.TotalGSTPayable.toFixed(2)));
                            $("#lbl_MTotalAmountPaid").text(formatAmount("0.00"));
                            $("#lbl_MTotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));
                        }
                        else {
                            reset();
                            $("#div1").removeClass("div1");
                            var row = '<tr>' +
                                '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
                                '</tr>';
                            tblFuelCommissionMontlyReportBody.append(row);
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
                url: 'GSTPayableReport.aspx/GetGSTPayableReport',
                data: JSON.stringify(dataToSend),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                async: true,
                success: function (response) {
                    tblFuelCommissionDailyReportBody.empty();
                    if (response != null && response.d != null) {
                        var data = response.d;
                        data = $.parseJSON(data);
                        if (data.length > 0) {
                            $("#div1").addClass("div1");
                            $.each(data, function (index, item) {
                                GlbReport.TotalGSTPaid = parseFloat(GlbReport.TotalGSTPaid) + parseFloat(item.TotalGSTPaid);
                                GlbReport.TotalGSTReceived = parseFloat(GlbReport.TotalGSTReceived) + parseFloat(item.TotalGSTReceived);
                                GlbReport.TotalGSTPayable = parseFloat(GlbReport.TotalGSTPayable) + parseFloat(item.TotalGSTPayable);
                                GlbReport.TotalAmountPaid = parseFloat(GlbReport.TotalAmountPaid) + parseFloat(item.TotalAmountPaid);
                                GlbReport.TotalBalance = parseFloat(GlbReport.TotalBalance) + parseFloat(item.TotalBalance);
                                var row = '<tr>' +
                                    '<td>' + (index + 1) + '</td>' +
                                    '<td>' + item.MonthName + '</td>' +
                                    '<td>' + item.Quarter + '</td>' +
                                    '<td>' + item.SiteName + '</td>' +

                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPaid).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTReceived).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalGSTPayable).toFixed(2) + '</td>' +
                                    '<td class="tableAmount">' + '<input type="text" class="form-control" id="exampleFormControlFile1" />' + '</td>' +
                                    '<td class="tableAmount">' + parseFloat(item.TotalBalance).toFixed(2) + '</td>' +
                                    '</tr>';
                                tblFuelCommissionDailyReportBody.append(row);
                            });
                            $("#lbl_TotalGSTPaid").text(formatAmount(GlbReport.TotalGSTPaid.toFixed(2)));
                            $("#lbl_TotalGSTReceived").text(formatAmount(GlbReport.TotalGSTReceived.toFixed(2)));
                            $("#lbl_TotalGSTPayable").text(formatAmount(GlbReport.TotalGSTPayable.toFixed(2)));
                            $("#lbl_TotalAmountPaid").text(formatAmount(GlbReport.TotalAmountPaid.toFixed(2)));
                            $("#lbl_TotalBalance").text(formatAmount(GlbReport.TotalBalance.toFixed(2)));
                        }
                        else {
                            reset();
                            $("#div1").removeClass("div1");
                            var row = '<tr>' +
                                '<td colspan="8" class="text-center"> NO RECORDS FOUND </td>' +
                                '</tr>';
                            tblFuelCommissionDailyReportBody.append(row);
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
    $("#lbl_TotalGSTPaid").text("");
    $("#lbl_TotalGSTReceived").text("");
    $("#lbl_TotalGSTPayable").text("");
    $("#lbl_TotalAmountPaid").text("");
    $("#lbl_TotalBalance").text("");
    $("#lbl_MTotalGSTPaid").text("");
    $("#lbl_MTotalGSTReceived").text("");
    $("#lbl_MTotalGSTPayable").text("");
    $("#lbl_MTotalAmountPaid").text("");
    $("#lbl_MTotalBalance").text("");
    GlbReport = {
        TotalGSTPaid: 0,
        TotalGSTReceived: 0,
        TotalGSTPayable: 0,
        TotalAmountPaid: 0,
        TotalBalance: 0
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
                if (data.FirstDate !== "" && data.LastDate != "") {
                    bindTable();
                }
            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}
function getQuarterDateRange(quarter, year) {
    debugger;
    var startDate, endDate;

    switch (quarter) {
        case 1:
            startDate = new Date(year, 0, 1);
            endDate = new Date(year, 2, 31);
            break;
        case 2:
            startDate = new Date(year, 3, 1);
            endDate = new Date(year, 5, 30);
            break;
        case 3:
            startDate = new Date(year, 6, 1);
            endDate = new Date(year, 8, 30);
            break;
        case 4:
            startDate = new Date(year, 9, 1);
            endDate = new Date(year, 11, 31);
            break;
        default:
            return null;
    }

    return { start: startDate, end: endDate };
}
function toggle_Report() {
    tblFuelCommissionDailyReportBody.empty();
    tblFuelCommissionMontlyReportBody.empty();
    reset();
    showHideTables()
    if ($("#fm_Datepicker").val() !== "" && $("#fm_Datepicker").val() !== "") {
        bindTable();
    }
}
function showHideTables() {
    let isChecked = $("#chkToggle").is(':checked');
    if (isChecked) {
        quarterSelector.hide();
        ddlMonth.show();
        let currentMonth = (new Date()).getMonth() + 1;
        var currentYear = (new Date()).getFullYear();
        var firstDate = new Date(currentYear, currentMonth - 1, 1);
        var lastDate = new Date(currentYear, currentMonth, 0);
        var firstDateString = formatDateString(firstDate);
        var lastDateString = formatDateString(lastDate);
        $("#fm_Datepicker").val(firstDateString);
        $("#to_Datepicker").val(lastDateString);
        tblFuelCommissionDailyReport.hide();
        tblFuelCommissionMontlyReport.show();
    } else {
        quarterSelector.show();
        ddlMonth.hide();
        $("#div1").removeClass("div1");
        var currentDate = new Date();
        var currentYear = currentDate.getFullYear();
        var dateRange = getQuarterDateRange(1, currentYear);
        if (dateRange) {
            var startDate = formatDateString(dateRange.start.toLocaleDateString());
            var endDate = formatDateString(dateRange.end.toLocaleDateString());
            $("#fm_Datepicker").val(startDate);
            $("#to_Datepicker").val(endDate);
        }
        tblFuelCommissionMontlyReport.hide();
        tblFuelCommissionDailyReport.show();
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