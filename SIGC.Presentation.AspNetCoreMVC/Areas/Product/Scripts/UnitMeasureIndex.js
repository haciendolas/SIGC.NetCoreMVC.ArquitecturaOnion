$(function () {
    let UnitMeasureValidate = null;
    const UnitMeasure = {
        _Init: function () {
            UnitMeasure._Validation.fnUnitMeasureCreateUpdateValidate();
            UnitMeasure._Search.fnUnitMeasureDataTable();
            $('#stxtUnitMeasureName,#txtUnitMeasureName').keypress(function (event) {
                return Uti.KeyBoard.LettersAndNumbers(event);
            });
            $('#stxtUnitMeasureName').on('keyup', Uti.SetTimeout.Debounce((event) => {
                const keyCode = event.keyCode ? event.keyCode : event.which;
                if (!(keyCode == 32 || keyCode == '32')) {
                    UnitMeasure._Search.fnUnitMeasureDataTable();
                };
            }));
            $('#scboStateID,#scboCountryID').on('change', function () {
                UnitMeasure._Search.fnUnitMeasureDataTable();
            });
            if ($('#btnUnitMeasureCreate').length > 0) {
                $('#btnUnitMeasureCreate').on('click', function () {
                    UnitMeasure._Operation.fnUnitMeasureCreateUpdate();
                });
            };
            if ($('#btnUnitMeasureUpdate').length > 0) {
                $('#btnUnitMeasureUpdate').hide();
                $('#btnUnitMeasureUpdate').on('click', function () {
                    UnitMeasure._Operation.fnUnitMeasureCreateUpdate();
                });
            };
            $('#btnUnitMeasureNew').on('click', function () {
                UnitMeasure._Clear.fnUnitMeasureGet();
            });    
        },
        _Clear: {
            fnUnitMeasureGet: function () {
                $('#txtUnitMeasureID').val('GENERADO');             
                $('#cboCountryID,#txtUnitMeasureName,#txtUnitMeasureCode').val('');
                $('#chkStateID').prop('checked', true);
                if ($('#btnUnitMeasureUpdate').length > 0) $('#btnUnitMeasureUpdate').hide();
                if ($('#btnUnitMeasureCreate').length > 0) $('#btnUnitMeasureCreate').show();
                UnitMeasure._Other.fnUnitMeasureTabs();
                UnitMeasure._Validation.fnUnitMeasureCreateUpdateReset();
                $('#txtUnitMeasureCode').focus();
            }
        },
        _Other: {
            fnUnitMeasureTabs: function () {
                $('#unitmeasure-card ul li a[href="#tab-search"]').removeClass('disabled');
                $('#unitmeasure-card ul li a[href="#tab-search"]').attr('data-bs-toggle', 'tab');
            }
        },
        _Validation: {
            fnUnitMeasureCreateUpdateReset: function () {
                UnitMeasureValidate.resetForm();
                $('#frmUnitMeasureCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnUnitMeasureCreateUpdateValidate: function () {
                UnitMeasureValidate = $('#frmUnitMeasureCreateUpdate').validate({
                    rules: {
                        CountryID: { required: true },
                        UnitMeasureCode: { required: true, minlength: 2, maxlength: 10 },
                        UnitMeasureName: { required: true, minlength: 2, maxlength: 50 }                     
                    },
                    messages: {
                        CountryID: { required: '*Campo requerido' },
                        UnitMeasureCode: { required: '*Campo requerido', minlength: '*Mínimo 2 caracteres', maxlength: '*Máximo 10 caracteres' },
                        UnitMeasureName: { required: '*Campo requerido', minlength: '*Mínimo 2 caracteres', maxlength: '*Máximo 50 caracteres' }                        
                    },
                    highlight: function (element) {
                        $(element).addClass('is-invalid');
                    },
                    unhighlight: function (element) {
                        $(element).removeClass('is-invalid');
                    },
                    errorPlacement: function (error, element) {
                        const $parent = $(element).closest('.error-placeholder');
                        error.addClass('invalid-feedback');

                        if ($parent.length) {
                            $parent.append(error);
                        } else {
                            error.insertAfter(element);
                        }
                    },
                    submitHandler: function (form) {
                    }
                });
            }
        },
        _Search: {
            fnUnitMeasureDataTable: function () {
                $('#dtUnitMeasure').dataTable({
                    oLanguage: {
                        sUrl: Uti.DataTable.sUrl,
                    },
                    bProcessing: true,
                    bServerSide: true,
                    iDisplayLength: Uti.DataTable.iDisplayLength.NumRows10,
                    //'<"row p-1 align-items-center"<"col-auto"B><"col-sm-4 col-auto m-0"f>>'
                    sDom: '<"row p-1 align-items-center"<"col-auto"B>>' +
                        'rt' +
                        '<"row"<"col-auto"l><"col text-center mt-2"i><"col-auto text-end"p>>',
                    buttons: [
                        { extend: 'copy', text: 'Copiar' },
                        { extend: 'excel', text: 'Excel' },
                        { extend: 'pdf', text: 'PDF' },
                        { extend: 'print', text: 'Imprimir' }
                    ],
                    lengthMenu: [[5, 10, 25, 50, 100], [5, 10, 25, 50, 100]],
                    initComplete: function () {
                        const input = $('#dtUnitMeasure_filter input');
                        input.removeClass().addClass('form-control');
                        input.attr({ placeholder: 'Buscar almacen...', type: 'text' });
                        input.off();
                        input.on('keyup', Uti.SetTimeout.Debounce((event) => {
                            const valor = event.target.value;
                            const keyCode = event.keyCode ? event.keyCode : event.which;
                            if (!(keyCode == 32 || keyCode == '32')) {
                                $('#dtUnitMeasure').DataTable().search(valor).draw();
                            };
                        })
                        );
                    },
                    bJQueryUI: false,
                    bAutoWidth: false,
                    bDestroy: true,
                    sServerMethod: "POST",
                    sAjaxSource: Uti.Url.Base + '/Product/UnitMeasure/UnitMeasureDataTable',
                    fnServerParams: function (aoData) {
                        aoData.push(
                            { name: 'RecordStateID', value: $('#scboStateID').val() },
                            { name: 'Search', value: $('#stxtUnitMeasureName').val().trim() },
                            { name: 'CountryID', value: $('#scboCountryID').val() }
                        );
                    },
                    sPaginationType: 'full_numbers',
                    aoColumnDefs: [
                        { bSortable: true, aTargets: [0], sClass: 'text-center' },
                        { bSortable: true, aTargets: [1], sClass: 'text-center' },
                        { bSortable: true, aTargets: [2], sClass: 'text-center' },
                        { bSortable: false, aTargets: [3], sClass: 'text-left' },
                        { bSortable: true, aTargets: [4], sClass: 'text-center' },
                        { bSortable: true, aTargets: [5], sClass: 'text-center' },
                        { bSortable: false, aTargets: [6], sClass: 'text-center' },
                        { bSortable: false, aTargets: [7], sClass: 'text-center' },
                        { bSortable: false, aTargets: [8], sClass: 'text-center' }
                    ],
                    order: [[0, 'desc']],
                    bSort: false,
                    rowCallback: function (row, data, dataIndex) {
                        $(row).find('a[name=slnkEdit]').on('click', function () {
                            UnitMeasure._Search.fnUnitMeasureGet(data[1], $(this).attr('countryid'));
                        }).tooltip();
                        $(row).find('a[name=slnkInactive]').on('click', function () {
                            UnitMeasure._Operation.fnUnitMeasureChangeState(data[1], Uti.Variable.StateType.Inactive, $(this).attr('countryid'));
                        }).tooltip();
                        $(row).find('a[name=slnkActive]').on('click', function () {
                            UnitMeasure._Operation.fnUnitMeasureChangeState(data[1], Uti.Variable.StateType.Active, $(this).attr('countryid'));
                        }).tooltip();
                    },
                    drawCallback: function (data) {
                        const response = data.json;
                    }
                });
            },
            fnUnitMeasureGet: function (UnitMeasureID, CountryID) {
                const options = {
                    url: Uti.Url.Base + '/Product/UnitMeasure/UnitMeasureGet/' + UnitMeasureID + '?CountryID=' + CountryID,
                    type: Uti.Variable.FetchAjax.Type.Get
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        UnitMeasure._Clear.fnUnitMeasureGet();
                        $('#txtUnitMeasureID').val(rowData.unitMeasureID);                       
                        $('#cboCountryID').val(rowData.countryID);
                        $('#txtUnitMeasureCode').val(rowData.unitMeasureCode.trim());
                        $('#txtUnitMeasureName').val(rowData.unitMeasureName.trim());                        
                        $('#chkStateID').attr('checked', rowData.recordStateID == Uti.Variable.StateType.Active);                  
                        $('#unitmeasure-card ul li a[href="#tab-search"]').addClass('disabled');
                        $('#unitmeasure-card ul li a[href="#tab-search"]').removeAttr('data-bs-toggle');
                        $('#unitmeasure-card ul li a[href="#tab-register"]').tab('show');
                        if ($('#btnUnitMeasureUpdate').length > 0) $('#btnUnitMeasureUpdate').show();
                        if ($('#btnUnitMeasureCreate').length > 0) $('#btnUnitMeasureCreate').hide();
                    };
                });
            }
        },
        _Operation: {
            fnUnitMeasureChangeState: function (UnitMeasureId, StateID, CountryID) {
                const options = {
                    url: Uti.Url.Base + '/Product/UnitMeasure/UnitMeasureChangeState',
                    data: {
                        UnitMeasureID: UnitMeasureId,
                        RecordStateID: StateID,
                        CountryID: CountryID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        UnitMeasure._Search.fnUnitMeasureDataTable();
                    }
                });
            },
            fnUnitMeasureCreateUpdate: function () {
                if ($('#frmUnitMeasureCreateUpdate').valid()) {
                    const UnitMeasureID = $('#txtUnitMeasureID').val() == 'GENERADO' ? 0 : $('#txtUnitMeasureID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/UnitMeasure/' + (UnitMeasureID == 0 ? 'UnitMeasureCreate' : 'UnitMeasureUpdate') + '',
                        data: {
                            UnitMeasureID: UnitMeasureID,
                            CountryID: $('#cboCountryID').val(),                            
                            UnitMeasureCode: $('#txtUnitMeasureCode').val().trim(),
                            UnitMeasureName: $('#txtUnitMeasureName').val().trim(),                           
                            RecordStateID: $('#chkStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive
                        },
                        type: UnitMeasureID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();
                            UnitMeasure._Search.fnUnitMeasureDataTable();
                            UnitMeasure._Clear.fnUnitMeasureGet();
                        };
                    });
                }
            },
        }
    }
    UnitMeasure._Init();
});