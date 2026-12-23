(() => {
  'use strict';

  window.VORTEX_RENDERERS = {
    renderHealth(ports, { $, t, lang, runtime, onFreePort, onServiceAction }) {
      const grid = $('healthGrid');
      grid.replaceChildren();
      const rt = runtime || {};
      for (const p of ports || []) {
        const svcKey = p.port === 5175 ? 'api' : (p.port === 3000 ? 'frontend' : (p.port >= 5432 && p.port <= 5439 ? 'db' : null));
        const hasErr = !p.inUse && ((svcKey === 'api' && rt.apiError) || (svcKey === 'frontend' && rt.frontendError));

        const card = document.createElement('div');
        card.className = 'health-tile';
        if (hasErr) card.style.borderColor = 'var(--crit-border)';

        const top = document.createElement('div');
        top.className = 'health-top';
        const portEl = document.createElement('span');
        portEl.className = 'health-port';
        portEl.textContent = `:${p.port}`;
        const badge = document.createElement('span');
        if (hasErr) {
          badge.className = 'badge crit';
          badge.textContent = t('portError');
        } else {
          badge.className = `badge ${p.inUse ? (p.isHealthy ? 'ok' : 'warn') : ''}`;
          badge.textContent = p.inUse ? (p.isHealthy ? t('portActive') : t('portBusy')) : t('portFree');
        }
        top.append(portEl, badge);

        const name = document.createElement('div');
        name.className = 'health-name';
        name.textContent = lang === 'en' ? p.labelEn : p.labelEs;

        const meta = document.createElement('div');
        meta.className = 'health-meta';
        meta.style.flexWrap = 'wrap';
        const info = document.createElement('span');
        info.textContent = p.inUse ? `${p.processName || 'PID'} (${p.pid || '?'})` : (hasErr ? t('btnViewLogs') : '—');
        if (hasErr) info.style.color = 'var(--crit-text)';
        meta.appendChild(info);

        const btns = document.createElement('div');
        btns.style.display = 'inline-flex';
        btns.style.gap = '4px';
        if (svcKey && onServiceAction) {
          const actBtn = document.createElement('button');
          actBtn.className = `btn btn-sm ${hasErr ? 'btn-primary' : ''}`;
          actBtn.disabled = Boolean(rt.busy);
          actBtn.textContent = p.inUse ? t('svcRestart') : t('svcStart');
          actBtn.addEventListener('click', () => onServiceAction(svcKey, p.inUse ? 'restart' : 'start'));
          btns.appendChild(actBtn);
        }
        if (p.inUse) {
          const freeBtn = document.createElement('button');
          freeBtn.className = 'btn btn-sm';
          freeBtn.textContent = t('freePort');
          freeBtn.addEventListener('click', () => onFreePort(p.port));
          btns.appendChild(freeBtn);
        }
        meta.appendChild(btns);
        card.append(top, name, meta);
        grid.appendChild(card);
      }
    },

    renderPresets(presets, selectedPreset, { $, t, lang, tools, onSelect }) {
      const grid = $('presetGrid');
      grid.replaceChildren();
      const hasPg = (tools || []).some((x) => x.key === 'pg17' && x.installed);
      const dockerTool = (tools || []).find((x) => x.key === 'docker');
      const hasDocker = Boolean(dockerTool && dockerTool.installed);
      const dockerRunning = Boolean(dockerTool && dockerTool.running);

      for (const pr of presets || []) {
        const btn = document.createElement('button');
        btn.className = `preset ${selectedPreset === pr.id ? 'selected' : ''}`;
        const head = document.createElement('div');
        head.className = 'preset-head';
        const title = document.createElement('div');
        title.className = 'preset-title';
        title.textContent = lang === 'en' ? pr.titleEn : pr.titleEs;
        const badge = document.createElement('span');

        let fallbackNote = '';
        if (pr.requiresDocker && !hasDocker) {
          badge.className = 'badge warn';
          badge.textContent = t('badgeAuto');
          fallbackNote = hasPg ? t('fallbackDockerToPg') : t('fallbackDockerToMem');
        } else if (pr.requiresDocker && hasDocker && !dockerRunning) {
          badge.className = 'badge cryo';
          badge.textContent = lang === 'en' ? pr.badgeEn : pr.badgeEs;
          fallbackNote = t('autoStartDocker');
        } else if (pr.requiresLocalPg && !hasPg) {
          badge.className = 'badge warn';
          badge.textContent = t('badgeAuto');
          fallbackNote = t('fallbackPgToMem');
        } else {
          badge.className = `badge ${pr.id === 'local-pg' ? 'ok' : pr.id === 'inmemory' ? 'cryo' : ''}`;
          badge.textContent = lang === 'en' ? pr.badgeEn : pr.badgeEs;
        }
        head.append(title, badge);
        const desc = document.createElement('div');
        desc.className = 'preset-desc';
        desc.textContent = lang === 'en' ? pr.descEn : pr.descEs;
        btn.append(head, desc);
        if (fallbackNote) {
          const note = document.createElement('div');
          note.className = 'preset-desc';
          note.style.color = 'var(--warn-text)';
          note.style.fontWeight = '600';
          note.textContent = fallbackNote;
          btn.appendChild(note);
        }
        btn.addEventListener('click', () => onSelect(pr.id));
        grid.appendChild(btn);
      }
    },

    renderSetup(snap, { $, t, lang }) {
      const reqTools = snap.tools.filter((x) => x.required);
      const reqOk = reqTools.filter((x) => x.installed).length;
      const missingReq = reqTools.length - reqOk;
      const pct = reqTools.length ? Math.round((reqOk / reqTools.length) * 100) : 0;

      $('readinessPct').textContent = `${pct}%`;
      $('readinessBar').style.width = `${pct}%`;
      $('readinessSub').textContent = missingReq === 0 ? t('allReady') : t('setupAlert');

      const sb = $('setupBadge');
      sb.textContent = missingReq === 0 ? 'OK' : String(missingReq);
      sb.className = `nav-dot ${missingReq === 0 ? 'ok' : ''}`;

      $('setupAlert').classList.toggle('hidden', missingReq === 0);
      $('setupAlertText').textContent = t('setupAlert');
      $('repoAlert').classList.toggle('hidden', snap.repoValid);

      const depsDone = ['dotnet8', 'nodejs', 'webview2'].every((k) => snap.tools.some((x) => x.key === k && x.installed));
      const cfgDone = snap.envExists && snap.tools.some((x) => x.key === 'node_modules' && x.installed);
      const runDone = snap.ports.some((p) => p.port === 5175 && p.inUse) && snap.ports.some((p) => p.port === 3000 && p.inUse);
      $('step1').classList.toggle('done', depsDone);
      $('step2').classList.toggle('done', cfgDone);
      $('step3').classList.toggle('done', runDone);

      const prevChecked = new Set(Array.from(document.querySelectorAll('.pkg-chk:checked')).map((i) => i.value));
      const pkgList = $('pkgList');
      pkgList.replaceChildren();
      for (const pkg of snap.packages) {
        const tool = snap.tools.find((x) => x.key === pkg.key);
        const label = document.createElement('label');
        label.className = 'pkg-item';
        const chk = document.createElement('input');
        chk.type = 'checkbox'; chk.className = 'pkg-chk'; chk.value = pkg.key;
        chk.checked = prevChecked.size > 0 ? prevChecked.has(pkg.key) : Boolean(tool && !tool.installed && pkg.required);
        const info = document.createElement('div');
        const name = document.createElement('div');
        name.className = 'pkg-name';
        name.textContent = `${lang === 'en' ? pkg.labelEn : pkg.labelEs} ${tool && tool.installed ? '✓' : ''}`;
        const note = document.createElement('div');
        note.className = 'pkg-note';
        note.textContent = lang === 'en' ? pkg.noteEn : pkg.noteEs;
        info.append(name, note);
        label.append(chk, info);
        pkgList.appendChild(label);
      }

      const tbody = $('diagBody');
      tbody.replaceChildren();
      for (const tool of snap.tools) {
        const tr = document.createElement('tr');
        const tdS = document.createElement('td');
        const b = document.createElement('span');
        b.className = `badge ${tool.installed ? 'ok' : (tool.required ? 'crit' : 'warn')}`;
        b.textContent = tool.installed ? t('badgeOk') : (tool.required ? t('badgeMiss') : t('badgeOpt'));
        tdS.appendChild(b);
        const tdN = document.createElement('td');
        tdN.textContent = lang === 'en' ? tool.nameEn : tool.nameEs;
        const tdD = document.createElement('td');
        tdD.className = 'mono';
        tdD.textContent = lang === 'en' ? tool.detailEn : tool.detailEs;
        tr.append(tdS, tdN, tdD);
        tbody.appendChild(tr);
      }
    },

    renderUsers(users, { $, t, lang, onCopy }) {
      const tbody = $('usersBody');
      tbody.replaceChildren();
      for (const u of users) {
        const tr = document.createElement('tr');
        const tdU = document.createElement('td'); tdU.className = 'mono'; tdU.textContent = u.username;
        const tdR = document.createElement('td'); tdR.textContent = lang === 'en' ? u.roleEn : u.roleEs;
        const tdS = document.createElement('td'); tdS.textContent = lang === 'en' ? u.scopeEn : u.scopeEs;
        const tdE = document.createElement('td'); tdE.className = 'mono'; tdE.textContent = u.email;
        const tdA = document.createElement('td'); tdA.style.textAlign = 'right';
        const btn = document.createElement('button');
        btn.className = 'btn btn-sm'; btn.textContent = t('btnCopy');
        btn.addEventListener('click', () => onCopy(u.username));
        tdA.appendChild(btn);
        tr.append(tdU, tdR, tdS, tdE, tdA);
        tbody.appendChild(tr);
      }
    }
  };
})();
