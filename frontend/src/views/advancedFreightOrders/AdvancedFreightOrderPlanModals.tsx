import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexDataTable, useVortexI18n } from '../../components/vortex';
import {
  FreightOrderPlanHeaderDto,
  CreateFreightOrderPlanRequest
} from '../../types/modular-engine';
import { planItemColumns } from './advancedFreightOrderColumns';

interface AdvancedFreightOrderPlanModalsProps {
  showCreatePlanModal: boolean;
  setShowCreatePlanModal: (show: boolean) => void;
  createPlanForm: CreateFreightOrderPlanRequest;
  setCreatePlanForm: React.Dispatch<React.SetStateAction<CreateFreightOrderPlanRequest>>;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;
  showPlanItemsModal: boolean;
  setShowPlanItemsModal: (show: boolean) => void;
  selectedPlanForDetails: FreightOrderPlanHeaderDto | null;
}

export const AdvancedFreightOrderPlanModals: React.FC<AdvancedFreightOrderPlanModalsProps> = ({
  showCreatePlanModal,
  setShowCreatePlanModal,
  createPlanForm,
  setCreatePlanForm,
  handleCreatePlan,
  showPlanItemsModal,
  setShowPlanItemsModal,
  selectedPlanForDetails
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCreatePlanModal}
        onClose={() => setShowCreatePlanModal(false)}
        title={t('Crear Nuevo Plan Maestro de Carga')}
      >
        <form onSubmit={handleCreatePlan} className="space-y-4">
          <VortexInput
            label="Nombre Descriptivo del Plan *"
            required
            placeholder="ej. PLAN SEMANAL RAMOS ARIZPE - SILAO NOV 2026"
            value={createPlanForm.planName}
            onChange={(val) => setCreatePlanForm({ ...createPlanForm, planName: val })}
          />

          <VortexInput
            label="Cliente Comercial *"
            required
            placeholder="ej. GENERAL MOTORS DE MEXICO"
            value={createPlanForm.commercialAccountName}
            onChange={(val) => setCreatePlanForm({ ...createPlanForm, commercialAccountName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Hub Origen *"
              required
              placeholder="ej. HUB MONTERREY"
              value={createPlanForm.originHubName}
              onChange={(val) => setCreatePlanForm({ ...createPlanForm, originHubName: val })}
            />
            <VortexInput
              label="Hub Destino *"
              required
              placeholder="ej. PLANTA QUERETARO"
              value={createPlanForm.destinationHubName}
              onChange={(val) => setCreatePlanForm({ ...createPlanForm, destinationHubName: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              type="date"
              label="Fecha Inicio Programada *"
              required
              value={createPlanForm.programmedStartDateUtc}
              onChange={(val) => setCreatePlanForm({ ...createPlanForm, programmedStartDateUtc: val })}
            />
            <VortexInput
              type="date"
              label="Fecha Fin Programada *"
              required
              value={createPlanForm.programmedEndDateUtc}
              onChange={(val) => setCreatePlanForm({ ...createPlanForm, programmedEndDateUtc: val })}
            />
          </div>

          <VortexTextarea
            label="Instrucciones Especiales de Operación"
            rows={2}
            placeholder={t('Custodia armada obligatoria, monitoreo de temperatura, etc.')}
            value={createPlanForm.specialOperatingInstructions ?? ''}
            onChange={(val) => setCreatePlanForm({ ...createPlanForm, specialOperatingInstructions: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowCreatePlanModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Plan de Carga
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showPlanItemsModal}
        onClose={() => setShowPlanItemsModal(false)}
        title={`Partidas del Plan de Carga (${selectedPlanForDetails?.planFolio})`}
      >
        <div className="space-y-4">
          <VortexDataTable
            data={selectedPlanForDetails?.items || []}
            columns={planItemColumns}
            emptyMessage="No hay partidas registradas en el plan de carga."
          />
          <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowPlanItemsModal(false)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
