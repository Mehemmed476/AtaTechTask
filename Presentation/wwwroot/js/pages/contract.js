(function () {
    function getModalInstance() {
        return bootstrap.Modal.getOrCreateInstance(document.getElementById('contractModal'));
    }

    function openModal(url) {
        $.ajax({
            url: url,
            type: 'GET',
            success: function (data) {
                $('#contractModalContent').html(data);
                getModalInstance().show();
            },
            error: function (xhr) {
                alert(xhr.responseText || 'Yuklenmedi');
            }
        });
    }

    function loadActiveContracts() {
        $.ajax({
            url: '/Contract/GetActiveContracts',
            type: 'GET',
            success: function (data) {
                $('#activeContractsContainer').html(data);
            },
            error: function () {
                $('#activeContractsContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function loadDeletedContracts() {
        $.ajax({
            url: '/Contract/GetDeletedContracts',
            type: 'GET',
            success: function (data) {
                $('#deletedContractsContainer').html(data);
            },
            error: function () {
                $('#deletedContractsContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function handleCreate() {
        var form = $('#createContractForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Contract/Create',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActiveContracts();
                } else if (typeof res === 'string') {
                    $('#contractModalContent').html(res);
                } else {
                    alert(res.message);
                }
            },
            error: function (xhr) {
                alert(xhr.responseText || 'Create xetasi');
            }
        });
    }

    function handleUpdate() {
        var form = $('#updateContractForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Contract/Update',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActiveContracts();

                    if (!$('#deletedContractsCard').hasClass('d-none')) {
                        loadDeletedContracts();
                    }
                } else if (typeof res === 'string') {
                    $('#contractModalContent').html(res);
                } else {
                    alert(res.message);
                }
            },
            error: function (xhr) {
                alert(xhr.responseText || 'Update xetasi');
            }
        });
    }

    $(function () {
        loadActiveContracts();
    });

    $(document).on('click', '#btnOpenCreateModal', function () {
        openModal('/Contract/GetCreatePartial');
    });

    $(document).on('click', '#btnToggleDeleted', function () {
        let deletedCard = $('#deletedContractsCard');

        if (deletedCard.hasClass('d-none')) {
            loadDeletedContracts();
            deletedCard.removeClass('d-none');
            $(this).text('Hide Deleted');
        } else {
            deletedCard.addClass('d-none');
            $(this).text('Show Deleted');
        }
    });

    $(document).on('click', '#btnCreateContract', handleCreate);
    $(document).on('click', '#btnUpdateContract', handleUpdate);

    $(document).on('click', '.btn-details', function () {
        openModal('/Contract/GetDetailsPartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-edit', function () {
        openModal('/Contract/GetUpdatePartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-trash', function () {
        var id = $(this).data('id');

        if (!confirm('Move to trash?')) {
            return;
        }

        $.post('/Contract/SoftDelete', { id: id }, function (res) {
            if (res.success) {
                loadActiveContracts();

                if (!$('#deletedContractsCard').hasClass('d-none')) {
                    loadDeletedContracts();
                }
            } else {
                alert(res.message);
            }
        });
    });

    $(document).on('click', '.btn-restore', function () {
        var id = $(this).data('id');

        $.post('/Contract/Restore', { id: id }, function (res) {
            if (res.success) {
                loadActiveContracts();
                loadDeletedContracts();
            } else {
                alert(res.message);
            }
        });
    });

    $(document).on('click', '.btn-hard-delete', function () {
        var id = $(this).data('id');

        if (!confirm('Delete permanently?')) {
            return;
        }

        $.post('/Contract/Delete', { id: id }, function (res) {
            if (res.success) {
                loadDeletedContracts();
            } else {
                alert(res.message);
            }
        });
    });

    window.loadActiveContracts = loadActiveContracts;
    window.loadDeletedContracts = loadDeletedContracts;
})();
