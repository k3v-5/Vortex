import { useMemo } from 'react';
import {
  FileCheck,
  RefreshCw,
  Plus,
} from 'lucide-react';
import {
  VortexDataTable,
  VortexButton,
} from '../../components/vortex';
import { VehicleTireInspectionLogDto, VehicleTireRetreadOrderDto } from '../../types/modular-engine';
import { TireManagementState } from './useTireManagementState';
import { useTireManagementOperations } from './useTireManagementOperations';
import { createTireColumns, createInspectionColumns } from './tireManagementColumns';
import { createRetreadColumns } from './tireManagementSecondaryColumns';
import { TireManagementInventoryTab } from './TireManagementInventoryTab';
import { TireManagementMountingTab } from './TireManagementMountingTab';
import { TireManagementTpmsTab } from './TireManagementTpmsTab';

export interface TireManagementTabsProps {
  state: TireManagementState;
  operations: ReturnType<typeof useTireManagementOperations>;
}

export const TireManagementTabs = ({
  state,
  operations,
}: TireManagementTabsProps) => {
  const {
    activeTab,
    setActiveTab,
    tires,
    inspections,
    retreadOrders,
    searchTerm,
    setSelectedTire,
    setShowDismountModal,
    setShowInspectionModal,
    setShowCreateRetreadModal,
    setSelectedRetreadOrder,
    setShowReceiveRetreadModal,
    setMountForm,
    setInspectionForm,
  } = state;

  const tireColumns = useMemo(
    () =>
      createTireColumns({
        onDismount: (tire) => {
          setSelectedTire(tire);
          setShowDismountModal(true);
        },
        onMount: (tireId) => {
          setMountForm((prev) => ({ ...prev, tireAssetId: tireId }));
          setActiveTab('mounting');
        },
        onInspect: (tireId) => {
          setInspectionForm((prev) => ({ ...prev, tireAssetId: tireId }));
          setShowInspectionModal(true);
        },
      }),
    [setSelectedTire, setShowDismountModal, setMountForm, setActiveTab, setInspectionForm, setShowInspectionModal]
  );

  const inspectionColumns = useMemo(() => createInspectionColumns(), []);

  const retreadColumns = useMemo(
    () =>
      createRetreadColumns({
        onReceive: (order) => {
          setSelectedRetreadOrder(order);
          setShowReceiveRetreadModal(true);
        },
      }),
    [setSelectedRetreadOrder, setShowReceiveRetreadModal]
  );

  const filteredTires = useMemo(() => {
    const term = searchTerm.toLowerCase();
    return tires.filter(
      (t) =>
        t.tireCode.toLowerCase().includes(term) ||
        t.brand.toLowerCase().includes(term) ||
        t.model.toLowerCase().includes(term) ||
        t.dotSerialNumber.toLowerCase().includes(term) ||
        (t.currentUnitEconomicNumber && t.currentUnitEconomicNumber.toLowerCase().includes(term))
    );
  }, [tires, searchTerm]);

  return (
    <div className="space-y-4">
      {activeTab === 'inventory' && (
        <TireManagementInventoryTab
          state={state}
          operations={operations}
          columns={tireColumns}
          data={filteredTires}
        />
      )}

      {activeTab === 'mounting' && (
        <TireManagementMountingTab
          state={state}
          operations={operations}
        />
      )}

      {activeTab === 'inspections' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <FileCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Bitácora Histórica de Inspecciones Físicas en Patio
            </h3>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowInspectionModal(true)}
            >
              Nueva Inspección
            </VortexButton>
          </div>

          <VortexDataTable<VehicleTireInspectionLogDto>
            columns={inspectionColumns}
            data={inspections}
            emptyText="No hay registros de inspección recientes en patio."
          />
        </div>
      )}

      {activeTab === 'tpms' && (
        <TireManagementTpmsTab
          state={state}
          operations={operations}
        />
      )}

      {activeTab === 'retread' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <RefreshCw className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                Órdenes de Renovado Precurado en Plantas Certificadas (Bandag / MRT)
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Ahorro económico mediante revitalización de cascos certificados y control estricto de vidas de rodamiento.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowCreateRetreadModal(true)}
            >
              Nueva Orden de Renovado
            </VortexButton>
          </div>

          <VortexDataTable<VehicleTireRetreadOrderDto>
            columns={retreadColumns}
            data={retreadOrders}
            emptyText="No hay órdenes de renovado registradas."
          />
        </div>
      )}
    </div>
  );
};
