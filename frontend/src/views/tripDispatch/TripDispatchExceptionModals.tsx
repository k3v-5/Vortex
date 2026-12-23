import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  TripDispatchAuthorizationDto,
  TripDispatchExceptionDto,
  ReportDispatchExceptionDto,
  ResolveDispatchExceptionDto,
} from '../../types/modular-engine';

interface TripDispatchExceptionModalsProps {
  showExceptionModal: boolean;
  onCloseException: () => void;
  exceptionForm: ReportDispatchExceptionDto;
  setExceptionForm: React.Dispatch<React.SetStateAction<ReportDispatchExceptionDto>>;
  onSubmitException: (e: React.FormEvent) => void;
  dispatches: TripDispatchAuthorizationDto[];

  showResolveModal: boolean;
  onCloseResolve: () => void;
  resolveForm: ResolveDispatchExceptionDto;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolveDispatchExceptionDto>>;
  onSubmitResolve: (e: React.FormEvent) => void;
  selectedException: TripDispatchExceptionDto | null;
}

export const TripDispatchExceptionModals: React.FC<TripDispatchExceptionModalsProps> = ({
  showExceptionModal,
  onCloseException,
  exceptionForm,
  setExceptionForm,
  onSubmitException,
  dispatches,
  showResolveModal,
  onCloseResolve,
  resolveForm,
  setResolveForm,
  onSubmitResolve,
  selectedException,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showExceptionModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseException}
          title={<>Reportar Incidencia / Retraso</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitException} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Despacho</label>
              <VortexSelect
                value={String(exceptionForm.dispatchAuthorizationId)}
                onChange={(val) => {
                  const id = Number(val);
                  const found = dispatches.find((d) => d.id === id);
                  setExceptionForm(prev => ({
                    ...prev,
                    dispatchAuthorizationId: id,
                    dispatchFolio: found?.dispatchFolio || '',
                  }));
                }}
                options={[
                  { value: '0', label: 'Seleccione Despacho...' },
                  ...dispatches.map((d) => ({
                    value: String(d.id),
                    label: `${d.dispatchFolio} - ${d.driverFullName}`,
                  })),
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Código Incidencia
                </label>
                <VortexSelect
                  value={exceptionForm.exceptionReasonCode}
                  onChange={(val) =>
                    setExceptionForm(prev => ({ ...prev, exceptionReasonCode: val }))
                  }
                  options={[
                    { value: 'DEMORA_ANDEN', label: 'Demora en Andén' },
                    { value: 'LLANTA_BAJA', label: 'Falla Mecánica / Llanta' },
                    { value: 'TRAFICO_CARRETERA', label: 'Tráfico en Carretera' },
                    { value: 'CLIMA_ADVERSO', label: 'Clima Adverso' },
                    { value: 'REVISION_ADUANA', label: 'Retén / Aduana' },
                  ]}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                  Minutos Demora
                </label>
                <VortexInput
                  type="number"
                  required
                  value={String(exceptionForm.delayMinutes || '')}
                  onChange={(val) =>
                    setExceptionForm(prev => ({ ...prev, delayMinutes: Number(val) }))
                  }
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Descripción del Problema
              </label>
              <VortexTextarea
                required
                value={exceptionForm.description}
                onChange={(val) => setExceptionForm(prev => ({ ...prev, description: val }))}
                rows={2}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseException}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="danger" size="sm" type="submit">
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && selectedException && (
        <VortexModal
          isOpen={true}
          onClose={onCloseResolve}
          title={<>Resolver Incidencia: {selectedException.exceptionReasonCode}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitResolve} className="space-y-4">
            <div className="p-3 bg-[var(--vtx-bgElevated)] border rounded text-xs">
              <span className="font-bold text-[var(--vtx-textSecondary)] block mb-1">Causa Reportada</span>
              <p className="text-[var(--vtx-textSecondary)]">{selectedException.description}</p>
              <span className="text-[var(--vtx-semanticCritText)] font-bold block mt-1">
                Demora: {selectedException.delayMinutes} min
              </span>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Notas de Resolución / Plan de Contingencia
              </label>
              <VortexTextarea
                required
                value={resolveForm.resolutionNotes}
                onChange={(val) =>
                  setResolveForm(prev => ({ ...prev, resolutionNotes: val }))
                }
                rows={3}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton variant="secondary" size="sm" onClick={onCloseResolve}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Marcar como Resuelta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
