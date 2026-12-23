import React from 'react';
import { VortexBlockShell, VortexDataTable, VortexDataTableColumn, useVortexI18n } from '../../components/vortex';
import {
  EdiTransactionBatchDto,
  EdiTransactionErrorDto,
  FreightOrderPlanHeaderDto,
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto,
  CustomerFreightOrderDto
} from '../../types/modular-engine';
import { AdvancedFreightOrdersTab } from './types';

interface AdvancedFreightOrderTabsContentProps {
  activeTab: AdvancedFreightOrdersTab;
  selectedBatchId: number | null;
  filteredEdiBatches: EdiTransactionBatchDto[];
  batchColumns: VortexDataTableColumn<EdiTransactionBatchDto>[];
  ediErrors: EdiTransactionErrorDto[];
  errorColumns: VortexDataTableColumn<EdiTransactionErrorDto>[];
  filteredLoadPlans: FreightOrderPlanHeaderDto[];
  loadPlanColumns: VortexDataTableColumn<FreightOrderPlanHeaderDto>[];
  pendingDispatch: CustomerFreightOrderDto[];
  pendingDispatchColumns: VortexDataTableColumn<CustomerFreightOrderDto>[];
  filteredExtraCharges: FreightOrderAdditionalChargeRequestDto[];
  extraChargeColumns: VortexDataTableColumn<FreightOrderAdditionalChargeRequestDto>[];
  filteredAuditItems: FreightOrderDispatchAuditItemDto[];
  auditItemColumns: VortexDataTableColumn<FreightOrderDispatchAuditItemDto>[];
}

export const AdvancedFreightOrderTabsContent: React.FC<AdvancedFreightOrderTabsContentProps> = ({
  activeTab,
  selectedBatchId,
  filteredEdiBatches,
  batchColumns,
  ediErrors,
  errorColumns,
  filteredLoadPlans,
  loadPlanColumns,
  pendingDispatch,
  pendingDispatchColumns,
  filteredExtraCharges,
  extraChargeColumns,
  filteredAuditItems,
  auditItemColumns
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'ediBatches' && (
        <div className="space-y-6">
          <VortexBlockShell
            code="ORD-EDI-01"
            businessRulesKey="fleet"
            title={t('Lotes de Transmisión EDI 204/214/210 y Archivos SOIS')}
            subtitle="Recepción y validación sintáctica de transacciones logísticas normalizadas"
          >
            <VortexDataTable
              data={filteredEdiBatches}
              columns={batchColumns}
              emptyMessage="No se han recibido o procesado transmisiones EDI o archivos SOIS en el periodo."
            />
          </VortexBlockShell>

          {selectedBatchId && (
            <VortexBlockShell
              code="ORD-EDI-02"
              title={`Bitácora de Inconsistencias y Errores del Lote Seleccionado (ID: ${selectedBatchId})`}
              subtitle="Segmentos con inconsistencias de formato, folios duplicados o datos faltantes"
            >
              <VortexDataTable
                data={ediErrors}
                columns={errorColumns}
                emptyMessage="El lote no presenta inconsistencias ni errores pendientes de solventar."
              />
            </VortexBlockShell>
          )}
        </div>
      )}

      {activeTab === 'loadPlans' && (
        <VortexBlockShell
          code="ORD-PLN-01"
          title="Programación y Ejecución de Planes Maestros de Carga"
          subtitle={t('Consolidación de embarques masivos por ruta, ventanas de cita y cliente')}
        >
          <VortexDataTable
            data={filteredLoadPlans}
            columns={loadPlanColumns}
            emptyMessage="Cree un nuevo plan maestro para calendarizar embarques y generar pedidos de flete masivos."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'pendingDispatch' && (
        <VortexBlockShell
          code="ORD-DSP-01"
          title={t('Monitor Operativo de Pedidos Pendientes de Asignar a Tráfico y Despacho')}
          subtitle="Órdenes confirmadas en espera de asignación de tractocamión, remolque y operador"
        >
          <VortexDataTable
            data={pendingDispatch}
            columns={pendingDispatchColumns}
            emptyMessage="No hay pedidos pendientes de asignar."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'extraCharges' && (
        <VortexBlockShell
          code="ORD-CHG-01"
          title="Solicitud y Autorización de Cargos Adicionales y Accesorios a Pedidos"
          subtitle={t('Gestión de sobreestadías, maniobras de carga/descarga y conceptos extraordinarios')}
        >
          <VortexDataTable
            data={filteredExtraCharges}
            columns={extraChargeColumns}
            emptyMessage="No se encuentran solicitudes de cargos accesorios, demoras o servicios extraordinarios."
          />
        </VortexBlockShell>
      )}

      {activeTab === 'auditReport' && (
        <VortexBlockShell
          code="ORD-AUD-01"
          title={t('Auditoría de Despachos sin Orden de Compra (PO) y Pedidos Desligados de Facturas')}
          subtitle={t('Control preventivo de riesgos de cobranza y cumplimiento de trazabilidad')}
        >
          <VortexDataTable
            data={filteredAuditItems}
            columns={auditItemColumns}
            emptyMessage="No existen anomalías de pedidos despachados sin PO o desligados de factura fiscal."
          />
        </VortexBlockShell>
      )}
    </>
  );
};
