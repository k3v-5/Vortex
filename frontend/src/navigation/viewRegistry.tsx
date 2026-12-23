import React from 'react';
import { renderBillingView } from './billingViews';
import { renderCommercialView } from './commercialViews';
import { renderExecutiveView } from './executiveViews';
import { renderFleetViewPart1 } from './fleetViewsPart1';
import { renderFleetViewPart2 } from './fleetViewsPart2';
import { renderFuelView } from './fuelViews';
import { renderMasterViewPart1 } from './masterViewsPart1';
import { renderMasterViewPart2 } from './masterViewsPart2';
import { renderPayrollView } from './payrollViews';
import { renderTreasuryView } from './treasuryViews';
import { renderWorkshopView } from './workshopViews';
import { renderCanonicalFallbackView } from './canonicalFallbackView';

function renderDomainViews(
  key: string,
  companyId: number,
  setCurrentView: (view: string) => void
): React.ReactNode | null {
  return (
    renderExecutiveView(key, companyId, setCurrentView) ??
    renderFleetViewPart1(key, companyId, setCurrentView) ??
    renderFleetViewPart2(key, companyId, setCurrentView) ??
    renderWorkshopView(key, companyId, setCurrentView) ??
    renderBillingView(key, companyId, setCurrentView) ??
    renderFuelView(key, companyId, setCurrentView) ??
    renderPayrollView(key, companyId, setCurrentView) ??
    renderTreasuryView(key, companyId, setCurrentView) ??
    renderCommercialView(key, companyId, setCurrentView) ??
    renderMasterViewPart1(key, companyId, setCurrentView) ??
    renderMasterViewPart2(key, companyId, setCurrentView)
  );
}

export function renderRegisteredView(
  currentView: string,
  companyId: number,
  setCurrentView: (view: string) => void,
  screenResolution: any,
  tokens: any
): React.ReactNode {
  // Collect all possible candidate keys for this screen (slugs, canonical names, route slugs, aliases)
  const candidates: string[] = [];
  if (currentView) candidates.push(currentView);
  if (screenResolution?.key && !candidates.includes(screenResolution.key)) {
    candidates.push(screenResolution.key);
  }
  if (screenResolution?.standardName && !candidates.includes(screenResolution.standardName)) {
    candidates.push(screenResolution.standardName);
  }
  if (currentView?.includes('/')) {
    const slug = currentView.replace(/^\//, '').split('/').pop();
    if (slug && !candidates.includes(slug)) {
      candidates.push(slug);
    }
  }
  if (Array.isArray(screenResolution?.aliases)) {
    for (const alias of screenResolution.aliases) {
      if (alias && !candidates.includes(alias)) {
        candidates.push(alias);
      }
    }
  }

  // Try matching against dedicated domain views with each candidate key
  for (const key of candidates) {
    const rendered = renderDomainViews(key, companyId, setCurrentView);
    if (rendered) {
      return rendered;
    }
  }

  return renderCanonicalFallbackView(currentView, companyId, setCurrentView, screenResolution, tokens);
}
