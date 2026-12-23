import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import type { useWarehousePartsForms } from './useWarehousePartsForms';
import type { useWarehousePartsOperations } from './useWarehousePartsOperations';

interface CatalogAndRequisitionModalsProps {
  forms: ReturnType<typeof useWarehousePartsForms>;
  ops: ReturnType<typeof useWarehousePartsOperations>;
}

export const WarehousePartsCatalogAndRequisitionModals: React.FC<CatalogAndRequisitionModalsProps> = ({
  forms,
  ops,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      <VortexModal
        isOpen={forms.isNewPartModalOpen}
        onClose={() => forms.setIsNewPartModalOpen(false)}
        title="Registrar Nueva Refacción en Catálogo"
        subtitle={t('Alta en catálogo maestro con stock mínimo y políticas de control')}
        badgeCode="ALM-NVA-REF"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewPartModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleCreatePart()}>
              Guardar Refacción
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleCreatePart} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexInput
            label="Número de Parte"
            required
            value={forms.newPartForm.partNumber}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, partNumber: val })}
            placeholder="Ej. FIL-ACE-099"
          />

          <VortexSelect
            label={t('Categoría')}
            value={forms.newPartForm.category}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, category: val })}
            options={[
              { value: 'FRENOS', label: 'FRENOS' },
              { value: 'FILTRACION', label: 'FILTRACION' },
              { value: 'LUBRICANTES', label: 'LUBRICANTES' },
              { value: 'SUSPENSION', label: 'SUSPENSION' },
              { value: 'ELECTRICO', label: 'ELECTRICO' },
              { value: 'MOTOR', label: 'MOTOR' },
            ]}
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Descripción de la Refacción"
              required
              value={forms.newPartForm.description}
              onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, description: val })}
              placeholder={t('Descripción completa de la pieza')}
            />
          </div>

          <VortexInput
            type="number"
            label="Stock Actual"
            value={String(forms.newPartForm.currentStock)}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, currentStock: Number(val) })}
          />

          <VortexInput
            type="number"
            label="Stock Mínimo"
            value={String(forms.newPartForm.minimumStock)}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, minimumStock: Number(val) })}
          />

          <VortexInput
            type="number"
            label="Punto de Reorden"
            value={String(forms.newPartForm.reorderPoint)}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, reorderPoint: Number(val) })}
          />

          <VortexInput
            type="number"
            step="0.01"
            label="Costo Unitario Promedio (MXN)"
            value={String(forms.newPartForm.averageUnitCost)}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, averageUnitCost: Number(val) })}
          />

          <VortexInput
            label="Ubicación (Pasillo/Anaquel)"
            value={forms.newPartForm.binLocation}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, binLocation: val })}
            placeholder="Ej. P-02-B-04"
          />

          <VortexInput
            label={t('Unidad de Medida')}
            value={forms.newPartForm.unitOfMeasure}
            onChange={(val) => forms.setNewPartForm({ ...forms.newPartForm, unitOfMeasure: val })}
          />

          <div className="flex items-center gap-2 mt-2">
            <VortexCheckbox
              checked={forms.newPartForm.isConsignment}
              onChange={(checked) => forms.setNewPartForm({ ...forms.newPartForm, isConsignment: checked })}
              label="Es material en consignación"
            />
          </div>

          <div className="flex items-center gap-2 mt-2">
            <VortexCheckbox
              checked={forms.newPartForm.requiresSerialNumberTracking}
              onChange={(checked) =>
                forms.setNewPartForm({ ...forms.newPartForm, requiresSerialNumberTracking: checked })
              }
              label="Requiere número de serie obligatorio"
            />
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isNewRequisitionModalOpen}
        onClose={() => forms.setIsNewRequisitionModalOpen(false)}
        title={t('Crear Requisición de Refacciones')}
        subtitle="Solicitud de material vinculado a orden de mantenimiento vehicular"
        badgeCode="ALM-NVA-REQ"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewRequisitionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleCreateRequisition()}>
              Emitir Requisición
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleCreateRequisition} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexInput
            label="Orden de Trabajo Folio"
            value={forms.newRequisitionForm.workOrderFolio || ''}
            onChange={(val) => forms.setNewRequisitionForm({ ...forms.newRequisitionForm, workOrderFolio: val })}
            placeholder="Ej. OT-2026-0045"
          />

          <VortexInput
            label="Unidad Económico"
            value={forms.newRequisitionForm.unitEconomicNumber || ''}
            onChange={(val) => forms.setNewRequisitionForm({ ...forms.newRequisitionForm, unitEconomicNumber: val })}
            placeholder="Ej. TR-108"
          />

          <VortexInput
            label="Solicitado Por"
            required
            value={forms.newRequisitionForm.requestedBy}
            onChange={(val) => forms.setNewRequisitionForm({ ...forms.newRequisitionForm, requestedBy: val })}
          />

          <VortexSelect
            label={t('Prioridad')}
            value={forms.newRequisitionForm.priority}
            onChange={(val) => forms.setNewRequisitionForm({ ...forms.newRequisitionForm, priority: val })}
            options={[
              { value: 'NORMAL', label: 'NORMAL' },
              { value: 'MEDIA', label: 'MEDIA' },
              { value: 'ALTA', label: 'ALTA' },
              { value: 'URGENTE', label: 'URGENTE' },
            ]}
          />

          <div className="md:col-span-2">
            <VortexTextarea
              label={t('Notas / Justificación')}
              rows={2}
              value={forms.newRequisitionForm.notes}
              onChange={(val) => forms.setNewRequisitionForm({ ...forms.newRequisitionForm, notes: val })}
            />
          </div>
        </form>
      </VortexModal>

      {forms.detailModalItem && (
        <VortexModal
          isOpen={true}
          onClose={() => forms.setDetailModalItem(null)}
          title={forms.detailModalItem.title}
          subtitle={t('Información detallada del registro operativo')}
          badgeCode="ALM-DET"
          footer={
            <div className="flex justify-end">
              <VortexButton variant="secondary" onClick={() => forms.setDetailModalItem(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          }
        >
          <div
            className="p-4 rounded border text-xs font-mono max-h-96 overflow-y-auto space-y-2"
            style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
          >
            {Object.entries(forms.detailModalItem.data).map(([key, val]) => (
              <div key={key} className="flex justify-between border-b pb-1" style={{ borderColor: tokens.borderDefault }}>
                <span className="font-semibold opacity-75">{key}:</span>
                <span className="text-right truncate max-w-xs">{typeof val === 'object' ? JSON.stringify(val) : String(val)}</span>
              </div>
            ))}
          </div>
        </VortexModal>
      )}
    </>
  );
};
