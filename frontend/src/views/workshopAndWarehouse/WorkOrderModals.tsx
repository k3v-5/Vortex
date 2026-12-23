import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CheckCircle2 } from 'lucide-react';
import type { WorkshopAndWarehouseFormsReturn } from './useWorkshopAndWarehouseForms';

interface WorkOrderModalsProps {
  forms: WorkshopAndWarehouseFormsReturn;
  onCreateOrder: (e: React.FormEvent) => void;
  onCompleteOrder: (e: React.FormEvent) => void;
}

export const WorkOrderModals: React.FC<WorkOrderModalsProps> = ({
  forms,
  onCreateOrder,
  onCompleteOrder,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.showOrderModal}
        title={t('Crear Nueva Orden de Mantenimiento')}
        onClose={() => forms.setShowOrderModal(false)}
      >
        <form onSubmit={onCreateOrder} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave Unidad / Tracto *"
              required
              placeholder="Ej. TR-101"
              value={forms.orderForm.unitCode}
              onChange={(val) => forms.setOrderForm({ ...forms.orderForm, unitCode: val })}
            />
            <VortexInput
              label="Remolque (Opcional)"
              placeholder="Ej. REM-02"
              value={forms.orderForm.trailerCode || ''}
              onChange={(val) => forms.setOrderForm({ ...forms.orderForm, trailerCode: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexSelect
              label="Tipo de Servicio *"
              value={forms.orderForm.workOrderType}
              onChange={(val) => forms.setOrderForm({ ...forms.orderForm, workOrderType: val })}
              options={[
                { value: 'Preventivo', label: 'Preventivo' },
                { value: 'Correctivo', label: 'Correctivo' },
                { value: 'Emergencia', label: 'Emergencia' },
              ]}
            />
            <VortexSelect
              label="Prioridad *"
              value={forms.orderForm.priority}
              onChange={(val) => forms.setOrderForm({ ...forms.orderForm, priority: val })}
              options={[
                { value: 'Baja', label: 'Baja' },
                { value: 'Media', label: 'Media' },
                { value: 'Alta', label: 'Alta' },
                { value: 'Urgente', label: 'Urgente' },
              ]}
            />
            <VortexInput
              type="number"
              label="Odómetro (KM) *"
              required
              value={forms.orderForm.odometerReading}
              onChange={(val) =>
                forms.setOrderForm({
                  ...forms.orderForm,
                  odometerReading: parseInt(val, 10) || 0,
                })
              }
            />
          </div>

          <VortexTextarea
            label="Diagnóstico Inicial y Fallas Reportadas *"
            required
            rows={3}
            placeholder={t('Describa el diagnóstico o motivo del mantenimiento...')}
            value={forms.orderForm.diagnosticNotes}
            onChange={(val) => forms.setOrderForm({ ...forms.orderForm, diagnosticNotes: val })}
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowOrderModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Crear Orden
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.showCompleteModal}
        title={`Finalizar Orden de Mantenimiento #${forms.selectedOrderToComplete?.workOrderNumber}`}
        onClose={() => forms.setShowCompleteModal(false)}
      >
        <form onSubmit={onCompleteOrder} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
            Al finalizar la orden se calcularán los costos totales de mano de obra y refacciones surtidas, y se generará la firma digital Control de auditoría del supervisor de taller.
          </p>

          <VortexTextarea
            label="Notas de Resolución y Cierre de Servicio *"
            required
            rows={3}
            value={forms.resolutionNotes}
            onChange={(val) => forms.setResolutionNotes(val)}
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowCompleteModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" icon={CheckCircle2}>
              Confirmar Cierre de Orden
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
