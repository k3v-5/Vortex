import React from 'react';
import {
  Building2,
  Sun,
  Moon,
  LogOut,
  ShieldCheck,
  Bot,
  Headphones,
  BarChart3,
} from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexLanguageSelector,
  VortexTooltip,
  VortexBusinessRulesButton,
  VortexButton,
  VortexIconButton,
  VortexSelect,
  useScreenDiagnostics,
} from '../vortex';
import { useAuth } from '../../contexts/AuthContext';

interface NavbarProps {
  currentCompanyId: number;
  onCompanyChange: (id: number) => void;
  onShowToast: (message: string, type?: 'success' | 'info' | 'error') => void;
  onNavigate?: (view: string) => void;
  currentView?: string;
}

export const Navbar: React.FC<NavbarProps> = ({
  currentCompanyId,
  onCompanyChange,
  onShowToast,
  onNavigate,
  currentView,
}) => {
  const {
    tokens,
    colorMode,
    setColorMode,
    toggleColorMode,
  } = useVortexTheme();
  const { t } = useVortexI18n();
  const { user, availableCompanies, activeCompanyId, switchCompany, logout } = useAuth();
  const companies = availableCompanies || [];
  const { openSupportDrawer } = useScreenDiagnostics();

  const handleCompanyChange = async (newId: number) => {
    try {
      await switchCompany(newId);
      onCompanyChange(newId);
      const companyObj = companies.find((c) => c.id === newId);
      if (companyObj) {
        onShowToast(t('navbar.companySwitched', 'Empresa activa cambiada a: {name}', { name: companyObj.name }), 'info');
      }
    } catch {
      onShowToast(t('navbar.companySwitchError', 'No se pudo cambiar de empresa.'), 'error');
    }
  };

  const isPlatformOwner = Boolean(
    user?.isPlatformOwner ||
    user?.isSuperAdmin ||
    user?.roles?.some((r) => /^(super_?admin|platform_?owner)$/i.test(r))
  );
  const canSwitchCompany = companies.length > 1;

  const effectiveCompanyId = activeCompanyId || currentCompanyId;

  const formatCompanyOptionLabel = (c: { id: number; name: string; isDemo?: boolean; environmentType?: string }) => {
    if (c.isDemo || c.environmentType === 'Demo') return `[DEMO] ${c.name}`;
    if (c.environmentType === 'Sandbox') return `[SANDBOX] ${c.name}`;
    return c.name;
  };

  const activeCompanyObj = companies.find((c) => c.id === effectiveCompanyId);

  return (
    <header
      className="min-h-[58px] border-b px-4 py-2 flex flex-wrap items-center justify-between gap-2.5 z-30 sticky top-0 vortex-smooth-card"
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderDefault,
        color: tokens.textPrimary,
      }}
    >
      {/* Brand & Company Identity */}
      <div className="flex flex-wrap items-center gap-3 min-w-0">
        <div className="flex items-center gap-2 shrink-0">
          <div
            className="w-7 h-7 rounded-[6px] flex items-center justify-center font-mono font-bold text-xs shadow-sm"
            style={{ backgroundColor: tokens.accentPrimary, color: tokens.accentPrimaryFg }}
          >
            VTX
          </div>
          <div className="hidden sm:block leading-tight">
            <span className="font-bold text-sm tracking-tight" style={{ color: tokens.textPrimary }}>
              Vortex Logistics ERP
            </span>
          </div>
        </div>

        {/* Dynamic Enterprise Company Selector or Static Badge */}
        <div
          className="flex items-center gap-2 px-2.5 py-1 rounded-[6px] border select-none"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <Building2 className="w-3.5 h-3.5 shrink-0" style={{ color: tokens.accentPrimary }} />
          <span
            className="text-[10px] font-mono font-bold uppercase tracking-wider hidden lg:inline"
            style={{ color: tokens.textSecondary }}
          >
            {t('common.company', 'Empresa')}:
          </span>
          {canSwitchCompany ? (
            <div className="max-w-[280px]">
              <VortexSelect
                value={effectiveCompanyId}
                onChange={(val) => handleCompanyChange(Number(val))}
                ariaLabel={t('navbar.selectCompany', 'Seleccionar empresa activa')}
                size="xs"
                className="!border-transparent !bg-transparent font-bold"
                tokens={tokens}
                options={companies.map((c) => ({
                  value: c.id,
                  label: formatCompanyOptionLabel(c),
                }))}
              />
            </div>
          ) : (
            <span
              className="text-xs font-mono font-bold truncate max-w-[280px]"
              style={{ color: tokens.textPrimary }}
            >
              {activeCompanyObj
                ? formatCompanyOptionLabel(activeCompanyObj)
                : t('navbar.companyNumber', 'Empresa #{id}', { id: effectiveCompanyId })}
            </span>
          )}
        </div>
      </div>

      {/* Actions & Session Controls */}
      <div className="flex flex-wrap items-center gap-2">
        {/* Active Business Rules Button */}
        <VortexBusinessRulesButton
          screenKey={currentView || 'dashboard'}
          size="sm"
          tokens={tokens}
        />

        {/* Botón del Asistente Operativo y Diagnóstico */}
        <VortexTooltip
          content={t('navbar.copilotTooltip', 'Asistente Operativo y Diagnóstico')}
          subtext={t('navbar.copilotSubtext', 'Ayuda contextual, totales en vivo y navegación asistida')}
          tokens={tokens}
        >
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Bot}
            onClick={() => openSupportDrawer()}
            tokens={tokens}
          >
            <span className="hidden md:inline">{t('navbar.copilot', 'Asistente IA')}</span>
          </VortexButton>
        </VortexTooltip>

        {/* Consola de Soporte (Solo SuperAdmin / Plataforma) */}
        {isPlatformOwner && onNavigate && (
          <VortexTooltip
            content={t('navbar.supportConsole', 'Consola de Soporte')}
            subtext={t('navbar.supportConsoleSubtext', 'Cola ejecutiva de tickets y atención de escalamientos')}
            tokens={tokens}
          >
            <VortexButton
              variant={currentView === 'company-support-console' ? 'primary' : 'secondary'}
              size="sm"
              icon={Headphones}
              onClick={() => onNavigate('company-support-console')}
              tokens={tokens}
            >
              <span className="hidden xl:inline">{t('navbar.supportConsole', 'Consola Soporte')}</span>
            </VortexButton>
          </VortexTooltip>
        )}

        {/* Tablero de Gobernanza IA (Solo SuperAdmin / Plataforma) */}
        {isPlatformOwner && onNavigate && (
          <VortexTooltip
            content={t('navbar.aiGovernance', 'Gobernanza IA')}
            subtext={t('navbar.aiGovernanceSubtext', 'Métricas de contención, mapa de errores y configuración del asistente')}
            tokens={tokens}
          >
            <VortexButton
              variant={currentView === 'support-governance-dashboard' ? 'primary' : 'secondary'}
              size="sm"
              icon={BarChart3}
              onClick={() => onNavigate('support-governance-dashboard')}
              tokens={tokens}
            >
              <span className="hidden xl:inline">{t('navbar.aiGovernance', 'Gobernanza IA')}</span>
            </VortexButton>
          </VortexTooltip>
        )}

        {/* Authenticated User & Role Indicator */}
        {user && (
          <VortexTooltip
            content={user.fullName || user.username}
            subtext={t('navbar.userContextSubtext', 'Roles: {roles} · Empresa: #{companyId}', {
              roles: user.roles?.join(', ') || t('navbar.standardUser', 'Usuario Estándar'),
              companyId: effectiveCompanyId,
            })}
            badge={
              user.isSuperAdmin
                ? t('navbar.superAdmin', 'SUPER ADMIN')
                : user.roles?.[0] || t('navbar.userRole', 'USUARIO')
            }
            position="bottom"
            tokens={tokens}
          >
            <div
              className="flex items-center gap-1.5 px-2.5 py-1 rounded-[6px] border text-[11px] font-mono"
              style={{
                backgroundColor: tokens.semanticCryoBg,
                borderColor: tokens.semanticCryoBorder,
                color: tokens.semanticCryoText,
              }}
            >
              <ShieldCheck className="w-3.5 h-3.5 shrink-0" />
              <span className="font-bold truncate max-w-[130px]">{user.username}</span>
            </div>
          </VortexTooltip>
        )}

        {/* Sign Out Button */}
        <VortexButton
          variant="ghost"
          size="xs"
          icon={LogOut}
          onClick={() => logout()}
          tokens={tokens}
          title={t('navbar.signOut', 'Cerrar Sesión')}
        >
          {t('navbar.signOut', 'Cerrar Sesión')}
        </VortexButton>

        {/* Light / Dark Mode Controls */}
        <div
          className="flex items-center gap-0.5 p-0.5 rounded-[6px] border"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
          role="group"
          aria-label={t('navbar.colorMode', 'Modo de Color')}
        >
          <VortexButton
            variant={colorMode === 'light' ? 'primary' : 'ghost'}
            size="xs"
            icon={Sun}
            onClick={() => setColorMode('light')}
            className="!min-h-[24px] !px-2 !py-0.5 !text-[10px] !font-mono !font-bold !border-transparent"
            title={t('navbar.lightMode', 'Activar Modo Claro')}
            tokens={tokens}
          >
            {t('navbar.light', 'Claro')}
          </VortexButton>
          <VortexButton
            variant={colorMode === 'dark' ? 'primary' : 'ghost'}
            size="xs"
            icon={Moon}
            onClick={() => setColorMode('dark')}
            className="!min-h-[24px] !px-2 !py-0.5 !text-[10px] !font-mono !font-bold !border-transparent"
            title={t('navbar.darkMode', 'Activar Modo Oscuro')}
            tokens={tokens}
          >
            {t('navbar.dark', 'Oscuro')}
          </VortexButton>
        </div>

        {/* Language Selector */}
        <VortexLanguageSelector tokens={tokens} />

        {/* Mobile theme toggle */}
        <VortexIconButton
          icon={colorMode === 'light' ? Moon : Sun}
          variant="secondary"
          size="xs"
          onClick={toggleColorMode}
          ariaLabel={colorMode === 'light' ? t('navbar.darkMode', 'Modo Oscuro') : t('navbar.lightMode', 'Modo Claro')}
          title={colorMode === 'light' ? t('navbar.darkMode', 'Modo Oscuro') : t('navbar.lightMode', 'Modo Claro')}
          className="sm:hidden"
          tokens={tokens}
        />
      </div>
    </header>
  );
};
