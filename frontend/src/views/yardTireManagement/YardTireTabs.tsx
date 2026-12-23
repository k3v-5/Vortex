import React from 'react';
import {
  Layers,
  Truck,
  Gauge,
  RotateCw,
  AlertTriangle,
  Wrench,
  Search,
  Plus,
  Trash2,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexButton,
  VortexEmptyState, useVortexI18n,
} from '../../components/vortex';
import { useYardTireState } from './useYardTireState';
import {
  getInventoryColumns,
  getMountingsColumns,
  getRetreadOrdersColumns,
  getScrapsColumns,
} from './yardTireColumns';
import {
  getInspectionsColumns,
  getRotationsColumns,
  getPendingColumns,
} from './yardTireInspectionColumns';
import {
  YardTireMountingResponseDto,
  YardTireRetreadResponseDto,
} from '../../types/modular-engine';

type YardTireState = ReturnType<typeof useYardTireState>;

interface YardTireTabsProps {
  state: YardTireState;
}

export const YardTireTabs: React.FC<YardTireTabsProps> = ({ state }) => {
  const { t: vt } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    tires,
    mountings,
    inspections,
    rotations,
    pendingTires,
    retreadOrders,
    scraps,
    selectedCompanyId,
    setTireForm,
    tireForm,
    setShowCreateTireModal,
    setMountForm,
    mountForm,
    setShowMountModal,
    setSelectedMounting,
    setDismountForm,
    setShowDismountModal,
    setInspForm,
    inspForm,
    setShowInspectionModal,
    setRotForm,
    rotForm,
    setShowRotationModal,
    setShipForm,
    shipForm,
    setShowRetreadShipModal,
    setSelectedRetreadOrder,
    setRecForm,
    setShowRetreadRecModal,
    setScrapForm,
    scrapForm,
    setShowScrapModal,
  } = state;

  const tabsConfig = [
    { id: 'inventory', label: 'Inventario de Patio & Racks', icon: Layers },
    { id: 'mountings', label: 'Montajes & Posiciones', icon: Truck },
    { id: 'inspections', label: 'Inspección Milimétrica & TPMS', icon: Gauge },
    { id: 'rotations', label: 'Rotaciones & Torque', icon: RotateCw },
    { id: 'pending', label: 'Monitor por Desmontar', icon: AlertTriangle },
    { id: 'retreadScrap', label: 'Cascos, Renovado & Scrap', icon: Wrench },
  ];

  const handleOpenDismount = (mnt: YardTireMountingResponseDto) => {
    setSelectedMounting(mnt);
    setDismountForm({
      mountingId: mnt.id,
      dismountOdometerKm: mnt.mountingOdometerKm + 30000,
      dismountTreadDepthMm: 4.0,
      dismountReason: 'DESGASTE_LIMITE_NOM068',
      dismountTechnicianName: mnt.technicianName,
      targetDestination: 'EN_PROCESO_RENOVADO',
      notes: '',
    });
    setShowDismountModal(true);
  };

  const handleOpenReceive = (ord: YardTireRetreadResponseDto) => {
    setSelectedRetreadOrder(ord);
    setRecForm({
      orderId: ord.id,
      receptionQualityInspector: 'Mario Delgado Soto',
      postRetreadTreadDepthMm: 20.0,
      retreadCost: ord.retreadCost,
      warrantyPeriodMonths: 12,
      isApproved: true,
      rejectionReason: '',
      notes: '',
    });
    setShowRetreadRecModal(true);
  };

  const inventoryColumns = getInventoryColumns();
  const mountingsColumns = getMountingsColumns(handleOpenDismount);
  const inspectionsColumns = getInspectionsColumns();
  const rotationsColumns = getRotationsColumns();
  const pendingColumns = getPendingColumns();
  const retreadOrdersColumns = getRetreadOrdersColumns(handleOpenReceive);
  const scrapsColumns = getScrapsColumns();

  const filteredTires = tires.filter(
    (t) =>
      !searchTerm ||
      t.tireCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
      t.brand.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChangeTab={(t) => setActiveTab(t as any)}
      />

      {activeTab === 'inventory' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="w-full sm:w-80">
              <VortexInput
                type="text"
                aria-label={vt('Buscar neumático por código o marca')}
                placeholder={vt('Buscar por código, marca, DOT...')}
                leadingIcon={Search}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              onClick={() => {
                setTireForm({ ...tireForm, companyId: selectedCompanyId, tireCode: '' });
                setShowCreateTireModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1" />
              Nuevo Neumático en Patio
            </VortexButton>
          </div>

          {filteredTires.length === 0 ? (
            <VortexEmptyState
              title="No hay neumáticos registrados"
              description="No se encontraron neumáticos en el patio de esta empresa que coincidan con la búsqueda."
              actionLabel="Nuevo Neumático en Patio"
              onAction={() => {
                setTireForm({ ...tireForm, companyId: selectedCompanyId, tireCode: '' });
                setShowCreateTireModal(true);
              }}
            />
          ) : (
            <VortexDataTable
              columns={inventoryColumns}
              data={filteredTires}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'mountings' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-base font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <Truck className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Bitácora de Llantas Montadas en Unidades
            </h3>
            <VortexButton
              variant="primary"
              onClick={() => {
                setMountForm({
                  ...mountForm,
                  companyId: selectedCompanyId,
                  tireInventoryId: tires.find((t) => t.status === 'EN_PATIO_STOCK')?.id || 0,
                });
                setShowMountModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1" />
              Montar Neumático en Unidad
            </VortexButton>
          </div>

          {mountings.length === 0 ? (
            <VortexEmptyState
              title="No hay registros de montaje activo"
              description="No hay montajes activos en las unidades de esta empresa."
            />
          ) : (
            <VortexDataTable
              columns={mountingsColumns}
              data={mountings}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'inspections' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-base font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <Gauge className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Lecturas Milimétricas Digitales de Profundidad (3 Puntos) & TPMS
            </h3>
            <VortexButton
              variant="primary"
              onClick={() => {
                setInspForm({
                  ...inspForm,
                  companyId: selectedCompanyId,
                  tireInventoryId: tires[0]?.id || 0,
                  unitEconomicNumber: tires[0]?.currentUnitEconomicNumber || 'TRACTO-101',
                });
                setShowInspectionModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1" />
              Capturar Medición Milimétrica
            </VortexButton>
          </div>

          {inspections.length === 0 ? (
            <VortexEmptyState
              title={vt('No hay inspecciones registradas')}
              description="No se han capturado lecturas milimétricas de profundidad ni TPMS."
            />
          ) : (
            <VortexDataTable
              columns={inspectionsColumns}
              data={inspections}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'rotations' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-base font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <RotateCw className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
              Control de Rotaciones Preventivas y Balanceo
            </h3>
            <VortexButton
              variant="primary"
              onClick={() => {
                setRotForm({ ...rotForm, companyId: selectedCompanyId });
                setShowRotationModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1" />
              Nueva Orden de Rotación
            </VortexButton>
          </div>

          {rotations.length === 0 ? (
            <VortexEmptyState
              title="No hay rotaciones registradas"
              description="No se han ejecutado órdenes de rotación preventiva en esta empresa."
            />
          ) : (
            <VortexDataTable
              columns={rotationsColumns}
              data={rotations}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'pending' && (
        <div className="space-y-4">
          {pendingTires.length === 0 ? (
            <VortexEmptyState
              title="Sin alertas de desgaste"
              description="No hay neumáticos bajo alerta de desgaste normativo en esta flota."
            />
          ) : (
            <VortexDataTable
              columns={pendingColumns}
              data={pendingTires}
              rowKey="id"
            />
          )}
        </div>
      )}

      {activeTab === 'retreadScrap' && (
        <div className="space-y-6">
          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <h3 className="text-base font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
                <RotateCw className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
                Órdenes de Renovado y Trazabilidad de Cascos
              </h3>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => {
                  setShipForm({
                    ...shipForm,
                    companyId: selectedCompanyId,
                    tireInventoryId: tires.find((t) => t.status === 'EN_PATIO_STOCK' || t.tireCondition === 'CASCO_USADO')?.id || 0,
                  });
                  setShowRetreadShipModal(true);
                }}
              >
                <Plus className="w-3.5 h-3.5 mr-1" />
                Enviar Casco a Planta
              </VortexButton>
            </div>

            {retreadOrders.length === 0 ? (
              <VortexEmptyState
                title="No hay órdenes de renovado"
                description="No hay cascos en proceso de recauchutado o enviados a planta."
              />
            ) : (
              <VortexDataTable
                columns={retreadOrdersColumns}
                data={retreadOrders}
                rowKey="id"
              />
            )}
          </div>

          <div className="space-y-3">
            <div className="flex justify-between items-center">
              <h3 className="text-base font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
                <Trash2 className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                Dictámenes Técnicos de Baja Definitiva & Certificados Ecológicos de Scrap
              </h3>
              <VortexButton
                variant="danger"
                size="sm"
                onClick={() => {
                  setScrapForm({
                    ...scrapForm,
                    companyId: selectedCompanyId,
                    tireInventoryId: tires.find((t) => t.status === 'EN_PATIO_STOCK')?.id || 0,
                  });
                  setShowScrapModal(true);
                }}
              >
                <Plus className="w-3.5 h-3.5 mr-1" />
                Emitir Dictamen de Scrap
              </VortexButton>
            </div>

            {scraps.length === 0 ? (
              <VortexEmptyState
                title={vt('No hay bajas definitivas')}
                description="No se han registrado dictámenes de baja técnica por scrap."
              />
            ) : (
              <VortexDataTable
                columns={scrapsColumns}
                data={scraps}
                rowKey="id"
              />
            )}
          </div>
        </div>
      )}
    </div>
  );
};
