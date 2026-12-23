import React, { useState } from 'react';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { PermissionGuard } from './components/auth/PermissionGuard';
import { LoginView } from './components/auth/LoginView';
import { Sidebar } from './components/layout/Sidebar';
import { Navbar } from './components/layout/Navbar';
import {
  useVortexTheme,
  useVortexI18n,
  VortexThemeProvider,
  VortexI18nProvider,
  VortexSpinner,
  VortexIconButton,
  ScreenDiagnosticProvider,
  VortexUserSupportDrawer,
  VortexErrorBoundary,
  VortexGlobalTruncationTooltip,
  VortexConfirmDialogHost,
  VortexUiSpotlightHost,
  VortexVisualGuideModal,
} from './components/vortex';
import { useScreenRouter } from './routing/useScreenRouter';
import { useScreenManifest } from './hooks/useScreenManifest';
import { setActiveCompanyId, setActiveScreenKey } from './api/client';
import { CheckCircle2, AlertCircle, Info, X } from 'lucide-react';
import { renderRegisteredView } from './navigation/viewRegistry';

const PopupPickerBridgeView = React.lazy(() =>
  import('./views/PopupPickerBridgeView').then((m) => ({ default: m.PopupPickerBridgeView }))
);

interface Toast {
  id: string;
  message: string;
  type: 'success' | 'info' | 'error';
}

const AppShell: React.FC = () => {
  const { tokens } = useVortexTheme();
  const { t, language } = useVortexI18n();
  const { isAuthenticated, isLoading, activeCompanyId, switchCompany, user, permissions } = useAuth();
  const { currentScreen: currentView, screenResolution, navigateTo: setCurrentView } = useScreenRouter('dashboard');
  const [companyId, setCompanyId] = useState<number>(activeCompanyId);
  const [toasts, setToasts] = useState<Toast[]>([]);
  const [menuTitles, setMenuTitles] = useState<Record<string, { titleEs: string; titleEn: string }>>({});

  React.useEffect(() => {
    setCompanyId(activeCompanyId);
  }, [activeCompanyId]);

  const activeScreenKey = screenResolution?.standardName || currentView;
  useScreenManifest(isAuthenticated && activeScreenKey !== 'dashboard' ? activeScreenKey : undefined);

  React.useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  React.useEffect(() => {
    setActiveScreenKey(isAuthenticated ? activeScreenKey : null);
  }, [isAuthenticated, activeScreenKey]);

  // Si un usuario de rol especializado entra en 'dashboard' pero no tiene acceso al tablero ejecutivo,
  // lo redirige automáticamente a su primera pantalla permitida en lugar de mostrar Acceso Denegado.
  React.useEffect(() => {
    if (!isAuthenticated || isLoading || currentView !== 'dashboard') return;
    const isPrivileged = Boolean(
      user?.isSuperAdmin ||
        user?.isPlatformOwner ||
        user?.roles?.some((r) => /^(super_?admin|platform_?owner)$/i.test(r))
    );
    if (isPrivileged || permissions?.['Executive.ExecutiveBiDashboard']?.canView) return;

    const firstAllowed = Object.entries(permissions || {}).find(
      ([key, perm]) => perm?.canView && key.includes('.')
    );
    if (firstAllowed) {
      setCurrentView(firstAllowed[0], true);
    }
  }, [isAuthenticated, isLoading, currentView, user, permissions, setCurrentView]);

  const isPopupBridge =
    typeof window !== 'undefined' &&
    (window.location.pathname.includes('/popup-picker') ||
      new URLSearchParams(window.location.search).get('mode') === 'popup-picker');

  const addToast = (message: string, type: 'success' | 'info' | 'error' = 'info') => {
    const id = Math.random().toString(36).substring(2, 9);
    setToasts((prev) => [...prev, { id, message, type }]);

    setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 4000);
  };

  const removeToast = (id: string) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  };

  if (isLoading) {
    return (
      <div
        className="flex items-center justify-center min-h-screen"
        style={{ backgroundColor: tokens.bgCanvas }}
      >
        <VortexSpinner size="lg" label={t('auth.restoringSession', 'Restaurando sesión...')} />
      </div>
    );
  }

  if (!isAuthenticated) {
    return <LoginView />;
  }

  if (isPopupBridge) {
    return (
      <PermissionGuard screenKey="Master.PopupPickerBridgeLookup">
        <PopupPickerBridgeView />
      </PermissionGuard>
    );
  }

  const renderCurrentView = () => {
    return renderRegisteredView(currentView, companyId, setCurrentView, screenResolution, tokens);
  };

  const matchedMenuTitle =
    menuTitles[activeScreenKey] ||
    menuTitles[currentView];
  const localizedScreenTitle =
    activeScreenKey === 'dashboard' || currentView === 'dashboard'
      ? t('nav.dashboard', language === 'en' ? 'Dashboard' : 'Tablero Operativo')
      : matchedMenuTitle
      ? (language === 'en' ? matchedMenuTitle.titleEn : matchedMenuTitle.titleEs)
      : t(`nav.${currentView}`, activeScreenKey);

  return (
    <ScreenDiagnosticProvider
      currentScreenKey={activeScreenKey}
      currentScreenTitle={localizedScreenTitle}
    >
      <div
        style={{ backgroundColor: tokens.bgCanvas, color: tokens.textPrimary }}
        className="flex h-screen overflow-hidden font-sans transition-colors duration-200"
      >
        <Sidebar
          currentView={currentView}
          onNavigate={setCurrentView}
          companyId={companyId}
          onMenuTitlesResolved={setMenuTitles}
        />

        <div className="flex-1 flex flex-col min-w-0 overflow-hidden">
          <Navbar
            currentCompanyId={companyId}
            onCompanyChange={(id) => {
              setCompanyId(id);
              switchCompany(id);
            }}
            onShowToast={addToast}
            onNavigate={setCurrentView}
            currentView={currentView}
          />

          <main
            style={{ backgroundColor: tokens.bgCanvas }}
            className="flex-1 overflow-y-auto transition-colors duration-200 p-6"
          >
            <div className="max-w-7xl mx-auto">
              <VortexErrorBoundary key={`${currentView}-${companyId}`} screenKey={currentView}>
                <React.Suspense
                  fallback={
                    <div className="flex items-center justify-center min-h-[400px]">
                      <VortexSpinner size="lg" label={t('common.loadingModule', 'Cargando módulo...')} />
                    </div>
                  }
                >
                  {renderCurrentView()}
                </React.Suspense>
              </VortexErrorBoundary>
            </div>
          </main>
        </div>

        <div className="fixed bottom-4 right-4 z-50 flex flex-col gap-2 pointer-events-none">
          {toasts.map((toast) => (
            <div
              key={toast.id}
              style={{
                backgroundColor:
                  toast.type === 'success'
                    ? tokens.semanticOkBg
                    : toast.type === 'error'
                    ? tokens.semanticCritBg
                    : tokens.bgElevated,
                borderColor:
                  toast.type === 'success'
                    ? tokens.semanticOkBorder
                    : toast.type === 'error'
                    ? tokens.semanticCritBorder
                    : tokens.borderDefault,
                color:
                  toast.type === 'success'
                    ? tokens.semanticOkText
                    : toast.type === 'error'
                    ? tokens.semanticCritText
                    : tokens.textPrimary,
              }}
              className="pointer-events-auto flex items-center gap-3 px-4 py-3 rounded-xl shadow-2xl text-xs font-semibold border backdrop-blur-md animate-in slide-in-from-bottom-3 duration-200"
            >
              {toast.type === 'success' ? (
                <CheckCircle2 style={{ color: tokens.semanticOkText }} className="w-4 h-4 shrink-0" />
              ) : toast.type === 'error' ? (
                <AlertCircle style={{ color: tokens.semanticCritText }} className="w-4 h-4 shrink-0" />
              ) : (
                <Info style={{ color: tokens.accentPrimary }} className="w-4 h-4 shrink-0" />
              )}

              <span>{toast.message}</span>

              <VortexIconButton
                icon={X}
                variant="ghost"
                size="xs"
                ariaLabel={t('common.close', 'Cerrar')}
                onClick={() => removeToast(toast.id)}
                className="ml-2 hover:bg-vtx-subtle"
                tokens={tokens}
              />
            </div>
          ))}
        </div>

        <VortexUserSupportDrawer companyId={companyId} onNavigate={setCurrentView} />
        <VortexUiSpotlightHost />
        <VortexVisualGuideModal onNavigate={setCurrentView} />
      </div>
    </ScreenDiagnosticProvider>
  );
};

export const App: React.FC = () => {
  return (
    <VortexI18nProvider defaultLanguage="es">
      <VortexThemeProvider defaultColorMode="dark" defaultRoleId="DIRECTOR_ALL">
        <VortexGlobalTruncationTooltip />
        <VortexConfirmDialogHost />
        <AuthProvider>
          <AppShell />
        </AuthProvider>
      </VortexThemeProvider>
    </VortexI18nProvider>
  );
};
