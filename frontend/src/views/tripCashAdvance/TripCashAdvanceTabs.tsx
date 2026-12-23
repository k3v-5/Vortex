import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexTabs,
  VortexDataTable,
  VortexButton,
} from '../../components/vortex';
import { TripCashAdvanceState } from './useTripCashAdvanceState';
import {
  getAdvancesColumns,
  getBatchesColumns,
  getVendorsColumns,
  TripCashAdvanceColumnsHandlers,
} from './tripCashAdvanceColumns';
import {
  getTeamColumns,
  getPoliciesColumns,
  getAuditLogsColumns,
} from './tripCashAdvanceSecondaryColumns';

interface TripCashAdvanceTabsProps {
  state: TripCashAdvanceState;
  handlers: TripCashAdvanceColumnsHandlers;
}

export const TripCashAdvanceTabs: React.FC<TripCashAdvanceTabsProps> = ({
  state,
  handlers,
}) => {
  const tabs = [
    { id: 'operadores', label: 'Anticipos Operadores' },
    { id: 'lotes', label: 'Lotes de Dispersión' },
    { id: 'proveedores', label: 'Terceros Permisionarios' },
    { id: 'team', label: 'Team Drivers' },
    { id: 'politicas', label: 'Tabulador de Rutas' },
    { id: 'auditoria', label: 'Bitácora de Auditoría' },
  ];

  const advancesColumns = getAdvancesColumns(handlers);
  const batchesColumns = getBatchesColumns(handlers);
  const vendorsColumns = getVendorsColumns(handlers);
  const teamColumns = getTeamColumns(handlers);
  const policiesColumns = getPoliciesColumns();
  const auditLogsColumns = getAuditLogsColumns();

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabs}
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as any)}
      />

      {state.activeTab === 'operadores' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Anticipos Operativos de Viaje a Operadores</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Solicitud, control de topes y autorización digital de viáticos</p>
            </div>
            <div className="flex gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => state.setIsNewBatchModalOpen(true)}
              >
                Generar Lote Bancario
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setIsNewAdvanceModalOpen(true)}
                icon={Plus}
              >
                Nuevo Anticipo
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={state.advances}
            columns={advancesColumns}
            emptyMessage="No hay anticipos operativos pendientes o registrados."
          />
        </div>
      )}

      {state.activeTab === 'lotes' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Lotes de Dispersión Electrónica y Layouts Bancarios</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Generación de archivos bancarios masivos SPEI y conciliación de acuses</p>
            </div>
          </div>

          <VortexDataTable
            data={state.batches}
            columns={batchesColumns}
            emptyMessage="No se han generado lotes de dispersión bancaria."
          />
        </div>
      )}

      {state.activeTab === 'proveedores' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Anticipos de Flete a Proveedores y Permisionarios</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Control de pagos anticipados para viajes subcontratados con validación CLABE</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setIsNewVendorAdvanceModalOpen(true)}
              icon={Plus}
            >
              Nuevo Anticipo Proveedor
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.vendors}
            columns={vendorsColumns}
            emptyMessage="No hay anticipos a proveedores registrados."
          />
        </div>
      )}

      {state.activeTab === 'team' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Distribución de Anticipos para Parejas de Operadores (Team Driving)</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Prorrateo y liquidación mancomunada de gastos de ruta transfronteriza</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setIsNewTeamSettlementModalOpen(true)}
              icon={Plus}
            >
              Nueva Deducción Team
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.teamSettlements}
            columns={teamColumns}
            emptyMessage="No hay liquidaciones team driver registradas."
          />
        </div>
      )}

      {state.activeTab === 'politicas' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Tabulador de Anticipos Fijos por Ruta</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Parámetros presupuestales y topes máximos por configuración vehicular</p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setIsNewPolicyModalOpen(true)}
              icon={Plus}
            >
              Nuevo Tabulador de Ruta
            </VortexButton>
          </div>

          <VortexDataTable
            data={state.fixedPolicies}
            columns={policiesColumns}
            emptyMessage="No hay tabuladores de anticipos fijos configurados."
          />
        </div>
      )}

      {state.activeTab === 'auditoria' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora Transaccional y Pistas de Auditoría</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Registro inmutable de solicitudes, autorizaciones, dispersiones y conciliaciones</p>
            </div>
          </div>

          <VortexDataTable
            data={state.auditLogs}
            columns={auditLogsColumns}
            emptyMessage="No hay registros de auditoría disponibles."
          />
        </div>
      )}
    </div>
  );
};
