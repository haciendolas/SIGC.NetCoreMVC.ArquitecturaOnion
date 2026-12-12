$(function () {
    let PresentationValidate = null;
    const Presentation = {
        _Init: function () {
            Presentation._Validation.fnPresentationCreateUpdateValidate();
            Presentation._Search.fnPresentationDataTable();
            $('#stxtPresentationName,#txtPresentationName').keypress(function (event) {
                return Uti.KeyBoard.LettersAndNumbers(event);
            });
            $('#stxtPresentationName').on('keyup', Uti.SetTimeout.Debounce((event) => {
                const keyCode = event.keyCode ? event.keyCode : event.which;
                if (!(keyCode == 32 || keyCode == '32')) {
                    Presentation._Search.fnPresentationDataTable();
                };
            }));
            $('#scboStateID,#scboUnitMeasureID').on('change', function () {
                Presentation._Search.fnPresentationDataTable();
            });
            if ($('#btnPresentationCreate').length > 0) {
                $('#btnPresentationCreate').on('click', function () {
                    Presentation._Operation.fnPresentationCreateUpdate();
                });
            };
            if ($('#btnPresentationUpdate').length > 0) {
                $('#btnPresentationUpdate').hide();
                $('#btnPresentationUpdate').on('click', function () {
                    Presentation._Operation.fnPresentationCreateUpdate();
                });
            };
            $('#btnPresentationNew').on('click', function () {
                Presentation._Clear.fnPresentationGet();
            });    
        },
        _Clear: {
            fnPresentationGet: function () {
                $('#txtPresentationID').val('GENERADO');             
                $('#cboUnitMeasureID,#txtPresentationName,#txtPresentationEquivalence').val('');
                $('#chkStateID').prop('checked', true);
                if ($('#btnPresentationUpdate').length > 0) $('#btnPresentationUpdate').hide();
                if ($('#btnPresentationCreate').length > 0) $('#btnPresentationCreate').show();
                Presentation._Other.fnPresentationTabs();
                Presentation._Validation.fnPresentationCreateUpdateReset();
                $('#txtPresentationName').focus();
            }
        },
        _Other: {
            fnPresentationTabs: function () {
                $('#presentation-card ul li a[href="#tab-search"]').removeClass('disabled');
                $('#presentation-card ul li a[href="#tab-search"]').attr('data-bs-toggle', 'tab');
            }
        },
        _Validation: {
            fnPresentationCreateUpdateReset: function () {
                PresentationValidate.resetForm();
                $('#frmPresentationCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnPresentationCreateUpdateValidate: function () {
                PresentationValidate = $('#frmPresentationCreateUpdate').validate({
                    rules: {
                        UnitMeasureID: { required: true },
                        PresentationEquivalence: { required: true, min: 0 },
                        PresentationName: { required: true, minlength: 2, maxlength: 50 }                     
                    },
                    messages: {
                        UnitMeasureID: { required: '*Campo requerido' },
                        PresentationEquivalence: { required: '*Campo requerido', min: '*Valor Mínimo 0',},
                        PresentationName: { required: '*Campo requerido', minlength: '*Mínimo 2 caracteres', maxlength: '*Máximo 50 caracteres' }                        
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
            fnPresentationDataTable: function () {
                $('#dtPresentation').dataTable({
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
                        const input = $('#dtPresentation_filter input');
                        input.removeClass().addClass('form-control');
                        input.attr({ placeholder: 'Buscar...', type: 'text' });
                        input.off();
                        input.on('keyup', Uti.SetTimeout.Debounce((event) => {
                            const valor = event.target.value;
                            const keyCode = event.keyCode ? event.keyCode : event.which;
                            if (!(keyCode == 32 || keyCode == '32')) {
                                $('#dtPresentation').DataTable().search(valor).draw();
                            };
                        })
                        );
                    },
                    bJQueryUI: false,
                    bAutoWidth: false,
                    bDestroy: true,
                    sServerMethod: "POST",
                    sAjaxSource: Uti.Url.Base + '/Product/Presentation/PresentationDataTable',
                    fnServerParams: function (aoData) {
                        aoData.push(
                            { name: 'RecordStateID', value: $('#scboStateID').val() },
                            { name: 'Search', value: $('#stxtPresentationName').val().trim() },
                            { name: 'UnitMeasureID', value: $('#scboUnitMeasureID').val() }
                        );
                    },
                    sPaginationType: 'full_numbers',
                    aoColumnDefs: [
                        { bSortable: true, aTargets: [0], sClass: 'text-center' },
                        { bSortable: true, aTargets: [1], sClass: 'text-left' },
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
                            Presentation._Search.fnPresentationGet(data[0]);
                        }).tooltip();
                        $(row).find('a[name=slnkInactive]').on('click', function () {
                            Presentation._Operation.fnPresentationChangeState(data[0], Uti.Variable.StateType.Inactive);
                        }).tooltip();
                        $(row).find('a[name=slnkActive]').on('click', function () {
                            Presentation._Operation.fnPresentationChangeState(data[0], Uti.Variable.StateType.Active);
                        }).tooltip();
                    },
                    drawCallback: function (data) {
                        const response = data.json;
                    }
                });
            },
            fnPresentationGet: function (PresentationID) {
                const options = {
                    url: Uti.Url.Base + '/Product/Presentation/PresentationGet/' + PresentationID,
                    type: Uti.Variable.FetchAjax.Type.Get
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        Presentation._Clear.fnPresentationGet();
                        $('#txtPresentationID').val(rowData.presentationID);                       
                        $('#cboUnitMeasureID').val(rowData.unitMeasureID);
                        $('#txtPresentationName').val(rowData.presentationName.trim());  
                        $('#txtPresentationEquivalence').val(rowData.presentationEquivalence);                               
                        $('#chkStateID').attr('checked', rowData.recordStateID == Uti.Variable.StateType.Active);                  
                        $('#presentation-card ul li a[href="#tab-search"]').addClass('disabled');
                        $('#presentation-card ul li a[href="#tab-search"]').removeAttr('data-bs-toggle');
                        $('#presentation-card ul li a[href="#tab-register"]').tab('show');
                        if ($('#btnPresentationUpdate').length > 0) $('#btnPresentationUpdate').show();
                        if ($('#btnPresentationCreate').length > 0) $('#btnPresentationCreate').hide();
                    };
                });
            }
        },
        _Operation: {
            fnPresentationChangeState: function (PresentationId, StateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/Presentation/PresentationChangeState',
                    data: {
                        PresentationID: PresentationId,
                        RecordStateID: StateID                        
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Presentation._Search.fnPresentationDataTable();
                    }
                });
            },
            fnPresentationCreateUpdate: function () {
                if ($('#frmPresentationCreateUpdate').valid()) {
                    const PresentationID = $('#txtPresentationID').val() == 'GENERADO' ? 0 : $('#txtPresentationID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/Presentation/' + (PresentationID == 0 ? 'PresentationCreate' : 'PresentationUpdate') + '',
                        data: {
                            PresentationID: PresentationID,
                            UnitMeasureID: $('#cboUnitMeasureID').val(),                            
                            PresentationEquivalence: $('#txtPresentationEquivalence').val(),
                            PresentationName: $('#txtPresentationName').val().trim(),                           
                            RecordStateID: $('#chkStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive
                        },
                        type: PresentationID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();
                            Presentation._Search.fnPresentationDataTable();
                            Presentation._Clear.fnPresentationGet();
                        };
                    });
                }
            }
        }
    }
    Presentation._Init();
});