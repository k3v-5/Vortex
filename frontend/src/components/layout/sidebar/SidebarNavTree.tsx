import React from 'react';
import { LayoutDashboard, ChevronDown, ChevronRight } from 'lucide-react';
import { MenuNodeDto } from '../../../api/client';
import { useVortexTheme, useVortexI18n, VortexButton } from '../../vortex';
import { getIconComponent } from './sidebarIcons';

export interface SidebarNavTreeProps {
  isCollapsed: boolean;
  isLoading: boolean;
  filteredNodes: MenuNodeDto[];
  expandedModules: Record<string, boolean>;
  onToggleModule: (code: string) => void;
  onExpandSidebar: () => void;
  currentView: string;
  onNavigate: (view: string) => void;
  canViewDashboard?: boolean;
}

export const SidebarNavTree: React.FC<SidebarNavTreeProps> = ({
  isCollapsed,
  isLoading,
  filteredNodes,
  expandedModules,
  onToggleModule,
  onExpandSidebar,
  currentView,
  onNavigate,
  canViewDashboard = true,
}) => {
  const { tokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();

  return (
    <div className="flex-1 overflow-y-auto p-2 space-y-1.5">
      {/* Tablero Operativo: solo se muestra si el usuario tiene acceso */}
      {canViewDashboard && (
        <VortexButton
          variant={currentView === 'dashboard' ? 'primary' : 'ghost'}
          size="sm"
          align={isCollapsed ? 'center' : 'between'}
          onClick={() => onNavigate('dashboard')}
          data-vtx-tooltip={t('sidebar.operationalDashboard', 'Tablero Operativo')}
          data-vtx-tooltip-sub={
            isEnglish
              ? 'Executive summary and operational metrics'
              : 'Resumen ejecutivo y métricas operativas'
          }
          className={`w-full !font-semibold ${
            isCollapsed ? '!p-2' : '!px-2.5 !py-2'
          } ${currentView === 'dashboard' ? 'shadow-sm' : '!border-transparent hover:bg-vtx-subtle'}`}
          tokens={tokens}
        >
          <div className="flex items-center gap-2.5 min-w-0">
            <LayoutDashboard className="w-4 h-4 shrink-0" />
            {!isCollapsed && <span className="truncate">{t('sidebar.dashboard', 'Tablero Operativo')}</span>}
          </div>
        </VortexButton>
      )}

      {/* Loading Spinner / Skeleton */}
      {isLoading && (
        <div className="py-8 flex flex-col items-center justify-center gap-2 text-xs font-mono" style={{ color: tokens.textMuted }}>
          <div className="w-5 h-5 border-2 border-t-transparent rounded-full animate-spin" style={{ borderColor: tokens.accentPrimary, borderTopColor: 'transparent' }} />
          {!isCollapsed && <span>{t('sidebar.loadingMenu', 'Cargando menú...')}</span>}
        </div>
      )}

      {/* Render Canonical 9 Modules Hierarchy */}
      {!isLoading && filteredNodes.map((moduleNode) => {
        const ModuleIcon = getIconComponent(moduleNode.icon);
        const isModuleExpanded = expandedModules[moduleNode.code] ?? true;

        return (
          <div key={moduleNode.code} className="space-y-1">
            {/* Level 1: Principal Module Header */}
            <VortexButton
              variant="ghost"
              size="sm"
              align={isCollapsed ? 'center' : 'between'}
              onClick={() => {
                if (isCollapsed) {
                  onExpandSidebar();
                }
                onToggleModule(moduleNode.code);
              }}
              data-vtx-tooltip={t(moduleNode.title)}
              data-vtx-tooltip-sub={
                isEnglish ? 'Expand or collapse module' : 'Expandir o contraer módulo'
              }
              className={`w-full !font-bold !border-transparent hover:bg-vtx-subtle !text-vtx-primary ${
                isCollapsed ? '!p-2' : '!px-2.5 !py-1.5'
              }`}
              tokens={tokens}
            >
              <div className="flex items-center justify-between w-full gap-2 min-w-0">
                <div className="flex items-center gap-2.5 min-w-0">
                  <ModuleIcon className="w-4 h-4 shrink-0" style={{ color: tokens.accentPrimary }} />
                  {!isCollapsed && <span className="truncate tracking-tight">{t(moduleNode.title)}</span>}
                </div>
                {!isCollapsed && moduleNode.children?.length > 0 && (
                  isModuleExpanded ? (
                    <ChevronDown className="w-3.5 h-3.5 shrink-0" style={{ color: tokens.textMuted }} />
                  ) : (
                    <ChevronRight className="w-3.5 h-3.5 shrink-0" style={{ color: tokens.textMuted }} />
                  )
                )}
              </div>
            </VortexButton>

            {/* Submodules & Screens */}
            {!isCollapsed && isModuleExpanded && moduleNode.children?.map((submoduleNode) => {
              const isSubExpanded = expandedModules[submoduleNode.code] ?? true;
              const hasScreens = submoduleNode.children && submoduleNode.children.length > 0;

              return (
                <div key={submoduleNode.code} className="pl-3 space-y-0.5">
                  {/* Level 2: Submodule Header */}
                  <VortexButton
                    variant="ghost"
                    size="xs"
                    align="between"
                    onClick={() => onToggleModule(submoduleNode.code)}
                    data-vtx-tooltip={t(submoduleNode.title)}
                    data-vtx-tooltip-sub={
                      isEnglish ? 'Expand or collapse section' : 'Expandir o contraer sección'
                    }
                    className="w-full !px-2 !py-1 !rounded-[4px] !font-semibold !border-transparent hover:bg-vtx-subtle"
                    tokens={tokens}
                  >
                    <div className="flex items-center justify-between w-full gap-1.5 min-w-0" style={{ color: tokens.textMuted }}>
                      <div className="flex items-center gap-1.5 min-w-0">
                        <span
                          className="w-1.5 h-1.5 rounded-full shrink-0"
                          style={{ backgroundColor: tokens.textMuted }}
                        />
                        <span className="truncate uppercase tracking-wider text-[10px]">{t(submoduleNode.title)}</span>
                      </div>
                      {hasScreens && (
                        isSubExpanded ? <ChevronDown className="w-3 h-3 shrink-0" /> : <ChevronRight className="w-3 h-3 shrink-0" />
                      )}
                    </div>
                  </VortexButton>

                  {/* Level 3: Individual Screens / Browsers */}
                  {isSubExpanded && submoduleNode.children?.map((screenNode) => {
                    const ScreenIcon = getIconComponent(screenNode.icon);
                    const targetNavKey = screenNode.canonicalScreenKey || screenNode.routePath || screenNode.code;
                    const cleanRoute = screenNode.routePath?.replace(/^\//, '') || '';
                    const routeSlug = cleanRoute.split('/').pop() || '';
                    const isActive =
                      currentView === targetNavKey ||
                      (screenNode.canonicalScreenKey && currentView === screenNode.canonicalScreenKey) ||
                      (screenNode.routePath && currentView === screenNode.routePath) ||
                      (cleanRoute && currentView === cleanRoute) ||
                      (routeSlug && currentView === routeSlug);

                    return (
                      <VortexButton
                        key={screenNode.code}
                        variant={isActive ? 'primary' : 'ghost'}
                        size="xs"
                        align="start"
                        onClick={() => {
                          const target = screenNode.canonicalScreenKey || screenNode.routePath || screenNode.code;
                          onNavigate(target);
                        }}
                        data-vtx-tooltip={t(screenNode.title)}
                        data-vtx-tooltip-sub={
                          isEnglish
                            ? `Open screen · ${t(moduleNode.title)}`
                            : `Abrir pantalla · ${t(moduleNode.title)}`
                        }
                        data-vtx-tooltip-badge={isEnglish ? 'OPEN' : 'VER'}
                        className={`w-full !pl-4 !pr-2 !py-1.5 !rounded-[5px] !text-xs ${
                          isActive ? '!font-bold shadow-xs' : '!font-normal !border-transparent hover:bg-vtx-subtle'
                        }`}
                        tokens={tokens}
                      >
                        <div className="flex items-center gap-2 min-w-0">
                          <ScreenIcon className="w-3.5 h-3.5 shrink-0" />
                          <span className="truncate">{t(screenNode.title)}</span>
                        </div>
                      </VortexButton>
                    );
                  })}
                </div>
              );
            })}
          </div>
        );
      })}
    </div>
  );
};
