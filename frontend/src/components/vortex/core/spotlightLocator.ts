function normalizeText(value: string): string {
  return value
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .replace(/[^a-z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

export function cleanSpotlightTitle(rawTitle?: string): string {
  if (!rawTitle) return '';
  return rawTitle
    .replace(/^(Enfocar|Focus|Abrir|Open|Consultar|View|Campo|Field|Ir a|Go to)\s+/i, '')
    .trim();
}

export function isVisibleElement(el?: Element | null): el is HTMLElement {
  if (!el || !(el instanceof HTMLElement)) return false;
  const style = window.getComputedStyle(el);
  if (style.display === 'none' || style.visibility === 'hidden' || style.opacity === '0') {
    return false;
  }
  const rect = el.getBoundingClientRect();
  return rect.width >= 8 && rect.height >= 8;
}

function getSearchContainers(): HTMLElement[] {
  const containers: HTMLElement[] = [];
  const dialogs = Array.from(document.querySelectorAll<HTMLElement>('[role="dialog"]')).filter(isVisibleElement);
  for (let i = dialogs.length - 1; i >= 0; i--) {
    containers.push(dialogs[i]);
  }
  const main = document.querySelector<HTMLElement>('main');
  if (main && isVisibleElement(main)) containers.push(main);
  if (containers.length === 0 && document.body) containers.push(document.body);
  return containers;
}

function findInputNearLabel(labelEl: HTMLElement): HTMLElement | null {
  const forId = labelEl.getAttribute('for');
  if (forId) {
    const bound = document.getElementById(forId);
    if (isVisibleElement(bound)) return bound;
  }
  const parent = labelEl.parentElement;
  if (!parent) return null;
  const control = parent.querySelector('input, select, textarea, button[role="combobox"]');
  return isVisibleElement(control) ? control : null;
}

export function findSpotlightTarget(targetKey: string, title?: string, altTitle?: string): HTMLElement | null {
  try {
    const exact = Array.from(document.querySelectorAll(`[data-vtx-target="${CSS.escape(targetKey)}"]`)).find(
      isVisibleElement
    );
    if (exact) return exact;
  } catch {
    // fallback below
  }

  const containers = getSearchContainers();
  const titleCandidates = [cleanSpotlightTitle(title), cleanSpotlightTitle(altTitle)]
    .map((candidate) => normalizeText(candidate))
    .filter((candidate, idx, arr) => candidate.length >= 2 && arr.indexOf(candidate) === idx);
  const normTitle = titleCandidates[0] || '';

  if (targetKey.startsWith('tab.')) {
    const tabId = normalizeText(targetKey.slice(4));
    for (const root of containers) {
      const tab = Array.from(root.querySelectorAll<HTMLElement>('[role="tab"]')).find((el) => {
        if (!isVisibleElement(el)) return false;
        const tabText = normalizeText(el.innerText);
        if (titleCandidates.length > 0) {
          return titleCandidates.some((cand) => tabText.includes(cand) || cand.includes(tabText));
        }
        return tabText.includes(tabId);
      });
      if (tab) return tab;
    }
  }

  for (const candidateNorm of titleCandidates) {
    for (const root of containers) {
      const labels = Array.from(root.querySelectorAll<HTMLElement>('label'));
      for (const lbl of labels) {
        if (!isVisibleElement(lbl)) continue;
        const lblText = normalizeText(lbl.innerText);
        if (lblText && (lblText === candidateNorm || lblText.includes(candidateNorm) || candidateNorm.includes(lblText))) {
          const input = findInputNearLabel(lbl);
          if (input) return input;
        }
      }

      const controls = Array.from(root.querySelectorAll<HTMLElement>('input, select, textarea, button, [role="tab"]'));
      for (const ctrl of controls) {
        if (!isVisibleElement(ctrl)) continue;
        const candidateText = normalizeText(
          ctrl.getAttribute('aria-label') ||
            ctrl.getAttribute('placeholder') ||
            ctrl.getAttribute('data-vtx-tooltip') ||
            ctrl.getAttribute('title') ||
            (ctrl.tagName === 'BUTTON' || ctrl.getAttribute('role') === 'tab' ? ctrl.innerText : '')
        );
        if (
          candidateText &&
          (candidateText === candidateNorm ||
            candidateText.includes(candidateNorm) ||
            candidateNorm.includes(candidateText))
        ) {
          return ctrl;
        }
      }
    }
  }

  if (targetKey.endsWith('.grid')) {
    const main = document.querySelector('main');
    const tableOrPanel = main?.querySelector('table, [data-vtx-grid], [role="table"]') || main?.firstElementChild;
    if (isVisibleElement(tableOrPanel)) return tableOrPanel;
  }

  if (targetKey.endsWith('.btnCreate')) {
    const createBtn = findPrimaryCreateButton();
    if (createBtn) return createBtn;
  }

  if (targetKey.endsWith('.btnExport')) {
    const main = document.querySelector<HTMLElement>('main') || document.body;
    const exportBtn = Array.from(main.querySelectorAll<HTMLElement>('button')).find((btn) => {
      if (!isVisibleElement(btn)) return false;
      return /\b(export|exportar|csv|excel)\b/i.test(normalizeText(btn.innerText));
    });
    if (exportBtn) return exportBtn;
  }

  if (normTitle.length === 0 && targetKey.includes('.')) {
    const suffix = normalizeText(targetKey.split('.').pop() || '');
    if (suffix.length >= 3) {
      for (const root of containers) {
        const match = Array.from(root.querySelectorAll<HTMLElement>('[data-vtx-target]')).find(
          (el) => isVisibleElement(el) && normalizeText(el.getAttribute('data-vtx-target') || '').includes(suffix)
        );
        if (match) return match;
      }
    }
  }

  return null;
}

export function findPrimaryCreateButton(): HTMLElement | null {
  const main = document.querySelector<HTMLElement>('main') || document.body;
  const tagged = main.querySelector('[data-vtx-target$=".btnCreate"]');
  if (isVisibleElement(tagged)) return tagged;

  const buttons = Array.from(main.querySelectorAll<HTMLElement>('button'));
  return (
    buttons.find((btn) => {
      if (!isVisibleElement(btn)) return false;
      const txt = normalizeText(btn.innerText);
      return /^(nueva|nuevo|registrar|crear|alta|abrir orden|agregar|new|create|add|register|open order)\b/.test(txt);
    }) || null
  );
}

export function isFormFieldTarget(targetKey: string): boolean {
  if (!targetKey) return false;
  if (targetKey.startsWith('tab.') || targetKey.startsWith('button:') || targetKey.startsWith('select:')) {
    return false;
  }
  return !targetKey.endsWith('.grid') && !targetKey.endsWith('.btnCreate') && !targetKey.endsWith('.btnExport');
}

export function tryAutoOpenFormOrTab(targetKey: string, title?: string, altTitle?: string): boolean {
  const hasOpenDialog = Array.from(document.querySelectorAll('[role="dialog"]')).some(isVisibleElement);
  const candidates = [cleanSpotlightTitle(title), cleanSpotlightTitle(altTitle)]
    .map((c) => normalizeText(c))
    .filter((c) => c.length >= 2);

  if (!hasOpenDialog && candidates.length > 0) {
    const tabs = Array.from(document.querySelectorAll<HTMLElement>('main [role="tab"]'));
    const matchingTab = tabs.find(
      (tab) =>
        isVisibleElement(tab) &&
        tab.getAttribute('aria-selected') !== 'true' &&
        candidates.some((cand) => normalizeText(tab.innerText).includes(cand))
    );
    if (matchingTab) {
      matchingTab.click();
      return true;
    }
  }

  if (!hasOpenDialog && isFormFieldTarget(targetKey)) {
    const createBtn = findPrimaryCreateButton();
    if (createBtn) {
      createBtn.click();
      return true;
    }
  }

  return false;
}
