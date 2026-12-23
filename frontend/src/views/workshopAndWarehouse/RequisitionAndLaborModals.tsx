import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { Clock } from 'lucide-react';
import type { WorkshopAndWarehouseFormsReturn } from './useWorkshopAndWarehouseForms';

interface RequisitionAndLaborModalsProps {
  forms: WorkshopAndWarehouseFormsReturn;
  onRequestPart: (e: React.FormEvent) => void;
  onRecordLabor: (e: React.FormEvent) => void;
}

export const RequisitionAndLaborModals: React.FC<RequisitionAndLaborModalsProps> = ({
  forms,
  onRequestPart,
  onRecordLabor,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.showRequisitionModal}
        title="Requisitar Refacción para Orden de Trabajo"
        onClose={() => forms.setShowRequisitionModal(false)}
      >
        <form onSubmit={onRequestPart} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave Refacción *"
              required
              placeholder="Ej. FILT-ACE-01"
              value={forms.requisitionForm.productCode}
              onChange={(val) =>
                forms.setRequisitionForm({ ...forms.requisitionForm, productCode: val })
              }
            />
            <VortexInput
              label="Ubicación Bodega *"
              required
              value={forms.requisitionForm.warehouseLocationCode}
              onChange={(val) =>
                forms.setRequisitionForm({ ...forms.requisitionForm, warehouseLocationCode: val })
              }
            />
          </div>

          <VortexInput
            label="Descripción de la Refacción *"
            required
            placeholder={t('Ej. Filtro de Aceite Sintético Fleetguard')}
            value={forms.requisitionForm.partDescription}
            onChange={(val) =>
              forms.setRequisitionForm({ ...forms.requisitionForm, partDescription: val })
            }
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              type="number"
              step="0.01"
              label="Cantidad Solicitada *"
              required
              value={forms.requisitionForm.quantityRequested}
              onChange={(val) =>
                forms.setRequisitionForm({
                  ...forms.requisitionForm,
                  quantityRequested: parseFloat(val) || 1,
                })
              }
            />
            <VortexInput
              type="number"
              step="0.01"
              label="Costo Unitario ($) *"
              required
              value={forms.requisitionForm.unitCost}
              onChange={(val) =>
                forms.setRequisitionForm({
                  ...forms.requisitionForm,
                  unitCost: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowRequisitionModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Solicitar Parte
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.showLaborModal}
        title="Registrar Mano de Obra y Horas Hombre"
        onClose={() => forms.setShowLaborModal(false)}
      >
        <form onSubmit={onRecordLabor} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre del Mecánico *"
              required
              placeholder="Ej. Juan Pérez"
              value={forms.laborForm.mechanicName}
              onChange={(val) =>
                forms.setLaborForm({ ...forms.laborForm, mechanicName: val })
              }
            />
            <VortexSelect
              label="Especialidad / Categoría *"
              value={forms.laborForm.category}
              onChange={(val) => forms.setLaborForm({ ...forms.laborForm, category: val })}
              options={[
                { value: 'Mecanica', label: 'Mecánica' },
                { value: 'Electrica', label: 'Eléctrica' },
                { value: 'Neumatica', label: 'Neumática' },
                { value: 'Soldadura', label: 'Soldadura' },
                { value: 'Hojalateria', label: 'Hojalatería' },
              ]}
            />
          </div>

          <VortexInput
            label="Descripción de la Labor *"
            required
            placeholder={t('Ej. Desmontaje, revisión y calibración de inyectores')}
            value={forms.laborForm.actionDescription}
            onChange={(val) =>
              forms.setLaborForm({ ...forms.laborForm, actionDescription: val })
            }
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              type="number"
              step="0.5"
              label="Horas Invertidas *"
              required
              value={forms.laborForm.hoursSpent}
              onChange={(val) =>
                forms.setLaborForm({
                  ...forms.laborForm,
                  hoursSpent: parseFloat(val) || 1,
                })
              }
            />
            <VortexInput
              type="number"
              step="10"
              label="Tarifa Horaria ($/hr) *"
              required
              value={forms.laborForm.hourlyRate ?? 180}
              onChange={(val) =>
                forms.setLaborForm({
                  ...forms.laborForm,
                  hourlyRate: parseFloat(val) || 180,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowLaborModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" icon={Clock}>
              Registrar Labor
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
