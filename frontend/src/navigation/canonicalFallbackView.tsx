import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { DynamicBrowserGrid } from '../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../components/modular/LookupPicker';
import { VortexBlockShell } from '../components/vortex';
import { lazyNamedView } from './lazyView';

const DashboardView = lazyNamedView(() => import('../views/DashboardView'), 'DashboardView');

export function renderCanonicalFallbackView(
  currentView: string,
  companyId: number,
  setCurrentView: (view: string) => void,
  screenResolution: any,
  tokens: any
): React.ReactNode {
  if (screenResolution) {
    if (screenResolution.component) {
      const ResolvedComponent = screenResolution.component;
      return (
        <PermissionGuard screenKey={screenResolution.standardName}>
          <ResolvedComponent {...screenResolution.props} companyId={companyId} />
        </PermissionGuard>
      );
    }
    if (screenResolution.type === 'Browser' || screenResolution.type === 'Report') {
      return (
        <PermissionGuard screenKey={screenResolution.standardName}>
          <DynamicBrowserGrid
            browserKey={screenResolution.key || currentView}
            companyId={companyId}
          />
        </PermissionGuard>
      );
    }
    if (screenResolution.type === 'Lookup') {
      return (
        <PermissionGuard screenKey={screenResolution.standardName}>
          <VortexBlockShell
            blockId={`blk-${screenResolution.key}`}
            code="LOOKUP"
            title={screenResolution.standardName}
            subtitle={`Selector operativo para registros de ${screenResolution.domain}.`}
            businessRulesKey={screenResolution.domain}
            showBusinessRules={true}
          >
            <div
              className="p-6 rounded-[6px] border max-w-2xl mx-auto my-6"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
            >
              <LookupPicker
                lookupKey={screenResolution.key || currentView}
                companyId={companyId}
                onSelect={() => {}}
              />
            </div>
          </VortexBlockShell>
        </PermissionGuard>
      );
    }
    if (screenResolution.type === 'Management' || screenResolution.type === 'Process') {
      return (
        <PermissionGuard screenKey={screenResolution.standardName}>
          <DynamicBrowserGrid
            browserKey={screenResolution.key || currentView}
            companyId={companyId}
          />
        </PermissionGuard>
      );
    }
  }
  return (
    <PermissionGuard screenKey="Executive.ExecutiveBiDashboard">
      <DashboardView onNavigate={setCurrentView} companyId={companyId} />
    </PermissionGuard>
  );
}
