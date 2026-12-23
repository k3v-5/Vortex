import React from 'react';
import { Sliders, Building } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CreateMaintenanceWorkshopRequest,
  CreatePredictiveMaintenancePlanRequest,
} from '../../types/modular-engine';

interface PredictiveMaintenancePlanAndWorkshopModalProps {
  showWorkshopModal: boolean;
  onCloseWorkshopModal: () => void;
  workshopForm: CreateMaintenanceWorkshopRequest;
  onWorkshopFormChange: (form: CreateMaintenanceWorkshopRequest) => void;
  onSubmitWorkshop: (e: React.FormEvent) => void;

  showPlanModal: boolean;
  onClosePlanModal: () => void;
  planForm: CreatePredictiveMaintenancePlanRequest;
  onPlanFormChange: (form: CreatePredictiveMaintenancePlanRequest) => void;
  onSubmitPlan: (e: React.FormEvent) => void;
}

export const PredictiveMaintenancePlanAndWorkshopModal: React.FC<PredictiveMaintenancePlanAndWorkshopModalProps> = ({
  showWorkshopModal,
  onCloseWorkshopModal,
  workshopForm,
  onWorkshopFormChange,
  onSubmitWorkshop,

  showPlanModal,
  onClosePlanModal,
  planForm,
  onPlanFormChange,
  onSubmitPlan,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showPlanModal && (
        <VortexModal
          isOpen={true}
          onClose={onClosePlanModal}
          title={
            <div className="flex items-center gap-2">
              <Sliders className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Nuevo Plan Preventivo & Predictivo</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitPlan} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Plan"
                required
                value={planForm.planCode}
                onChange={(val) => onPlanFormChange({ ...planForm, planCode: val })}
              />
              <VortexSelect
                label="Tipo Servicio"
                value={planForm.serviceType}
                onChange={(val) => onPlanFormChange({ ...planForm, serviceType: val })}
                options={[
                  { value: 'SERVICIO_A', label: 'Servicio A (Básico / Lubricación)' },
                  { value: 'SERVICIO_B', label: 'Servicio B (Intermedio / Filtros)' },
                  { value: 'SERVICIO_C', label: 'Servicio C (Mayor / Tren Motriz)' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre del Plan"
              required
              value={planForm.planName}
              onChange={(val) => onPlanFormChange({ ...planForm, planName: val })}
            />

            <VortexInput
              label="Familia / Modelo Motor"
              required
              value={planForm.vehicleModelFamily}
              onChange={(val) => onPlanFormChange({ ...planForm, vehicleModelFamily: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                label="Intervalo (km)"
                required
                value={planForm.intervalKm}
                onChange={(val) => onPlanFormChange({ ...planForm, intervalKm: Number(val) })}
              />
              <VortexInput
                type="number"
                label="Pre-Alerta (km)"
                required
                value={planForm.advanceWarningKm}
                onChange={(val) => onPlanFormChange({ ...planForm, advanceWarningKm: Number(val) })}
              />
            </div>

            <VortexInput
              type="number"
              label="Tolerancia de Gracia Exceso (km)"
              value={planForm.graceExcessKmAllowed}
              onChange={(val) => onPlanFormChange({ ...planForm, graceExcessKmAllowed: Number(val) })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onClosePlanModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Plan
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showWorkshopModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseWorkshopModal}
          title={
            <div className="flex items-center gap-2">
              <Building className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
              <span>Nuevo Taller Mecánico o Centro de Servicio</span>
            </div>
          }
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onSubmitWorkshop} className="space-y-4 text-sm">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Taller"
                required
                value={workshopForm.workshopCode}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, workshopCode: val })}
              />
              <VortexSelect
                label="Tipo Taller"
                value={workshopForm.workshopType}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, workshopType: val })}
                options={[
                  { value: 'PROPIO_PATIO', label: 'Propio de Patio' },
                  { value: 'EXTERNO_CONVENIO', label: 'Externo Conveniado' },
                  { value: 'AGENCIA_CONCESIONARIO', label: 'Agencia Concesionario' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre del Taller"
              required
              value={workshopForm.workshopName}
              onChange={(val) => onWorkshopFormChange({ ...workshopForm, workshopName: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Patio / Ubicación"
                value={workshopForm.yardLocation || ''}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, yardLocation: val })}
              />
              <VortexInput
                type="number"
                label="Bahías de Servicio"
                value={workshopForm.capacityBays}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, capacityBays: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                label="Tarifa Mano de Obra ($/hr)"
                value={workshopForm.hourlyLaborRate}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, hourlyLaborRate: Number(val) })}
              />
              <VortexInput
                label="Teléfono Contacto"
                value={workshopForm.contactPhone || ''}
                onChange={(val) => onWorkshopFormChange({ ...workshopForm, contactPhone: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseWorkshopModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Taller
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
