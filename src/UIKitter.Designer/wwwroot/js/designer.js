// UIKitter Designer – palette, region canvas, property panel, render/generate/export.
(() => {
    'use strict';

    const STORAGE_KEY = 'uikitter.designer.design';
    const $ = id => document.getElementById(id);

    let catalog = { regions: [], components: [] };
    const byKey = new Map();
    let design = null;
    let selectedId = null;
    let dragging = null;     // { kind: 'new', key } | { kind: 'move', id }
    let dropTarget = null;   // { region, index }

    // ---------- model helpers ----------

    const newId = () => 'n' + Math.random().toString(36).slice(2, 10);

    function emptyDesign() {
        const regions = {};
        catalog.regions.forEach(r => regions[r] = []);
        return { name: 'Demo', title: 'Demo page', regions };
    }

    function normalize(d) {
        if (!d || typeof d !== 'object') return null;
        const result = emptyDesign();
        result.name = typeof d.name === 'string' ? d.name : result.name;
        result.title = typeof d.title === 'string' ? d.title : result.title;
        for (const r of catalog.regions) {
            const nodes = Array.isArray(d.regions?.[r]) ? d.regions[r] : [];
            result.regions[r] = nodes
                .filter(n => n && byKey.has(n.componentKey))
                .map(n => ({ id: n.id || newId(), componentKey: n.componentKey, values: { ...(n.values || {}) } }));
        }
        return result;
    }

    function createNode(key) {
        const values = {};
        for (const p of byKey.get(key).parameters) {
            if (p.default != null) values[p.propertyName] = p.default;
        }
        return { id: newId(), componentKey: key, values };
    }

    function findNode(id) {
        for (const region of catalog.regions) {
            const index = design.regions[region].findIndex(n => n.id === id);
            if (index >= 0) return { region, index, node: design.regions[region][index] };
        }
        return null;
    }

    function removeNode(id) {
        const found = findNode(id);
        if (!found) return;
        design.regions[found.region].splice(found.index, 1);
        if (selectedId === id) selectedId = null;
        changed();
    }

    function fileName() {
        return (design.name || '').replace(/[^A-Za-z0-9_-]/g, '') || 'Page';
    }

    function summary(node) {
        const component = byKey.get(node.componentKey);
        const textParam = component.parameters.find(p =>
            (p.editor === 'Text' || p.editor === 'TextArea') && node.values[p.propertyName]);
        const text = textParam ? String(node.values[textParam.propertyName]).replace(/\s+/g, ' ') : '';
        return text.length > 48 ? text.slice(0, 47) + '…' : text;
    }

    // ---------- persistence (per-browser convenience only) ----------

    function save() {
        try { localStorage.setItem(STORAGE_KEY, JSON.stringify(design)); } catch { /* storage unavailable */ }
    }

    function loadSaved() {
        try {
            const raw = localStorage.getItem(STORAGE_KEY);
            return raw ? JSON.parse(raw) : null;
        } catch { return null; }
    }

    function changed() {
        save();
        renderCanvas();
        renderProps();
    }

    // ---------- palette ----------

    function renderPalette() {
        const palette = $('palette');
        palette.innerHTML = '';
        const categories = [...new Set(catalog.components.map(c => c.category))];

        for (const category of categories) {
            const heading = document.createElement('div');
            heading.className = 'd-category';
            heading.textContent = category;
            palette.appendChild(heading);

            for (const c of catalog.components.filter(x => x.category === category)) {
                const item = document.createElement('button');
                item.type = 'button';
                item.className = 'd-palette-item';
                item.draggable = true;
                item.title = c.description || '';
                item.innerHTML = `<span></span><small></small>`;
                item.querySelector('span').textContent = c.displayName;
                item.querySelector('small').textContent = `<${c.tagName}>`;

                item.addEventListener('dragstart', e => {
                    dragging = { kind: 'new', key: c.key };
                    e.dataTransfer.effectAllowed = 'copy';
                    e.dataTransfer.setData('text/plain', c.key);
                });
                item.addEventListener('dragend', endDrag);
                item.addEventListener('click', () => {
                    const node = createNode(c.key);
                    design.regions.Main.push(node);
                    selectedId = node.id;
                    changed();
                });
                palette.appendChild(item);
            }
        }
    }

    // ---------- canvas ----------

    function renderCanvas() {
        const canvas = $('canvas');
        canvas.innerHTML = '';

        for (const region of catalog.regions) {
            const zone = document.createElement('section');
            zone.className = `d-region d-region--${region}`;
            zone.style.gridArea = region;
            zone.dataset.region = region;

            const label = document.createElement('div');
            label.className = 'd-region__label';
            label.textContent = region;
            zone.appendChild(label);

            const list = document.createElement('div');
            list.className = 'd-region__list';
            design.regions[region].forEach(node => list.appendChild(nodeElement(node)));
            zone.appendChild(list);

            zone.addEventListener('dragover', e => onDragOver(e, zone, list));
            zone.addEventListener('dragleave', e => {
                if (!zone.contains(e.relatedTarget)) clearDropUi();
            });
            zone.addEventListener('drop', e => onDrop(e));

            canvas.appendChild(zone);
        }
    }

    function nodeElement(node) {
        const component = byKey.get(node.componentKey);
        const el = document.createElement('div');
        el.className = 'd-node' + (node.id === selectedId ? ' is-selected' : '');
        el.draggable = true;
        el.dataset.id = node.id;
        el.tabIndex = 0;
        el.innerHTML = `<span class="d-node__tag"></span><span class="d-node__summary"></span>
                        <button type="button" class="d-node__remove" title="Remove" aria-label="Remove">×</button>`;
        el.querySelector('.d-node__tag').textContent = component.displayName;
        el.querySelector('.d-node__summary').textContent = summary(node);

        el.addEventListener('click', e => {
            if (e.target.closest('.d-node__remove')) return;
            selectedId = node.id;
            renderCanvas();
            renderProps();
        });
        el.querySelector('.d-node__remove').addEventListener('click', () => removeNode(node.id));
        el.addEventListener('dragstart', e => {
            dragging = { kind: 'move', id: node.id };
            e.dataTransfer.effectAllowed = 'move';
            e.dataTransfer.setData('text/plain', node.id);
            requestAnimationFrame(() => el.classList.add('is-dragging'));
        });
        el.addEventListener('dragend', endDrag);
        return el;
    }

    function onDragOver(e, zone, list) {
        if (!dragging) return;
        e.preventDefault();
        e.dataTransfer.dropEffect = dragging.kind === 'new' ? 'copy' : 'move';

        const horizontal = zone.dataset.region === 'Header';
        const nodes = [...list.querySelectorAll('.d-node')];
        let index = nodes.length;
        for (let i = 0; i < nodes.length; i++) {
            const box = nodes[i].getBoundingClientRect();
            const mid = horizontal ? box.left + box.width / 2 : box.top + box.height / 2;
            if ((horizontal ? e.clientX : e.clientY) < mid) { index = i; break; }
        }

        if (dropTarget?.region === zone.dataset.region && dropTarget.index === index) return;
        clearDropUi();
        dropTarget = { region: zone.dataset.region, index };
        zone.classList.add('is-over');
        const marker = document.createElement('div');
        marker.className = 'd-drop-marker';
        list.insertBefore(marker, nodes[index] || null);
    }

    function onDrop(e) {
        if (!dragging || !dropTarget) return;
        e.preventDefault();
        const { region } = dropTarget;
        let { index } = dropTarget;

        let node;
        if (dragging.kind === 'new') {
            node = createNode(dragging.key);
        } else {
            const found = findNode(dragging.id);
            if (!found) return endDrag();
            design.regions[found.region].splice(found.index, 1);
            if (found.region === region && found.index < index) index--;
            node = found.node;
        }
        design.regions[region].splice(index, 0, node);
        selectedId = node.id;
        endDrag();
        changed();
    }

    function clearDropUi() {
        document.querySelectorAll('.d-drop-marker').forEach(m => m.remove());
        document.querySelectorAll('.d-region.is-over').forEach(z => z.classList.remove('is-over'));
        dropTarget = null;
    }

    function endDrag() {
        dragging = null;
        clearDropUi();
        document.querySelectorAll('.d-node.is-dragging').forEach(n => n.classList.remove('is-dragging'));
    }

    // ---------- property panel ----------

    function renderProps() {
        const panel = $('props');
        panel.innerHTML = '';
        const found = selectedId && findNode(selectedId);
        if (!found) {
            panel.innerHTML = '<p class="d-hint">Select a component on the canvas.</p>';
            return;
        }

        const { node } = found;
        const component = byKey.get(node.componentKey);

        const h = document.createElement('h3');
        h.className = 'd-props__heading';
        h.textContent = component.displayName;
        const tag = document.createElement('div');
        tag.className = 'd-props__tag';
        tag.textContent = `<${component.tagName}> · in ${found.region}`;
        panel.append(h, tag);

        for (const p of component.parameters) {
            panel.appendChild(editorFor(p, node));
        }

        const remove = document.createElement('button');
        remove.type = 'button';
        remove.className = 'd-btn d-btn--danger';
        remove.textContent = 'Remove component';
        remove.addEventListener('click', () => removeNode(node.id));
        panel.appendChild(remove);
    }

    function editorFor(p, node) {
        const wrapper = document.createElement('label');
        wrapper.className = 'd-prop' + (p.editor === 'Checkbox' ? ' d-prop--check' : '');
        const caption = document.createElement('span');
        caption.textContent = p.displayName + ' ';
        const attr = document.createElement('code');
        attr.textContent = p.attributeName;
        caption.appendChild(attr);

        const current = node.values[p.propertyName] ?? '';
        let input;
        switch (p.editor) {
            case 'TextArea':
                input = document.createElement('textarea');
                input.value = current;
                break;
            case 'Number':
                input = document.createElement('input');
                input.type = 'number';
                input.value = current;
                break;
            case 'Checkbox':
                input = document.createElement('input');
                input.type = 'checkbox';
                input.checked = String(current).toLowerCase() === 'true';
                break;
            case 'Select':
                input = document.createElement('select');
                for (const option of p.options || []) {
                    const o = document.createElement('option');
                    o.value = o.textContent = option;
                    input.appendChild(o);
                }
                input.value = current || (p.options || [])[0] || '';
                break;
            default:
                input = document.createElement('input');
                input.type = 'text';
                input.value = current;
        }

        const update = () => {
            node.values[p.propertyName] = p.editor === 'Checkbox' ? String(input.checked) : input.value;
            save();
            // Refresh only the canvas so the focused editor keeps focus.
            renderCanvas();
        };
        input.addEventListener(p.editor === 'Checkbox' || p.editor === 'Select' ? 'change' : 'input', update);

        if (p.editor === 'Checkbox') wrapper.append(input, caption);
        else wrapper.append(caption, input);
        return wrapper;
    }

    // ---------- toolbar actions ----------

    function download(content, name, type) {
        const url = URL.createObjectURL(new Blob([content], { type }));
        const a = document.createElement('a');
        a.href = url;
        a.download = name;
        document.body.appendChild(a);
        a.click();
        a.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    async function generate() {
        const response = await fetch('/api/generate', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(design)
        });
        if (!response.ok) {
            alert('Generation failed: ' + response.status);
            return;
        }
        const source = await response.text();
        $('dlg-filename').textContent = fileName() + '.cshtml';
        $('dlg-code').textContent = source;
        $('dlg-source').showModal();
    }

    function wireToolbar() {
        $('page-name').addEventListener('input', e => { design.name = e.target.value; save(); });
        $('page-title').addEventListener('input', e => { design.title = e.target.value; save(); });

        $('btn-render').addEventListener('click', () => {
            $('render-design').value = JSON.stringify(design);
            $('render-form').submit();
        });

        $('btn-generate').addEventListener('click', generate);

        $('btn-copy').addEventListener('click', async () => {
            try {
                await navigator.clipboard.writeText($('dlg-code').textContent);
                $('btn-copy').textContent = 'Copied';
                setTimeout(() => $('btn-copy').textContent = 'Copy', 1200);
            } catch { alert('Clipboard not available – select the text and copy manually.'); }
        });

        $('btn-download').addEventListener('click', () =>
            download($('dlg-code').textContent, fileName() + '.cshtml', 'text/plain'));

        $('btn-export').addEventListener('click', () =>
            download(JSON.stringify(design, null, 2), fileName() + '.design.json', 'application/json'));

        $('file-import').addEventListener('change', async e => {
            const file = e.target.files[0];
            e.target.value = '';
            if (!file) return;
            try {
                const imported = normalize(JSON.parse(await file.text()));
                if (!imported) throw new Error('Not a design file');
                design = imported;
                selectedId = null;
                syncToolbar();
                changed();
            } catch (err) {
                alert('Could not import design: ' + err.message);
            }
        });

        $('btn-clear').addEventListener('click', () => {
            if (!confirm('Remove all components from the page?')) return;
            catalog.regions.forEach(r => design.regions[r] = []);
            selectedId = null;
            changed();
        });

        document.addEventListener('keydown', e => {
            if (e.key !== 'Delete' || !selectedId) return;
            if (e.target.closest('input, textarea, select')) return;
            removeNode(selectedId);
        });
    }

    function syncToolbar() {
        $('page-name').value = design.name;
        $('page-title').value = design.title;
    }

    // ---------- init ----------

    async function init() {
        const response = await fetch('/api/components');
        catalog = await response.json();
        catalog.components.forEach(c => byKey.set(c.key, c));

        design = normalize(loadSaved()) || emptyDesign();

        syncToolbar();
        wireToolbar();
        renderPalette();
        renderCanvas();
        renderProps();
    }

    init().catch(err => {
        $('canvas').textContent = 'Failed to load component catalog: ' + err.message;
    });
})();
