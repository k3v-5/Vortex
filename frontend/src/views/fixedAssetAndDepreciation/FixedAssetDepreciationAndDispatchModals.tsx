import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  GenerateMonthlyDepreciationRequest,
  AssetIdleUnitMonitoringDto,
} from '../../types/modular-engine';

interface FixedAssetDepreciationAndDispatchModalsProps {
  showDepreciationModal: boolean;
  setShowDepreciationModal: (open: boolean) => void;
  handleGenerateDepreciation: (e: React.FormEvent) => Promise<void>;
  depreciationForm: GenerateMonthlyDepreciationRequest;
  setDepreciationForm: React.Dispatch<
    React.SetStateAction<GenerateMonthlyDepreciationRequest>
  >;
  showCancelDepreciationModal: boolean;
  setShowCancelDepreciationModal: (open: boolean) => void;
  handleCancelDepreciation: (e: React.FormEvent) => Promise<void>;
  cancelDepreciationReason: string;
  setCancelDepreciationReason: (val: string) => void;
  cancelDepreciationToken: string;
  setCancelDepreciationToken: (val: string) => void;
  showAuthorizeDispatchModal: boolean;
  setShowAuthorizeDispatchModal: (open: boolean) => void;
  handleAuthorizeDispatch: (e: React.FormEvent) => Promise<void>;
  selectedIdleUnit: AssetIdleUnitMonitoringDto | null;
  dispatchRemarks: string;
  setDispatchRemarks: (val: string) => void;
}

export const FixedAssetDepreciationAndDispatchModals: React.FC<
  FixedAssetDepreciationAndDispatchModalsProps
> = ({
  showDepreciationModal,
  setShowDepreciationModal,
  handleGenerateDepreciation,
  depreciationForm,
  setDepreciationForm,
  showCancelDepreciationModal,
  setShowCancelDepreciationModal,
  handleCancelDepreciation,
  cancelDepreciationReason,
  setCancelDepreciationReason,
  cancelDepreciationToken,
  setCancelDepreciationToken,
  showAuthorizeDispatchModal,
  setShowAuthorizeDispatchModal,
  handleAuthorizeDispatch,
  selectedIdleUnit,
  dispatchRemarks,
  setDispatchRemarks,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showDepreciationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDepreciationModal(false)}
          title={<>Generar Pólizas de Depreciación</>}
          maxWidthClass="max-w-md"
        >
          <form
            onSubmit={handleGenerateDepreciation}
            className="space-y-4 text-sm"
          >
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Ejercicio')}
                type="number"
                value={depreciationForm.fiscalYear}
                onChange={(val) =>
                  setDepreciationForm({
                    ...depreciationForm,
                    fiscalYear: Number(val),
                  })
                }
              />

              <VortexSelect
                label="Mes Contable"
                value={depreciationForm.fiscalPeriodMonth}
                onChange={(val) =>
                  setDepreciationForm({
                    ...depreciationForm,
                    fiscalPeriodMonth: Number(val),
                  })
                }
                options={[
                  { value: 1, label: 'Enero (01)' },
                  { value: 2, label: 'Febrero (02)' },
                  { value: 3, label: 'Marzo (03)' },
                  { value: 4, label: 'Abril (04)' },
                  { value: 5, label: 'Mayo (05)' },
                  { value: 6, label: 'Junio (06)' },
                  { value: 7, label: 'Julio (07)' },
                  { value: 8, label: 'Agosto (08)' },
                  { value: 9, label: 'Septiembre (09)' },
                  { value: 10, label: 'Octubre (10)' },
                  { value: 11, label: 'Noviembre (11)' },
                  { value: 12, label: 'Diciembre (12)' },
                ]}
              />
            </div>

            <p className="text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgCanvas)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
              Se calcularán las cuotas mensuales de amortización fiscal y contable para todos los tractocamiones, remolques y maquinaria no enajenados.
            </p>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowDepreciationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Ejecutar Cálculo & Póliza
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCancelDepreciationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancelDepreciationModal(false)}
          title={<>Cancelar Póliza de Depreciación</>}
          maxWidthClass="max-w-md"
        >
          <form
            onSubmit={handleCancelDepreciation}
            className="space-y-4 text-sm"
          >
            <VortexTextarea
              label="Motivo Contable"
              required
              rows={3}
              value={cancelDepreciationReason}
              onChange={(val) => setCancelDepreciationReason(val)}
              placeholder={t('Ajuste de vida útil por peritaje mecánico...')}
            />

            <div>
              <div className="flex items-center justify-between text-xs text-[var(--vtx-semanticWarnText)] font-semibold mb-1">
                <span>Token de Autorización</span>
              </div>
              <VortexInput
                type="text"
                placeholder="Token de autorización..."
                value={cancelDepreciationToken}
                onChange={(val) => setCancelDepreciationToken(val)}
                className="font-mono text-[var(--vtx-semanticWarnText)]"
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCancelDepreciationModal(false)}
              >
                
                {t('Volver')}
              </VortexButton>
              <VortexButton variant="danger" type="submit">
                
                {t('Cancelar Póliza')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeDispatchModal && selectedIdleUnit && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeDispatchModal(false)}
          title={<>Autorizar Despacho de Unidad</>}
          maxWidthClass="max-w-md"
        >
          <form
            onSubmit={handleAuthorizeDispatch}
            className="space-y-4 text-sm"
          >
            <div className="p-3 bg-[var(--vtx-bgCanvas)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-1">
              <div className="font-bold text-[var(--vtx-textPrimary)] text-base">
                {selectedIdleUnit.economicNumber}
              </div>
              <div className="text-xs text-[var(--vtx-textMuted)]">
                Patio: {selectedIdleUnit.yardName}
              </div>
              <div className="text-xs text-[var(--vtx-semanticWarnText)] font-semibold">
                Horas Detenido: {selectedIdleUnit.idleHours.toFixed(1)} hrs
              </div>
            </div>

            <VortexTextarea
              label="Observaciones de Despacho"
              required
              rows={3}
              value={dispatchRemarks}
              onChange={(val) => setDispatchRemarks(val)}
              placeholder={t('Motivo de salida y justificación de despacho...')}
            />

            <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowAuthorizeDispatchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Liberar & Autorizar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
