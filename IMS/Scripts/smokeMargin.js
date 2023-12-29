var arrItem = []
$(document).ready(function () {
    getItemList();
    $('#ddlCategory').change(function () {
        getItemList();
    });
    $('#btnSubmit').click(function () {
        saveRecord();
    })
});
function getRecord() {
    let dataToSend = {
        transactionDate: $('#txtDate').val(),
        siteCode: sessionSiteCode,
        itemCategoryId:$('#ddlCategory').val()
    };
    $.ajax({
        type: 'POST',
        url: 'SmokeMargin.aspx/GetRecordBySiteAndDate',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                let count = 0;
                if (data.length > 0) {
                    $('#tbl_SmokeMargin tbody tr').each(function (index, row) {
                        count = index + 1;
                        var itemId = $(row).find('.ItemId').html(); // Assuming the ID is in the first column
                        var itemName = $(row).find('.Item').html();
                        $.each(data, function (index, item) {
                            if (parseInt(itemId) === item.Pk_ItemId && itemName === item.Item) {
                                var updatedRow = '<tr class="row-select">' +
                                    '<td style="text-align:center"><input type="checkbox" checked class="checkboxVal" value="' + count + '" id="chk_' + count + '" /></td>' +
                                    '<td style="text-align:center" class="ItemCategoryName">' + item.ItemCategoryName + '</td>' +
                                    '<td style="text-align:center" class="Item">' + item.Item + '</td>' +
                                    '<td style="display:none" class="ItemId">' + item.Pk_ItemId + '</td>' +
                                    '<td style="text-align:center" class="PackSize">' + item.PackSize + '</td>' +
                                    '<td style="text-align:center" class="PurchasePricePerPack">' + item.BuyingPrice + '</td>' +
                                    '<td><input type="text" style="width:50px" class="Markup" id="txtMarkUp_' + count + '" value="' + item.MarkUp + '"/></td>' +

                                    '<td><input type="text" style="width:50px" class="txtSpPkOne" id="txtSpPkOne_' + count + '" value="' + item.SPOnePk + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginPkOne" id="txtMarginPkOne_' + count + '" value="' + item.MarginOnePk + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginPkDealOne" id="txtMarginPkDealOne_' + count + '" value="' + item.MarginOnePkDeal + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtSpPkDealOne" id="txtSpPkDealOne_' + count + '" value="' + item.SPOnePkDeal + '"/></td>' +

                                    '<td><input type="text" style="width:50px" class="txtSpPkTwo" id="txtSpPkTwo_' + count + '" value="' + item.SPTwoPk + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginPkTwo" id="txtMarginPkTwo_' + count + '" value="' + item.MarginTwoPk + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginPkDealTwo" id="txtMarginPkDealTwo_' + count + '" value="' + item.MarginTwoPkDeal + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtSpPkDealTwo" id="txtSpPkDealTwo_' + count + '" value="' + item.SPTwoPkDeal + '"/></td>' +

                                    '<td><input type="text" style="width:50px" class="txtRegularCarton" id="txtRegularCarton_' + count + '" value="' + item.RegularCarton + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginRegularCarton" id="txtMarginRegularCarton_' + count + '" value="' + item.MarginRegularCarton + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtDiscountedCarton" id="txtDiscountedCarton_' + count + '" value="' + item.DiscountedCarton + '"/></td>' +
                                    '<td><input type="text" style="width:50px" class="txtMarginDiscountedCarton" id="txtMarginDiscountedCarton_' + count + '" value="' + item.MarginDiscountedCarton + '"/></td>' +

                                    '</tr>';
                                if (parseInt(itemId) === item.Pk_ItemId && itemName === item.Item) {
                                    $('#tbl_SmokeMargin tbody').find('tr').filter(':contains("' + item.Item + '")').replaceWith(updatedRow);
                                }
                                return false;
                            }
                        });
                    });
                  
                }
                else {
                    getItemList();
                }

            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}

function getItemList() {
    $('#tbd_SmokeMargin').empty();
    let dataToSend = {
        categoryId: $('#ddlCategory option:selected').val() || 0
    };
    $.ajax({
        type: 'POST',
        url: 'SmokeMargin.aspx/BindItems',
        data: JSON.stringify(dataToSend),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        async: true,
        success: function (response) {
            if (response != null && response.d != null) {
                var data = response.d;
                data = $.parseJSON(data);
                let count = 0;
                if (data.length > 0) {
                    $.each(data, function (index, item) {
                        count = (index + 1);
                        var row = '<tr class="row-select">' +
                            '<td style="text-align:center"><input type="checkbox" class="checkboxVal" value="' + count + '" id="chk_' + count + '" /></td>' +
                            '<td style="text-align:center" class="ItemCategoryName">' + item.ItemCategoryName + '</td>' +
                            '<td style="text-align:center" class="Item">' + item.Item + '</td>' +
                            '<td style="display:none" class="ItemId">' + item.Pk_ItemId + '</td>' +
                            '<td style="text-align:center" class="PackSize">' + item.PackSize + '</td>' +
                            '<td style="text-align:center" class="PurchasePricePerPack">' + item.PurchasePricePerPack + '</td>' +
                            '<td><input type="text" style="width:50px" class="Markup" id="txtMarkUp_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" class="txtSpPkOne" id="txtSpPkOne_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginPkOne" id="txtMarginPkOne_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginPkDealOne" id="txtMarginPkDealOne_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtSpPkDealOne" id="txtSpPkDealOne_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" class="txtSpPkTwo" id="txtSpPkTwo_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginPkTwo" id="txtMarginPkTwo_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginPkDealTwo" id="txtMarginPkDealTwo_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtSpPkDealTwo" id="txtSpPkDealTwo_' + count + '"/></td>' +

                            '<td><input type="text" style="width:50px" class="txtRegularCarton" id="txtRegularCarton_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginRegularCarton" id="txtMarginRegularCarton_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtDiscountedCarton" id="txtDiscountedCarton_' + count + '"/></td>' +
                            '<td><input type="text" style="width:50px" class="txtMarginDiscountedCarton" id="txtMarginDiscountedCarton_' + count + '"/></td>' +

                            '</tr>';
                        $('#tbd_SmokeMargin').append(row);
                    });
                }
                else {
                    var row = '<tr>' +
                        '<td colspan="30" class="text-center"> NO RECORDS FOUND </td>' +
                        '</tr>';
                    $('#tbd_SmokeMargin').append(row);
                }

            }
        },
        error: function (error) {
            console.log('Error:', error);
        }
    });
}
function saveRecord() {
    $('.row-select input:checked').each(function () {
        var modelVal = {
            id: "",
            itemCategoryName: "",
            itemName: "",
            Pk_ItemId: 0,
            PackSize: "",
            BuyingPrice: "",
            MarkUp: "",

            SPOnePk: "",
            MarginOnePk: "",
            MarginOnePkDeal: "",
            SPOnePkDeal: "",

            SPTwoPk: "",
            MarginTwoPk: "",
            MarginTwoPkDeal: "",
            SPTwoPkDeal: "",

            RegularCarton: "",
            MarginRegularCarton: "",
            DiscountedCarton: "",
            MarginDiscountedCarton: "",

            TransactionDate: "",
            ItemCategoryId: 0,
            CreatedBy: "",
            SiteCode: "",
        };
        modelVal.id = $(this).closest('tr').find('.checkboxVal')[0].defaultValue;
        modelVal.itemCategoryName = $(this).closest('tr').find('.ItemCategoryName').html();
        modelVal.itemName = $(this).closest('tr').find('.Item').html();
        modelVal.Pk_ItemId = $(this).closest('tr').find('.ItemId').html();
        modelVal.PackSize = $(this).closest('tr').find('.PackSize').html();
        modelVal.BuyingPrice = $(this).closest('tr').find('.PurchasePricePerPack').html();

        modelVal.MarkUp = $(this).closest('tr').find('.Markup')[0].value;

        modelVal.SPOnePk = $(this).closest('tr').find('.txtSpPkOne')[0].value;
        modelVal.MarginOnePk = $(this).closest('tr').find('.txtMarginPkOne')[0].value;
        modelVal.MarginOnePkDeal = $(this).closest('tr').find('.txtMarginPkDealOne')[0].value;
        modelVal.SPOnePkDeal = $(this).closest('tr').find('.txtSpPkDealOne')[0].value;

        modelVal.SPTwoPk = $(this).closest('tr').find('.txtSpPkTwo')[0].value;
        modelVal.MarginTwoPk = $(this).closest('tr').find('.txtMarginPkTwo')[0].value;
        modelVal.MarginTwoPkDeal = $(this).closest('tr').find('.txtMarginPkDealTwo')[0].value;
        modelVal.SPTwoPkDeal = $(this).closest('tr').find('.txtSpPkDealTwo')[0].value;

        modelVal.RegularCarton = $(this).closest('tr').find('.txtRegularCarton')[0].value;
        modelVal.MarginRegularCarton = $(this).closest('tr').find('.txtMarginRegularCarton')[0].value;
        modelVal.DiscountedCarton = $(this).closest('tr').find('.txtDiscountedCarton')[0].value;
        modelVal.MarginDiscountedCarton = $(this).closest('tr').find('.txtMarginDiscountedCarton')[0].value;

        modelVal.TransactionDate = $('#txtDate').val();
        modelVal.ItemCategoryId = $('#ddlCategory').val();
        modelVal.CreatedBy = empId;
        modelVal.SiteCode = sessionSiteCode;

        arrItem.push(modelVal);
    })
    var model = {
        LstSmokeMarginModels: []
    }
    model.LstSmokeMarginModels = arrItem;
    if (arrItem.length > 0) {
        let dataToSend = {
            model: model
        };
        $.ajax({
            type: 'POST',
            url: 'SmokeMargin.aspx/SaveRecords',
            data: JSON.stringify(dataToSend),
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            async: true,
            success: function (response) {
                if (response != null && response.d != null) {
                    var data = response.d;
                    data = $.parseJSON(data);
                    if (data > 0)
                        alert("Record saved successfully!")
                }
            },
            error: function (error) {
                alert("Oops! Something went wrong.")
                console.log('Error:', error);
            }
        });
    }
}