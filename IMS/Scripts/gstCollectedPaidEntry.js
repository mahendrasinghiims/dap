var gstEntryId = 0;
var isFormLocked = false;
var loadRequestId = 0;
var isSaving = false;

$(document).ready(function () {
    getCurrentMonthDateRange();
    getCompanyList();
    bindMonths();
    initSiteSelect();

    $('#ddlCompany').change(function () { getSiteByCompany(true); });
    $('#chkToggle').change(function () { loadData(); });
    $('#fm_Datepicker, #to_Datepicker').change(function () { loadData(); });
    $('#ddlMonth').change(function () {
        var selectedMonth = parseInt($("#ddlMonth").val(), 10);
        if (selectedMonth <= 0) return;
        var currentYear = (new Date()).getFullYear();
        var firstDate = new Date(currentYear, selectedMonth - 1, 1);
        var lastDate = new Date(currentYear, selectedMonth, 0);
        $("#fm_Datepicker").val(formatDate(firstDate));
        $("#to_Datepicker").val(formatDate(lastDate));
        loadData();
    });
});

function num(val) {
    var parsed = parseFloat(val);
    return isNaN(parsed) ? 0 : parsed;
}

function fmt(val) {
    return num(val).toFixed(2);
}

function formatDate(date) {
    var months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
    var day = ('0' + date.getDate()).slice(-2);
    return day + '-' + months[date.getMonth()] + '-' + date.getFullYear();
}

function initSiteSelect() {
    var $ddl = $('#ddlSite');
    if (!$ddl.length) return;
    if ($ddl.hasClass('select2-hidden-accessible')) {
        $ddl.select2('destroy');
    }
    $ddl.select2({
        placeholder: 'Select site(s)',
        allowClear: true,
        width: '100%',
        closeOnSelect: false
    });
}

function getSelectedCompanyValue() {
    return $('#ddlCompany').val() || '';
}

function getSelectedSiteCodes() {
    var selected = $('#ddlSite').val();
    if (selected == null || selected === undefined) return '';
    var arr = $.isArray(selected) ? selected.slice() : [selected];
    arr = $.grep(arr, function (v) { return v !== null && v !== undefined && String(v).length > 0; });
    if (arr.length === 0) return '';
    arr.sort();
    return arr.join(',');
}

function getSelectedSiteCount() {
    var selected = $('#ddlSite').val();
    if (!selected) return 0;
    return $.isArray(selected) ? selected.length : 1;
}

function populateSiteDropdown(sites, selectAll) {
    var $ddl = $('#ddlSite');
    if ($ddl.hasClass('select2-hidden-accessible')) {
        $ddl.select2('destroy');
    }
    $ddl.empty();
    var allValues = [];
    $.each(sites || [], function (i, item) {
        var value = item.SiteId != null ? item.SiteId : item.SiteCode;
        if (!value) return;
        allValues.push(String(value));
        $ddl.append($('<option>', { value: value, text: item.SiteName }));
    });
    initSiteSelect();
    if (selectAll && allValues.length > 0) {
        $ddl.val(allValues).trigger('change');
    } else {
        $ddl.val(null).trigger('change');
    }
}

function getCurrentMonthDateRange() {
    $.ajax({
        type: 'POST',
        url: 'GSTCollectedPaid.aspx/GetCurrentMonthDateRange',
        data: '{}',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response && response.d) {
                var data = $.parseJSON(response.d);
                $('#fm_Datepicker').val(data.FirstDate);
                $('#to_Datepicker').val(data.LastDate);
            }
        }
    });
}

function bindMonths() {
    var months = ['Select Month', 'January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
    $('#ddlMonth').empty();
    for (var i = 0; i < months.length; i++) {
        $('#ddlMonth').append($('<option>', { value: i, text: months[i] }));
    }
    $('#ddlMonth').val((new Date()).getMonth() + 1);
}

function getCompanyList() {
    $.ajax({
        type: 'POST',
        url: 'GSTCollectedPaid.aspx/GetCompanyForDropdown',
        data: '{}',
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $('#ddlCompany').empty().append($('<option>', { value: '', text: 'Select Company' }));
            if (response && response.d) {
                var data = $.parseJSON(response.d);
                $.each(data, function (i, item) {
                    $('#ddlCompany').append($('<option>', {
                        value: item.PayrollCompanyId,
                        text: item.PayrollCompanyName
                    }));
                });
            }
            clearEntryForm('Please select a company and site(s) to load consolidated GST data.');
        }
    });
}

function getSiteByCompany(autoLoad) {
    var companyName = getSelectedCompanyValue();
    if (!companyName) {
        populateSiteDropdown([], false);
        clearEntryForm('Please select a company and site(s) to load consolidated GST data.');
        return;
    }

    $.ajax({
        type: 'POST',
        url: 'GSTCollectedPaid.aspx/GetSiteByCompanyNameForDropdown',
        data: JSON.stringify({ companyName: companyName }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var sites = response && response.d ? $.parseJSON(response.d) : [];
            populateSiteDropdown(sites, true);

            if (sessionSiteCode && sessionSiteCode !== '') {
                var current = $('#ddlSite').val() || [];
                if ($.inArray(sessionSiteCode, current) < 0 && $('#ddlSite option[value="' + sessionSiteCode + '"]').length) {
                    current.push(sessionSiteCode);
                    $('#ddlSite').val(current).trigger('change');
                }
            }

            if (autoLoad) {
                loadData();
            }
        },
        error: function () {
            populateSiteDropdown([], false);
            clearEntryForm('Unable to load sites for the selected company.');
        }
    });
}

function clearEntryForm(message) {
    $('#txtNetGstPayable').data('userEdited', false);
    populateFromReport({
        TotalSales: 0,
        SalesGstCollected: 0,
        PdiGstCollectedReceived: 0,
        OtherGstReceived: 0,
        TotalInvoiceAmount: 0,
        InvoiceGstPaid: 0,
        PdiGstPaid: 0,
        OtherGstPaid: 0,
        InvoiceGstAdjusted: 0,
        PdiGstAdjusted: 0,
        OtherGstAdjusted: 0,
        NetGstPayable: 0,
        TotalGstPaid: 0
    });
    applyFormState(false, 0);
    $('#lblConsolidated').hide();
    if (message) {
        $('#submitNote').text(message).show();
    } else {
        $('#submitNote').hide();
    }
}

function isSuperAdmin() {
    return sessionRoleId === '8';
}

function isPeriodLocked(submitted) {
    return submitted === true && !isSuperAdmin();
}

function setFormLocked(locked, overlapMessage) {
    isFormLocked = locked;
    if (locked) {
        $('#gstDataPanel').addClass('gst-locked');
        $('.gst-adjust').prop('readonly', true);
        $('#txtGstPaidDate').prop('disabled', true);
        $('#btnSubmit').hide().prop('disabled', true);
        $('#submitNote').text(overlapMessage || 'This period has already been submitted and cannot be changed. Select a different date range to save new data.').show();
    } else {
        $('#gstDataPanel').removeClass('gst-locked');
        $('.gst-adjust').prop('readonly', false);
        $('#txtGstPaidDate').prop('disabled', false);
        $('#btnSubmit').show().prop('disabled', false);
        $('#submitNote').hide();
    }
}

function setLoadingState(isLoading) {
    if (isLoading) {
        $('#btnSubmit').prop('disabled', true);
        $('#btnLoad').prop('disabled', true);
    } else {
        $('#btnLoad').prop('disabled', false);
        if (!isFormLocked) {
            $('#btnSubmit').show().prop('disabled', false);
        }
    }
}

function applyFormState(locked, entryId, overlapMessage) {
    gstEntryId = entryId || 0;
    $('#hd_ID').val(gstEntryId);
    setFormLocked(locked, overlapMessage);
}

function sumReportItems(items) {
    var agg = {
        TotalSales: 0,
        SalesGstCollected: 0,
        PdiGstCollectedReceived: 0,
        OtherGstReceived: 0,
        TotalInvoiceAmount: 0,
        InvoiceGstPaid: 0,
        PdiGstPaid: 0,
        OtherGstPaid: 0
    };

    $.each(items, function (i, item) {
        agg.TotalSales += num(item.TotalSales);
        agg.SalesGstCollected += num(item.SalesGstCollected);
        agg.PdiGstCollectedReceived += num(item.PdiGstCollectedReceived);
        agg.OtherGstReceived += num(item.OtherGstReceived);
        agg.TotalInvoiceAmount += num(item.TotalInvoiceAmount);
        agg.InvoiceGstPaid += num(item.InvoiceGstPaid);
        agg.PdiGstPaid += num(item.PdiGstPaid);
        agg.OtherGstPaid += num(item.OtherGstPaid);
    });

    agg.TotalGstReceived = agg.SalesGstCollected + agg.PdiGstCollectedReceived + agg.OtherGstReceived;
    agg.TotalGstPaid = agg.InvoiceGstPaid + agg.PdiGstPaid + agg.OtherGstPaid;
    agg.TotalGstPayable = agg.TotalGstReceived - agg.TotalGstPaid;
    return agg;
}

// Entry page shows consolidated totals only (no site-wise breakdown)
function aggregateReportData(data) {
    if (!data || data.length === 0) return null;

    var consolidated = $.grep(data, function (item) { return item.IsConsolidated; });
    if (consolidated.length > 0) {
        return consolidated.length === 1 ? consolidated[0] : sumReportItems(consolidated);
    }

    var siteRows = $.grep(data, function (item) { return !item.IsConsolidated; });
    if (siteRows.length === 0) return null;
    return siteRows.length === 1 ? siteRows[0] : sumReportItems(siteRows);
}

function populateFromReport(item) {
    item = item || {};
    var invoiceAdj = num(item.InvoiceGstAdjusted);
    var pdiAdj = num(item.PdiGstAdjusted);
    var otherAdj = num(item.OtherGstAdjusted);

    // Saved entries store final paid (= base + adj). Fresh report rows have adj = 0.
    var invoiceBase = num(item.InvoiceGstPaid) - invoiceAdj;
    var pdiBase = num(item.PdiGstPaid) - pdiAdj;
    var otherBase = num(item.OtherGstPaid) - otherAdj;

    $('#txtTotalSales').val(fmt(item.TotalSales));
    $('#txtSalesGstCollected').val(fmt(item.SalesGstCollected));
    $('#txtPdiGstCollectedReceived').val(fmt(item.PdiGstCollectedReceived));
    $('#txtOtherGstReceived').val(fmt(item.OtherGstReceived));
    $('#txtTotalInvoiceAmount').val(fmt(item.TotalInvoiceAmount));

    $('#hdInvoiceGstPaidBase').val(fmt(invoiceBase));
    $('#hdPdiGstPaidBase').val(fmt(pdiBase));
    $('#hdOtherGstPaidBase').val(fmt(otherBase));

    $('#txtInvoiceGstAdjustment').val(fmt(invoiceAdj));
    $('#txtPdiGstAdjustment').val(fmt(pdiAdj));
    $('#txtOtherGstAdjustment').val(fmt(otherAdj));

    var paidDate = item.StrGstPaidDate || '';
    if (!paidDate && !$('#txtGstPaidDate').val()) {
        paidDate = formatDate(new Date());
    }
    if (paidDate) {
        $('#txtGstPaidDate').val(paidDate);
    }

    // Editable Total GST Paid: prefer saved NetGstPayable, else calculated line total
    var hasSavedNet = Object.prototype.hasOwnProperty.call(item, 'NetGstPayable')
        && item.NetGstPayable !== null && item.NetGstPayable !== '';
    $('#txtNetGstPayable').data('userEdited', hasSavedNet);

    calculateTotals({ syncNetPaid: !hasSavedNet });
    if (hasSavedNet) {
        $('#txtNetGstPayable').val(fmt(num(item.NetGstPayable)));
        refreshPayableFromNetPaid();
    }
}

// Live report drives totals when available; otherwise keep saved entry values.
function mergeSavedWithLiveReport(saved, reportItem) {
    saved = saved || {};
    var live = reportItem || {};
    var invoiceAdj = num(saved.InvoiceGstAdjusted);
    var pdiAdj = num(saved.PdiGstAdjusted);
    var otherAdj = num(saved.OtherGstAdjusted);

    var liveInvoiceBase = num(live.InvoiceGstPaid);
    var livePdiBase = num(live.PdiGstPaid);
    var liveOtherBase = num(live.OtherGstPaid);
    var liveHasData =
        liveInvoiceBase !== 0 || livePdiBase !== 0 || liveOtherBase !== 0 ||
        num(live.TotalSales) !== 0 || num(live.SalesGstCollected) !== 0 ||
        num(live.PdiGstCollectedReceived) !== 0 || num(live.TotalInvoiceAmount) !== 0 ||
        num(live.TotalGstPaid) !== 0;

    // Saved paid fields are already base + adjustment
    var invoicePaid = liveHasData ? (liveInvoiceBase + invoiceAdj) : num(saved.InvoiceGstPaid);
    var pdiPaid = liveHasData ? (livePdiBase + pdiAdj) : num(saved.PdiGstPaid);
    var otherPaid = liveHasData ? (liveOtherBase + otherAdj) : num(saved.OtherGstPaid);
    var lineTotalPaid = invoicePaid + pdiPaid + otherPaid;
    var savedNet = (saved.NetGstPayable !== undefined && saved.NetGstPayable !== null)
        ? num(saved.NetGstPayable)
        : num(saved.TotalGstPaid);

    return {
        TotalSales: liveHasData ? live.TotalSales : saved.TotalSales,
        SalesGstCollected: liveHasData ? live.SalesGstCollected : saved.SalesGstCollected,
        PdiGstCollectedReceived: liveHasData ? live.PdiGstCollectedReceived : saved.PdiGstCollectedReceived,
        OtherGstReceived: liveHasData ? live.OtherGstReceived : saved.OtherGstReceived,
        TotalInvoiceAmount: liveHasData ? live.TotalInvoiceAmount : saved.TotalInvoiceAmount,
        InvoiceGstPaid: invoicePaid,
        PdiGstPaid: pdiPaid,
        OtherGstPaid: otherPaid,
        TotalGstPaid: lineTotalPaid,
        NetGstPayable: savedNet || lineTotalPaid,
        InvoiceGstAdjusted: invoiceAdj,
        PdiGstAdjusted: pdiAdj,
        OtherGstAdjusted: otherAdj,
        Remarks: saved.Remarks || '',
        StrGstPaidDate: saved.StrGstPaidDate || ''
    };
}

function onNetGstPayableChanged() {
    $('#txtNetGstPayable').data('userEdited', true);
    refreshPayableFromNetPaid();
}

function refreshPayableFromNetPaid() {
    var totalReceived = num($('#txtSalesGstCollected').val())
        + num($('#txtPdiGstCollectedReceived').val())
        + num($('#txtOtherGstReceived').val());
    var netPaid = num($('#txtNetGstPayable').val());
    $('#txtTotalGstReceived').val(fmt(totalReceived));
    $('#txtTotalGstPayable').val(fmt(totalReceived - netPaid));
}

function calculateTotals(options) {
    options = options || {};
    var invoiceBase = num($('#hdInvoiceGstPaidBase').val());
    var pdiBase = num($('#hdPdiGstPaidBase').val());
    var otherBase = num($('#hdOtherGstPaidBase').val());

    var invoiceAdj = num($('#txtInvoiceGstAdjustment').val());
    var pdiAdj = num($('#txtPdiGstAdjustment').val());
    var otherAdj = num($('#txtOtherGstAdjustment').val());

    var invoicePaid = invoiceBase + invoiceAdj;
    var pdiPaid = pdiBase + pdiAdj;
    var otherPaid = otherBase + otherAdj;
    var totalAdjustment = invoiceAdj + pdiAdj + otherAdj;
    var totalPaid = invoicePaid + pdiPaid + otherPaid;

    $('#txtInvoiceGstPaid').val(fmt(invoicePaid));
    $('#txtPdiGstPaid').val(fmt(pdiPaid));
    $('#txtOtherGstPaid').val(fmt(otherPaid));
    $('#txtTotalGstAdjustment').val(fmt(totalAdjustment));
    $('#txtTotalGstPaid').val(fmt(totalPaid));
    $('#txtAdjustment').val(fmt(totalAdjustment));

    // Editable Total GST Paid: auto-sync from line total unless user/saved override
    if (options.syncNetPaid || !$('#txtNetGstPayable').data('userEdited')) {
        $('#txtNetGstPayable').val(fmt(totalPaid));
    }

    refreshPayableFromNetPaid();
}

function getOverlapMessage(status) {
    if (!status || !status.HasOverlap) return '';
    return 'Data already saved for this site selection from ' + status.SavedFromDate + ' to ' + status.SavedToDate + '. Overlapping date ranges cannot be saved again.';
}

function updateConsolidatedLabel() {
    var count = getSelectedSiteCount();
    var companyName = $('#ddlCompany option:selected').text() || '';
    if (count > 1) {
        $('#lblConsolidated').text('Consolidated totals for ' + count + ' selected sites' + (companyName && companyName !== 'Select Company' ? ' (' + companyName + ')' : '')).show();
    } else if (count === 1) {
        $('#lblConsolidated').text('GST totals for selected site').show();
    } else {
        $('#lblConsolidated').hide();
    }
}

function loadData(keepLockState) {
    var companyName = getSelectedCompanyValue();
    var siteCode = getSelectedSiteCodes();
    var fromDate = $('#fm_Datepicker').val();
    var toDate = $('#to_Datepicker').val();
    var isMonthly = $('#chkToggle').is(':checked');

    if (!companyName) {
        clearEntryForm('Please select a company and site(s) to load consolidated GST data.');
        return;
    }

    if (!siteCode || !fromDate || !toDate) {
        clearEntryForm('Please select at least one site and date range.');
        return;
    }

    var requestId = ++loadRequestId;
    setLoadingState(true);
    updateConsolidatedLabel();

    $.ajax({
        type: 'POST',
        url: 'GSTCollectedPaid.aspx/GetGSTCollectedPaidReport',
        data: JSON.stringify({ isMonthly: !!isMonthly, siteCode: siteCode, fromDate: fromDate, toDate: toDate }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        cache: false,
        success: function (response) {
            if (requestId !== loadRequestId) return;

            if (!response || !response.d) {
                setLoadingState(false);
                alert('Unable to load GST data from database.');
                return;
            }

            var data = $.parseJSON(response.d);
                var reportItem = aggregateReportData(data);
            if (!reportItem) {
                reportItem = {
                    TotalSales: 0,
                    SalesGstCollected: 0,
                    PdiGstCollectedReceived: 0,
                    OtherGstReceived: 0,
                    TotalInvoiceAmount: 0,
                    InvoiceGstPaid: 0,
                    PdiGstPaid: 0,
                    OtherGstPaid: 0,
                    TotalGstReceived: 0,
                    TotalGstPaid: 0,
                    TotalGstPayable: 0
                };
            }

            $.ajax({
                type: 'POST',
                url: 'GSTCollectedPaid.aspx/GetGSTCollectedPaidPeriodStatus',
                data: JSON.stringify({ siteCode: siteCode, fromDate: fromDate, toDate: toDate }),
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                cache: false,
                success: function (entryResponse) {
                    if (requestId !== loadRequestId) return;

                    var status = entryResponse && entryResponse.d ? $.parseJSON(entryResponse.d) : null;
                    var hasOverlap = status && status.HasOverlap;
                    var overlapMessage = getOverlapMessage(status);

                    if (hasOverlap && status.ID > 0) {
                        $.ajax({
                            type: 'POST',
                            url: 'GSTCollectedPaid.aspx/GetGSTCollectedPaidEntryById',
                            data: JSON.stringify({ id: status.ID }),
                            contentType: 'application/json; charset=utf-8',
                            dataType: 'json',
                            cache: false,
                            success: function (savedResponse) {
                                if (requestId !== loadRequestId) return;
                                var saved = savedResponse && savedResponse.d ? $.parseJSON(savedResponse.d) : null;
                                if (saved && saved.ID > 0) {
                                    populateFromReport(mergeSavedWithLiveReport(saved, reportItem));
                                } else {
                                    populateFromReport(reportItem);
                                }
                                setLoadingState(false);
                                applyFormState(isPeriodLocked(status.IsSubmitted), status.ID, overlapMessage);
                            },
                            error: function () {
                                if (requestId !== loadRequestId) return;
                                populateFromReport(reportItem);
                                setLoadingState(false);
                                applyFormState(isPeriodLocked(status.IsSubmitted), status.ID, overlapMessage);
                            }
                        });
                        return;
                    }

                    populateFromReport(reportItem);
                    setLoadingState(false);
                    applyFormState(false, 0);
                },
                error: function () {
                    if (requestId !== loadRequestId) return;
                    populateFromReport(reportItem);
                    applyFormState(false, 0);
                    setLoadingState(false);
                }
            });
        },
        error: function () {
            if (requestId !== loadRequestId) return;
            setLoadingState(false);
            alert('Unable to load GST data from database.');
        }
    });
}

function saveRecord() {
    if (isSaving) {
        return;
    }

    if (isFormLocked) {
        alert('This period has already been submitted and cannot be changed. Please select a different date range.');
        return;
    }

    var siteCode = getSelectedSiteCodes();
    var companyName = $('#ddlCompany option:selected').text() || '';
    var fromDate = $('#fm_Datepicker').val();
    var toDate = $('#to_Datepicker').val();

    if (!siteCode || !fromDate || !toDate) {
        alert('Please select company, site(s), and date range before submitting.');
        return;
    }

    var gstPaidDate = ($('#txtGstPaidDate').val() || '').trim();
    if (!gstPaidDate) {
        alert('Please enter GST Paid Date.');
        $('#txtGstPaidDate').focus();
        return;
    }

    calculateTotals();
    // Keep the editable Total GST Paid the user entered (do not overwrite)
    refreshPayableFromNetPaid();

    var model = {
        ID: num($('#hd_ID').val()),
        CompanyName: companyName === 'Select Company' ? '' : companyName,
        SiteCode: siteCode,
        FromDate: fromDate,
        ToDate: toDate,
        MonthNo: parseInt($('#ddlMonth').val(), 10) || 0,
        MonthName: $('#ddlMonth option:selected').text(),
        IsMonthly: $('#chkToggle').is(':checked'),
        SalesGstCollected: num($('#txtSalesGstCollected').val()),
        PdiGstCollectedReceived: num($('#txtPdiGstCollectedReceived').val()),
        OtherGstReceived: num($('#txtOtherGstReceived').val()),
        TotalGstReceived: num($('#txtTotalGstReceived').val()),
        TotalSales: num($('#txtTotalSales').val()),
        TotalInvoiceAmount: num($('#txtTotalInvoiceAmount').val()),
        InvoiceGstPaid: num($('#txtInvoiceGstPaid').val()),
        PdiGstPaid: num($('#txtPdiGstPaid').val()),
        OtherGstPaid: num($('#txtOtherGstPaid').val()),
        TotalGstPaid: num($('#txtTotalGstPaid').val()),
        TotalGstPayable: num($('#txtTotalGstPayable').val()),
        InvoiceGstAdjusted: num($('#txtInvoiceGstAdjustment').val()),
        PdiGstAdjusted: num($('#txtPdiGstAdjustment').val()),
        OtherGstAdjusted: num($('#txtOtherGstAdjustment').val()),
        Adjustment: num($('#txtTotalGstAdjustment').val()),
        NetGstPayable: num($('#txtNetGstPayable').val()),
        GstPaidDate: gstPaidDate,
        StrGstPaidDate: gstPaidDate,
        Remarks: ''
    };

    if (!confirm('Are you sure you want to submit this consolidated GST entry for the selected site(s) and period?')) {
        return;
    }

    isSaving = true;
    $('#btnSubmit').prop('disabled', true);

    $.ajax({
        type: 'POST',
        url: 'GSTCollectedPaid.aspx/SaveUpdateGSTCollectedPaidEntry',
        data: JSON.stringify({ model: model }),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var payload = null;
            try {
                payload = response && response.d ? $.parseJSON(response.d) : null;
            } catch (e) {
                payload = response && response.d ? response.d : null;
            }

            var message = payload && typeof payload === 'object' && payload.Result !== undefined
                ? payload.Result
                : payload;

            if (message === '1' || message === '2') {
                alert(message === '1' ? 'Record saved successfully. Matching invoices marked as GST Paid.' : 'Record updated successfully. Matching invoices marked as GST Paid.');
                var savedId = payload && payload.ID ? num(payload.ID) : (num($('#hd_ID').val()) || gstEntryId);
                $('#hd_ID').val(savedId);
                if (!isSuperAdmin()) {
                    applyFormState(true, savedId);
                }
                loadData();
            } else {
                alert(message || 'Unable to save record.');
            }
        },
        error: function () { alert('Unable to save record.'); },
        complete: function () {
            isSaving = false;
            if (!isFormLocked) {
                $('#btnSubmit').prop('disabled', false);
            }
        }
    });
}
