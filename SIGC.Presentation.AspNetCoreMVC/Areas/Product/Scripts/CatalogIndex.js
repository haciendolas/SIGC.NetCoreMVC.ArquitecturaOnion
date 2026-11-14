$(function () {
    let CatalogValidate = null;
    let CatalogVariantValidate = null;
    let ChoicesControl = null;
    let CatalogPriceValidate = null;
    let CatalogTaxValidate = null;
    let CatalogStockValidate = null;
    const hdAcctionNew = 'NEW';
    const hdAcctionEdit = 'EDIT';
    const Catalog = {
        _Init: function () {
            $("#txtCatalogName").stringToSlug({
                setEvents: 'keyup keydown blur',
                getPut: '#txtCatalogSlug',
                space: '-'
            });
            Catalog._Validation.fnCatalogCreateUpdateValidate();
            Catalog._Validation.fnCatalogVariantCreateUpdateValidate();
            Catalog._Validation.fnCatalogPriceCreateUpdateValidate();
            Catalog._Validation.fnCatalogTaxCreateUpdateValidate();
            Catalog._Validation.fnCatalogStockCreateUpdateValidate();
            Catalog._Other.fnCatalogTabs();
            Catalog._Other.fnOpenFile();
            Catalog._Search.fnCatalogDataTable();
            ChoicesControl = Catalog._Other.fnChoices();
            ChoicesControl;
            Catalog._Search.fnWarehouseComboBox();           
            $('#stxtCatalogName,#txtCatalogName').keypress(function (event) {
                return Uti.KeyBoard.LettersAndNumbers(event);
            });
            $('#stxtCatalogName').on('keyup', Uti.SetTimeout.Debounce((event) => {
                const keyCode = event.keyCode ? event.keyCode : event.which;
                if (!(keyCode == 32 || keyCode == '32')) {
                    Catalog._Search.fnCatalogDataTable();
                };
            }));
            $('#scboStateID,#scboCatalogTypeID,#scboCategoryID,#scboManufacturerID,#scboBrandID').on('change', function () {
                Catalog._Search.fnCatalogDataTable();
            });
            if ($('#btnCatalogCreate').length > 0) {
                $('#btnCatalogCreate').on('click', function () {
                    Catalog._Operation.fnCatalogCreateUpdate();
                });
            };
            if ($('#btnCatalogUpdate').length > 0) {
                $('#btnCatalogUpdate').hide();
                $('#btnCatalogUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogCreateUpdate();
                });
            };
            $('#btnCatalogNew').on('click', function () {              
                Catalog._Clear.fnCatalogGet();
            });
            if ($('#btnCatalogVariantCreate').length > 0) {
                $('#btnCatalogVariantCreate').on('click', function () {
                    Catalog._Operation.fnCatalogVariantCreateUpdate();
                });
            };
            if ($('#btnCatalogVariantUpdate').length > 0) {
                $('#btnCatalogVariantUpdate').hide();
                $('#btnCatalogVariantUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogVariantCreateUpdate();
                });
            };
            $('#btnCatalogVariantNew').on('click', function () {            
                let CatalogHasVariants = $('#hdCatalogHasVariants').val();
                CatalogHasVariants = CatalogHasVariants === true || CatalogHasVariants === 'true';
                if (CatalogHasVariants) {
                    Catalog._Clear.fnCatalogVariantGet();
                    Catalog._Clear.fnCatalogPresentationGet();
                    const btnCatalogPresentationCreate = $('#btnCatalogPresentationCreate');
                    if (btnCatalogPresentationCreate.length > 0) btnCatalogPresentationCreate.hide();
                }
                else {
                    Catalog._Clear.fnCatalogPresentationGet();
                    $('#txtCatalogVariantSKU').attr('disabled', true);
                    const btnCatalogVariantCreate = $('#btnCatalogVariantCreate');     
                    const btnCatalogPresentationCreate = $('#btnCatalogPresentationCreate');
                    if (btnCatalogVariantCreate.length > 0) btnCatalogVariantCreate.hide();
                    if (btnCatalogPresentationCreate.length > 0) btnCatalogPresentationCreate.show();
                };       
            });

            if ($('#btnCatalogPresentationCreate').length > 0) {
                $('#btnCatalogPresentationCreate').hide();
                $('#btnCatalogPresentationCreate').on('click', function () {
                    Catalog._Operation.fnCatalogPresentationCreate();
                });
            };

            $('#btnCatalogPriceNew').on('click', function () {
                Catalog._Clear.fnCatalogPriceGet();
            });
            if ($('#btnCatalogPriceCreate').length > 0) {
                $('#btnCatalogPriceCreate').on('click', function () {
                    Catalog._Operation.fnCatalogPriceCreateUpdate();
                });
            };
            if ($('#btnCatalogPriceUpdate').length > 0) {
                $('#btnCatalogPriceUpdate').hide();
                $('#btnCatalogPriceUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogPriceCreateUpdate();
                });
            };

            $('#btnCatalogTaxNew').on('click', function () {
                Catalog._Clear.fnCatalogTaxGet();
            });
            if ($('#btnCatalogTaxCreate').length > 0) {
                $('#btnCatalogTaxCreate').on('click', function () {
                    Catalog._Operation.fnCatalogTaxCreateUpdate();
                });
            };
            if ($('#btnCatalogTaxUpdate').length > 0) {
                $('#btnCatalogTaxUpdate').hide();
                $('#btnCatalogTaxUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogTaxCreateUpdate();
                });
            };

            $('#btnCatalogStockNew').on('click', function () {
                Catalog._Clear.fnCatalogStockGet();
            });
            if ($('#btnCatalogStockCreate').length > 0) {
                $('#btnCatalogStockCreate').on('click', function () {
                    Catalog._Operation.fnCatalogStockCreateUpdate();
                });
            };
            if ($('#btnCatalogStockUpdate').length > 0) {
                $('#btnCatalogStockUpdate').hide();
                $('#btnCatalogStockUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogStockCreateUpdate();
                });
            };

            $('#btnCatalogConfigurationNew').on('click', function () {
                Catalog._Clear.fnCatalogConfigurationGet();
            });
            if ($('#btnCatalogConfigurationCreate').length > 0) {
                $('#btnCatalogConfigurationCreate').on('click', function () {
                    Catalog._Operation.fnCatalogConfigurationCreateUpdate();
                });
            };
            if ($('#btnCatalogConfigurationUpdate').length > 0) {
                $('#btnCatalogConfigurationUpdate').hide();
                $('#btnCatalogConfigurationUpdate').on('click', function () {
                    Catalog._Operation.fnCatalogConfigurationCreateUpdate();
                });
            };

            $('#btnQuitar').hide();
            $('#btnQuitar').on('click', function () {
                Uti.Image.Preview('imgCatalogImage');
                $('#profile-img-file-input').val('');
                $(this).hide();
                $('#hdCatalogImageBandera').val('DELETE');
            });
            $('#cboUnitMeasureID').on('change', function () {
                const UnitMeasureID = $(this).val();
                if (UnitMeasureID) {
                    Catalog._Search.fnPresentationComboBox(UnitMeasureID);
                };
            });
            $('#btnAttributeSearchOpen').on('click', function () {
                Catalog._Modal.fnAttributeSearchOpen();
            });
            $('#btnModalAttributeAccept').on('click', function () {
                Catalog._Other.fnAttributeChecked();
            });
            $('#cboGlobalEstablishmentID').on('change', function () {
                Catalog._Search.fnWarehouseComboBox();
                Catalog._Search.fnCatalogStockGrid();
                Catalog._Search.fnCatalogConfigurationGrid();
            });
            $('#chkCatalogHasVariants').on('change', function () {
                const CatalogHasVariants = $(this).is(':checked');
                Catalog._Other.fnCatalogHasVariants(CatalogHasVariants);
            });
            $('#txtCatalogVariantName').val('Único').attr('disabled', true);
            $('#btnAttributeSearchOpen').hide();
            $('#cboPresentationID').on('change', function () {
                const equivalence = $(this).find('option:selected').attr('presentationequivalence');
                $('#txtCatalogPresentationEquivalence').val(equivalence);
            });
            $('#txtCatalogName').on('input', function () {
                $('input[name="CatalogNameLabel"]').val($(this).val());
            });
            $('#btn-modal-yes').on('click', function () {
                const modal_action = $('#message-modal-generic #hd-modal-action').val();
                const modal_id = $('#message-modal-generic #hd-modal-id').val();
                if (modal_action === Uti.Variable.FormAction.CatalogDelete)
                    Catalog._Operation.fnCatalogChangeState(modal_id, Uti.Variable.StateType.Delete);
                else if (modal_action === Uti.Variable.FormAction.CatalogPriceDelete)
                    Catalog._Operation.fnCatalogPriceDelete(modal_id);
                else if (modal_action === Uti.Variable.FormAction.CatalogTaxExemptionDelete)
                    Catalog._Operation.fnCatalogTaxExemptionDelete(modal_id);
            });
            $('button[name="btnCatalogReturn"]').on('click', function () {               
                Catalog._Other.fnCatalogTabs();
                Catalog._Clear.fnCatalogGet();
                Catalog._Clear.fnCatalogVariantGet();
                Catalog._Clear.fnCatalogPresentationGet();
                Catalog._Clear.fnCatalogPriceGet();
                Catalog._Clear.fnCatalogTaxGet();
                $('#hdCatalogHasVariants').val('false');
                $('#catalog-card ul li a[href="#tab-register"]').removeClass('disabled');
                $('#catalog-card ul li a[href="#tab-register"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-register"]').tab('show');
            });
        },
        _Clear: {
            fnCatalogGet: function () {
                $('#txtCatalogID').val('GENERADO');
                $('#hdAction').val(hdAcctionNew);
                $('#txtCatalogName,#txtCatalogSlug,#cboCatalogTypeID,#txtCatalogCode').val('');
                $('#chkCatalogStateID').prop('checked', true);
                if ($('#btnCatalogUpdate').length > 0) $('#btnCatalogUpdate').hide();
                if ($('#btnCatalogCreate').length > 0) $('#btnCatalogCreate').show();
                ChoicesControl.CboCategoryID.setChoiceByValue('');
                ChoicesControl.CboManufacturerID.setChoiceByValue('');
                ChoicesControl.CboBrandID.setChoiceByValue('');
                ChoicesControl.CboPharmaceuticalFormID.setChoiceByValue();
                ChoicesControl.CboTherapeuticActionID.removeActiveItems();
                ChoicesControl.CboActiveIngredientID.removeActiveItems();
                $('#txtCatalogConcentration,#txtCatalogDescription,#cboSaleConditionID').val('');
                $('#chkCatalogHasVariants').prop('checked', false);
                Catalog._Other.fnCatalogTabs();
                Catalog._Validation.fnCatalogCreateUpdateReset();
                Uti.Image.Preview('imgCatalogImage');
                $('#txtCatalogName').focus();
                $('#hdCatalogImage,#hdCatalogImageBandera').val('');
                $('#profile-img-file-input').val('');
                $('#btnQuitar').hide();
            },
            fnCatalogVariantGet: function () {
                $('#hdCatalogVariantID,#txtCatalogVariantName,#txtCatalogVariantSKU').val('');
                $('#txtCatalogVariantName,#txtCatalogVariantSKU').attr('disabled', false);
                $('#btnAttributeSearchOpen').show();
            },
            fnCatalogPresentationGet: function () {
                $('#hdCatalogPresentationID,#txtCatalogPresentationEquivalence,#txtCatalogPresentationSKU,#txtCatalogPresentationBarcode,#cboPresentationID').val('');
                ChoicesControl.CboUnitMeasureID.setChoiceByValue('');
                $('#chkCatalogPresentationStateID').prop('checked', true);
                const btnCatalogVariantCreate = $('#btnCatalogVariantCreate');
                const btnCatalogVariantUpdate = $('#btnCatalogVariantUpdate');
                if (btnCatalogVariantCreate.length > 0) btnCatalogVariantCreate.show();
                if (btnCatalogVariantUpdate.length > 0) btnCatalogVariantUpdate.hide();
                Catalog._Validation.fnCatalogVariantCreateUpdateReset();
            },
            fnCatalogPriceGet: function () {
                $('#hdCatalogPriceID,#cboCatalogPresentationID,#cboPriceTypeID,#cboCurrencyTypeID,#txtCatalogPriceAmount').val('');
                $('#chkCatalogPriceIsTaxIncluded').prop('checked', true);
                $('#chkCatalogPriceStateID').prop('checked', true);
                const btnCatalogPriceCreate = $('#btnCatalogPriceCreate');
                const btnCatalogPriceUpdate = $('#btnCatalogPriceUpdate');
                if (btnCatalogPriceCreate.length > 0) btnCatalogPriceCreate.show();
                if (btnCatalogPriceUpdate.length > 0) btnCatalogPriceUpdate.hide();
                Catalog._Validation.fnCatalogPriceCreateUpdateReset();
            },
            fnCatalogTaxGet: function () {
                $('#hdCatalogTaxID,#cboTaxID').val('');
                ChoicesControl.CboTaxAffectationTypeID.setChoiceByValue('');
                $('#chkCatalogTaxStateID').prop('checked', true);
                const btnCatalogTaxCreate = $('#btnCatalogTaxCreate');
                const btnCatalogTaxUpdate = $('#btnCatalogTaxUpdate');
                if (btnCatalogTaxCreate.length > 0) btnCatalogTaxCreate.show();
                if (btnCatalogTaxUpdate.length > 0) btnCatalogTaxUpdate.hide();
                Catalog._Validation.fnCatalogTaxCreateUpdateReset();
            },
            fnCatalogStockGet: function () {
                $('#hdCatalogStockID,#cboWarehouseID,#cboCatalogVariantID,#txtCatalogStockMinimumQuantity,#txtCatalogStockMaximumQuantity').val('');
                const btnCatalogStockCreate = $('#btnCatalogStockCreate');
                const btnCatalogStockUpdate = $('#btnCatalogStockUpdate');
                if (btnCatalogStockCreate.length > 0) btnCatalogStockCreate.show();
                if (btnCatalogStockUpdate.length > 0) btnCatalogStockUpdate.hide();
                Catalog._Validation.fnCatalogStockCreateUpdateReset();
            },
            fnCatalogConfigurationGet: function () {
                $('#hdCatalogConfigurationID').val('');
                $('#chkCatalogConfigurationIsStockManaged').prop('checked', true);
                $('#chkCatalogConfigurationIsAffectStock').prop('checked', true);
                const btnCatalogConfigurationCreate = $('#btnCatalogConfigurationCreate');
                const btnCatalogConfigurationUpdate = $('#btnCatalogConfigurationUpdate');
                if (btnCatalogConfigurationCreate.length > 0) btnCatalogConfigurationCreate.show();
                if (btnCatalogConfigurationUpdate.length > 0) btnCatalogConfigurationUpdate.hide();              
            }
        },
        _Other: {
            fnOpenFile: function () {
                $('#profile-img-file-input').on('change', function (event) {
                    const _URL = window.URL || window.webkitURL;
                    const file = event.target.files[0];
                    if (file) {
                        const tmppath = _URL.createObjectURL(file);
                        if (!(file.type == 'image/png' || file.type == 'image/jpeg' || file.type == 'image/jpg')) {
                            Uti.Modal.Message(Uti.Message.Type.Warning, 'Solo se admite archivos con extensión: (jpg,png,jpeg)');
                            $('#profile-img-file-input').val('');
                            return;
                        };
                        $('#imgCatalogImage').fadeIn('fast').attr('src', tmppath);
                        $('#btnQuitar').show();
                        $('#hdCatalogImageBandera').val('');
                    }
                });
            },
            fnSearchDisabledTabs: function () {
                $('#catalog-card ul li a[href="#tab-search"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-search"]').removeAttr('data-bs-toggle');
            },
            fnRegisterDisabledTabs: function () {
                $('#catalog-card ul li a[href="#tab-register"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-register"]').removeAttr('data-bs-toggle');
            },
            fnCatalogTabs: function () {
                $('#catalog-card ul li a[href="#tab-search"]').removeClass('disabled');
                $('#catalog-card ul li a[href="#tab-search"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-presentation"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-presentation"]').removeAttr('data-bs-toggle');
                $('#catalog-card ul li a[href="#tab-price"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-price"]').removeAttr('data-bs-toggle');
                $('#catalog-card ul li a[href="#tab-tax"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-tax"]').removeAttr('data-bs-toggle');
                $('#catalog-card ul li a[href="#tab-configuration"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-configuration"]').removeAttr('data-bs-toggle');
            },            
            fnPresentationTabs: function () {
                $('#catalog-card ul li a[href="#tab-register"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-register"]').removeAttr('data-bs-toggle');

                $('#catalog-card ul li a[href="#tab-presentation"]').removeClass('disabled');           
                $('#catalog-card ul li a[href="#tab-presentation"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-presentation"]').tab('show');
            },
            fnPriceTabs: function () {
                $('#catalog-card ul li a[href="#tab-presentation"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-presentation"]').removeAttr('data-bs-toggle');

                $('#catalog-card ul li a[href="#tab-price"]').removeClass('disabled');
                $('#catalog-card ul li a[href="#tab-price"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-price"]').tab('show');
            },
            fnTaxTabs: function () {
                $('#catalog-card ul li a[href="#tab-price"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-price"]').removeAttr('data-bs-toggle');

                $('#catalog-card ul li a[href="#tab-tax"]').removeClass('disabled');
                $('#catalog-card ul li a[href="#tab-tax"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-tax"]').tab('show');
            },
            fnConfigurationTabs: function () {
                $('#catalog-card ul li a[href="#tab-tax"]').addClass('disabled');
                $('#catalog-card ul li a[href="#tab-tax"]').removeAttr('data-bs-toggle');

                $('#catalog-card ul li a[href="#tab-configuration"]').removeClass('disabled');
                $('#catalog-card ul li a[href="#tab-configuration"]').attr('data-bs-toggle', 'tab');
                $('#catalog-card ul li a[href="#tab-configuration"]').tab('show');
            },
            fnChoices: function () {
                return {
                    CboCategoryID: new Choices('#cboCategoryID', {
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboManufacturerID: new Choices('#cboManufacturerID', {
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboBrandID: new Choices('#cboBrandID', {
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboPharmaceuticalFormID: new Choices('#cboPharmaceuticalFormID', {
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboTaxAffectationTypeID: new Choices('#cboTaxAffectationTypeID', {
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboTherapeuticActionID: new Choices('#cboTherapeuticActionID', {
                        removeItemButton: true,
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboActiveIngredientID: new Choices('#cboActiveIngredientID', {
                        removeItemButton: true,
                        noResultsText: 'No se encontraron registros'
                    }),
                    CboUnitMeasureID: new Choices('#cboUnitMeasureID', {
                        noResultsText: 'No se encontraron registros'
                    })
                }
            },
            fnAttributeChecked: function () {
                const attributes = [];
                $('#tb-modal-attribute-list input:checkbox[name=chkAttributeValueID]:checked').each(function (index, element) {
                    const attributeID = $(element).data('attributeid');
                    let attribute = attributes.find(x => x.attributeID === attributeID);
                    if (!attribute) {
                        attribute = {
                            attributeID: attributeID,
                            attributeName: $(element).data('attributename'),
                            attributeValues: []
                        };
                        attributes.push(attribute);
                    };
                    attribute.attributeValues.push({
                        attributeValueID: $(element).data('attributevalueid'),
                        attributeValueName: $(element).data('attributevaluename')
                    });
                });
                if (attributes.length === 0) {
                    Uti.Modal.Toastify(Uti.Message.Description.AtLeastOneItemMustBeSelected('un valor'), Uti.Message.Type.Warning);
                    return;
                };
                const catalogName = $('input:text[name=CatalogNameLabel]').val().trim();
                const catalogVariantName = attributes
                    .map(item =>
                        item.attributeName + '/' +
                        item.attributeValues.map(subItem => subItem.attributeValueName).join('/')
                    ).join(' - ');
                const attributeValueIDs = attributes.flatMap(item =>
                    item.attributeValues.map(subItem => subItem.attributeValueID)
                );
                $('#txtCatalogVariantName').val(catalogVariantName.trim()).data("attributeValueIDs", attributeValueIDs);
                $('#span-catalog-variant-name').text(catalogVariantName);
                $('#txtCatalogVariantSKU').val(Catalog._Other.fnGetInitials(catalogName) + '-' + catalogVariantName.replace(/\s+/g, '').replace(/[\/-]/g, '-'));
                Catalog._Modal.fnAttributeSearchClose();
            },
            fnGetInitials(text) {
                return text
                    .trim()
                    .split(/\s+/)
                    .map(word => word.charAt(0))
                    .join('')
                    .toUpperCase();
            },
            fnCatalogHasVariants: function (CatalogHasVariants) {              
                CatalogHasVariants = CatalogHasVariants === true || CatalogHasVariants === 'true';
                if (CatalogHasVariants) {
                    $('#btnAttributeSearchOpen').show();
                    $('#txtCatalogVariantName').val('').attr('disabled', false);
                }
                else {
                    $('#btnAttributeSearchOpen').hide();
                    $('#txtCatalogVariantName').val('Único').attr('disabled', true);
                };
            }
        },
        _Validation: {
            fnCatalogCreateUpdateReset: function () {
                CatalogValidate.resetForm();
                $('#frmCatalogCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnCatalogCreateUpdateValidate: function () {
                CatalogValidate = $('#frmCatalogCreateUpdate').validate({
                    ignore: [],
                    rules: {
                        CatalogTypeID: { required: true },
                        CatalogSlug: { required: true, minlength: 3, maxlength: 200 },
                        CatalogName: { required: true, minlength: 3, maxlength: 200 },
                        CategoryID: { required: true },
                        SaleConditionID: { required: true },
                        ManufacturerID: { required: true },
                        BrandID: { required: true },
                    },
                    messages: {
                        CatalogTypeID: { required: '*Campo requerido' },
                        CatalogSlug: { required: '*Campo requerido', minlength: '*Mínimo 3 caracteres', maxlength: '*Máximo 200 caracteres' },
                        CatalogName: { required: '*Campo requerido', minlength: '*Mínimo 3 caracteres', maxlength: '*Máximo 200 caracteres' },
                        CategoryID: { required: '*Campo requerido' },
                        SaleConditionID: { required: '*Campo requerido' },
                        ManufacturerID: { required: '*Campo requerido' },
                        BrandID: { required: '*Campo requerido' },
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
            },
            fnCatalogVariantCreateUpdateReset: function () {
                CatalogVariantValidate.resetForm();
                $('#frmCatalogVariantCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnCatalogVariantCreateUpdateValidate: function () {
                CatalogVariantValidate = $('#frmCatalogVariantCreateUpdate').validate({
                    ignore: [],
                    rules: {
                        CatalogVariantSKU: { minlength: 3, maxlength: 50 },
                        CatalogVariantName: { required: true, minlength: 3, maxlength: 100 },
                        UnitMeasureID: { required: true },
                        PresentationID: { required: true },
                        CatalogPresentationEquivalence: { required: true },
                        CatalogPresentationSKU: { maxlength: 50 },
                        CatalogPresentationBarcode: { maxlength: 50 },
                    },
                    messages: {
                        CatalogVariantSKU: { minlength: '*Mínimo 3 caracteres', maxlength: '*Máximo 50 caracteres' },
                        CatalogVariantName: { required: '*Campo requerido', minlength: '*Mínimo 3 caracteres', maxlength: '*Máximo 100 caracteres' },
                        UnitMeasureID: { required: '*Campo requerido' },
                        CategoryID: { required: '*Campo requerido' },
                        PresentationID: { required: '*Campo requerido' },
                        CatalogPresentationEquivalence: { required: '*Campo requerido' },
                        CatalogPresentationSKU: { maxlength: '*Máximo 50 caracteres' },
                        CatalogPresentationBarcode: { maxlength: '*Máximo 50 caracteres' },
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
            },
            fnCatalogPriceCreateUpdateReset: function () {
                CatalogPriceValidate.resetForm();
                $('#frmCatalogPriceCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnCatalogPriceCreateUpdateValidate: function () {
                CatalogPriceValidate = $('#frmCatalogPriceCreateUpdate').validate({
                    ignore: [],
                    rules: {                         
                        CatalogPresentationID: { required: true },
                        PriceTypeID: { required: true },
                        CurrencyTypeID: { required: true },
                        CatalogPriceAmount: { required: true }                 
                    },
                    messages: {                      
                        CatalogPresentationID: { required: '*Campo requerido' },
                        PriceTypeID: { required: '*Campo requerido' },
                        CurrencyTypeID: { required: '*Campo requerido' },
                        CatalogPriceAmount: { required: '*Campo requerido' }              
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
            },
            fnCatalogTaxCreateUpdateReset: function () {
                CatalogTaxValidate.resetForm();
                $('#frmCatalogTaxCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnCatalogTaxCreateUpdateValidate: function () {
                CatalogTaxValidate = $('#frmCatalogTaxCreateUpdate').validate({
                    ignore: [],
                    rules: {
                        TaxID: { required: true },
                        TaxAffectationTypeID: { required: true }                       
                    },
                    messages: {
                        TaxID: { required: '*Campo requerido' },
                        TaxAffectationTypeID: { required: '*Campo requerido' }                       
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
            },

            fnCatalogStockCreateUpdateReset: function () {
                CatalogStockValidate.resetForm();
                $('#frmCatalogStockCreateUpdate *').removeClass(['invalid-feedback', 'is-invalid']);
            },
            fnCatalogStockCreateUpdateValidate: function () {
                CatalogStockValidate = $('#frmCatalogStockCreateUpdate').validate({
                    ignore: [],
                    rules: {
                        WarehouseID: { required: true },
                        CatalogVariantID: { required: true },
                        CatalogStockMinimumQuantity: { required: true },
                        CatalogStockMaximumQuantity: { required: true }
                    },
                    messages: {
                        WarehouseID: { required: '*Campo requerido' },
                        CatalogVariantID: { required: '*Campo requerido' },
                        CatalogStockMinimumQuantity: { required: '*Campo requerido' },
                        CatalogStockMaximumQuantity: { required: '*Campo requerido' }                        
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
            },
        },
        _Modal: {
            fnAttributeSearchOpen: function () {
                $('#modal-attribute-search').modal('show');
            },
            fnAttributeSearchClose: function () {
                $('#modal-attribute-search').modal('hide');
            }
        },
        _Search: {
            fnCatalogDataTable: function () {
                $('#dtCatalog').dataTable({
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
                        const input = $('#dtCatalog_filter input');
                        input.removeClass().addClass('form-control');
                        input.attr({ placeholder: 'Buscar categoría...', type: 'text' });
                        input.off();
                        input.on('keyup', Uti.SetTimeout.Debounce((event) => {
                            const valor = event.target.value;
                            const keyCode = event.keyCode ? event.keyCode : event.which;
                            if (!(keyCode == 32 || keyCode == '32')) {
                                $('#dtCatalog').DataTable().search(valor).draw();
                            };
                        })
                        );
                    },
                    bJQueryUI: false,
                    bAutoWidth: false,
                    bDestroy: true,
                    sServerMethod: "POST",
                    sAjaxSource: Uti.Url.Base + '/Product/Catalog/CatalogDataTable',
                    fnServerParams: function (aoData) {
                        aoData.push(
                            { name: 'CatalogTypeID', value: $('#scboCatalogTypeID').val() },
                            { name: 'CategoryID', value: $('#scboCategoryID').val() },
                            { name: 'ManufacturerID', value: $('#scboManufacturerID').val() },
                            { name: 'BrandID', value: $('#scboBrandID').val() },
                            { name: 'RecordStateID', value: $('#scboStateID').val() },
                            { name: 'Search', value: $('#stxtCatalogName').val().trim() }
                        );
                    },
                    sPaginationType: 'full_numbers',
                    aoColumnDefs: [
                        { bSortable: true, aTargets: [0], sClass: 'text-center' },
                        { bSortable: true, aTargets: [1], sClass: 'text-left' },
                        { bSortable: true, aTargets: [2], sClass: 'text-left' },
                        { bSortable: false, aTargets: [3], sClass: 'text-center' },
                        { bSortable: true, aTargets: [4], sClass: 'text-center' },
                        { bSortable: true, aTargets: [5], sClass: 'text-center' },
                        { bSortable: false, aTargets: [6], sClass: 'text-center' },
                        { bSortable: false, aTargets: [7], sClass: 'text-center' },
                        { bSortable: false, aTargets: [8], sClass: 'text-center' },
                        { bSortable: false, aTargets: [9], sClass: 'text-center' },
                        { bSortable: false, aTargets: [10], sClass: 'text-center' },
                        { bSortable: false, aTargets: [11], sClass: 'text-center' }
                    ],
                    order: [[0, 'desc']],
                    bSort: false,
                    rowCallback: function (row, data, dataIndex) {
                        $(row).find('a[name=lnkEdit]').on('click', function () {
                            $('#hdAction').val(hdAcctionEdit);
                            Catalog._Search.fnCatalogGet(data[0]);
                        });
                        $(row).find('a[name=lnkInactive]').on('click', function () {
                            Catalog._Operation.fnCatalogChangeState(data[0], Uti.Variable.StateType.Inactive);
                        });
                        $(row).find('a[name=lnkActive]').on('click', function () {
                            Catalog._Operation.fnCatalogChangeState(data[0], Uti.Variable.StateType.Active);
                        });
                        $(row).find('a[name=lnkDelete]').on('click', function () {
                            Uti.Modal.Message(Uti.Message.Type.ConfirmDelete);
                            $('#message-modal-generic #hd-modal-id').val(data[0]);
                            $('#message-modal-generic #hd-modal-action').val(Uti.Variable.FormAction.CatalogDelete); 
                        });
                        $(row).find('a[name=lnkPresentation]').on('click', function () {    
                            $('#hdAction').val(hdAcctionEdit);
                            Catalog._Other.fnCatalogTabs();
                            Catalog._Other.fnSearchDisabledTabs();
                            Catalog._Other.fnRegisterDisabledTabs(); 
                            Catalog._Other.fnPresentationTabs(); 
                            const CatalogHasVariants = $(this).attr('cataloghasvariants');
                            Catalog._Other.fnCatalogHasVariants(CatalogHasVariants);
                            $('#hdCatalogHasVariants').val(CatalogHasVariants);
                            $('#txtCatalogID').val(data[0]);
                            $('input[name="CatalogNameLabel"]').val(data[2]);
                            Catalog._Search.fnCatalogVariantGrid();
                        });
                        $(row).find('a[name=lnkPrice]').on('click', function () {
                            $('#hdAction').val(hdAcctionEdit);
                            Catalog._Other.fnCatalogTabs();
                            Catalog._Other.fnSearchDisabledTabs();
                            Catalog._Other.fnRegisterDisabledTabs(); 
                            Catalog._Other.fnPriceTabs();
                            $('#txtCatalogID').val(data[0]);
                            $('input[name="CatalogNameLabel"]').val(data[2]);
                            Catalog._Search.fnCatalogPresentationComboBox();
                            Catalog._Search.fnCatalogPriceGrid();
                        });
                        $(row).find('a[name=lnkTax]').on('click', function () {
                            $('#hdAction').val(hdAcctionEdit);
                            Catalog._Other.fnCatalogTabs();
                            Catalog._Other.fnSearchDisabledTabs();
                            Catalog._Other.fnRegisterDisabledTabs(); 
                            Catalog._Other.fnTaxTabs();
                            $('#txtCatalogID').val(data[0]);
                            $('input[name="CatalogNameLabel"]').val(data[2]);
                            Catalog._Search.fnCatalogTaxGrid();
                            Catalog._Search.fnCatalogTaxExemptionGrid();
                        });
                        $(row).find('a[name=lnkConfiguration]').on('click', function () {
                            $('#hdAction').val(hdAcctionEdit);
                            Catalog._Other.fnCatalogTabs();
                            Catalog._Other.fnSearchDisabledTabs();
                            Catalog._Other.fnRegisterDisabledTabs(); 
                            Catalog._Other.fnConfigurationTabs();
                            $('#txtCatalogID').val(data[0]);
                            $('input[name="CatalogNameLabel"]').val(data[2]);
                            Catalog._Search.fnCatalogConfigurationGrid();
                        });
                    },
                    drawCallback: function (data) {
                        const response = data.json;
                    }
                });
            },
            fnCatalogGet: function (CatalogID) {
                const options = {
                    url: Uti.Url.Base + '/Product/Catalog/CatalogGet/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        Catalog._Clear.fnCatalogGet();
                        $('#txtCatalogID').val(rowData.catalogID);
                        $('#cboCatalogTypeID').val(rowData.catalogTypeID)
                        $('#txtCatalogCode').val(rowData.catalogCode.trim());
                        $('#txtCatalogName').val(rowData.catalogName.trim());
                        $('input[name="CatalogNameLabel"]').val(rowData.catalogName.trim());
                        $('#txtCatalogSlug').val(rowData.catalogSlug.trim());
                        $('#chkCatalogStateID').attr('checked', rowData.recordStateID == Uti.Variable.StateType.Active);
                        ChoicesControl.CboCategoryID.setChoiceByValue(String(rowData.categoryID));
                        ChoicesControl.CboManufacturerID.setChoiceByValue(String(rowData.manufacturerID));
                        ChoicesControl.CboBrandID.setChoiceByValue(String(rowData.brandID));
                        $('#cboSaleConditionID').val(rowData.saleConditionID);
                        ChoicesControl.CboPharmaceuticalFormID.setChoiceByValue(String(rowData.pharmaceuticalFormID));
                        ChoicesControl.CboTherapeuticActionID.setChoiceByValue((rowData.therapeuticActionIDs || []).map(id => id.toString()));
                        ChoicesControl.CboActiveIngredientID.setChoiceByValue((rowData.activeIngredientIDs || []).map(id => id.toString()));
                        $('#txtCatalogConcentration').val(rowData.catalogConcentration.trim());
                        $('#txtCatalogDescription').val(rowData.catalogDescription.trim());
                        $('#chkCatalogHasVariants').prop('checked', rowData.catalogHasVariants);
                        $('#hdCatalogImage').val(rowData.catalogImage.trim());
                        Uti.Image.Preview('imgCatalogImage', rowData.catalogUrl.trim());
                        if (rowData.catalogImage.trim() != '') $('#btnQuitar').show();
                        Catalog._Other.fnSearchDisabledTabs();
                        $('#catalog-card ul li a[href="#tab-register"]').tab('show');
                        if ($('#btnCatalogUpdate').length > 0) $('#btnCatalogUpdate').show();
                        if ($('#btnCatalogCreate').length > 0) $('#btnCatalogCreate').hide();
                    };
                });
            },
            fnPresentationComboBox: function (UnitMeasureID, async = true) {
                const options = {
                    url: Uti.Url.Base + '/Product/Presentation/PresentationList/' + UnitMeasureID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    async: async
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        $('#cboPresentationID').empty();
                        let options = '';
                        if (rowData && rowData.length > 0) {
                            options = `<option value="">${Uti.Message.Description.Select}</option>`;
                            rowData.forEach(row => {
                                options += `<option value="${row.presentationID}" presentationEquivalence="${row.presentationEquivalence}">${row.presentationName}</option>`;
                            });
                        }
                        else {
                            options = `<option value="">${Uti.Message.Description.NoRecordsFound}</option>`;
                        }
                        $('#cboPresentationID').append(options);
                    };
                });
            },
            fnCatalogPresentationComboBox: function () {
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogPresentation/CatalogPresentationList/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        $('#cboCatalogPresentationID').empty();
                        let options = '';
                        if (rowData && rowData.length > 0) {
                            options = `<option value="">${Uti.Message.Description.Select}</option>`;
                            rowData.forEach(row => {
                                options += `<optgroup label="${row.catalogVariantName}">`;
                                row.catalogPresentations.forEach(subRow => {
                                    options += `<option value="${subRow.catalogPresentationID}">${subRow.catalogPresentationName}</option>`;
                                })
                                options += `</optgroup>`;
                            });
                        }
                        else {
                            options = `<option value="">${Uti.Message.Description.NoRecordsFound}</option>`;
                        }
                        $('#cboCatalogPresentationID').append(options);
                    };
                });
            },
            fnWarehouseComboBox: function () {
                const EstablishmentID = $('#cboGlobalEstablishmentID').val() === '' ? 0 : $('#cboGlobalEstablishmentID').val();
                const options = {
                    url: Uti.Url.Base + '/Organization/Warehouse/WarehouseList/' + EstablishmentID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: false
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        $('#cboWarehouseID').empty();
                        let options = '';
                        if (rowData && rowData.length > 0) {
                            options = `<option value="">${Uti.Message.Description.Select}</option>`;
                            rowData.forEach(row => {
                                options += `<option value="${row.warehouseID}">${row.warehouseCode}-${row.warehouseName}</option>`;
                            });
                        }
                        else {
                            options = `<option value="">${Uti.Message.Description.NoRecordsFound}</option>`;
                        }
                        $('#cboWarehouseID').append(options);
                    };
                });
            },
            fnCatalogVariantComboBox: function (preload = false) {
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogVariant/CatalogVariantListActive/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        const comboBox = $('#cboCatalogVariantID');
                        comboBox.empty();
                        let options = '';
                        if (rowData && rowData.length > 0) {
                            options = `<option value="">${Uti.Message.Description.Select}</option>`;
                            rowData.forEach(row => {
                                options += `<option value="${row.value}">${row.label}</option>`;
                            });
                        }
                        else {
                            options = `<option value="">${Uti.Message.Description.NoRecordsFound}</option>`;
                        }
                        comboBox.append(options);
                    };
                });
            },
            fnCatalogVariantGrid: function (preload = false) {
               const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogVariant/CatalogVariantList/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const { data: rowData } = response;
                        $('.grid-variant').remove();
                        if (rowData && rowData.length > 0) {                          
                            const linkUpdate = Uti.Variable.Control();
                            linkUpdate.Type = Uti.Variable.ButtonType.Update;
                            const linkChange = Uti.Variable.Control();
                            linkChange.Type = Uti.Variable.ButtonType.Change;
                            const linkUnchange = Uti.Variable.Control();
                            linkUnchange.Type = Uti.Variable.ButtonType.Unchange;
                            const linkAdd = Uti.Variable.Control();
                            linkAdd.Type = Uti.Variable.ButtonType.Add;
                            let CatalogHasVariants = $('#hdCatalogHasVariants').val();
                            CatalogHasVariants = CatalogHasVariants === true || CatalogHasVariants === 'true';
                            rowData.forEach(catalogVariant => {
                                const attributeValueIDs = catalogVariant.catalogVariantValues.map(catalogVariantValue => catalogVariantValue.attributeValueID);
                                const containerVariantButtonId = `acction${catalogVariant.catalogVariantID}`;
                                const containerPresentationId = `catalog-presentation${catalogVariant.catalogVariantID}`;
                                const collapse = `collapse${catalogVariant.catalogVariantID}`;
                                const grid = `<div class="card grid-variant">
                                            <div class="card-header p-2" style="background:#f3f3f9">
                                                <div class="d-flex align-items-center">
                                                    <div class="flex-grow-1">
                                                        <h6 class="card-title mb-0">${catalogVariant.catalogVariantName} &nbsp;&nbsp;&nbsp;&nbsp;SKU: ${catalogVariant.catalogVariantSKU}</h6>
                                                    </div>
                                                    <div class="flex-shrink-0" id="${containerVariantButtonId}">
                                                        <ul class="list-inline card-toolbar-menu d-flex align-items-center mb-0">
                                                            <li class="list-inline-item">
                                                                  ${catalogVariant.catalogVariantStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkAdd) : "&nbsp;&nbsp;"}
                                                            </li>
                                                            <li class="list-inline-item">
                                                                  ${catalogVariant.catalogVariantStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUnchange) : Uti.Control.LinkHRef(linkChange)}
                                                            </li>
                                                             <li class="list-inline-item">
                                                                <a class="align-middle minimize-card link-primary" data-bs-toggle="collapse" href="#${collapse}" role="button" aria-expanded="false" aria-controls="${collapse}">
                                                                    <i class="ri-arrow-up-s-line align-middle plus fs-24 "></i>
                                                                    <i class="ri-arrow-down-s-line align-middle minus fs-24"></i>
                                                                </a>
                                                            </li>
                                                        </ul>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body pb-2 collapse show" id="${collapse}">
                                                <div class="table-responsive table-card p-1">
                                                    <table class="table align-middle" id="dtCompany">
                                                        <thead class="table-light text-muted">
                                                            <tr>
                                                                <th class="text-center" style="width:10%">ID</th>
                                                                <th class="text-center" style="width:13%">Unid.Medida </th>
                                                                <th class="text-center" style="width:18%">Presentación</th>
                                                                <th class="text-center" style="width:11%">Equivalencia</th>
                                                                <th class="text-center" style="width:11%">SKU</th>
                                                                <th class="text-center" style="width:11%">COD.QR</th>
                                                                <th class="text-center" style="width:10%">Por Defecto</th>
                                                                <th class="text-center" style="width:10%">Estado</th>
                                                                <th class="text-center" style="width:6%"colspan="2">Opciones</th>
                                                            </tr>
                                                        </thead>
                                                        <tbody id="${containerPresentationId}">
                                                        </tbody>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>`;
                                $('#div-variant').after(grid);
                                if (CatalogHasVariants === false) {
                                    $('#hdCatalogVariantID').val(catalogVariant.catalogVariantID);
                                    $('#txtCatalogVariantName').val(catalogVariant.catalogVariantName.trim()).data("attributeValueIDs", attributeValueIDs).attr('disabled', true);
                                    $('#txtCatalogVariantSKU').val(catalogVariant.catalogVariantSKU.trim()).attr('disabled', true);
                                    $('#span-catalog-variant-name').text(catalogVariant.catalogVariantName.trim());
                                };
                                const element = $('#' + containerVariantButtonId);
                                element.find('a[name=slnkAdd]').on('click', function () {
                                    $('#hdCatalogVariantID').val(catalogVariant.catalogVariantID);
                                    $('#txtCatalogVariantName').val(catalogVariant.catalogVariantName.trim()).data("attributeValueIDs", attributeValueIDs).attr('disabled',true);
                                    $('#txtCatalogVariantSKU').val(catalogVariant.catalogVariantSKU.trim()).attr('disabled',true);
                                    $('#span-catalog-variant-name').text(catalogVariant.catalogVariantName.trim());
                                    Catalog._Clear.fnCatalogPresentationGet();
                                    $('#btnAttributeSearchOpen').hide();
                                    const btnCatalogPresentationCreate = $('#btnCatalogPresentationCreate');
                                    const btnCatalogVariantCreate = $('#btnCatalogVariantCreate');
                                    if (btnCatalogPresentationCreate.length > 0) btnCatalogPresentationCreate.show();
                                    if (btnCatalogVariantCreate.length > 0) btnCatalogVariantCreate.hide();
                                }).tooltip();
                                element.find('a[name=slnkInactive]').on('click', function () {
                                    Catalog._Operation.fnCatalogVariantChangeState(catalogVariant.catalogVariantID, Uti.Variable.StateType.Inactive);
                                }).tooltip();
                                element.find('a[name=slnkActive]').on('click', function () {
                                    Catalog._Operation.fnCatalogVariantChangeState(catalogVariant.catalogVariantID, Uti.Variable.StateType.Active);
                                }).tooltip();

                                catalogVariant.catalogPresentations.forEach(catalogPresentation => {
                                    const rowId = `row${catalogPresentation.catalogPresentationID}`;
                                    const column = `<tr id='${rowId}'>
                                            <td class="text-center">${catalogPresentation.catalogPresentationID}</td>
                                            <td>${catalogPresentation.unitMeasureName}</td>
                                            <td>${catalogPresentation.presentationName}</td>
                                            <td class="text-center">${catalogPresentation.catalogPresentationEquivalence}</td>
                                            <td class="text-center">${catalogPresentation.catalogPresentationSKU}</td>
                                            <td class="text-center">${catalogPresentation.catalogPresentationBarcode}</td>
                                            <td class="text-center">
                                               <div class="form-check form-radio-success text-center">
                                                     <input type="radio" class="form-check-input" name="chkIsDefault${catalogVariant.catalogVariantID}" id="chkIsDefault${catalogPresentation.catalogPresentationID}" style="width:23px;height:23px" ${(catalogPresentation.catalogPresentationIsDefault ? "checked" : "")}>                                                    
                                                </div>
                                            </td>
                                            <td class="text-center">${Uti.Control.SpanStateType(catalogPresentation.catalogPresentationStateID)}</td>
                                            <td class="text-center" style="width:3%">${catalogPresentation.catalogPresentationStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUpdate) : "&nbsp;&nbsp;"}</td>
                                            <td class="text-center" style="width:3%">${catalogPresentation.catalogPresentationStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUnchange) : Uti.Control.LinkHRef(linkChange)}</td>
                                          </tr>`;
                                    const element = $('#' + containerPresentationId);
                                    element.append(column).fadeIn('slow');
                                    element.find('#' + rowId + ' a[name = slnkEdit]').on('click', function () {                                         
                                        $('#hdCatalogVariantID').val(catalogVariant.catalogVariantID);
                                        $('#txtCatalogVariantName').val(catalogVariant.catalogVariantName.trim()).data("attributeValueIDs", attributeValueIDs).attr('disabled', CatalogHasVariants ? false : true);
                                        $('#txtCatalogVariantSKU').val(catalogVariant.catalogVariantSKU.trim()).attr('disabled', false);
                                        $('#span-catalog-variant-name').text(catalogVariant.catalogVariantName.trim());
                                        $('#hdCatalogPresentationID').val(catalogPresentation.catalogPresentationID);
                                        ChoicesControl.CboUnitMeasureID.setChoiceByValue(String(catalogPresentation.unitMeasureID))
                                        Catalog._Search.fnPresentationComboBox(catalogPresentation.unitMeasureID, false);
                                        $('#cboPresentationID').val(catalogPresentation.presentationID);
                                        $('#txtCatalogPresentationEquivalence').val(catalogPresentation.catalogPresentationEquivalence);
                                        $('#txtCatalogPresentationSKU').val(catalogPresentation.catalogPresentationSKU);
                                        $('#txtCatalogPresentationBarcode').val(catalogPresentation.catalogPresentationBarcode);
                                        $('#chkCatalogPresentationStateID').prop('checked', catalogPresentation.catalogPresentationStateID == Uti.Variable.StateType.Active);
                                        const btnCatalogVariantCreate = $('#btnCatalogVariantCreate');
                                        const btnCatalogVariantUpdate = $('#btnCatalogVariantUpdate');
                                        const btnCatalogPresentationCreate = $('#btnCatalogPresentationCreate');                                         
                                        if (btnCatalogVariantCreate.length > 0) btnCatalogVariantCreate.hide();
                                        if (btnCatalogVariantUpdate.length > 0) btnCatalogVariantUpdate.show();
                                        if (btnCatalogPresentationCreate.length > 0) btnCatalogPresentationCreate.hide();
                                    }).tooltip();
                                    element.find('#' + rowId + ' a[name=slnkInactive]').on('click', function () {
                                        Catalog._Operation.fnCatalogPresentationChangeState(catalogPresentation.catalogPresentationID, Uti.Variable.StateType.Inactive);
                                    }).tooltip();
                                    element.find('#' + rowId + ' a[name=slnkActive]').on('click', function () {
                                        Catalog._Operation.fnCatalogPresentationChangeState(catalogPresentation.catalogPresentationID, Uti.Variable.StateType.Active);
                                    }).tooltip();
                                });
                            });
                        }
                        else {
                            $('#div-variant').after('<div class="card grid-variant text-center">'+Uti.Message.Description.NoRecordsFound+'</div>');
                        }
                    };
                });
            },
            fnCatalogPriceGrid: function (preload = false) {
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogPrice/CatalogPriceList/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const element = $('#catalog-price-list');
                        element.html('');
                        const { data: rowData } = response;
                        if (rowData && rowData.length > 0) {                            
                            const linkUpdate = Uti.Variable.Control();
                            linkUpdate.Type = Uti.Variable.ButtonType.Update;
                            const linkChange = Uti.Variable.Control();
                            linkChange.Type = Uti.Variable.ButtonType.Change;
                            const linkUnchange = Uti.Variable.Control();
                            linkUnchange.Type = Uti.Variable.ButtonType.Unchange;
                            const linkDelete = Uti.Variable.Control();
                            linkDelete.Type = Uti.Variable.ButtonType.Delete;                          
                           
                            rowData.forEach(item => {  
                                    const rowId = `row${item.catalogPriceID}`;
                                    const column = `<tr id='${rowId}'>
                                            <td class="text-center">${item.establishmentName}</td>
                                            <td class="text-center">${item.catalogPriceID}</td>
                                            <td>${item.catalogVariantName} - ${item.catalogPresentationName}</td>
                                            <td class="text-center">${item.priceTypeName}</td>
                                            <td class="text-center">${item.currencyTypeName}</td>
                                            <td class="text-end">${Uti.Format.NumericSeparator(item.catalogPriceAmount,2)}</td>
                                            <td class="text-center">${item.catalogPriceIsTaxIncluded ? 'SI':'NO'}</td>                                         
                                            <td class="text-center">${Uti.Control.SpanStateType(item.recordStateID)}</td>
                                            <td class="text-center" style="width:2%">${item.recordStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUpdate) : "&nbsp;&nbsp;"}</td>
                                            <td class="text-center" style="width:2%">${item.recordStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUnchange) : Uti.Control.LinkHRef(linkChange)}</td>
                                            <td class="text-center" style="width:2%">${Uti.Control.LinkHRef(linkDelete)}</td>
                                          </tr>`;                                   
                                    element.append(column).fadeIn('slow');
                                    element.find('#' + rowId + ' a[name = slnkEdit]').on('click', function () {
                                        $('#hdCatalogPriceID').val(item.catalogPriceID);
                                        $('#cboCatalogPresentationID').val(item.catalogPresentationID);
                                        $('#cboPriceTypeID').val(item.priceTypeID);
                                        $('#cboCurrencyTypeID').val(item.currencyTypeID);
                                        $('#txtCatalogPriceAmount').val(item.catalogPriceAmount);
                                        $('#chkCatalogPriceIsTaxIncluded').prop('checked', item.catalogPriceIsTaxIncluded);
                                        $('#chkCatalogPriceStateID').prop('checked', item.recordStateID == Uti.Variable.StateType.Active);
                                        const btnCatalogPriceCreate = $('#btnCatalogPriceCreate');
                                        const btnCatalogPriceUpdate = $('#btnCatalogPriceUpdate');                                      
                                        if (btnCatalogPriceCreate.length > 0) btnCatalogPriceCreate.hide();
                                        if (btnCatalogPriceUpdate.length > 0) btnCatalogPriceUpdate.show();                                       
                                    }).tooltip();
                                   element.find('#' + rowId + ' a[name=slnkInactive]').on('click', function () {
                                        Catalog._Operation.fnCatalogPriceChangeState(item.catalogPriceID, Uti.Variable.StateType.Inactive);
                                    }).tooltip();
                                    element.find('#' + rowId + ' a[name=slnkActive]').on('click', function () {
                                        Catalog._Operation.fnCatalogPriceChangeState(item.catalogPriceID, Uti.Variable.StateType.Active);
                                    }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkDelete]').on('click', function () {
                                    Uti.Modal.Message(Uti.Message.Type.ConfirmDelete);
                                    $('#message-modal-generic #hd-modal-id').val(item.catalogPriceID);
                                    $('#message-modal-generic #hd-modal-action').val(Uti.Variable.FormAction.CatalogPriceDelete);  
                                    }).tooltip();
                                });                            
                        }
                        else {
                            element.append(`<tr><td colspan="11" class="text-center">${Uti.Message.Description.NoRecordsFound}'</td></tr>`);
                        }
                    };
                });
            },
            fnCatalogTaxGrid: function (preload = false) {
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTax/CatalogTaxList/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const element = $('#catalog-tax-list');
                        element.html('');
                        const { data: rowData } = response;
                        if (rowData && rowData.length > 0) {
                            const linkUpdate = Uti.Variable.Control();
                            linkUpdate.Type = Uti.Variable.ButtonType.Update;
                            const linkChange = Uti.Variable.Control();
                            linkChange.Type = Uti.Variable.ButtonType.Change;
                            const linkUnchange = Uti.Variable.Control();
                            linkUnchange.Type = Uti.Variable.ButtonType.Unchange;
                            const linkDelete = Uti.Variable.Control();
                            linkDelete.Type = Uti.Variable.ButtonType.Delete;
                            const linkAdd = Uti.Variable.Control();
                            linkAdd.Type = Uti.Variable.ButtonType.Add;
                            linkAdd.Label = 'Asignar';
                            linkAdd.Icon = 'ri-share-forward-fill';  
                            rowData.forEach(item => {
                                const rowId = `row${item.catalogTaxID}`;
                                const column = `<tr id='${rowId}'>
                                            <td class="text-center">${item.catalogTaxID}</td>
                                            <td class="text-center">${item.taxName} (${Uti.Format.NumericSeparator(item.taxValor, 2)})</td>
                                            <td class="text-center">${item.calculationTypeName}</td>
                                            <td class="text-center">${item.taxAffectationTypeName}</td>                                                                         
                                            <td class="text-center">${Uti.Control.SpanStateType(item.recordStateID)}</td>
                                            <td class="text-center" style="width:2%">${item.recordStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUpdate) : "&nbsp;&nbsp;"}</td>
                                            <td class="text-center" style="width:2%">${item.recordStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUnchange) : Uti.Control.LinkHRef(linkChange)}</td>
                                            <td class="text-center" style="width:2%">${Uti.Control.LinkHRef(linkAdd)}</td>
                                          </tr>`;
                                element.append(column).fadeIn('slow');
                                element.find('#' + rowId + ' a[name = slnkEdit]').on('click', function () {
                                    $('#hdCatalogTaxID').val(item.catalogTaxID);
                                    $('#cboTaxID').val(item.taxID);    
                                    ChoicesControl.CboTaxAffectationTypeID.setChoiceByValue(String(item.taxAffectationTypeID));                                                          
                                    $('#chkCatalogTaxStateID').prop('checked', item.recordStateID == Uti.Variable.StateType.Active);
                                    const btnCatalogTaxCreate = $('#btnCatalogTaxCreate');
                                    const btnCatalogTaxUpdate = $('#btnCatalogTaxUpdate');
                                    if (btnCatalogTaxCreate.length > 0) btnCatalogTaxCreate.hide();
                                    if (btnCatalogTaxUpdate.length > 0) btnCatalogTaxUpdate.show();
                                }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkInactive]').on('click', function () {
                                    Catalog._Operation.fnCatalogTaxChangeState(item.catalogTaxID, Uti.Variable.StateType.Inactive);
                                }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkActive]').on('click', function () {
                                    Catalog._Operation.fnCatalogTaxChangeState(item.catalogTaxID, Uti.Variable.StateType.Active);
                                }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkAdd]').on('click', function () {
                                    Catalog._Operation.fnCatalogTaxExemptionCreate(item.catalogTaxID);
                                }).tooltip();
                            });
                        }
                        else {
                            element.append(`<tr><td colspan="8" class="text-center">${Uti.Message.Description.NoRecordsFound}'</td></tr>`);
                        }
                    };
                });
            },
            fnCatalogTaxExemptionGrid: function (preload = false) {
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTaxExemption/CatalogTaxExemptionList/' + CatalogID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const element = $('#catalog-tax-exemption-list');
                        element.html('');
                        const { data: rowData } = response;
                        if (rowData && rowData.length > 0) {                            
                            const linkChange = Uti.Variable.Control();
                            linkChange.Type = Uti.Variable.ButtonType.Change;
                            const linkUnchange = Uti.Variable.Control();
                            linkUnchange.Type = Uti.Variable.ButtonType.Unchange;
                            const linkDelete = Uti.Variable.Control();
                            linkDelete.Type = Uti.Variable.ButtonType.Delete;                          
                            rowData.forEach(item => {
                                const rowId = `row${item.catalogTaxExemptionID}`;
                                const column = `<tr id='${rowId}'>
                                            <td class="text-left">${item.establishmentName}</td>
                                            <td class="text-center"">${item.catalogTaxExemptionID}</td>
                                            <td class="text-center">${item.catalogTaxID}</td>                                                                                                           
                                            <td class="text-center">${Uti.Control.SpanStateType(item.recordStateID)}</td>                                           
                                            <td class="text-center" style="width:2%">${item.recordStateID === Uti.Variable.StateType.Active ? Uti.Control.LinkHRef(linkUnchange) : Uti.Control.LinkHRef(linkChange)}</td>
                                            <td class="text-center" style="width:2%">${Uti.Control.LinkHRef(linkDelete)}</td>
                                          </tr>`;
                                element.append(column).fadeIn('slow');                                
                                element.find('#' + rowId + ' a[name=slnkInactive]').on('click', function () {
                                    Catalog._Operation.fnCatalogTaxExemptionChangeState(item.catalogTaxExemptionID, Uti.Variable.StateType.Inactive);
                                }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkActive]').on('click', function () {
                                    Catalog._Operation.fnCatalogTaxExemptionChangeState(item.catalogTaxExemptionID, Uti.Variable.StateType.Active);
                                }).tooltip();
                                element.find('#' + rowId + ' a[name=slnkDelete]').on('click', function () {
                                    Uti.Modal.Message(Uti.Message.Type.ConfirmDelete);
                                    $('#message-modal-generic #hd-modal-id').val(item.catalogTaxExemptionID);
                                    $('#message-modal-generic #hd-modal-action').val(Uti.Variable.FormAction.CatalogTaxExemptionDelete);  
                                }).tooltip();
                            });
                        }
                        else {
                            element.append(`<tr><td colspan="6" class="text-center">${Uti.Message.Description.NoRecordsFound}'</td></tr>`);
                        }
                    };
                });
            },
            fnCatalogStockGrid: function (preload = false) {
                const EstablishmentID = $('#cboGlobalEstablishmentID').val() === '' ? null : $('#cboGlobalEstablishmentID').val();
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogStock/CatalogStockList/' + CatalogID+'?EstablishmentID='+EstablishmentID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const element = $('#catalog-stock-list');
                        element.html('');
                        const { data: rowData } = response;
                        if (rowData && rowData.length > 0) {
                            const linkUpdate = Uti.Variable.Control();
                            linkUpdate.Type = Uti.Variable.ButtonType.Update;                          
                            rowData.forEach(item => {
                                const rowId = `row${item.catalogStockID}`;
                                const column = `<tr id='${rowId}'>
                                            <td class="text-center">${item.catalogStockID}</td>
                                            <td class="text-center">${item.establishmentName}</td>
                                            <td class="text-center">${item.warehouseCode}-${item.warehouseName}</td>
                                            <td class="text-center">${item.catalogVariantName}</td>
                                            <td class="text-center">${Uti.Format.Numeric2(item.catalogStockMinimumQuantity)}</td>
                                            <td class="text-center">${Uti.Format.Numeric2(item.catalogStockMaximumQuantity)}</td>
                                            <td class="text-center">${Uti.Format.NumericSeparator(item.catalogStockCurrentQuantity, 2)}</td>  
                                            <td class="text-center" style="width:2%">${Uti.Control.LinkHRef(linkUpdate)}</td>
                                          </tr>`;
                                element.append(column).fadeIn('slow');
                                element.find('#' + rowId + ' a[name = slnkEdit]').on('click', function () {
                                    $('#hdCatalogStockID').val(item.catalogStockID);
                                    $('#cboWarehouseID').val(item.warehouseID);                                    
                                    $('#cboCatalogVariantID').val(item.catalogVariantID);
                                    $('#txtCatalogStockMinimumQuantity').val(item.catalogStockMinimumQuantity);
                                    $('#txtCatalogStockMaximumQuantity').val(item.catalogStockMaximumQuantity);                                    
                                    const btnCatalogStockCreate = $('#btnCatalogStockCreate');
                                    const btnCatalogStockUpdate = $('#btnCatalogStockUpdate');
                                    if (btnCatalogStockCreate.length > 0) btnCatalogStockCreate.hide();
                                    if (btnCatalogStockUpdate.length > 0) btnCatalogStockUpdate.show();
                                }).tooltip();                       
                            });
                        }
                        else {
                            element.append(`<tr><td colspan="8" class="text-center">${Uti.Message.Description.NoRecordsFound}'</td></tr>`);
                        }
                    };
                });
            },
            fnCatalogConfigurationGrid: function (preload = false) {
                const EstablishmentID = $('#cboGlobalEstablishmentID').val() === '' ? null : $('#cboGlobalEstablishmentID').val();
                const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogConfiguration/CatalogConfigurationList/' + CatalogID + '?EstablishmentID=' + EstablishmentID,
                    type: Uti.Variable.FetchAjax.Type.Get,
                    preload: preload
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Query) {
                        const element = $('#catalog-configuration-list');
                        element.html('');
                        const { data: rowData } = response;
                        if (rowData && rowData.length > 0) {
                            const linkUpdate = Uti.Variable.Control();
                            linkUpdate.Type = Uti.Variable.ButtonType.Update;
                            rowData.forEach(item => {
                                const rowId = `row${item.CatalogConfigurationID}`;
                                const column = `<tr id='${rowId}'>                                      
                                            <td class="text-center">${item.establishmentName}</td> 
                                            <td class="text-center">${item.catalogConfigurationIsStockManaged ? 'SI' : 'NO'}</td>
                                            <td class="text-center">${item.catalogConfigurationIsAffectStock ? 'SI': 'NO'}</td> 
                                            <td class="text-center" style="width:2%">${Uti.Control.LinkHRef(linkUpdate)}</td>
                                          </tr>`;
                                element.append(column).fadeIn('slow');
                                element.find('#' + rowId + ' a[name = slnkEdit]').on('click', function () {
                                    $('#hdCatalogConfigurationID').val(item.catalogConfigurationID);
                                    $('#cboGlobalEstablishmentID').val(item.establishmentID);           
                                    $('#chkCatalogConfigurationIsStockManaged').prop('checked', item.catalogConfigurationIsStockManaged);
                                    $('#chkCatalogConfigurationIsAffectStock').prop('checked', item.catalogConfigurationIsAffectStock);                    
                                    const btnCatalogConfigurationCreate = $('#btnCatalogConfigurationCreate');
                                    const btnCatalogConfigurationUpdate = $('#btnCatalogConfigurationUpdate');
                                    if (btnCatalogConfigurationCreate.length > 0) btnCatalogConfigurationCreate.hide();
                                    if (btnCatalogConfigurationUpdate.length > 0) btnCatalogConfigurationUpdate.show();
                                }).tooltip();
                            });
                        }
                        else {
                            element.append(`<tr><td colspan="4" class="text-center">${Uti.Message.Description.NoRecordsFound}'</td></tr>`);
                        }
                    };
                });
            }
        },
        _Operation: {
            fnCatalogChangeState: function (CatalogId, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/Catalog/CatalogChangeState',
                    data: {
                        CatalogID: CatalogId,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogDataTable();
                    }
                });
            },
            fnCatalogPresentationChangeState: function (CatalogPresentationID, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogPresentation/CatalogPresentationChangeState',
                    data: {
                        CatalogPresentationID: CatalogPresentationID,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogVariantGrid();
                    }
                });
            },
            fnCatalogVariantChangeState: function (CatalogVariantID, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogVariant/CatalogVariantChangeState',
                    data: {
                        CatalogVariantID: CatalogVariantID,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogVariantGrid();
                    }
                });
            },
            fnCatalogPriceChangeState: function (CatalogPriceID, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogPrice/CatalogPriceChangeState',
                    data: {
                        CatalogPriceID: CatalogPriceID,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogPriceGrid();
                    }
                });
            },
            fnCatalogPriceDelete: function (CatalogPriceID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogPrice/CatalogPriceDelete/' + CatalogPriceID,                    
                    type: Uti.Variable.FetchAjax.Type.Delete
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogPriceGrid();
                    }
                });
            },
            fnCatalogTaxChangeState: function (CatalogTaxID, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTax/CatalogTaxChangeState',
                    data: {
                        CatalogTaxID: CatalogTaxID,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogTaxGrid();
                    }
                });
            },
            fnCatalogTaxExemptionChangeState: function (CatalogTaxExemptionID, RecordStateID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTaxExemption/CatalogTaxExemptionChangeState',
                    data: {
                        CatalogTaxExemptionID: CatalogTaxExemptionID,
                        RecordStateID: RecordStateID
                    },
                    type: Uti.Variable.FetchAjax.Type.Put
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogTaxExemptionGrid();
                    }
                });
            },
            fnCatalogTaxExemptionDelete: function (CatalogTaxExemptionID) {
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTaxExemption/CatalogTaxExemptionDelete/' + CatalogTaxExemptionID,
                    type: Uti.Variable.FetchAjax.Type.Delete
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    }
                    if (response.type === Uti.Message.Type.Success) {
                        Catalog._Search.fnCatalogTaxExemptionGrid();
                    }
                });
            },
            fnCatalogCreateUpdate: function () {
                if ($('#frmCatalogCreateUpdate').valid()) {
                    const file = document.getElementById('profile-img-file-input').files[0];
                    if (file) {
                        if (!(file.type == 'image/png' || file.type == 'image/jpeg' || file.type == 'image/jpg')) {
                            Uti.Modal.Message(Uti.Message.Type.Warning, 'Solo se admite archivos con extensión: (jpg,png,jpeg)');
                            return;
                        };
                    };
                    const CatalogID = $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val();
                    const CatalogHasVariants = $('#chkCatalogHasVariants').is(':checked');
                    var formData = new FormData();
                    formData.append('CatalogID', CatalogID);
                    formData.append('CatalogTypeID', $('#cboCatalogTypeID').val());
                    formData.append('CatalogCode', $('#txtCatalogCode').val().trim());
                    formData.append('RecordStateID', $('#chkCatalogStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive);
                    formData.append('CatalogName', $('#txtCatalogName').val().trim());
                    formData.append('CatalogSlug', $('#txtCatalogSlug').val().trim());
                    formData.append('CategoryID', $('#cboCategoryID').val());
                    formData.append('ManufacturerID', $('#cboManufacturerID').val());
                    formData.append('BrandID', $('#cboBrandID').val());
                    formData.append('SaleConditionID', $('#cboSaleConditionID').val());
                    formData.append('PharmaceuticalFormID', $('#cboPharmaceuticalFormID').val());

                    const therapeuticActions = $('#cboTherapeuticActionID').val() || [];
                    therapeuticActions.forEach((id, index) => {
                        formData.append(`CatalogTherapeuticActions[${index}].TherapeuticActionID`, id );
                    });

                    const activeIngredients = $('#cboActiveIngredientID').val() || [];
                    activeIngredients.forEach((id, index) => {
                        formData.append(`CatalogActiveIngredients[${index}].ActiveIngredientID`, id);
                        formData.append(`CatalogActiveIngredients[${index}].CatalogActiveIngredientQuantity`, null);
                    });

                    formData.append('CatalogHasVariants', CatalogHasVariants);
                    formData.append('ActiveIngredientID', $('#cboActiveIngredientID').val());
                    formData.append('CatalogConcentration', $('#txtCatalogConcentration').val().trim());
                    formData.append('CatalogDescription', $('#txtCatalogDescription').val().trim());
                    formData.append('CatalogBrandType', 'NINGUNO');
                    formData.append('FormFile', file);
                    formData.append('CatalogImage', $('#hdCatalogImage').val().trim());
                    formData.append('CatalogImageBandera', $('#hdCatalogImageBandera').val().trim());

                    const options = {
                        url: Uti.Url.Base + '/Product/Catalog/' + (CatalogID == 0 ? 'CatalogCreate' : 'CatalogUpdate') + '',
                        data: formData,
                        type: CatalogID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {                       
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {                           
                            if (response.data) { 
                               $('#txtCatalogID').val(response.data.catalogID);
                            };
                            Uti.Modal.Process();
                            if ($('#hdAction').val() === hdAcctionNew) {
                                Catalog._Other.fnPresentationTabs();
                            }
                            else {
                                if (CatalogHasVariants) {
                                    $('#chkCatalogHasVariants').change();
                                    Catalog._Other.fnPresentationTabs();
                                    Catalog._Search.fnCatalogVariantGrid();
                                }
                                else {
                                    Catalog._Clear.fnCatalogGet();
                                    Catalog._Search.fnCatalogDataTable();
                                }
                            };                         
                        };
                    });
                }
            },
            fnCatalogVariantCreateUpdate: function () {
                if ($('#frmCatalogVariantCreateUpdate').valid()) {               
                    const CatalogVariantID = $('#hdCatalogVariantID').val() == '' ? 0 : $('#hdCatalogVariantID').val();   
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogVariant/' + (CatalogVariantID == 0 ? 'CatalogVariantCreate' : 'CatalogVariantUpdate') + '',
                        data: {
                            CatalogVariantID: CatalogVariantID,
                            CatalogID: $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val(),
                            CatalogVariantName: $('#txtCatalogVariantName').val().trim(),
                            CatalogVariantSKU: $('#txtCatalogVariantSKU').val().trim(),
                            RecordStateID: Uti.Variable.StateType.Active,
                            CatalogVariantValues:($('#txtCatalogVariantName').data().attributeValueIDs ?? []).map(map => ({
                                AttributeValueID: map,
                            })) , 
                            CatalogPresentations: [{
                                CatalogPresentationID: $('#hdCatalogPresentationID').val()==='' ? 0 :$('#hdCatalogPresentationID').val(),
                                PresentationID: $('#cboPresentationID').val(),
                                CatalogPresentationIsDefault: true,
                                CatalogPresentationEquivalence: $('#txtCatalogPresentationEquivalence').val(),
                                CatalogPresentationSKU: $('#txtCatalogPresentationSKU').val().trim(),
                                CatalogPresentationBarcode: $('#txtCatalogPresentationBarcode').val().trim(),
                                RecordStateID: $('#chkCatalogPresentationStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive
                            }]
                        },
                        type: CatalogVariantID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            if (response.data) {
                                $('#hdCatalogVariantID').val(response.data.catalogVariantID);
                            };
                            Uti.Modal.Process();
                            Catalog._Search.fnCatalogVariantGrid();
                            if ($('#hdAction').val() === hdAcctionNew) {
                                Catalog._Other.fnPriceTabs();
                                Catalog._Search.fnCatalogPresentationComboBox();
                            }
                            else {
                                $('#btnCatalogVariantNew').click();
                            };
                        };
                    });
                }
            },
            fnCatalogPresentationCreate: function () {
                if ($('#frmCatalogVariantCreateUpdate').valid()) {                
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogPresentation/CatalogPresentationCreate',
                        data: {
                            CatalogVariantID: $('#hdCatalogVariantID').val() == '' ? 0 : $('#hdCatalogVariantID').val(),                         
                            PresentationID: $('#cboPresentationID').val(),
                            CatalogPresentationIsDefault: false,
                            CatalogPresentationEquivalence: $('#txtCatalogPresentationEquivalence').val(),
                            CatalogPresentationSKU: $('#txtCatalogPresentationSKU').val().trim(),
                            CatalogPresentationBarcode: $('#txtCatalogPresentationBarcode').val().trim(),
                            RecordStateID: $('#chkCatalogPresentationStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive                            
                        },
                        type: Uti.Variable.FetchAjax.Type.Post
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {                             
                            Uti.Modal.Process();
                            Catalog._Search.fnCatalogVariantGrid();
                        };
                    });
                }
            },
            fnCatalogPriceCreateUpdate: function () {
                if ($('#frmCatalogPriceCreateUpdate').valid()) {
                    const EstablishmentID = $('#cboGlobalEstablishmentID').val() | 0;
                    if (EstablishmentID === 0) {
                        Uti.Message.Modal.Toastify('Debe seleccionar el establecimiento', Uti.Message.Type.Warning);
                        return;
                    };
                    const CatalogPriceID = $('#hdCatalogPriceID').val() == '' ? 0 : $('#hdCatalogPriceID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogPrice/' + (CatalogPriceID == 0 ? 'CatalogPriceCreate' : 'CatalogPriceUpdate') + '',
                        data: {
                            CatalogPriceID: CatalogPriceID ,
                            CatalogPresentationID: $('#cboCatalogPresentationID').val(),
                            EstablishmentID: EstablishmentID,
                            PriceTypeID: $('#cboPriceTypeID').val(),
                            CurrencyTypeID: $('#cboCurrencyTypeID').val(),
                            CatalogPriceAmount: $('#txtCatalogPriceAmount').val(),
                            CatalogPriceIsTaxIncluded: $('#chkCatalogPriceIsTaxIncluded').is(':checked'),
                            RecordStateID: $('#chkCatalogPriceStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive
                        },
                        type: CatalogPriceID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();                         
                            if ($('#hdAction').val() === hdAcctionNew) {
                                Catalog._Other.fnTaxTabs();
                            }
                            else {
                                Catalog._Clear.fnCatalogPriceGet();
                                Catalog._Search.fnCatalogPriceGrid();
                            };                          
                        };
                    });
                }
            },
            fnCatalogTaxCreateUpdate: function () {
                if ($('#frmCatalogTaxCreateUpdate').valid()) {                   
                    const CatalogTaxID = $('#hdCatalogTaxID').val() == '' ? 0 : $('#hdCatalogTaxID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogTax/' + (CatalogTaxID == 0 ? 'CatalogTaxCreate' : 'CatalogTaxUpdate') + '',
                        data: {
                            CatalogTaxID: CatalogTaxID,
                            CatalogID: $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val(),
                            TaxID: $('#cboTaxID').val(),
                            TaxAffectationTypeID: $('#cboTaxAffectationTypeID').val(),                          
                            RecordStateID: $('#chkCatalogTaxStateID').is(':checked') ? Uti.Variable.StateType.Active : Uti.Variable.StateType.Inactive
                        },
                        type: CatalogTaxID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();
                            if ($('#hdAction').val() === hdAcctionNew) {
                                Catalog._Other.fnConfigurationTabs();
                            }
                            else{
                               Catalog._Clear.fnCatalogTaxGet();
                               Catalog._Search.fnCatalogTaxGrid();
                            };
                        };
                    });
                }
            },
            fnCatalogTaxExemptionCreate: function (CatalogTaxID) {
                const EstablishmentID = $('#cboGlobalEstablishmentID').val() | 0;
                if (EstablishmentID === 0) {
                    Uti.Message.Modal.Toastify('Debe seleccionar el establecimiento', Uti.Message.Type.Warning);
                    return;
                };
                const options = {
                    url: Uti.Url.Base + '/Product/CatalogTaxExemption/CatalogTaxExemptionCreate',
                    data: {
                        CatalogTaxID: CatalogTaxID,
                        EstablishmentID: EstablishmentID,
                        RecordStateID: Uti.Variable.StateType.Active
                    },
                    type: Uti.Variable.FetchAjax.Type.Post
                };
                Uti.Ajax.Custom(options, function (response) {
                    Uti.Modal.Message(response.type, response.message, response.function);
                    if (response.type === Uti.Message.Type.Session) {
                        Uti.Modal.Process();
                    };
                    if (response.type === Uti.Message.Type.Success) {
                        Uti.Modal.Process();
                        Catalog._Search.fnCatalogTaxExemptionGrid();
                    };
                });
            },
            fnCatalogStockCreateUpdate: function () {    
                if ($('#frmCatalogStockCreateUpdate').valid()) {                   
                    const CatalogStockID = $('#hdCatalogStockID').val() == '' ? 0 : $('#hdCatalogStockID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogStock/' + (CatalogStockID == 0 ? 'CatalogStockCreate' : 'CatalogStockUpdate') + '',
                        data: {
                            CatalogStockID: CatalogStockID,
                            WarehouseID: $('#cboWarehouseID').val(),
                            CatalogVariantID: $('#cboCatalogVariantID').val(),
                            CatalogStockMinimumQuantity: $('#txtCatalogStockMinimumQuantity').val(),
                            CatalogStockMaximumQuantity: $('#txtCatalogStockMaximumQuantity').val(),
                            RecordStateID: Uti.Variable.StateType.Active
                        },                        
                        type: CatalogStockID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();
                            Catalog._Clear.fnCatalogStockGet();
                            Catalog._Search.fnCatalogStockGrid();
                        };
                    });
                }
            },
            fnCatalogConfigurationCreateUpdate: function () {      
                const EstablishmentID = $('#cboGlobalEstablishmentID').val() | 0;
                if (EstablishmentID === 0) {
                    Uti.Message.Modal.Toastify('Debe seleccionar el establecimiento', Uti.Message.Type.Warning);
                    return;
                };

                const CatalogConfigurationID = $('#hdCatalogConfigurationID').val() == '' ? 0 : $('#hdCatalogConfigurationID').val();
                    const options = {
                        url: Uti.Url.Base + '/Product/CatalogConfiguration/' + (CatalogConfigurationID == 0 ? 'CatalogConfigurationCreate' : 'CatalogConfigurationUpdate') + '',
                        data: {
                            CatalogConfigurationID: CatalogConfigurationID,
                            EstablishmentID: EstablishmentID,
                            CatalogID: $('#txtCatalogID').val() == 'GENERADO' ? 0 : $('#txtCatalogID').val(),
                            CatalogConfigurationIsStockManaged: $('#chkCatalogConfigurationIsStockManaged').is(':checked'),
                            CatalogConfigurationIsAffectStock: $('#chkCatalogConfigurationIsAffectStock').is(':checked'),
                            RecordStateID: Uti.Variable.StateType.Active
                        },
                        type: CatalogConfigurationID == 0 ? Uti.Variable.FetchAjax.Type.Post : Uti.Variable.FetchAjax.Type.Put
                    };
                    Uti.Ajax.Custom(options, function (response) {
                        Uti.Modal.Message(response.type, response.message, response.function);
                        if (response.type === Uti.Message.Type.Session) {
                            Uti.Modal.Process();
                        };
                        if (response.type === Uti.Message.Type.Success) {
                            Uti.Modal.Process();
                            Catalog._Clear.fnCatalogConfigurationGet();
                            Catalog._Search.fnCatalogConfigurationGrid();
                        };
                    });                
            }
        }
    }
    Catalog._Init();
});