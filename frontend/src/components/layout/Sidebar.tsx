import React, { useState, useEffect, useMemo } from 'react';
import {
  PanelLeftClose,
  PanelLeftOpen,
  Search,
  ShieldCheck,
} from 'lucide-react';
import { useVortexTheme, useVortexI18n, VortexIconButton, VortexInput } from '../vortex';
import { useAuth } from '../../contexts/AuthContext';
import { api, MenuNodeDto } from '../../api/client';
import { SidebarNavTree } from './sidebar/SidebarNavTree';
export { ICON_MAP, getIconComponent } from './sidebar/sidebarIcons';

export interface SidebarProps {
  currentView: string;
  onNavigate: (view: string) => void;
  companyId?: number;
  onMenuTitlesResolved?: (titles: Record<string, { titleEs: string; titleEn: string }>) => void;
}

export const Sidebar: React.FC<SidebarProps> = ({
  currentView,
  onNavigate,
  companyId: propCompanyId,
  onMenuTitlesResolved,
}) => {
  const { user, permissions } = useAuth();
  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;
  const { tokens } = useVortexTheme();
  const { language, t } = useVortexI18n();
  const [isCollapsed, setIsCollapsed] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');
  const [expandedModules, setExpandedModules] = useState<Record<string, boolean>>({});
  const [menuNodes, setMenuNodes] = useState<MenuNodeDto[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  const isPrivilegedAdmin = Boolean(
    user?.isSuperAdmin ||
      user?.isPlatformOwner ||
      user?.roles?.some((r) => /^(super_?admin|platform_?owner)$/i.test(r))
  );

  const canViewDashboard =
    isPrivilegedAdmin || Boolean(permissions?.['Executive.ExecutiveBiDashboard']?.canView);

  // Oculta del menú lateral cualquier pantalla a la que el usuario no tenga permiso de lectura
  const accessibleNodes = useMemo(() => {
    if (isPrivilegedAdmin) return menuNodes;

    const hasPerm = (key?: string | null): boolean => {
      if (!key) return false;
      const direct = permissions?.[key];
      if (direct) return Boolean(direct.canView);
      const lower = key.toLowerCase();
      const matched = Object.keys(permissions || {}).find((k) => k.toLowerCase() === lower);
      return matched ? Boolean(permissions[matched].canView) : false;
    };

    const filterAccess = (node: MenuNodeDto): MenuNodeDto | null => {
      const children = node.children || [];
      if (children.length > 0) {
        const visibleChildren = children
          .map(filterAccess)
          .filter((c): c is MenuNodeDto => c !== null);
        if (visibleChildren.length === 0) return null;
        return { ...node, children: visibleChildren };
      }

      const key = node.canonicalScreenKey || node.code;
      return hasPerm(key) ? node : null;
    };

    return menuNodes.map(filterAccess).filter((n): n is MenuNodeDto => n !== null);
  }, [menuNodes, permissions, isPrivilegedAdmin]);

  // Fetch dynamic menu from API whenever company or language changes
  useEffect(() => {
    let isMounted = true;
    setIsLoading(true);

    api.getUserMenu(undefined, companyId, language)
      .then((data) => {
        if (isMounted) {
          setMenuNodes(data || []);
          if (onMenuTitlesResolved) {
            const titleMap: Record<string, { titleEs: string; titleEn: string }> = {};
            const collectTitles = (nodes: MenuNodeDto[]) => {
              nodes.forEach((n) => {
                const pair = { titleEs: n.titleEs, titleEn: n.titleEn };
                if (n.canonicalScreenKey) titleMap[n.canonicalScreenKey] = pair;
                if (n.routePath) titleMap[n.routePath] = pair;
                if (n.code) titleMap[n.code] = pair;
                if (n.children?.length) collectTitles(n.children);
              });
            };
            collectTitles(data || []);
            onMenuTitlesResolved(titleMap);
          }
          // Expand all top-level modules by default for convenience
          const initialExpanded: Record<string, boolean> = {};
          data.forEach((mod) => {
            initialExpanded[mod.code] = true;
            mod.children?.forEach((sub) => {
              initialExpanded[sub.code] = true;
            });
          });
          setExpandedModules(initialExpanded);
          setIsLoading(false);
        }
      })
      .catch(() => {
        if (isMounted) {
          setIsLoading(false);
        }
      });

    return () => {
      isMounted = false;
    };
  }, [companyId, language]);

  const toggleModule = (code: string) => {
    setExpandedModules((prev) => ({
      ...prev,
      [code]: !prev[code],
    }));
  };

  // Filter accessible nodes according to search query
  const filteredNodes = useMemo(() => {
    if (!searchQuery.trim()) return accessibleNodes;
    const q = searchQuery.toLowerCase();

    function filterNode(node: MenuNodeDto): MenuNodeDto | null {
      const titleMatches =
        node.title?.toLowerCase().includes(q) ||
        node.titleEn?.toLowerCase().includes(q) ||
        node.titleEs?.toLowerCase().includes(q) ||
        node.canonicalScreenKey?.toLowerCase().includes(q);

      const matchingChildren = (node.children || [])
        .map(filterNode)
        .filter((child): child is MenuNodeDto => child !== null);

      if (titleMatches || matchingChildren.length > 0) {
        return {
          ...node,
          children: matchingChildren.length > 0 ? matchingChildren : node.children,
        };
      }
      return null;
    }

    return accessibleNodes
      .map(filterNode)
      .filter((n): n is MenuNodeDto => n !== null);
  }, [accessibleNodes, searchQuery]);

  return (
    <aside
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderDefault,
        color: tokens.textPrimary,
      }}
      className={`border-r flex flex-col shrink-0 transition-all duration-300 relative z-20 ${
        isCollapsed ? 'w-16' : 'w-72'
      }`}
    >
      {/* Sidebar Header */}
      <div
        className="p-3 border-b flex items-center justify-between gap-2"
        style={{ borderColor: tokens.borderDefault }}
      >
        {!isCollapsed && (
          <div className="flex items-center gap-2 min-w-0">
            <div
              className="w-2.5 h-2.5 rounded-full animate-pulse shrink-0"
              style={{ backgroundColor: tokens.accentPrimary }}
            />
            <span className="font-bold text-xs uppercase tracking-wider font-mono truncate" style={{ color: tokens.textSecondary }}>
              {t('sidebar.navigationMenu', 'Menú de Navegación')}
            </span>
          </div>
        )}
        <VortexIconButton
          icon={isCollapsed ? PanelLeftOpen : PanelLeftClose}
          variant="ghost"
          size="sm"
          onClick={() => setIsCollapsed(!isCollapsed)}
          className="ml-auto hover:bg-vtx-subtle"
          ariaLabel={isCollapsed ? t('sidebar.expand', 'Expandir navegación') : t('sidebar.collapse', 'Colapsar navegación')}
          title={isCollapsed ? t('sidebar.expand', 'Expandir navegación') : t('sidebar.collapse', 'Colapsar navegación')}
          tokens={tokens}
        />
      </div>

      {/* Search Input */}
      {!isCollapsed && (
        <div className="p-3 border-b" style={{ borderColor: tokens.borderDefault }}>
          <VortexInput
            type="text"
            leadingIcon={Search}
            placeholder={t('sidebar.searchPlaceholder', 'Buscar pantallas y módulos...')}
            value={searchQuery}
            onChange={setSearchQuery}
            size="sm"
            tokens={tokens}
          />
        </div>
      )}

      {/* Navigation Tree */}
      <SidebarNavTree
        isCollapsed={isCollapsed}
        isLoading={isLoading}
        filteredNodes={filteredNodes}
        expandedModules={expandedModules}
        onToggleModule={toggleModule}
        onExpandSidebar={() => setIsCollapsed(false)}
        currentView={currentView}
        onNavigate={onNavigate}
        canViewDashboard={canViewDashboard}
      />

      {/* Footer Branding */}
      {!isCollapsed && (
        <div
          className="p-3 border-t text-[11px] font-mono flex items-center justify-between"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textSecondary,
          }}
        >
          <span className="flex items-center gap-1.5 font-bold" style={{ color: tokens.textPrimary }}>
            <ShieldCheck className="w-3.5 h-3.5" style={{ color: tokens.semanticOkText }} />
            <span>Vortex ERP</span>
          </span>
          <span
            className="text-[9px] font-bold px-1.5 py-0.5 rounded"
            style={{
              backgroundColor: tokens.semanticOkBg,
              color: tokens.semanticOkText,
              border: `1px solid ${tokens.semanticOkBorder}`,
            }}
          >
            {t('sidebar.connected', 'Conectado')}
          </span>
        </div>
      )}
    </aside>
  );
};
