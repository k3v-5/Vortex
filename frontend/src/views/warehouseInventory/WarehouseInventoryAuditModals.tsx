import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import { PhysicalAuditType } from '../../types/modular-engine';
import { WarehouseInventoryState } from './useWarehouseInventoryState';

interface WarehouseInventoryAuditModalsProps {
  state: WarehouseInventoryState;
  reconcileColumns: VortexDataTableColumn<any>[];
  handleCreateAudit: (e: React.FormEvent) => Promise<void>;
  handleScheduleCyclicAudit: (e: React.FormEvent) => Promise<void>;
  handleReconcileSubmit: (e: React.FormEvent) => Promise<void>;
}

export const WarehouseInventoryAuditModals: React.FC<WarehouseInventoryAuditModalsProps> = ({
  state,
  reconcileColumns,
  handleCreateAudit,
  handleScheduleCyclicAudit,
  handleReconcileSubmit,
}) => {
  const { t } = useVortexI18n();
  const {
    stores,
    showCreateAuditModal,
    setShowCreateAuditModal,
    showScheduleCyclicModal,
    setShowScheduleCyclicModal,
    showReconcileModal,
    setShowReconcileModal,
    selectedAuditForReconcile,
    reconcileSupervisor,
    setReconcileSupervisor,
    newAuditForm,
    setNewAuditForm,
    scheduleAuditForm,
    setScheduleAuditForm,
  } = state;

  return (
    <>
      {showCreateAuditModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateAuditModal(false)}
          title="Programar Auditoría de Inventario Cíclica"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateAudit} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Almacén a Auditar"
                value={String(newAuditForm.warehouseStoreId)}
                onChange={(val) =>
                  setNewAuditForm({ ...newAuditForm, warehouseStoreId: Number(val) })
                }
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
              <VortexSelect
                label="Tipo de Auditoría"
                value={newAuditForm.auditType}
                onChange={(val) =>
                  setNewAuditForm({ ...newAuditForm, auditType: val as PhysicalAuditType })
                }
                options={[
                  { value: 'CyclicHighValueSku', label: 'Cíclica Artículos Críticos (A-B-C)' },
                  { value: 'FullAnnualWallToWall', label: 'Cierre Anual / Pared a Pared' },
                  { value: 'RandomSampling', label: 'Muestreo Aleatorio' },
                  { value: 'LossPreventionInvestigation', label: 'Investigación de Mermas' },
                ]}
              />
            </div>

            <VortexInput
              label={t('Auditor Responsable')}
              required
              value={newAuditForm.auditorEmployeeName}
              onChange={(val) => setNewAuditForm({ ...newAuditForm, auditorEmployeeName: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowCreateAuditModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Programar Auditoría
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReconcileModal && selectedAuditForReconcile && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileModal(false)}
          title={`Conciliación de Conteo Físico - ${selectedAuditForReconcile.auditFolio}`}
          subtitle={`Almacén: ${selectedAuditForReconcile.warehouseName} | Capture las existencias contadas`}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleReconcileSubmit} className="space-y-4">
            <VortexDataTable
              columns={reconcileColumns}
              data={selectedAuditForReconcile.items}
              emptyMessage="No hay partidas para conciliar."
            />

            <VortexInput
              label="Supervisor Autorizador de Ajustes (NIF C-4)"
              required
              value={reconcileSupervisor}
              onChange={(val) => setReconcileSupervisor(val)}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowReconcileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Conciliación & Ajustar Kardex
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScheduleCyclicModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowScheduleCyclicModal(false)}
          title="Programar Auditoría Cíclica ABC"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleScheduleCyclicAudit} className="space-y-3">
            <VortexSelect
              label="Almacén a Auditar"
              value={String(scheduleAuditForm.warehouseId)}
              onChange={(val) => setScheduleAuditForm({ ...scheduleAuditForm, warehouseId: Number(val) })}
              options={stores.map((s) => ({
                value: String(s.id),
                label: `${s.code} - ${s.name}`,
              }))}
            />

            <VortexSelect
              label="Filtro de Criticidad ABC"
              value={String(scheduleAuditForm.abcClassification)}
              onChange={(val) => setScheduleAuditForm({ ...scheduleAuditForm, abcClassification: Number(val) })}
              options={[
                { value: '1', label: 'Todos los SKUs del Almacén' },
                { value: '2', label: 'Clase A - Alta Rotación / Alto Valor' },
                { value: '3', label: 'Clase B - Rotación Media' },
                { value: '4', label: 'Clase C - Consumibles y Misceláneos' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Empleado Auditor"
                type="number"
                min={1}
                required
                value={String(scheduleAuditForm.auditorEmployeeId)}
                onChange={(val) => setScheduleAuditForm({ ...scheduleAuditForm, auditorEmployeeId: Number(val) || 0 })}
              />
              <VortexInput
                label="Auditor Interno Responsable"
                required
                value={scheduleAuditForm.auditorName}
                onChange={(val) => setScheduleAuditForm({ ...scheduleAuditForm, auditorName: val })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowScheduleCyclicModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Programar Auditoría
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
