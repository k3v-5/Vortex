import React from 'react';
import { RefreshCw } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';

export interface TireManagementRetreadModalsProps {
  state: TireManagementState;
  onCreateSubmit: (e: React.FormEvent) => void;
  onReceiveSubmit: (e: React.FormEvent) => void;
}

export const TireManagementRetreadModals = ({
  state,
  onCreateSubmit,
  onReceiveSubmit,
}: TireManagementRetreadModalsProps) => {
  const { t } = useVortexI18n();
  const {
    showCreateRetreadModal,
    setShowCreateRetreadModal,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    tires,
    retreadForm,
    setRetreadForm,
    receiveForm,
    setReceiveForm,
  } = state;

  return (
    <>
      {showCreateRetreadModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateRetreadModal(false)}
          title={
            <span className="flex items-center gap-2">
              <RefreshCw className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              Generar Orden de Renovado Precurado
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onCreateSubmit} className="space-y-3">
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Casco a Renovar (Stock Almacén)</label>
              <VortexSelect
                value={retreadForm.tireAssetId}
                onChange={(val) => setRetreadForm({ ...retreadForm, tireAssetId: parseInt(val) })}
                options={[
                  { value: 0, label: '-- Seleccione Casco --' },
                  ...tires.filter(t => t.status === 'STOCK_ALMACEN' || t.status === 'RETIRO_PENDIENTE').map(t => ({
                    value: t.id,
                    label: `${t.tireCode} (${t.brand} ${t.model}, ${t.currentTreadDepthMm}mm, R-${t.retreadCycleCount})`,
                  })),
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Planta Renovadora Certificada</label>
              <VortexInput
                value={retreadForm.retreadSupplierName}
                onChange={(val) => setRetreadForm({ ...retreadForm, retreadSupplierName: val })}
                placeholder="Bandag Planta Monterrey / MRT"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Diseño de Banda</label>
                <VortexInput
                  value={retreadForm.treadPatternName}
                  onChange={(val) => setRetreadForm({ ...retreadForm, treadPatternName: val })}
                  placeholder="B710 FuelTech"
                  required
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Profundidad Objetivo (mm)</label>
                <VortexInput
                  type="number"
                  step="0.5"
                  value={retreadForm.targetTreadDepthMm}
                  onChange={(val) => setRetreadForm({ ...retreadForm, targetTreadDepthMm: parseFloat(val) })}
                  placeholder="20.0"
                  required
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Costo Acordado Renovado (MXN)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={retreadForm.retreadCost}
                onChange={(val) => setRetreadForm({ ...retreadForm, retreadCost: parseFloat(val) })}
                required
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Términos de Garantía</label>
              <VortexTextarea
                value={retreadForm.warrantyNotes || ''}
                onChange={(val) => setRetreadForm({ ...retreadForm, warrantyNotes: val })}
                rows={2}
                placeholder={t('Garantía de 12 meses o despegue de banda...')}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowCreateRetreadModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Enviar a Planta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReceiveRetreadModal && selectedRetreadOrder && (
        <VortexModal
          isOpen={true}
          onClose={() => {
            setShowReceiveRetreadModal(false);
            setSelectedRetreadOrder(null);
          }}
          title={
            <span className="flex items-center gap-2">
              <RefreshCw className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Recepción e Inspección de Renovado {selectedRetreadOrder.retreadFolio}
            </span>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onReceiveSubmit} className="space-y-3">
            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg border text-xs">
              
              {t('Neumático:')} <strong>{selectedRetreadOrder.tireCode}</strong> | Banda:{' '}
              <strong>{selectedRetreadOrder.treadPatternName}</strong> | Costo:{' '}
              <strong>${selectedRetreadOrder.retreadCost.toLocaleString()} MXN</strong>
            </div>

            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg">
              <VortexCheckbox
                checked={receiveForm.isCasqueApproved}
                onChange={(checked) => setReceiveForm({ ...receiveForm, isCasqueApproved: checked })}
                label="Dictamen Shearografía / Inspección: Casco Aprobado"
              />
            </div>

            {receiveForm.isCasqueApproved ? (
              <>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio Certificado de Planta</label>
                  <VortexInput
                    value={receiveForm.supplierCertificateFolio || ''}
                    onChange={(val) => setReceiveForm({ ...receiveForm, supplierCertificateFolio: val })}
                    placeholder="CERT-BANDAG-9912"
                    required
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Profundidad Real Recibida (mm)</label>
                  <VortexInput
                    type="number"
                    step="0.1"
                    value={receiveForm.actualTreadDepthMm}
                    onChange={(val) => setReceiveForm({ ...receiveForm, actualTreadDepthMm: parseFloat(val) })}
                    required
                  />
                </div>
              </>
            ) : (
              <>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-semanticCritText)] mb-1">Motivo de Rechazo Estructural (Scrap)</label>
                  <VortexInput
                    value={receiveForm.rejectionReason || ''}
                    onChange={(val) => setReceiveForm({ ...receiveForm, rejectionReason: val })}
                    placeholder="Separación de cinturones / Alambre expuesto"
                    required
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Crédito Bonificado por Casco Rechazado (MXN)</label>
                  <VortexInput
                    type="number"
                    step="0.01"
                    value={receiveForm.scrappedCasqueCreditAmount || 0}
                    onChange={(val) => setReceiveForm({ ...receiveForm, scrappedCasqueCreditAmount: parseFloat(val) })}
                  />
                </div>
              </>
            )}

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => {
                  setShowReceiveRetreadModal(false);
                  setSelectedRetreadOrder(null);
                }}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Finalizar Recepción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
