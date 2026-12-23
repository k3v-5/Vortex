import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import {
  EquipmentMaintenanceOrderDto,
  MaintenanceTaskItemDto,
} from '../../types/modular-engine';

interface TrailerMaintenanceOrdersTabProps {
  orders: EquipmentMaintenanceOrderDto[];
  selectedOrder: EquipmentMaintenanceOrderDto | null;
  orderTasks: MaintenanceTaskItemDto[];
  onSelectOrder: (order: EquipmentMaintenanceOrderDto) => void;
  onOpenAddTaskModal: () => void;
  onCertifyOrder: (orderId: number) => void;
  onCompleteTask: (taskId: number) => void;
}

export const TrailerMaintenanceOrdersTab: React.FC<TrailerMaintenanceOrdersTabProps> = ({
  orders,
  selectedOrder,
  orderTasks,
  onSelectOrder,
  onOpenAddTaskModal,
  onCertifyOrder,
  onCompleteTask,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="lg:col-span-2 space-y-3">
        <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
          Órdenes de Servicio y Taller
        </h2>
        <div className="space-y-2">
          {orders.map((o) => {
            const isSelected = selectedOrder?.id === o.id;
            return (
              <div
                key={o.id}
                onClick={() => onSelectOrder(o)}
                className={`p-4 rounded-xl border cursor-pointer transition ${
                  isSelected
                    ? 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] shadow'
                    : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)] hover:bg-[var(--vtx-bgSubtle)]'
                }`}
              >
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">{o.folio}</span>
                    <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
                      {o.equipmentCode}
                    </span>
                    <span className="px-2 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                      {o.orderType}
                    </span>
                  </div>
                  <span
                    className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
                      o.status === 'ClosedBilled'
                        ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                        : o.status === 'CompletedQualityCheck'
                        ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
                        : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                    }`}
                  >
                    {o.status}
                  </span>
                </div>

                <p className="text-xs text-[var(--vtx-textMuted)] mt-2 line-clamp-1">{o.reportedDefectDescription}</p>

                <div className="flex items-center justify-between mt-3 text-xs text-[var(--vtx-textMuted)] pt-2 border-t border-[var(--vtx-borderStrong)]">
                  <span>{vt('Ubicación:')} <strong className="text-[var(--vtx-textSecondary)]">{o.workshopLocation}</strong></span>
                  <span>Total Real: <strong className="text-[var(--vtx-semanticOkText)]">${o.totalActualCostMxn.toLocaleString()} MXN</strong></span>
                </div>
              </div>
            );
          })}
          {orders.length === 0 && (
            <p className="text-center py-10 text-[var(--vtx-textMuted)] text-sm">
              No hay órdenes de mantenimiento registradas.
            </p>
          )}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-4">
        <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
          Detalle de Orden y Tareas
        </h2>
        {selectedOrder ? (
          <div className="space-y-4 text-xs">
            <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl">
              <div className="flex justify-between items-center">
                <strong className="text-[var(--vtx-textPrimary)] text-sm">{selectedOrder.folio}</strong>
                <span className="text-[var(--vtx-textMuted)]">{selectedOrder.status}</span>
              </div>
              <p className="text-[var(--vtx-textMuted)] mt-1">{vt('Equipo:')} <strong className="text-[var(--vtx-textPrimary)]">{selectedOrder.equipmentCode}</strong></p>
            </div>

            <div className="grid grid-cols-2 gap-2 text-[var(--vtx-textSecondary)]">
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Mano de Obra:</span>
                <strong>${selectedOrder.actualLaborCostMxn.toLocaleString()} MXN</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Refacciones / Partes:</span>
                <strong>${selectedOrder.actualSparePartsCostMxn.toLocaleString()} MXN</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Llantas / Insumos:</span>
                <strong>${selectedOrder.actualTiresCostMxn.toLocaleString()} MXN</strong>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Costo Total:</span>
                <strong className="text-[var(--vtx-semanticOkText)] text-sm">${selectedOrder.totalActualCostMxn.toLocaleString()} MXN</strong>
              </div>
            </div>

            <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderStrong)]">
              <div className="flex items-center justify-between">
                <span className="font-bold text-[var(--vtx-textSecondary)]">Tareas en Taller ({orderTasks.length})</span>
                <VortexButton variant="primary" size="xs" onClick={onOpenAddTaskModal}>
                  ➕ Tarea
                </VortexButton>
              </div>
              <div className="space-y-1.5 max-h-48 overflow-y-auto">
                {orderTasks.map((t) => (
                  <div
                    key={t.id}
                    className="p-2 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-lg flex items-center justify-between"
                  >
                    <div>
                      <p className="font-semibold text-[var(--vtx-textPrimary)]">{t.taskName}</p>
                      <p className="text-[10px] text-[var(--vtx-textMuted)]">{t.taskCategory} - {t.actualLaborMinutes} min - ${t.costLaborMxn + t.costPartsMxn} MXN</p>
                    </div>
                    {t.isCompleted ? (
                      <span className="text-[var(--vtx-semanticOkText)] text-xs font-bold">✓ Lista</span>
                    ) : (
                      <VortexButton variant="success" size="xs" onClick={() => onCompleteTask(t.id)}>
                        Concluir
                      </VortexButton>
                    )}
                  </div>
                ))}
              </div>
            </div>

            {selectedOrder.status !== 'ClosedBilled' ? (
              <VortexButton
                variant="success"
                size="sm"
                className="w-full font-bold shadow"
                onClick={() => onCertifyOrder(selectedOrder.id)}
              >
                🔐 Certificar y Cerrar Orden
              </VortexButton>
            ) : (
              <div className="p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-lg">
                <span className="text-[10px] text-[var(--vtx-textMuted)] uppercase font-bold block">Sello de Certificación Control</span>
                <p className="font-mono text-[10px] text-[var(--vtx-semanticCryoText)] break-all">{selectedOrder.certificationDigitalSealSha256}</p>
              </div>
            )}
          </div>
        ) : (
          <p className="text-sm text-[var(--vtx-textMuted)]">Seleccione una orden para ver tareas y costos.</p>
        )}
      </div>
    </div>
  );
};
