(function () {
    function getModalInstance() {
        return bootstrap.Modal.getOrCreateInstance(document.getElementById('employeeModal'));
    }

    function openModal(url) {
        $.ajax({
            url: url,
            type: 'GET',
            success: function (data) {
                $('#employeeModalContent').html(data);
                getModalInstance().show();
            },
            error: function (xhr) {
                alert(xhr.responseText || 'Yuklenmedi');
            }
        });
    }

    function loadActiveEmployees() {
        $.ajax({
            url: '/Employee/GetActiveEmployees',
            type: 'GET',
            success: function (data) {
                $('#activeEmployeesContainer').html(data);
            },
            error: function () {
                $('#activeEmployeesContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function loadDeletedEmployees() {
        $.ajax({
            url: '/Employee/GetDeletedEmployees',
            type: 'GET',
            success: function (data) {
                $('#deletedEmployeesContainer').html(data);
            },
            error: function () {
                $('#deletedEmployeesContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function handleCreate() {
        var form = $('#createEmployeeForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Employee/Create',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActiveEmployees();
                } else if (typeof res === 'string') {
                    $('#employeeModalContent').html(res);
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
        var form = $('#updateEmployeeForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Employee/Update',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActiveEmployees();

                    if (!$('#deletedEmployeesCard').hasClass('d-none')) {
                        loadDeletedEmployees();
                    }
                } else if (typeof res === 'string') {
                    $('#employeeModalContent').html(res);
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
        loadActiveEmployees();
    });

    $(document).on('click', '#btnOpenCreateModal', function () {
        openModal('/Employee/GetCreatePartial');
    });

    $(document).on('click', '#btnToggleDeleted', function () {
        let deletedCard = $('#deletedEmployeesCard');

        if (deletedCard.hasClass('d-none')) {
            loadDeletedEmployees();
            deletedCard.removeClass('d-none');
            $(this).text('Hide Deleted');
        } else {
            deletedCard.addClass('d-none');
            $(this).text('Show Deleted');
        }
    });

    $(document).on('click', '#btnCreateEmployee', handleCreate);
    $(document).on('click', '#btnUpdateEmployee', handleUpdate);

    $(document).on('click', '.btn-details', function () {
        openModal('/Employee/GetDetailsPartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-edit', function () {
        openModal('/Employee/GetUpdatePartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-trash', function () {
        var id = $(this).data('id');

        if (!confirm('Move to trash?')) {
            return;
        }

        $.post('/Employee/SoftDelete', { id: id }, function (res) {
            if (res.success) {
                loadActiveEmployees();

                if (!$('#deletedEmployeesCard').hasClass('d-none')) {
                    loadDeletedEmployees();
                }
            } else {
                alert(res.message);
            }
        });
    });

    $(document).on('click', '.btn-restore', function () {
        var id = $(this).data('id');

        $.post('/Employee/Restore', { id: id }, function (res) {
            if (res.success) {
                loadActiveEmployees();
                loadDeletedEmployees();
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

        $.post('/Employee/Delete', { id: id }, function (res) {
            if (res.success) {
                loadDeletedEmployees();
            } else {
                alert(res.message);
            }
        });
    });

    window.loadActiveEmployees = loadActiveEmployees;
    window.loadDeletedEmployees = loadDeletedEmployees;
})();
