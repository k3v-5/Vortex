(() => {
  'use strict';

  const R = window.VORTEX_RENDERERS;
  const pending = new Map();
  let reqSeq = 0;
  const state = {
    lang: 'es',
    theme: 'dark',
    snapshot: null,
    selectedPreset: 'local-pg',
    logs: [],
    logFilter: 'all',
    demoPwShown: false,
    demoUsers: []
  };

  const t = (key) => (window.VORTEX_I18N[state.lang] && window.VORTEX_I18N[state.lang][key]) || key;
  const $ = (id) => document.getElementById(id);
  const ctx = () => ({
    $, t, lang: state.lang,
    tools: state.snapshot && state.snapshot.tools,
    runtime: state.snapshot && state.snapshot.runtime,
    onFreePort: handleFreePort,
    onServiceAction: handleServiceAction,
    onCopy: copyValue,
    onSelect: (id) => { state.selectedPreset = id; renderPresets(); }
  });

  function call(action, payload = {}) {
    return new Promise((resolve, reject) => {
      const id = `r_${++reqSeq}`;
      pending.set(id, { resolve, reject });
      window.chrome.webview.postMessage(JSON.stringify({ id, action, payload }));
    });
  }

  window.chrome.webview.addEventListener('message', (ev) => {
    const msg = typeof ev.data === 'string' ? JSON.parse(ev.data) : ev.data;
    if (!msg) return;
    if (msg.type === 'response' && msg.payload) {
      const entry = pending.get(msg.payload.id);
      if (entry) {
        pending.delete(msg.payload.id);
        msg.payload.ok ? entry.resolve(msg.payload.data) : entry.reject(new Error(msg.payload.error || 'Error'));
      }
    } else if (msg.type === 'event') {
      if (msg.name === 'log') addLog(msg.payload.level, msg.payload.text, msg.payload.time);
      if (msg.name === 'quickSetupStep' && window.VORTEX_QUICK_SETUP) window.VORTEX_QUICK_SETUP.onStepEvent(msg.payload);
      if (msg.name === 'runtime' && state.snapshot) {
        state.snapshot.runtime = msg.payload;
        renderRuntime();
      }
    }
  });

  function showToast(text, isErr = false) {
    const el = $('toast');
    el.textContent = text;
    el.style.borderColor = isErr ? 'var(--crit-border)' : 'var(--accent-primary)';
    el.classList.add('show');
    clearTimeout(showToast._t);
    showToast._t = setTimeout(() => el.classList.remove('show'), 2600);
  }

  function addLog(level, text, time) {
    state.logs.push({ level: level || 'info', text: String(text || ''), time: time || new Date().toTimeString().slice(0, 8) });
    if (state.logs.length > 600) state.logs.shift();
    renderLogs();
  }

  function renderLogs() {
    const box = $('logBox');
    box.replaceChildren();
    const list = state.logFilter === 'issues' ? state.logs.filter((l) => l.level === 'warn' || l.level === 'err') : state.logs;
    for (const item of list) {
      const div = document.createElement('div');
      div.className = `log-line ${item.level}`;
      div.textContent = `[${item.time}] ${item.text}`;
      box.appendChild(div);
    }
    box.scrollTop = box.scrollHeight;
  }

  function applyTranslations() {
    document.documentElement.lang = state.lang;
    document.documentElement.setAttribute('data-theme', state.theme);
    document.querySelectorAll('[data-i18n]').forEach((el) => { el.textContent = t(el.getAttribute('data-i18n')); });
    $('txtSeedPw').placeholder = t('seedPlaceholder');
    $('btnTheme').textContent = state.theme === 'dark' ? t('themeDark') : t('themeLight');
    $('btnToggleDemoPw').textContent = state.demoPwShown ? t('btnHide') : t('btnReveal');
    document.querySelectorAll('.seg [data-lang]').forEach((b) => b.classList.toggle('active', b.getAttribute('data-lang') === state.lang));
    if (window.VORTEX_QUICK_SETUP) window.VORTEX_QUICK_SETUP.refreshTranslations(ctx());
  }

  function renderPresets() {
    R.renderPresets(state.snapshot && state.snapshot.presets, state.selectedPreset, ctx());
  }

  function renderRuntime() {
    const rt = state.snapshot && state.snapshot.runtime;
    if (!rt) return;
    const busy = Boolean(rt.busy);
    $('btnStart').disabled = busy;
    $('btnInstall').disabled = busy;
    $('btnPrepare').disabled = busy;
    $('btnRepairQuick').disabled = busy;
    const labelText = busy ? (state.lang === 'en' ? (rt.activeTaskEn || t('statusBusy')) : (rt.activeTaskEs || t('statusBusy'))) : t('btnStart');
    const btnStart = $('btnStart');
    btnStart.replaceChildren();
    if (busy) { const sp = document.createElement('span'); sp.className = 'spinner'; btnStart.appendChild(sp); }
    const lbl = document.createElement('span'); lbl.id = 'btnStartLabel'; lbl.textContent = labelText;
    btnStart.appendChild(lbl);
    $('statusText').textContent = busy ? labelText : t('statusReady');
    const parts = [];
    if (rt.activeMode) parts.push(rt.activeMode);
    if (rt.apiPid) parts.push(`API:${rt.apiPid}`);
    if (rt.frontendPid) parts.push(`UI:${rt.frontendPid}`);
    if (rt.dbPort && rt.dbPort !== 5432) parts.push(`PG:${rt.dbPort}`);
    else if (rt.localPgManaged) parts.push('PG17');
    if (rt.dockerManaged) parts.push('Docker');
    $('runtimeMeta').textContent = parts.length ? parts.join(' · ') : 'IDLE';

    const errMsg = rt.apiError || rt.frontendError || '';
    const errBanner = $('serviceErrorAlert');
    errBanner.classList.toggle('hidden', !errMsg);
    if (errMsg) $('serviceErrorText').textContent = errMsg;
    $('btnErrRetryApi').disabled = busy;
    $('btnErrFallbackMem').disabled = busy;
    $('btnRebuildApi').disabled = busy;
  }

  function renderSnapshot(snap) {
    state.snapshot = snap;
    state.lang = snap.settings.language || state.lang;
    state.theme = snap.settings.theme || state.theme;
    state.selectedPreset = snap.settings.lastPreset || state.selectedPreset;
    $('chkAutoOpen').checked = Boolean(snap.settings.autoOpenBrowser);
    $('chkPullOllama').checked = Boolean(snap.settings.pullOllamaModels);
    $('repoPathText').textContent = snap.repoRoot;
    $('txtRepoAdv').value = snap.repoRoot;
    $('appVersion').textContent = snap.appVersion;

    if (snap.git && snap.git.available) {
      $('gitPill').replaceChildren();
      const l1 = document.createElement('div'); l1.textContent = `${t('branch')}: ${snap.git.branch}`;
      const l2 = document.createElement('div'); l2.textContent = `${t('commit')}: ${snap.git.commitShort} (${snap.git.dirtyCount})`;
      $('gitPill').append(l1, l2);
      $('gitDetailAdv').textContent = `${snap.git.branch} @ ${snap.git.commitShort} · ${snap.git.lastCommitDate} · ${snap.git.lastCommitMessage}`;
    } else {
      $('gitPill').textContent = t('gitNA');
      $('gitDetailAdv').textContent = t('gitNA');
    }

    applyTranslations();
    R.renderHealth(snap.ports, ctx());
    renderPresets();
    R.renderSetup(snap, ctx());
    R.renderUsers(state.demoUsers, ctx());
    renderRuntime();
  }

  function switchView(name) {
    document.querySelectorAll('.nav-btn').forEach((b) => b.classList.toggle('active', b.getAttribute('data-view') === name));
    document.querySelectorAll('.view').forEach((v) => v.classList.toggle('active', v.id === `view-${name}`));
  }

  async function copyValue(text) {
    await call('copyText', { text });
    showToast(t('copied'));
  }

  async function handleFreePort(port) {
    if (!window.confirm(t('confirmFreePort').replace('{port}', String(port)))) return;
    try {
      const res = await call('freePort', { port });
      R.renderHealth(res.ports, ctx());
      showToast(res.message);
    } catch (e) { showToast(e.message, true); }
  }

  async function handleServiceAction(service, mode, opts = {}) {
    try {
      const action = mode === 'restart' ? 'restartService' : 'startService';
      const r = await call(action, { service, forceInMemory: Boolean(opts.forceInMemory), rebuild: Boolean(opts.rebuild) });
      renderSnapshot(r.snapshot);
      showToast(r.message);
    } catch (e) {
      showToast(e.message, true);
      addLog('err', e.message);
      await refresh();
    }
  }

  async function refresh() {
    try { renderSnapshot(await call('snapshot')); } catch (e) { showToast(e.message, true); }
  }

  document.querySelectorAll('.nav-btn').forEach((b) => b.addEventListener('click', () => switchView(b.getAttribute('data-view'))));
  $('btnGoSetup').addEventListener('click', () => switchView('setup'));
  $('btnRefresh').addEventListener('click', refresh);
  $('btnClearLog').addEventListener('click', () => { state.logs = []; renderLogs(); });
  $('btnErrRetryApi').addEventListener('click', () => handleServiceAction('api', 'restart'));
  $('btnErrFallbackMem').addEventListener('click', () => handleServiceAction('api', 'restart', { forceInMemory: true }));
  $('btnErrLogs').addEventListener('click', () => {
    state.logFilter = 'issues';
    document.querySelectorAll('#logFilter button').forEach((x) => x.classList.toggle('active', x.getAttribute('data-filter') === 'issues'));
    renderLogs(); switchView('advanced');
  });
  $('btnRebuildApi').addEventListener('click', () => handleServiceAction('api', 'restart', { rebuild: true }));
  document.querySelectorAll('#logFilter button').forEach((b) => b.addEventListener('click', () => {
    state.logFilter = b.getAttribute('data-filter');
    document.querySelectorAll('#logFilter button').forEach((x) => x.classList.toggle('active', x === b));
    renderLogs();
  }));
  document.querySelectorAll('.seg [data-lang]').forEach((b) => b.addEventListener('click', async () => {
    state.lang = b.getAttribute('data-lang');
    applyTranslations();
    if (state.snapshot) renderSnapshot(state.snapshot);
    await call('saveSettings', { language: state.lang });
  }));
  $('btnTheme').addEventListener('click', async () => {
    state.theme = state.theme === 'dark' ? 'light' : 'dark';
    applyTranslations();
    await call('saveSettings', { theme: state.theme });
  });
  $('btnBrowseTop').addEventListener('click', async () => renderSnapshot(await call('browseRepo')));
  $('btnBrowseAdv').addEventListener('click', async () => renderSnapshot(await call('browseRepo')));
  $('btnOpenFolder').addEventListener('click', () => call('openFolder'));
  $('btnOpenUi').addEventListener('click', () => call('openUrl', { url: 'http://localhost:3000' }));
  $('btnOpenApi').addEventListener('click', () => call('openUrl', { url: 'http://localhost:5175/scalar/v1' }));
  $('btnGenPw').addEventListener('click', async () => {
    const r = await call('generatePassword');
    $('txtSeedPw').value = r.password; $('txtSeedPw').type = 'text';
  });
  $('btnPrepare').addEventListener('click', async () => {
    try {
      const r = await call('prepareProject', { seedPassword: $('txtSeedPw').value.trim() });
      renderSnapshot(r.snapshot); showToast('OK');
    } catch (e) { showToast(e.message, true); addLog('err', e.message); }
  });
  $('btnRepairQuick').addEventListener('click', () => $('btnPrepare').click());
  $('btnRegenEnv').addEventListener('click', async () => {
    if (!window.confirm(t('confirmRegen'))) return;
    try {
      const r = await call('repairEnv', { forceOverwrite: true, seedPassword: $('txtSeedPw').value.trim() });
      renderSnapshot(r.snapshot); showToast('OK');
    } catch (e) { showToast(e.message, true); }
  });
  $('btnInstall').addEventListener('click', async () => {
    const keys = Array.from(document.querySelectorAll('.pkg-chk:checked')).map((c) => c.value);
    try {
      renderSnapshot(await call('installPackages', { keys, pullOllamaModels: $('chkPullOllama').checked }));
      showToast('OK');
    } catch (e) { showToast(e.message, true); addLog('err', e.message); }
  });
  $('btnStart').addEventListener('click', async () => {
    const dockerProfiles = Array.from(document.querySelectorAll('.docker-prof:checked')).map((c) => c.value);
    try {
      const r = await call('startPreset', {
        presetId: state.selectedPreset, dockerProfiles,
        seedPassword: $('txtSeedPw').value.trim(), autoOpenBrowser: $('chkAutoOpen').checked
      });
      renderSnapshot(r.snapshot); showToast(r.message);
    } catch (e) { showToast(e.message, true); addLog('err', e.message); await refresh(); }
  });
  $('btnStop').addEventListener('click', async () => {
    const r = await call('stopAll');
    renderSnapshot(r.snapshot); showToast(r.message);
  });
  $('btnToggleDemoPw').addEventListener('click', async () => {
    state.demoPwShown = !state.demoPwShown;
    if (state.demoPwShown) {
      const r = await call('revealSeedPassword');
      $('txtDemoPwDisplay').type = 'text';
      $('txtDemoPwDisplay').value = r.password || '—';
    } else {
      $('txtDemoPwDisplay').type = 'password';
      $('txtDemoPwDisplay').value = '••••••••••••';
    }
    applyTranslations();
  });
  $('btnCopyDemoPw').addEventListener('click', async () => {
    const r = await call('revealSeedPassword');
    if (r.password) await copyValue(r.password);
  });

  if (window.VORTEX_QUICK_SETUP) {
    window.VORTEX_QUICK_SETUP.bind({ getCtx: ctx, call, renderSnapshot, showToast, addLog });
  }

  (async () => {
    try {
      const [snap, users] = await Promise.all([call('snapshot'), call('getDemoUsers')]);
      state.demoUsers = users || [];
      renderSnapshot(snap);
      if (window.VORTEX_QUICK_SETUP) window.VORTEX_QUICK_SETUP.maybeAutoOpen(snap, ctx());
      addLog('ok', `Vortex ERP Launcher ${snap.appVersion} ready.`);
    } catch (e) { addLog('err', e.message); }

    setInterval(async () => {
      try {
        const tick = await call('healthTick');
        R.renderHealth(tick.ports, ctx());
        if (state.snapshot) { state.snapshot.runtime = tick.runtime; renderRuntime(); }
      } catch { /* ignore transient poll failure */ }
    }, 3000);
  })();
})();
