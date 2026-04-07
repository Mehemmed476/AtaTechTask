(function () {
    function getModalInstance() {
        return bootstrap.Modal.getOrCreateInstance(document.getElementById('positionModal'));
    }

    function openModal(url) {
        $.ajax({
            url: url,
            type: 'GET',
            success: function (data) {
                $('#positionModalContent').html(data);
                getModalInstance().show();
            },
            error: function (xhr) {
                alert(xhr.responseText || 'Yuklenmedi');
            }
        });
    }

    function loadActivePositions() {
        $.ajax({
            url: '/Position/GetActivePositions',
            type: 'GET',
            success: function (data) {
                $('#activePositionsContainer').html(data);
            },
            error: function () {
                $('#activePositionsContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function loadDeletedPositions() {
        $.ajax({
            url: '/Position/GetDeletedPositions',
            type: 'GET',
            success: function (data) {
                $('#deletedPositionsContainer').html(data);
            },
            error: function () {
                $('#deletedPositionsContainer').html('<div class="text-danger">Yuklenmedi</div>');
            }
        });
    }

    function handleCreate() {
        var form = $('#createPositionForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Position/Create',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActivePositions();
                } else if (typeof res === 'string') {
                    $('#positionModalContent').html(res);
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
        var form = $('#updatePositionForm');
        $.validator.unobtrusive.parse(form);

        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: '/Position/Update',
            type: 'POST',
            data: form.serialize(),
            success: function (res) {
                if (res.success) {
                    getModalInstance().hide();
                    loadActivePositions();

                    if (!$('#deletedPositionsCard').hasClass('d-none')) {
                        loadDeletedPositions();
                    }
                } else if (typeof res === 'string') {
                    $('#positionModalContent').html(res);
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
        loadActivePositions();
    });

    $(document).on('click', '#btnOpenCreateModal', function () {
        openModal('/Position/GetCreatePartial');
    });

    $(document).on('click', '#btnToggleDeleted', function () {
        let deletedCard = $('#deletedPositionsCard');

        if (deletedCard.hasClass('d-none')) {
            loadDeletedPositions();
            deletedCard.removeClass('d-none');
            $(this).text('Hide Deleted');
        } else {
            deletedCard.addClass('d-none');
            $(this).text('Show Deleted');
        }
    });

    $(document).on('click', '#btnCreatePosition', handleCreate);
    $(document).on('click', '#btnUpdatePosition', handleUpdate);

    $(document).on('click', '.btn-details', function () {
        openModal('/Position/GetDetailsPartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-edit', function () {
        openModal('/Position/GetUpdatePartial/' + $(this).data('id'));
    });

    $(document).on('click', '.btn-trash', function () {
        var id = $(this).data('id');

        if (!confirm('Move to trash?')) {
            return;
        }

        $.post('/Position/SoftDelete', { id: id }, function (res) {
            if (res.success) {
                loadActivePositions();

                if (!$('#deletedPositionsCard').hasClass('d-none')) {
                    loadDeletedPositions();
                }
            } else {
                alert(res.message);
            }
        });
    });

    $(document).on('click', '.btn-restore', function () {
        var id = $(this).data('id');

        $.post('/Position/Restore', { id: id }, function (res) {
            if (res.success) {
                loadActivePositions();
                loadDeletedPositions();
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

        $.post('/Position/Delete', { id: id }, function (res) {
            if (res.success) {
                loadDeletedPositions();
            } else {
                alert(res.message);
            }
        });
    });

    window.loadActivePositions = loadActivePositions;
    window.loadDeletedPositions = loadDeletedPositions;
})();
