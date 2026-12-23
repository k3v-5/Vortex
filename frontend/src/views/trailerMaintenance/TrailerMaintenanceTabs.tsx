import React from 'react';
import {
  VortexDataTable,
  VortexButton,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import {
  TowingEquipmentDto,
  DollyCouplingAssignmentDto,
  EquipmentMaintenanceOrderDto,
  MaintenanceTaskItemDto,
  ReeferTelemetryLogDto,
  EquipmentInspectionRecordDto,
} from '../../types/modular-engine';
import { getTelemetryColumns } from './trailerMaintenanceOrderColumns';
import { TrailerMaintenanceCatalogTab } from './TrailerMaintenanceCatalogTab';
import { TrailerMaintenanceOrdersTab } from './TrailerMaintenanceOrdersTab';
import { TrailerMaintenanceTabType } from './useTrailerMaintenanceState';

interface TrailerMaintenanceTabsProps {
  activeTab: TrailerMaintenanceTabType;
  equipments: TowingEquipmentDto[];
  selectedEquipment: TowingEquipmentDto | null;
  couplings: DollyCouplingAssignmentDto[];
  orders: EquipmentMaintenanceOrderDto[];
  selectedOrder: EquipmentMaintenanceOrderDto | null;
  orderTasks: MaintenanceTaskItemDto[];
  telemetryLogs: ReeferTelemetryLogDto[];
  inspections: EquipmentInspectionRecordDto[];
  onSelectEquipment: (eq: TowingEquipmentDto) => void;
  onSelectOrder: (order: EquipmentMaintenanceOrderDto) => void;
  onDecouple: (couplingId: number) => void;
  onOpenCouplingModal: () => void;
  onOpenAddTaskModal: () => void;
  onOpenInspectionModal: () => void;
  onOpenTelemetryModal: () => void;
  onCertifyOrder: (orderId: number) => void;
  onCompleteTask: (taskId: number) => void;
}

export const TrailerMaintenanceTabs: React.FC<TrailerMaintenanceTabsProps> = ({
  activeTab,
  equipments,
  selectedEquipment,
  couplings,
  orders,
  selectedOrder,
  orderTasks,
  telemetryLogs,
  inspections,
  onSelectEquipment,
  onSelectOrder,
  onDecouple,
  onOpenCouplingModal,
  onOpenAddTaskModal,
  onOpenInspectionModal,
  onOpenTelemetryModal,
  onCertifyOrder,
  onCompleteTask,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'catalogo' && (
        <TrailerMaintenanceCatalogTab
          equipments={equipments}
          selectedEquipment={selectedEquipment}
          onSelectEquipment={onSelectEquipment}
          onOpenInspectionModal={onOpenInspectionModal}
          onOpenTelemetryModal={onOpenTelemetryModal}
        />
      )}

      {activeTab === 'couplings' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
              Acoplamientos Activos de Dollys (Configuraciones Full / Doble Articulado)
            </h2>
            <VortexButton variant="secondary" size="sm" onClick={onOpenCouplingModal}>
              ➕ Nuevo Acople Full
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {couplings.map((c) => (
              <div key={c.id} className="p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-3">
                <div className="flex items-center justify-between border-b border-[var(--vtx-borderStrong)] pb-2">
                  <span className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                    🚜 Dolly: {c.dollyCode}
                  </span>
                  <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
                    FULL ACTIVO
                  </span>
                </div>

                <div className="text-xs space-y-1.5 text-[var(--vtx-textSecondary)]">
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Remolque Delantero (1):</span>
                    <strong className="text-[var(--vtx-textPrimary)]">{c.leadTrailerCode}</strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Remolque Trasero (2):</span>
                    <strong className="text-[var(--vtx-textPrimary)]">{c.trailingTrailerCode}</strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Tractocamión Asignado:</span>
                    <strong className="text-[var(--vtx-semanticWarnText)]">{c.assignedTractorCode || 'N/A'}</strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">{t('Operador:')}</span>
                    <strong>{c.assignedOperatorName || 'No asignado'}</strong>
                  </div>
                  <div className="flex justify-between">
                    <span className="text-[var(--vtx-textMuted)]">Patio de Acople:</span>
                    <strong>{c.yardLocation}</strong>
                  </div>
                </div>

                <div className="p-2 bg-[var(--vtx-bgSurface)] rounded-lg text-[10px] text-[var(--vtx-textMuted)] space-y-1">
                  <div className="flex items-center justify-between">
                    <span>Perno Quinta Rueda:</span>
                    <span className="text-[var(--vtx-semanticOkText)] font-bold">{c.fifthWheelPinLockVerified ? 'OK' : 'FAIL'}</span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span>Cadenas de Seguridad:</span>
                    <span className="text-[var(--vtx-semanticOkText)] font-bold">{c.safetyChainsInspectionPassed ? 'OK' : 'FAIL'}</span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span>Líneas de Frenos Aire:</span>
                    <span className="text-[var(--vtx-semanticOkText)] font-bold">{c.airBrakeHoseInspectionPassed ? 'OK' : 'FAIL'}</span>
                  </div>
                </div>

                <VortexButton variant="danger" size="xs" className="w-full" onClick={() => onDecouple(c.id)}>
                  🔓 Desacoplar Equipos
                </VortexButton>
              </div>
            ))}
            {couplings.length === 0 && (
              <p className="col-span-3 text-center py-10 text-[var(--vtx-textMuted)] text-sm">
                No hay acoplamientos Full activos en este momento.
              </p>
            )}
          </div>
        </div>
      )}

      {activeTab === 'orders' && (
        <TrailerMaintenanceOrdersTab
          orders={orders}
          selectedOrder={selectedOrder}
          orderTasks={orderTasks}
          onSelectOrder={onSelectOrder}
          onOpenAddTaskModal={onOpenAddTaskModal}
          onCertifyOrder={onCertifyOrder}
          onCompleteTask={onCompleteTask}
        />
      )}

      {activeTab === 'telemetry' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
                Monitoreo de Telemetría de Frío & Termógrafo (Carrier / Thermo King)
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Historial de lecturas de sensores de temperatura en ruta y alertas por desviación.
              </p>
            </div>
            {selectedEquipment && selectedEquipment.hasReeferUnit && (
              <VortexButton variant="secondary" size="sm" onClick={onOpenTelemetryModal}>
                📡 Inyectar Telemetría
              </VortexButton>
            )}
          </div>

          <VortexDataTable<ReeferTelemetryLogDto>
            data={telemetryLogs}
            columns={getTelemetryColumns()}
            emptyMessage="No hay lecturas de telemetría de frío registradas para este equipo."
          />
        </div>
      )}

      {activeTab === 'inspections' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-sm font-bold uppercase tracking-wider text-[var(--vtx-textMuted)]">
              Bitácoras de Inspección Físico-Mecánica (NOM-035-SCT) y Seguridad Seguridad (17 Puntos)
            </h2>
            {selectedEquipment && (
              <VortexButton variant="success" size="sm" onClick={onOpenInspectionModal}>
                📋 Nueva Inspección
              </VortexButton>
            )}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {inspections.map((insp) => (
              <div key={insp.id} className="p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-3">
                <div className="flex items-center justify-between border-b border-[var(--vtx-borderStrong)] pb-2">
                  <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">{insp.inspectionFolio}</span>
                  <VortexStatusBadge status={insp.canDispatch ? 'success' : 'danger'}>
                    {insp.canDispatch ? 'AUTORIZADO DESPACHO' : 'BLOQUEADO'}
                  </VortexStatusBadge>
                </div>

                <div className="text-xs space-y-1 text-[var(--vtx-textSecondary)]">
                  <p><span className="text-[var(--vtx-textMuted)]">{t('Tipo:')}</span> {insp.inspectionType}</p>
                  <p><span className="text-[var(--vtx-textMuted)]">Inspector:</span> {insp.inspectorName}</p>
                  <p><span className="text-[var(--vtx-textMuted)]">Patio:</span> {insp.yardLocation}</p>
                  <p><span className="text-[var(--vtx-textMuted)]">Profundidad Dibujo:</span> <strong className="text-[var(--vtx-semanticOkText)]">{insp.minTreadDepthMeasuredMm} mm</strong></p>
                  <p><span className="text-[var(--vtx-textMuted)]">Seguridad 17 Puntos:</span> <strong className={insp.ctpat17PointSecurityPassed ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'}>{insp.ctpat17PointSecurityPassed ? 'Aprobado' : 'Falló'}</strong></p>
                  <p><span className="text-[var(--vtx-textMuted)]">Observaciones:</span> {insp.remarks}</p>
                </div>

                <div className="p-2 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-lg">
                  <span className="text-[10px] text-[var(--vtx-textMuted)] block uppercase font-bold">Firma Digital Seguridad</span>
                  <p className="font-mono text-[9px] text-[var(--vtx-semanticCryoText)] break-all">{insp.digitalSignatureSha256}</p>
                </div>
              </div>
            ))}
            {inspections.length === 0 && (
              <p className="col-span-3 text-center py-10 text-[var(--vtx-textMuted)] text-sm">
                No hay registros de inspección física para este equipo.
              </p>
            )}
          </div>
        </div>
      )}
    </>
  );
};
