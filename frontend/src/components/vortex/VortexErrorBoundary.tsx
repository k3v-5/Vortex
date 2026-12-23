import { Component, ErrorInfo, ReactNode } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from './VortexCoreComponents';
import { useVortexTheme } from './VortexThemeContext';
import { useVortexI18n } from './VortexI18nContext';
import { telemetryClient } from '../../services/telemetry/telemetryClient';
import { RotateCcw, Send, Home, ChevronDown, ChevronRight } from 'lucide-react';

interface Props {
  children: ReactNode;
  fallback?: ReactNode;
  screenKey?: string;
}

interface State {
  hasError: boolean;
  error: Error | null;
  errorInfo: ErrorInfo | null;
  incidentId: string;
  isReported: boolean;
  isReporting: boolean;
  showDetails: boolean;
}

/**
 * Enterprise Error Boundary adhering strictly to the Vortex Nordic Authority design system.
 * Catches unhandled React component exceptions, generates unique Incident IDs,
 * automatically records error telemetry, and offers seamless recovery actions.
 */
export class VortexErrorBoundary extends Component<Props, State> {
  constructor(props: Props) {
    super(props);
    this.state = {
      hasError: false,
      error: null,
      errorInfo: null,
      incidentId: '',
      isReported: false,
      isReporting: false,
      showDetails: false,
    };
  }

  static getDerivedStateFromError(error: Error): Partial<State> {
    const incidentId = `vtx-inc-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 7)}`;
    return {
      hasError: true,
      error,
      incidentId,
    };
  }

  componentDidCatch(error: Error, errorInfo: ErrorInfo): void {
    this.setState({ errorInfo });

    // Automatically record the incident event
    telemetryClient.recordError(
      'VortexErrorBoundary',
      error,
      JSON.stringify({
        componentStack: errorInfo.componentStack?.slice(0, 1000),
        incidentId: this.state.incidentId,
      }),
      this.props.screenKey
    );
  }

  private handleReset = (): void => {
    this.setState({
      hasError: false,
      error: null,
      errorInfo: null,
      incidentId: '',
      isReported: false,
      isReporting: false,
      showDetails: false,
    });
  };

  private handleReportIncident = async (): Promise<void> => {
    const { error, errorInfo, incidentId } = this.state;
    if (!error || this.state.isReporting || this.state.isReported) {
      return;
    }

    this.setState({ isReporting: true });

    try {
      await telemetryClient.reportIncident({
        incidentKey: incidentId,
        title: error.name || 'Unhandled React Exception',
        errorType: error.constructor.name || 'ComponentCrash',
        stackTrace: `${error.stack || ''}\n--- Component Stack ---\n${errorInfo?.componentStack || ''}`,
        route: typeof window !== 'undefined' ? window.location.pathname + window.location.hash : undefined,
        metadata: {
          screenKey: this.props.screenKey || 'unknown',
          userAgent: typeof navigator !== 'undefined' ? navigator.userAgent : 'unknown',
        },
      });

      this.setState({ isReported: true, isReporting: false });
    } catch {
      this.setState({ isReporting: false });
    }
  };

  private handleNavigateHome = (): void => {
    if (typeof window !== 'undefined') {
      window.location.hash = '#/';
      window.location.reload();
    }
  };

  render(): ReactNode {
    if (!this.state.hasError) {
      return this.props.children;
    }

    if (this.props.fallback) {
      return this.props.fallback;
    }

    return (
      <VortexErrorFallback
        error={this.state.error}
        errorInfo={this.state.errorInfo}
        incidentId={this.state.incidentId}
        isReported={this.state.isReported}
        isReporting={this.state.isReporting}
        showDetails={this.state.showDetails}
        onReset={this.handleReset}
        onReportIncident={this.handleReportIncident}
        onNavigateHome={this.handleNavigateHome}
        onToggleDetails={() => this.setState({ showDetails: !this.state.showDetails })}
      />
    );
  }
}

interface VortexErrorFallbackProps {
  error: Error | null;
  errorInfo: ErrorInfo | null;
  incidentId: string;
  isReported: boolean;
  isReporting: boolean;
  showDetails: boolean;
  onReset: () => void;
  onReportIncident: () => void;
  onNavigateHome: () => void;
  onToggleDetails: () => void;
}

const VortexErrorFallback: React.FC<VortexErrorFallbackProps> = ({
  error,
  errorInfo,
  incidentId,
  isReported,
  isReporting,
  showDetails,
  onReset,
  onReportIncident,
  onNavigateHome,
  onToggleDetails,
}) => {
  const { tokens } = useVortexTheme();
  const { isEnglish, t } = useVortexI18n();

  return (
    <div className="p-6 max-w-4xl mx-auto my-8">
      <VortexBlockShell
        title={isEnglish ? 'Application Incident Detected' : 'Incidente de Aplicación Detectado'}
        subtitle={
          isEnglish
            ? 'An unhandled exception occurred while rendering this component.'
            : 'Ocurrió una excepción no controlada al renderizar este componente.'
        }
        code="ERR-BOUNDARY"
        tokens={tokens}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexStatusBadge
              status={isReported ? 'CONFIRMED' : 'CRITICAL'}
              labelOverride={
                isReported
                  ? (isEnglish ? 'Incident Logged' : 'Incidente Registrado')
                  : (isEnglish ? 'Unhandled Error' : 'Error No Controlado')
              }
              tokens={tokens}
            />
            <VortexCopyChip label={isEnglish ? 'Incident ID' : 'ID Incidente'} value={incidentId} tokens={tokens} />
          </div>
        }
      >
        <div className="space-y-4">
          <div
            className="p-4 rounded-md border text-sm"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
            }}
          >
            <div className="font-semibold" style={{ color: tokens.semanticCritText }}>
              {error?.name || t('common.error', 'Error')}:{' '}
              {error?.message || (isEnglish ? 'An unknown error occurred.' : 'Ocurrió un error desconocido.')}
            </div>
            <div className="text-xs mt-1" style={{ color: tokens.textSecondary }}>
              {isEnglish
                ? 'This incident was captured locally. You can report it to technical support or reload the view.'
                : 'Este incidente se capturó localmente. Puedes reportarlo a soporte técnico o recargar la vista.'}
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-3 pt-2">
            <VortexButton
              variant="primary"
              onClick={onReset}
              icon={RotateCcw}
              tokens={tokens}
            >
              {isEnglish ? 'Reload Component' : 'Recargar Componente'}
            </VortexButton>

            <VortexButton
              variant="secondary"
              onClick={onReportIncident}
              loading={isReporting}
              disabled={isReported || isReporting}
              icon={Send}
              tokens={tokens}
            >
              {isReporting
                ? (isEnglish ? 'Sending...' : 'Enviando...')
                : isReported
                ? (isEnglish ? 'Incident Reported' : 'Incidente Reportado')
                : (isEnglish ? 'Report Incident' : 'Reportar Incidente')}
            </VortexButton>

            <VortexButton
              variant="ghost"
              onClick={onNavigateHome}
              icon={Home}
              tokens={tokens}
            >
              {isEnglish ? 'Return to Dashboard' : 'Volver al Tablero'}
            </VortexButton>
          </div>

          {error?.stack && (
            <div className="mt-4 border-t pt-3" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={onToggleDetails}
                icon={showDetails ? ChevronDown : ChevronRight}
                tokens={tokens}
                className="!border-transparent !px-1"
              >
                {showDetails
                  ? (isEnglish ? 'Hide Diagnostics' : 'Ocultar Diagnóstico')
                  : (isEnglish ? 'Show Diagnostics' : 'Mostrar Diagnóstico')}
              </VortexButton>

              {showDetails && (
                <div
                  className="mt-2 p-3 rounded border text-xs font-mono overflow-x-auto max-h-60 whitespace-pre-wrap"
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderColor: tokens.borderDefault,
                    color: tokens.textPrimary,
                  }}
                >
                  {error.stack}
                  {errorInfo?.componentStack && (
                    <>
                      {isEnglish
                        ? '\n\n--- Component Stack ---\n'
                        : '\n\n--- Jerarquía de Componentes ---\n'}
                      {errorInfo.componentStack}
                    </>
                  )}
                </div>
              )}
            </div>
          )}
        </div>
      </VortexBlockShell>
    </div>
  );
};
