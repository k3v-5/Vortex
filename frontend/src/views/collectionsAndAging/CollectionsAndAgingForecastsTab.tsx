import React from 'react';
import { Plus, Lock } from 'lucide-react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { CashFlowCollectionForecastDto } from '../../types/modular-engine';

interface CollectionsAndAgingForecastsTabProps {
  tokens: any;
  forecasts: CashFlowCollectionForecastDto[];
  onOpenNewForecastModal: () => void;
  onOpenCloseForecastModal: (fc: CashFlowCollectionForecastDto) => void;
}

export const CollectionsAndAgingForecastsTab: React.FC<CollectionsAndAgingForecastsTabProps> = ({
  tokens,
  forecasts,
  onOpenNewForecastModal,
  onOpenCloseForecastModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-base font-black" style={{ color: tokens.textPrimary }}>
            Cortes de Pronóstico de Cobranza (Semanales & Mensuales)
          </h3>
          <p className="text-xs" style={{ color: tokens.textMuted }}>
            Flujo proyectado vs cobros reales y cumplimiento de metas.
          </p>
        </div>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenNewForecastModal}
        >
          <Plus className="w-3.5 h-3.5 mr-1" />
          Nuevo Corte de Pronóstico
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 gap-4">
        {forecasts.length === 0 ? (
          <div
            className="p-8 text-center rounded-2xl"
            style={{
              background: tokens.bgElevated,
              border: `1px solid ${tokens.borderDefault}`,
              color: tokens.textMuted,
            }}
          >
            No hay pronósticos de cobranza generados. Crea el primer corte para proyectar el flujo de efectivo.
          </div>
        ) : (
          forecasts.map((fc) => (
            <div
              key={fc.id}
              className="p-5 rounded-2xl space-y-4"
              style={{
                background: tokens.bgElevated,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              <div
                className="flex flex-col md:flex-row justify-between items-start md:items-center gap-3 pb-3"
                style={{ borderBottom: `1px solid ${tokens.borderDefault}` }}
              >
                <div>
                  <div className="flex items-center gap-2">
                    <span className="font-mono font-black text-sm" style={{ color: tokens.accentPrimary }}>
                      {fc.forecastFolio}
                    </span>
                    <VortexStatusBadge
                      status={fc.isClosed ? 'OK' : 'WARN'}
                      labelOverride={fc.isClosed ? 'Cerrado & Certificado' : 'En Proceso'}
                    />
                  </div>
                  <h4 className="font-bold text-sm mt-0.5" style={{ color: tokens.textPrimary }}>
                    {fc.periodDescription}
                  </h4>
                </div>

                <div className="flex items-center gap-4 text-xs">
                  <div>
                    <span className="block" style={{ color: tokens.textMuted }}>Proyectado</span>
                    <strong className="font-mono" style={{ color: tokens.textPrimary }}>
                      ${fc.totalProjectedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </strong>
                  </div>
                  <div>
                    <span className="block" style={{ color: tokens.textMuted }}>Cobrado Real</span>
                    <strong className="font-mono" style={{ color: tokens.semanticOkText }}>
                      ${fc.totalCollectedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </strong>
                  </div>
                  <div>
                    <span className="block" style={{ color: tokens.textMuted }}>Cumplimiento</span>
                    <strong className="font-mono" style={{ color: tokens.accentPrimary }}>
                      {fc.complianceRatePercentage}%
                    </strong>
                  </div>

                  {!fc.isClosed && (
                    <VortexButton
                      size="xs"
                      variant="secondary"
                      onClick={() => onOpenCloseForecastModal(fc)}
                    >
                      <Lock className="w-3.5 h-3.5 mr-1" />
                      Cerrar Corte
                    </VortexButton>
                  )}
                </div>
              </div>

              {fc.digitalSealSha256 && (
                <div
                  className="p-2 rounded-lg text-[11px] font-mono flex items-center justify-between"
                  style={{
                    background: tokens.bgSurface,
                    border: `1px solid ${tokens.borderDefault}`,
                    color: tokens.textMuted,
                  }}
                >
                  <span className="truncate">Folio de Control: {fc.digitalSealSha256}</span>
                  <span className="font-bold ml-2" style={{ color: tokens.semanticOkText }}>Auditado</span>
                </div>
              )}

              <div>
                <p className="text-xs font-bold mb-2" style={{ color: tokens.textPrimary }}>
                  Desglose de Facturas en Corte ({fc.details.length}):
                </p>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-2 text-xs">
                  {fc.details.map((det) => (
                    <div
                      key={det.id}
                      className="p-2.5 rounded-lg flex justify-between items-center"
                      style={{
                        background: tokens.bgSurface,
                        border: `1px solid ${tokens.borderDefault}`,
                      }}
                    >
                      <div>
                        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>{det.invoiceFolio}</span>
                        <span className="block text-[11px]" style={{ color: tokens.textMuted }}>{det.customerName}</span>
                        {det.bankReferenceTrackingKey && (
                          <span className="text-[10px] font-mono block" style={{ color: tokens.accentPrimary }}>
                            
                            {t('Ref:')} {det.bankReferenceTrackingKey}
                          </span>
                        )}
                      </div>
                      <div className="text-right">
                        <span className="block font-mono font-bold" style={{ color: tokens.textPrimary }}>
                          ${det.projectedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                        </span>
                        <VortexStatusBadge
                          status={det.status === 'CobradoTotal' ? 'OK' : 'WARN'}
                          labelOverride={det.status}
                        />
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};
