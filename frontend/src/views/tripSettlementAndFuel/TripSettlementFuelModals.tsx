import React from 'react';
import { Fuel, Receipt } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateFuelLoadPayload,
  FuelLoadDetails,
  SettlementFuelAuditResult,
} from '../../types/modular-engine';
import { getAuditStatusBadge } from './tripSettlementAndFuelColumns';

interface TripSettlementFuelModalsProps {
  tokens: {
    borderDefault: string;
    bgElevated: string;
    textPrimary: string;
    textSecondary: string;
    textMuted: string;
    semanticOkBg: string;
    semanticOkBorder: string;
    semanticOkText: string;
    semanticCritBg: string;
    semanticCritBorder: string;
    semanticCritText: string;
    accentPrimary: string;
  };
  loading: boolean;
  showCreateFuelModal: boolean;
  onCloseCreateFuel: () => void;
  newFuelLoad: CreateFuelLoadPayload;
  setNewFuelLoad: (val: CreateFuelLoadPayload) => void;
  onSubmitCreateFuel: (e: React.FormEvent) => void;
  showAuditModal: boolean;
  onCloseAuditModal: () => void;
  auditResult: SettlementFuelAuditResult | null;
  showFuelDetailModal: boolean;
  onCloseFuelDetailModal: () => void;
  selectedFuelDetail: FuelLoadDetails | null;
}

export const TripSettlementFuelModals: React.FC<TripSettlementFuelModalsProps> = ({
  tokens,
  loading,
  showCreateFuelModal,
  onCloseCreateFuel,
  newFuelLoad,
  setNewFuelLoad,
  onSubmitCreateFuel,
  showAuditModal,
  onCloseAuditModal,
  auditResult,
  showFuelDetailModal,
  onCloseFuelDetailModal,
  selectedFuelDetail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Create Fuel Load Modal */}
      {showCreateFuelModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseCreateFuel}
          title="Registrar Carga de Diésel"
          subtitle={t('Capturar ticket o vale de combustible con volumen, odómetro y precio.')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitCreateFuel} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Unidad / Tractor"
                type="number"
                required
                value={newFuelLoad.unitId}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, unitId: Number(val) })}
              />
              <VortexInput
                label={t('ID Operador')}
                type="number"
                required
                value={newFuelLoad.operatorId}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, operatorId: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Litros Cargados"
                type="number"
                step="0.01"
                required
                value={newFuelLoad.liters}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, liters: Number(val) })}
              />
              <VortexInput
                label="Precio por Litro ($ MXN)"
                type="number"
                step="0.01"
                required
                value={newFuelLoad.pricePerLiter}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, pricePerLiter: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Odómetro en Carga (km)"
                type="number"
                required
                value={newFuelLoad.odometerKm}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, odometerKm: Number(val) })}
              />
              <VortexSelect
                label="Fuente de Suministro"
                value={newFuelLoad.sourceType}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, sourceType: val })}
                options={[
                  { value: 'AUTOCONSUMO_PATIO', label: 'Autoconsumo Patio' },
                  { value: 'ESTACION_CONVENIO', label: 'Estación en Convenio' },
                  { value: 'VALE_EFECTIVO', label: 'Vale en Efectivo' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Nombre Estación / Patio"
                type="text"
                value={newFuelLoad.stationName || ''}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, stationName: val })}
              />
              <VortexInput
                label="No. Vale o Ticket"
                type="text"
                value={newFuelLoad.voucherNumber || ''}
                onChange={(val) => setNewFuelLoad({ ...newFuelLoad, voucherNumber: val })}
                placeholder="ej. VALE-2026-0091"
              />
            </div>

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end gap-2"
            >
              <VortexButton
                type="button"
                variant="ghost"
                size="sm"
                onClick={onCloseCreateFuel}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                icon={Fuel}
              >
                Guardar Carga
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Fuel Audit Result Modal */}
      {showAuditModal && auditResult && (
        <VortexModal
          isOpen={true}
          onClose={onCloseAuditModal}
          title="Resultado de Auditoría de Rendimiento Diésel"
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-4 text-xs">
            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="text-center p-3 rounded-xl border"
            >
              {getAuditStatusBadge(auditResult.status)}
              <p style={{ color: tokens.textSecondary }} className="mt-2 font-medium">
                {auditResult.message}
              </p>
            </div>

            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="grid grid-cols-2 gap-3 p-3 rounded-xl border"
            >
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Rendimiento Real:</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold text-sm">
                  {auditResult.actualEfficiencyKmPerLiter.toFixed(2)} km/L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Meta por Política:</span>
                <p style={{ color: tokens.accentPrimary }} className="font-mono font-bold text-sm">
                  {auditResult.targetEfficiencyKmPerLiter.toFixed(2)} km/L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Volumen Esperado:</span>
                <p style={{ color: tokens.textSecondary }} className="font-mono font-semibold">
                  {auditResult.expectedLiters.toFixed(2)} L
                </p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Volumen Real Cargado:</span>
                <p style={{ color: tokens.textSecondary }} className="font-mono font-semibold">
                  {auditResult.actualLiters.toFixed(2)} L
                </p>
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div
                style={{
                  backgroundColor: tokens.semanticCritBg,
                  borderColor: tokens.semanticCritBorder,
                  color: tokens.semanticCritText,
                }}
                className="p-3 rounded-xl border"
              >
                <span className="font-semibold block text-[11px]">Deducción por Sobreconsumo:</span>
                <p className="font-mono font-bold text-base mt-1">
                  ${auditResult.fuelDeductionAmount.toFixed(2)} MXN
                </p>
              </div>
              <div
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                  color: tokens.semanticOkText,
                }}
                className="p-3 rounded-xl border"
              >
                <span className="font-semibold block text-[11px]">Bono de Rendimiento:</span>
                <p className="font-mono font-bold text-base mt-1">
                  ${auditResult.fuelBonusAmount.toFixed(2)} MXN
                </p>
              </div>
            </div>

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end"
            >
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onCloseAuditModal}
              >
                Entendido
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Fuel Load Detail Modal */}
      {showFuelDetailModal && selectedFuelDetail && (
        <VortexModal
          isOpen={true}
          onClose={onCloseFuelDetailModal}
          title={`Detalle de Carga Diésel (${selectedFuelDetail.folio})`}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-4 text-xs">
            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="grid grid-cols-2 gap-3 p-3 rounded-xl border"
            >
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">{t('Unidad:')}</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold">{selectedFuelDetail.unitEconomicNumber}</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">{t('Operador:')}</span>
                <p style={{ color: tokens.textPrimary }} className="font-medium">{selectedFuelDetail.operatorName}</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">{t('Estación:')}</span>
                <p style={{ color: tokens.textPrimary }} className="font-medium">{selectedFuelDetail.stationName}</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Ciudad:</span>
                <p style={{ color: tokens.textPrimary }} className="font-medium">{selectedFuelDetail.stationCity}</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Volumen:</span>
                <p style={{ color: tokens.semanticOkText }} className="font-mono font-bold">{selectedFuelDetail.liters.toFixed(2)} L</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Precio / L:</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold">${selectedFuelDetail.pricePerLiter.toFixed(2)} MXN</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Importe Total:</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold">${selectedFuelDetail.totalAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN</p>
              </div>
              <div>
                <span style={{ color: tokens.textMuted }} className="block text-[11px]">Odómetro:</span>
                <p style={{ color: tokens.textPrimary }} className="font-mono font-bold">{selectedFuelDetail.odometerKm.toLocaleString()} km</p>
              </div>
            </div>

            {selectedFuelDetail.voucher && (
              <div
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
                className="p-3 border rounded-xl space-y-1.5"
              >
                <span style={{ color: tokens.textPrimary }} className="font-bold text-xs flex items-center gap-1.5">
                  <Receipt style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
                  Vale de Combustible ({selectedFuelDetail.voucher.voucherNumber})
                </span>
                <div style={{ color: tokens.textSecondary }} className="grid grid-cols-2 gap-2 text-xs">
                  <div>Litros Autorizados: <strong className="font-mono">{selectedFuelDetail.voucher.authorizedLiters} L</strong></div>
                  <div>Monto Máximo: <strong className="font-mono">${selectedFuelDetail.voucher.maxAmountAuthorized.toFixed(2)}</strong></div>
                  <div>Redimido: <strong>{selectedFuelDetail.voucher.isRedeemed ? 'Sí' : 'No'}</strong></div>
                  <div>Autorizado Por: <strong>{selectedFuelDetail.voucher.authorizedBy}</strong></div>
                </div>
              </div>
            )}

            <div
              style={{ borderColor: tokens.borderDefault }}
              className="pt-3 border-t flex justify-end"
            >
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={onCloseFuelDetailModal}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
