/* ==========================================================
   Inventory Management System — Reusable Toast Notifications
   ========================================================== */

(function (window) {
    'use strict';

    const TOAST_STORAGE_KEY = 'ims_pending_toast';
    const DEFAULT_DURATION = 3800;

    const TOAST_CONFIG = {
        success: {
            title: 'Success',
            role: 'status',
            ariaLive: 'polite',
            icon: '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/></svg>'
        },
        error: {
            title: 'Error',
            role: 'alert',
            ariaLive: 'assertive',
            icon: '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/></svg>'
        },
        warning: {
            title: 'Warning',
            role: 'alert',
            ariaLive: 'assertive',
            icon: '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3Z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12.01" y2="17"/></svg>'
        },
        info: {
            title: 'Information',
            role: 'status',
            ariaLive: 'polite',
            icon: '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="12" cy="12" r="10"/><line x1="12" y1="16" x2="12" y2="12"/><line x1="12" y1="8" x2="12.01" y2="8"/></svg>'
        }
    };

    function getToastContainer() {
        let container = document.getElementById('toastContainer');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toastContainer';
            container.className = 'erp-toast-container';
            container.setAttribute('aria-live', 'polite');
            container.setAttribute('aria-atomic', 'false');
            document.body.appendChild(container);
        }
        return container;
    }

    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text == null ? '' : String(text);
        return div.innerHTML;
    }

    function showToast(type, message, title, duration) {
        const cfg = TOAST_CONFIG[type] || TOAST_CONFIG.info;
        const container = getToastContainer();
        const toastTitle = title || cfg.title;
        const autoHideMs = typeof duration === 'number' ? duration : DEFAULT_DURATION;

        const toast = document.createElement('div');
        toast.className = 'erp-toast erp-toast-' + (TOAST_CONFIG[type] ? type : 'info');
        toast.setAttribute('role', cfg.role);
        toast.setAttribute('aria-live', cfg.ariaLive);

        toast.innerHTML =
            '<div class="erp-toast-icon">' + cfg.icon + '</div>' +
            '<div class="erp-toast-content">' +
                '<div class="erp-toast-title">' + escapeHtml(toastTitle) + '</div>' +
                '<div class="erp-toast-message">' + escapeHtml(message) + '</div>' +
            '</div>' +
            '<button type="button" class="erp-toast-close" aria-label="Close notification">&times;</button>';

        container.appendChild(toast);

        // Trigger smooth slide-in
        requestAnimationFrame(function () {
            toast.classList.add('show');
        });

        let remaining = autoHideMs;
        let timerId = null;
        let startedAt = Date.now();
        let dismissed = false;

        function dismiss() {
            if (dismissed) return;
            dismissed = true;
            if (timerId) clearTimeout(timerId);
            toast.classList.remove('show');
            toast.classList.add('hiding');
            setTimeout(function () {
                if (toast.parentNode) {
                    toast.parentNode.removeChild(toast);
                }
            }, 300);
        }

        function startTimer() {
            startedAt = Date.now();
            timerId = setTimeout(dismiss, remaining);
        }

        function pauseTimer() {
            if (timerId) {
                clearTimeout(timerId);
                timerId = null;
                remaining = Math.max(400, remaining - (Date.now() - startedAt));
            }
        }

        toast.querySelector('.erp-toast-close').addEventListener('click', dismiss);
        toast.addEventListener('mouseenter', pauseTimer);
        toast.addEventListener('mouseleave', startTimer);

        if (autoHideMs > 0) {
            startTimer();
        }
    }

    function queueToast(type, message, title) {
        try {
            sessionStorage.setItem(TOAST_STORAGE_KEY, JSON.stringify({
                type: type,
                message: message,
                title: title || ''
            }));
        } catch (e) {
            // Fallback silently if storage is unavailable
        }
    }

    function showPendingToast() {
        try {
            const raw = sessionStorage.getItem(TOAST_STORAGE_KEY);
            if (!raw) return;
            sessionStorage.removeItem(TOAST_STORAGE_KEY);
            const data = JSON.parse(raw);
            if (data && data.message) {
                showToast(data.type || 'info', data.message, data.title || undefined);
            }
        } catch (e) {
            // Ignore malformed storage entries
        }
    }

    window.showToast = showToast;
    window.showSuccessToast = function (message, title) { showToast('success', message, title); };
    window.showErrorToast = function (message, title) { showToast('error', message, title); };
    window.showWarningToast = function (message, title) { showToast('warning', message, title); };
    window.showInfoToast = function (message, title) { showToast('info', message, title); };
    window.queueToast = queueToast;

    // Reinitialize jQuery Unobtrusive Validation cleanly for dynamically loaded modal forms
    window.reparseFormValidation = function (formSelector) {
        if (!window.jQuery) return;
        const $form = $(formSelector);
        if (!$form.length) return;
        $form.removeData('validator');
        $form.removeData('unobtrusiveValidation');
        if ($.validator && $.validator.unobtrusive) {
            $.validator.unobtrusive.parse($form);
            const validator = $form.data('validator');
            if (validator && validator.settings) {
                validator.settings.ignore = ':hidden:not(.erp-native-select-hidden)';
            }
        }
    };

    // Custom Professional ERP Select Dropdown (searchable ONLY when data-erp-searchable="true")
    let activeErpMenu = null;

    function closeActiveErpMenu() {
        if (!activeErpMenu) return;
        activeErpMenu.wrapper.classList.remove('open');
        activeErpMenu.trigger.setAttribute('aria-expanded', 'false');
        activeErpMenu.menu.classList.remove('open');
        if (activeErpMenu.menu.parentNode) {
            activeErpMenu.menu.parentNode.removeChild(activeErpMenu.menu);
        }
        activeErpMenu = null;
    }

    function positionErpMenu(trigger, menu) {
        const rect = trigger.getBoundingClientRect();
        const viewportH = window.innerHeight || document.documentElement.clientHeight;
        const viewportW = window.innerWidth || document.documentElement.clientWidth;

        const minWidth = Math.max(rect.width, 120);
        const maxWidth = Math.min(Math.max(minWidth, 240), viewportW - 16);
        menu.style.minWidth = minWidth + 'px';
        menu.style.width = Math.min(Math.max(rect.width, minWidth), maxWidth) + 'px';

        // Measure after attaching
        const menuHeight = Math.min(menu.scrollHeight || 220, 290);
        const spaceBelow = viewportH - rect.bottom - 8;
        const spaceAbove = rect.top - 8;

        let top;
        if (spaceBelow >= menuHeight || spaceBelow >= spaceAbove) {
            top = rect.bottom + 4;
        } else {
            top = Math.max(8, rect.top - menuHeight - 4);
        }

        let left = rect.left;
        const actualWidth = menu.offsetWidth || minWidth;
        if (left + actualWidth > viewportW - 8) {
            left = Math.max(8, viewportW - actualWidth - 8);
        }

        menu.style.top = top + 'px';
        menu.style.left = left + 'px';
    }

    window.initErpSelect = function (selectEl) {
        if (!selectEl || selectEl.dataset.erpEnhanced === 'true') return;
        selectEl.dataset.erpEnhanced = 'true';

        const searchable = selectEl.dataset.erpSearchable === 'true';
        const variant = selectEl.dataset.erpVariant || ''; // 'compact' | 'filter' | ''
        const searchPlaceholder = selectEl.dataset.erpSearchPlaceholder || 'Search...';

        const wrapper = document.createElement('div');
        wrapper.className = 'erp-select' + (variant ? ' erp-select-' + variant : '');

        const trigger = document.createElement('button');
        trigger.type = 'button';
        trigger.className = 'erp-select-trigger';
        trigger.setAttribute('aria-haspopup', 'listbox');
        trigger.setAttribute('aria-expanded', 'false');

        const valueSpan = document.createElement('span');
        valueSpan.className = 'erp-select-value';

        const chevronSpan = document.createElement('span');
        chevronSpan.className = 'erp-select-chevron';
        chevronSpan.innerHTML = '<svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="6 9 12 15 18 9"/></svg>';

        trigger.appendChild(valueSpan);
        trigger.appendChild(chevronSpan);

        selectEl.parentNode.insertBefore(wrapper, selectEl);
        wrapper.appendChild(selectEl);
        wrapper.appendChild(trigger);
        selectEl.classList.add('erp-native-select-hidden');
        selectEl.setAttribute('tabindex', '-1');

        function syncTrigger() {
            const opt = selectEl.options[selectEl.selectedIndex];
            const text = opt ? opt.text : '';
            const isPlaceholder = !opt || opt.value === '';
            valueSpan.textContent = text;
            valueSpan.classList.toggle('is-placeholder', isPlaceholder);
        }

        function syncInvalidState() {
            const invalid = selectEl.classList.contains('input-validation-error') || selectEl.getAttribute('aria-invalid') === 'true';
            wrapper.classList.toggle('is-invalid', invalid);
        }

        syncTrigger();
        syncInvalidState();

        // Keep visual invalid state in sync with jQuery Validation class changes
        if (window.MutationObserver) {
            const observer = new MutationObserver(syncInvalidState);
            observer.observe(selectEl, { attributes: true, attributeFilter: ['class', 'aria-invalid'] });
        }

        function buildMenu() {
            const menu = document.createElement('div');
            menu.className = 'erp-select-menu';
            menu.setAttribute('role', 'listbox');

            let searchInput = null;
            if (searchable) {
                const searchWrap = document.createElement('div');
                searchWrap.className = 'erp-select-search-wrap';
                searchWrap.innerHTML =
                    '<svg class="erp-select-search-icon" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>';
                searchInput = document.createElement('input');
                searchInput.type = 'search';
                searchInput.className = 'erp-select-search';
                searchInput.placeholder = searchPlaceholder;
                searchInput.setAttribute('aria-label', searchPlaceholder);
                searchWrap.appendChild(searchInput);
                menu.appendChild(searchWrap);
            }

            const list = document.createElement('ul');
            list.className = 'erp-select-options';
            menu.appendChild(list);

            let optionNodes = [];
            let focusedIdx = -1;

            function renderOptions(filterText) {
                list.innerHTML = '';
                optionNodes = [];
                focusedIdx = -1;
                const q = (filterText || '').trim().toLowerCase();

                Array.from(selectEl.options).forEach(function (opt) {
                    if (q && opt.text.toLowerCase().indexOf(q) === -1) return;

                    const li = document.createElement('li');
                    li.className = 'erp-select-option' + (opt.value === selectEl.value ? ' is-selected' : '');
                    li.setAttribute('role', 'option');
                    li.setAttribute('aria-selected', opt.value === selectEl.value ? 'true' : 'false');
                    li.dataset.value = opt.value;

                    const label = document.createElement('span');
                    label.textContent = opt.text;

                    const check = document.createElement('span');
                    check.className = 'erp-select-check';
                    check.innerHTML = '<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><polyline points="20 6 9 17 4 12"/></svg>';

                    li.appendChild(label);
                    li.appendChild(check);

                    li.addEventListener('click', function () {
                        selectEl.value = opt.value;
                        syncTrigger();
                        closeActiveErpMenu();
                        trigger.focus();

                        if (window.jQuery) {
                            $(selectEl).trigger('change');
                            const $form = $(selectEl).closest('form');
                            if ($form.length && $form.data('validator')) {
                                $(selectEl).valid();
                            }
                        } else {
                            selectEl.dispatchEvent(new Event('change', { bubbles: true }));
                        }
                    });

                    list.appendChild(li);
                    optionNodes.push(li);
                });

                if (optionNodes.length === 0) {
                    const empty = document.createElement('li');
                    empty.className = 'erp-select-empty';
                    empty.textContent = 'No matching options';
                    list.appendChild(empty);
                }
            }

            renderOptions('');

            if (searchInput) {
                searchInput.addEventListener('input', function () {
                    renderOptions(searchInput.value);
                    positionErpMenu(trigger, menu);
                });
                searchInput.addEventListener('keydown', handleKeyNav);
            }

            function handleKeyNav(e) {
                if (e.key === 'Escape') {
                    e.preventDefault();
                    closeActiveErpMenu();
                    trigger.focus();
                } else if (e.key === 'ArrowDown') {
                    e.preventDefault();
                    if (!optionNodes.length) return;
                    focusedIdx = (focusedIdx + 1) % optionNodes.length;
                    highlightFocused();
                } else if (e.key === 'ArrowUp') {
                    e.preventDefault();
                    if (!optionNodes.length) return;
                    focusedIdx = (focusedIdx - 1 + optionNodes.length) % optionNodes.length;
                    highlightFocused();
                } else if (e.key === 'Enter' && focusedIdx >= 0 && optionNodes[focusedIdx]) {
                    e.preventDefault();
                    optionNodes[focusedIdx].click();
                }
            }

            function highlightFocused() {
                optionNodes.forEach(function (node, i) {
                    node.classList.toggle('is-focused', i === focusedIdx);
                    if (i === focusedIdx) {
                        node.scrollIntoView({ block: 'nearest' });
                    }
                });
            }

            menu.addEventListener('keydown', handleKeyNav);

            return { menu: menu, searchInput: searchInput };
        }

        function openMenu() {
            if (activeErpMenu && activeErpMenu.wrapper === wrapper) {
                closeActiveErpMenu();
                return;
            }
            closeActiveErpMenu();

            const built = buildMenu();
            // Mount inside the closest Bootstrap modal so focus-trap allows typing in the search box,
            // while staying outside .modal-content / .modal-body so it is never clipped.
            const host = selectEl.closest('.modal') || document.body;
            host.appendChild(built.menu);
            positionErpMenu(trigger, built.menu);

            requestAnimationFrame(function () {
                built.menu.classList.add('open');
                if (built.searchInput) {
                    built.searchInput.focus();
                }
            });

            wrapper.classList.add('open');
            trigger.setAttribute('aria-expanded', 'true');
            activeErpMenu = { wrapper: wrapper, trigger: trigger, menu: built.menu };
        }

        trigger.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();
            openMenu();
        });

        trigger.addEventListener('keydown', function (e) {
            if (e.key === 'Enter' || e.key === ' ' || e.key === 'ArrowDown') {
                e.preventDefault();
                openMenu();
            } else if (e.key === 'Escape') {
                closeActiveErpMenu();
            }
        });

        selectEl.addEventListener('change', syncTrigger);
    };

    window.initAllErpSelects = function (root) {
        const scope = root ? (typeof root === 'string' ? document.querySelector(root) : root) : document;
        if (!scope) return;
        scope.querySelectorAll('select[data-erp-select="true"]').forEach(function (el) {
            window.initErpSelect(el);
        });
    };

    document.addEventListener('click', function (e) {
        if (activeErpMenu && !activeErpMenu.wrapper.contains(e.target) && !activeErpMenu.menu.contains(e.target)) {
            closeActiveErpMenu();
        }
    });

    window.addEventListener('resize', function () {
        if (activeErpMenu) {
            positionErpMenu(activeErpMenu.trigger, activeErpMenu.menu);
        }
    });

    window.addEventListener('scroll', function (e) {
        if (!activeErpMenu) return;
        // Keep open while scrolling inside the dropdown menu itself
        if (activeErpMenu.menu.contains(e.target)) return;
        positionErpMenu(activeErpMenu.trigger, activeErpMenu.menu);
    }, true);

    // Enforce digits-only input on fields with .erp-digits-only
    document.addEventListener('input', function (e) {
        const target = e.target;
        if (target && target.classList && target.classList.contains('erp-digits-only')) {
            const maxLen = parseInt(target.getAttribute('maxlength') || '0', 10);
            let cleaned = target.value.replace(/\D+/g, '');
            if (maxLen > 0 && cleaned.length > maxLen) {
                cleaned = cleaned.slice(0, maxLen);
            }
            if (target.value !== cleaned) {
                target.value = cleaned;
            }
        }
    });

    // Auto-uppercase fields with .erp-uppercase (e.g. GSTIN, Codes)
    document.addEventListener('blur', function (e) {
        const target = e.target;
        if (target && target.classList && target.classList.contains('erp-uppercase')) {
            target.value = (target.value || '').trim().toUpperCase();
        }
    }, true);

    // Reusable client-side DataTable initializer (search, optional filter, sort, pagination, info)
    window.initErpTable = function (opts) {
        const $table = $(opts.table);
        const $tbody = $(opts.tbody);
        const $search = $(opts.search);
        const $pageSize = $(opts.pageSize);
        const $info = $(opts.info);
        const $pagination = $(opts.pagination);
        const $filter = opts.filter ? $(opts.filter) : null;
        const colCount = opts.colCount || $table.find('thead th').length;
        const emptyTitle = opts.emptyTitle || 'No matching records';
        const emptyText = opts.emptyText || 'Try adjusting your search or filter criteria.';

        const allRows = $tbody.find('tr').not('.erp-no-data-row').toArray();
        let filteredRows = allRows.slice();
        let currentPage = 1;
        let pageSize = parseInt($pageSize.val(), 10) || 10;
        let sortColumn = null;
        let sortDirection = 'asc';

        function updateSortIndicators() {
            $table.find('thead th.erp-sortable').each(function () {
                const th = $(this);
                const col = th.data('sort');
                th.removeClass('sort-asc sort-desc');
                const icon = th.find('.erp-sort-icon');
                if (col === sortColumn) {
                    th.addClass(sortDirection === 'asc' ? 'sort-asc' : 'sort-desc');
                    icon.text(sortDirection === 'asc' ? '↑' : '↓');
                } else {
                    icon.text('↕');
                }
            });
        }

        function renderPagination(totalPages) {
            $pagination.empty();
            if (totalPages <= 1) return;

            const prevBtn = $('<button type="button" class="erp-page-btn" aria-label="Previous page">&laquo;</button>');
            prevBtn.prop('disabled', currentPage === 1);
            prevBtn.on('click', function () {
                if (currentPage > 1) {
                    currentPage--;
                    render();
                }
            });
            $pagination.append($('<li></li>').append(prevBtn));

            for (let p = 1; p <= totalPages; p++) {
                const pageBtn = $('<button type="button" class="erp-page-btn"></button>').text(p);
                if (p === currentPage) {
                    pageBtn.addClass('active').attr('aria-current', 'page');
                }
                pageBtn.on('click', (function (pageNum) {
                    return function () {
                        currentPage = pageNum;
                        render();
                    };
                })(p));
                $pagination.append($('<li></li>').append(pageBtn));
            }

            const nextBtn = $('<button type="button" class="erp-page-btn" aria-label="Next page">&raquo;</button>');
            nextBtn.prop('disabled', currentPage === totalPages);
            nextBtn.on('click', function () {
                if (currentPage < totalPages) {
                    currentPage++;
                    render();
                }
            });
            $pagination.append($('<li></li>').append(nextBtn));
        }

        function render() {
            const total = filteredRows.length;
            if (allRows.length === 0) {
                $info.text('Showing 0 to 0 of 0 entries');
                $pagination.empty();
                return;
            }

            const totalPages = Math.max(1, Math.ceil(total / pageSize));
            if (currentPage > totalPages) currentPage = totalPages;

            $tbody.find('.erp-search-empty-row').remove();
            $(allRows).hide();

            if (total === 0) {
                $tbody.append(
                    '<tr class="erp-search-empty-row">' +
                        '<td colspan="' + colCount + '" class="erp-empty-cell">' +
                            '<div class="erp-empty-state">' +
                                '<div class="erp-empty-title">' + escapeHtml(emptyTitle) + '</div>' +
                                '<p class="erp-empty-text">' + escapeHtml(emptyText) + '</p>' +
                            '</div>' +
                        '</td>' +
                    '</tr>'
                );
                $info.text('Showing 0 to 0 of 0 entries');
                $pagination.empty();
                return;
            }

            const startIdx = (currentPage - 1) * pageSize;
            const endIdx = Math.min(startIdx + pageSize, total);

            for (let i = startIdx; i < endIdx; i++) {
                $tbody.append(filteredRows[i]);
                $(filteredRows[i]).show();
            }

            $info.text('Showing ' + (startIdx + 1) + ' to ' + endIdx + ' of ' + total + ' entries');
            renderPagination(totalPages);
        }

        function apply() {
            const query = ($search.val() || '').trim().toLowerCase();
            const filterVal = $filter && $filter.length ? String($filter.val() || '').trim().toLowerCase() : '';

            filteredRows = allRows.filter(function (row) {
                const $row = $(row);
                if (filterVal && String($row.data(opts.filterAttr || 'category') || '') !== filterVal) {
                    return false;
                }
                if (!query) return true;
                const haystack = String($row.data('search') || $row.text() || '').toLowerCase();
                return haystack.includes(query);
            });

            if (sortColumn) {
                const isNumeric = opts.numericSortCols && opts.numericSortCols.indexOf(sortColumn) !== -1;
                filteredRows.sort(function (a, b) {
                    let valA = $(a).data(sortColumn);
                    let valB = $(b).data(sortColumn);
                    if (isNumeric) {
                        valA = parseFloat(valA) || 0;
                        valB = parseFloat(valB) || 0;
                    } else {
                        valA = String(valA == null ? '' : valA).toLowerCase();
                        valB = String(valB == null ? '' : valB).toLowerCase();
                    }
                    if (valA < valB) return sortDirection === 'asc' ? -1 : 1;
                    if (valA > valB) return sortDirection === 'asc' ? 1 : -1;
                    return 0;
                });
            }

            render();
        }

        $search.on('input', function () {
            currentPage = 1;
            apply();
        });

        if ($filter && $filter.length) {
            $filter.on('change', function () {
                currentPage = 1;
                apply();
            });
        }

        $pageSize.on('change', function () {
            pageSize = parseInt($(this).val(), 10) || 10;
            currentPage = 1;
            render();
        });

        $table.find('thead th.erp-sortable').on('click keydown', function (e) {
            if (e.type === 'keydown' && e.key !== 'Enter' && e.key !== ' ') return;
            e.preventDefault();
            const col = $(this).data('sort');
            if (sortColumn === col) {
                sortDirection = sortDirection === 'asc' ? 'desc' : 'asc';
            } else {
                sortColumn = col;
                sortDirection = 'asc';
            }
            updateSortIndicators();
            apply();
        });

        render();
    };

    document.addEventListener('DOMContentLoaded', function () {
        showPendingToast();
        window.initAllErpSelects(document);
    });
})(window);
