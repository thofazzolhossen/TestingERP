(function (window) {
    'use strict';

    /**
     * Builds AG Grid action-cell HTML based on ABP client-side permission grants.
     * Host-disabled features hide related permissions from abp.auth automatically.
     */
    window.crmActionButtons = function (params, permissions) {
        if (!params || !params.data) {
            return '';
        }

        var encodedRow = encodeURIComponent(JSON.stringify(params.data));
        var id = params.data.id || params.data.Id || '';
        var name = params.data.name || params.data.Name || '';
        var html = '<div class="d-flex align-items-center h-100 gap-2">';

        if (!permissions || abp.auth.isGranted(permissions.edit)) {
            html +=
                '<button type="button" class="btn btn-sm btn-outline-primary border-0 edit-button" data-row="' +
                encodedRow +
                '" title="Edit"><i class="bi bi-pencil-square"></i></button>';
        }

        if (!permissions || abp.auth.isGranted(permissions.delete)) {
            html +=
                '<button type="button" class="btn btn-sm btn-outline-danger border-0 delete-button" data-id="' +
                id +
                '" data-name="' +
                name +
                '" title="Delete"><i class="bi bi-trash"></i></button>';
        }

        html += '</div>';
        return html;
    };

    window.crmCreateButton = function (options) {
        if (options.permission && !abp.auth.isGranted(options.permission)) {
            return null;
        }

        return {
            id: options.id || 'BtnCreateNew',
            html: options.html,
            className: options.className ||
                'form-control form-control-sm w-auto d-inline-flex align-items-center gap-1 bg-white border border-primary text-primary shadow-none',
            onClick: options.onClick
        };
    };
})(window);
