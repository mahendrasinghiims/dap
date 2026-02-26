$(document).ready(function () {
    getSiteList();
    bindMonths();
    getCurrentMonthDateRange();
    $('#ddlMonth').change(function () {
        var selectedMonth = parseInt($("#ddlMonth").val(), 10);
        var currentYear = (new Date()).getFullYear();
        var firstDate = new Date(currentYear, selectedMonth - 1, 1);
        var lastDate = new Date(currentYear, selectedMonth, 0);
        var firstDateString = formatDate(firstDate);
        var lastDateString = formatDate(lastDate);
        $("#fm_Datepicker").val(firstDateString);
        $("#to_Datepicker").val(lastDateString);
        bindTable()
    });
})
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

function formatDate(date) {
    var year = date.getFullYear();
    var month = String(date.getMonth() + 1).padStart(2, '0');
    var monthAbbreviation = new Intl.DateTimeFormat('en', { month: 'short' }).format(date);
    var day = String(date.getDate()).padStart(2, '0');
    return `${day}-${monthAbbreviation}-${year}`;
}

function highlightRow(element) {
    // Get the parent row of the textbox
    var row = element.closest('tr');
    // Check if the value is not empty
    if (element.value.trim() !== "") {
        // Change the background color of the row
        row.style.backgroundColor = "#ffcccc"; // Light red
    } else {
        // Reset the background color if empty
        row.style.backgroundColor = "";
    }
}
function highlightRowReturn(element) {
    // Get the parent row of the textbox
    var row = element.closest('tr');
    // Check if the value is not empty
    if (element.value.trim() !== "") {
        // Change the background color of the row
        row.style.backgroundColor = "#8bc992"; // Light red
    } else {
        // Reset the background color if empty
        row.style.backgroundColor = "";
    }
}

/**
 * Apply color coding to report difference cells:
 * - Red for negative differences (< 0)
 * - Green for positive differences (> 0)
 * @param {HTMLElement} tableElement - The table element to process
 */
window.applyReportNegativeDiffColors = function (tableElement) {
    if (!tableElement) return;

    // Find all cells with class 'report-diff' in tbody and tfoot
    var diffCells = tableElement.querySelectorAll('tbody .report-diff, tfoot .report-diff');

    diffCells.forEach(function (cell) {
        // Get the text content and parse as number
        var textContent = cell.textContent || cell.innerText;
        var value = parseFloat(textContent.replace(/[^0-9.-]/g, ''));

        // Remove existing diff classes
        cell.classList.remove('diff-negative', 'diff-positive');

        // Apply appropriate class based on value
        if (!isNaN(value)) {
            if (value < 0) {
                cell.classList.add('diff-negative');
            } else if (value > 0) {
                cell.classList.add('diff-positive');
            }
        }
    });
};


