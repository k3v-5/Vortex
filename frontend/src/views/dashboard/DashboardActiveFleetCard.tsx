import React from 'react';
import {
  Clock,
  TrendingUp,
  CheckCircle2,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';

interface DashboardActiveFleetCardProps {
  onNavigate: (view: string) => void;
}

export const DashboardActiveFleetCard: React.FC<DashboardActiveFleetCardProps> = ({ onNavigate }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexBlockShell
      blockId="BLK-FLEET-DASH"
      code="BLK-01"
      title={t('Flota y Órdenes de Asignación Activas')}
      subtitle="Seguimiento operativo, asignación de unidades y operadores, itinerarios de ruta y cumplimiento fiscal SAT Carta Porte"
      businessRulesKey="Fleet.AssignmentOrder"
      showBusinessRules={true}
      tokens={tokens}
      childReport={{
        tone: 'cryo',
        summaryBadge: '3 Viajes Monitoreados',
        tooltip: 'Estatus consolidado en tiempo real de viajes en tránsito.',
      }}
      headerExtra={
        <VortexButton
          tokens={tokens}
          variant="ghost"
          size="sm"
          onClick={() => onNavigate('assignment-orders')}
        >
          Ver Todos los Viajes &rarr;
        </VortexButton>
      }
    >
      <div className="p-5 space-y-4">
        <p
          style={{ color: tokens.textSecondary }}
          className="text-xs leading-relaxed"
        >
          Gestión centralizada de tractocamiones, semirremolques, operadores certificados e itinerarios de ruta con telemetría satelital continua.
        </p>

        <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-3 pt-1">
          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-3.5 border rounded-lg space-y-2 min-w-0 overflow-hidden"
          >
            <div className="flex flex-wrap items-center justify-between gap-2 min-w-0">
              <span
                style={{ color: tokens.textSecondary }}
                className="flex items-center gap-1.5 text-xs font-semibold whitespace-nowrap shrink-0"
              >
                <Clock style={{ color: tokens.semanticCryoText }} className="w-3.5 h-3.5 shrink-0" />
                
                {t('Programado')}
              </span>
              <VortexStatusBadge status="INFO" labelOverride="Cadena de Frío" tokens={tokens} size="sm" />
            </div>
            <div
              style={{ color: tokens.textPrimary }}
              className="text-lg font-extrabold font-mono truncate"
            >
              OA-2026-0003
            </div>
            <div
              style={{ color: tokens.textMuted }}
              className="text-[11px] truncate"
              title="Querétaro → Altamira (FULL)"
            >
              Querétaro &rarr; Altamira (FULL)
            </div>
          </div>

          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-3.5 border rounded-lg space-y-2 min-w-0 overflow-hidden"
          >
            <div className="flex flex-wrap items-center justify-between gap-2 min-w-0">
              <span
                style={{ color: tokens.textSecondary }}
                className="flex items-center gap-1.5 text-xs font-semibold whitespace-nowrap shrink-0"
              >
                <TrendingUp style={{ color: tokens.semanticWarnText }} className="w-3.5 h-3.5 shrink-0" />
                
                {t('En Tránsito')}
              </span>
              <VortexStatusBadge status="WARNING" labelOverride="Inspección" tokens={tokens} size="sm" />
            </div>
            <div
              style={{ color: tokens.textPrimary }}
              className="text-lg font-extrabold font-mono truncate"
            >
              OA-2026-0002
            </div>
            <div
              style={{ color: tokens.textMuted }}
              className="text-[11px] truncate"
              title="Guadalajara → Nuevo Laredo"
            >
              Guadalajara &rarr; Nuevo Laredo
            </div>
          </div>

          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-3.5 border rounded-lg space-y-2 min-w-0 overflow-hidden"
          >
            <div className="flex flex-wrap items-center justify-between gap-2 min-w-0">
              <span
                style={{ color: tokens.textSecondary }}
                className="flex items-center gap-1.5 text-xs font-semibold whitespace-nowrap shrink-0"
              >
                <CheckCircle2 style={{ color: tokens.semanticOkText }} className="w-3.5 h-3.5 shrink-0" />
                
                {t('Entregado')}
              </span>
              <VortexStatusBadge status="COMPLETED" labelOverride="A Tiempo" tokens={tokens} size="sm" />
            </div>
            <div
              style={{ color: tokens.textPrimary }}
              className="text-lg font-extrabold font-mono truncate"
            >
              OA-2026-0001
            </div>
            <div
              style={{ color: tokens.textMuted }}
              className="text-[11px] truncate"
              title="Monterrey → CDMX"
            >
              Monterrey &rarr; CDMX
            </div>
          </div>
        </div>
      </div>
    </VortexBlockShell>
  );
};
