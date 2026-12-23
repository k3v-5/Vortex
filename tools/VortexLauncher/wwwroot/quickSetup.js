(() => {
  'use strict';

  const PROFILES = [
    { id: 'quick-test', titleKey: 'qsProfQuick', descKey: 'qsProfQuickDesc', badgeKey: 'qsBadgeRec', cls: 'ok' },
    { id: 'docker-db', titleKey: 'qsProfDocker', descKey: 'qsProfDockerDesc', badgeKey: 'qsBadgeFull', cls: 'cryo' },
    { id: 'with-ollama', titleKey: 'qsProfOllama', descKey: 'qsProfOllamaDesc', badgeKey: 'qsBadgeAi', cls: '' }
  ];

  const STEPS = [
    { id: 'deps', key: 'qsStepDeps' },
    { id: 'env', key: 'qsStepEnv' },
    { id: 'restore', key: 'qsStepRestore' },
    { id: 'start', key: 'qsStepStart' }
  ];

  let selectedProfile = 'quick-test';
  let running = false;
  let autoPromptedOnce = false;

  function renderModal(ctx) {
    const { $, t } = ctx;
    const grid = $('qsProfileGrid');
    grid.replaceChildren();
    for (const p of PROFILES) {
      const btn = document.createElement('button');
      btn.type = 'button';
      btn.className = `preset ${selectedProfile === p.id ? 'selected' : ''}`;
      btn.disabled = running;
      const head = document.createElement('div');
      head.className = 'preset-head';
      const title = document.createElement('div');
      title.className = 'preset-title';
      title.textContent = t(p.titleKey);
      const badge = document.createElement('span');
      badge.className = `badge ${p.cls}`;
      badge.textContent = t(p.badgeKey);
      head.append(title, badge);
      const desc = document.createElement('div');
      desc.className = 'preset-desc';
      desc.textContent = t(p.descKey);
      btn.append(head, desc);
      btn.addEventListener('click', () => { selectedProfile = p.id; renderModal(ctx); });
      grid.appendChild(btn);
    }
  }

  function setStepProgress($, stepId, pct) {
    $('qsBar').style.width = `${pct}%`;
    $('qsPct').textContent = `${pct}%`;
    const order = ['deps', 'env', 'restore', 'start', 'done'];
    const curIdx = order.indexOf(stepId);
    for (let i = 0; i < STEPS.length; i++) {
      const el = $(`qs-step-${STEPS[i].id}`);
      if (!el) continue;
      el.classList.toggle('done', curIdx > i || stepId === 'done');
      el.classList.toggle('active', curIdx === i && stepId !== 'done');
    }
  }

  function open(ctx) {
    renderModal(ctx);
    $('qsError').classList.add('hidden');
    $('qsModal').classList.remove('hidden');
  }

  function close($) {
    if (running) return;
    $('qsModal').classList.add('hidden');
  }

  function maybeAutoOpen(snap, ctx) {
    if (autoPromptedOnce || !snap || !snap.repoValid) return;
    if (snap.settings && snap.settings.onboardingDismissed) return;
    const reqMissing = snap.tools.some((x) => x.required && !x.installed);
    if (reqMissing || !snap.envExists) {
      autoPromptedOnce = true;
      open(ctx);
    }
  }

  function bind({ getCtx, call, renderSnapshot, showToast, addLog }) {
    const $ = (id) => document.getElementById(id);

    $('btnOpenQuickSetup').addEventListener('click', () => open(getCtx()));
    $('btnQsClose').addEventListener('click', async () => {
      if ($('chkQsDontShow').checked) {
        await call('saveSettings', { onboardingDismissed: true });
      }
      close($);
    });
    $('btnQsSkip').addEventListener('click', async () => {
      if ($('chkQsDontShow').checked) {
        await call('saveSettings', { onboardingDismissed: true });
      }
      close($);
    });
    $('btnQsRun').addEventListener('click', async () => {
      if (running) return;
      running = true;
      $('btnQsRun').disabled = true;
      $('btnQsSkip').disabled = true;
      $('btnQsClose').disabled = true;
      $('qsError').classList.add('hidden');
      $('qsProgressWrap').classList.remove('hidden');
      setStepProgress($, 'deps', 6);
      renderModal(getCtx());

      try {
        const res = await call('quickSetup', {
          profile: selectedProfile,
          seedPassword: $('txtSeedPw').value.trim(),
          autoOpenBrowser: $('chkAutoOpen').checked
        });
        setStepProgress($, 'done', 100);
        renderSnapshot(res.snapshot);
        showToast(res.message);
        setTimeout(() => { running = false; $('btnQsRun').disabled = false; $('btnQsSkip').disabled = false; $('btnQsClose').disabled = false; close($); }, 900);
      } catch (e) {
        running = false;
        $('btnQsRun').disabled = false;
        $('btnQsSkip').disabled = false;
        $('btnQsClose').disabled = false;
        $('qsError').textContent = e.message;
        $('qsError').classList.remove('hidden');
        addLog('err', `[QuickSetup] ${e.message}`);
        showToast(e.message, true);
        renderModal(getCtx());
      }
    });
  }

  window.VORTEX_QUICK_SETUP = {
    open,
    maybeAutoOpen,
    bind,
    onStepEvent(payload) {
      const $ = (id) => document.getElementById(id);
      if (payload && payload.step) setStepProgress($, payload.step, payload.pct || 0);
    },
    refreshTranslations(ctx) {
      if (!$('qsModal').classList.contains('hidden')) renderModal(ctx);
      function $(id) { return document.getElementById(id); }
    }
  };
})();
