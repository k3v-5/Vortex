import React from 'react';
import { CheckCircle2 } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  ControlTowerAlertDto,
  CreateKpiTargetPayload,
  ResolveControlTowerAlertPayload,
} from '../../types/modular-engine';

interface ExecutiveBiModalsProps {
  showCreateTargetModal: boolean;
  setShowCreateTargetModal: (show: boolean) => void;
  targetForm: CreateKpiTargetPayload;
  setTargetForm: React.Dispatch<React.SetStateAction<CreateKpiTargetPayload>>;
  handleCreateTarget: (e: React.FormEvent) => Promise<void>;
  showResolveModal: boolean;
  setShowResolveModal: (show: boolean) => void;
  selectedAlert: ControlTowerAlertDto | null;
  resolveForm: ResolveControlTowerAlertPayload;
  setResolveForm: React.Dispatch<React.SetStateAction<ResolveControlTowerAlertPayload>>;
  handleResolveAlert: (e: React.FormEvent) => Promise<void>;
  opLoading: boolean;
}

export const ExecutiveBiModals: React.FC<ExecutiveBiModalsProps> = ({
  showCreateTargetModal,
  setShowCreateTargetModal,
  targetForm,
  setTargetForm,
  handleCreateTarget,
  showResolveModal,
  setShowResolveModal,
  selectedAlert,
  resolveForm,
  setResolveForm,
  handleResolveAlert,
  opLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateTargetModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTargetModal(false)}
          title={<>Nueva Meta Corporativa de KPI</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateTarget} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                Código del KPI
              </label>
              <VortexInput
                value={targetForm.kpiCode}
                onChange={(val) => setTargetForm({ ...targetForm, kpiCode: val.toUpperCase() })}
                size="sm"
                placeholder="ej. OTD_PCT, DIESEL_KM_L"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                
                {t('Nombre Descriptivo')}
              </label>
              <VortexInput
                value={targetForm.kpiName}
                onChange={(val) => setTargetForm({ ...targetForm, kpiName: val })}
                size="sm"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                  
                  {t('Categoría')}
                </label>
                <VortexSelect
                  value={targetForm.category}
                  onChange={(val) => setTargetForm({ ...targetForm, category: val })}
                  size="sm"
                  options={[
                    { value: 'OPERACIONAL', label: 'OPERACIONAL' },
                    { value: 'FINANCIERO', label: 'FINANCIERO' },
                    { value: 'FLOTA', label: 'FLOTA' },
                    { value: 'SEGURIDAD', label: 'SEGURIDAD' },
                    { value: 'FISCAL', label: 'FISCAL' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                  U.M.
                </label>
                <VortexInput
                  value={targetForm.unitOfMeasure}
                  onChange={(val) => setTargetForm({ ...targetForm, unitOfMeasure: val })}
                  size="sm"
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-2">
              <div>
                <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                  Meta
                </label>
                <VortexInput
                  type="number"
                  value={String(targetForm.targetValue)}
                  onChange={(val) =>
                    setTargetForm({ ...targetForm, targetValue: parseFloat(val) || 0 })
                  }
                  size="sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                  
                  {t('Advertencia')}
                </label>
                <VortexInput
                  type="number"
                  value={String(targetForm.warningThreshold)}
                  onChange={(val) =>
                    setTargetForm({ ...targetForm, warningThreshold: parseFloat(val) || 0 })
                  }
                  size="sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                  
                  {t('Crítico')}
                </label>
                <VortexInput
                  type="number"
                  value={String(targetForm.criticalThreshold)}
                  onChange={(val) =>
                    setTargetForm({ ...targetForm, criticalThreshold: parseFloat(val) || 0 })
                  }
                  size="sm"
                />
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="ghost"
                onClick={() => setShowCreateTargetModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={opLoading} disabled={opLoading}
              >
                Guardar Meta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveModal && selectedAlert && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowResolveModal(false)}
          title={<>Dictamen y Remediación de Alerta</>}
          maxWidthClass="max-w-lg"
        >
          <div className="p-3 bg-[color:var(--vtx-bgSubtle)] border border-[color:var(--vtx-borderDefault)] rounded-lg text-xs space-y-1 mb-4">
            <p className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedAlert.title}</p>
            <p className="text-[color:var(--vtx-textSecondary)]">{selectedAlert.description}</p>
          </div>

          <form onSubmit={handleResolveAlert} className="space-y-4">
            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                Acción Operativa Ejecutada
              </label>
              <VortexInput
                value={resolveForm.actionTaken}
                onChange={(val) => setResolveForm({ ...resolveForm, actionTaken: val })}
                placeholder="ej. Reasignación de tractor en rampa, confirmación con custodio armado"
                size="sm"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
                Notas de Resolución y Cierre
              </label>
              <VortexTextarea
                rows={3}
                value={resolveForm.resolutionNotes}
                onChange={(val) => setResolveForm({ ...resolveForm, resolutionNotes: val })}
                placeholder={t('Dictamen formal emitido por la Torre de Control...')}
                size="sm"
              />
            </div>

            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="ghost"
                onClick={() => setShowResolveModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={opLoading} disabled={opLoading}
              >
                <CheckCircle2 className="w-4 h-4 mr-1.5" /> Cerrar Alerta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
