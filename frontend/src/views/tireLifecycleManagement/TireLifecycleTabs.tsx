import React from 'react';
import {
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  TireTechnicalSpecificationDto,
  TireDamageDiagnosisDto,
  TireRoadsideEmergencyServiceDto,
  TireRetreadBatchItemDto,
} from '../../types/modular-engine';
import {
  createSpecificationColumns,
  createDamageColumns,
} from './tireLifecycleColumns';
import {
  createRoadsideColumns,
  createRetreadColumns,
} from './tireLifecycleSecondaryColumns';
import { useTireLifecycleState } from './useTireLifecycleState';
import {
  Disc,
  Layers,
  AlertTriangle,
  Wrench,
  RefreshCw,
  Plus,
  CheckCircle2,
} from 'lucide-react';

interface TireLifecycleTabsProps {
  state: ReturnType<typeof useTireLifecycleState>;
}

export const TireLifecycleTabs: React.FC<TireLifecycleTabsProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    specifications,
    axlePositions,
    damageDiagnoses,
    roadsideServices,
    retreadBatches,
    searchTerm,
    setSearchTerm,
    conditionFilter,
    setConditionFilter,
    mountedFilter,
    setMountedFilter,
    setShowSpecModal,
    setShowDamageModal,
    setShowRoadsideModal,
    setShowRetreadModal,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    damageForm,
    setDamageForm,
    setSelectedTire,
    setShowMountModal,
    setShowDismountModal,
  } = state;

  const filteredSpecs = specifications.filter((s) => {
    const matchesSearch =
      s.tireCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
      s.serialNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
      s.brand.toLowerCase().includes(searchTerm.toLowerCase()) ||
      (s.currentUnitPlate && s.currentUnitPlate.toLowerCase().includes(searchTerm.toLowerCase()));
    const matchesCondition = !conditionFilter || s.conditionStatus === conditionFilter;
    const matchesMounted =
      mountedFilter === ''
        ? true
        : mountedFilter === 'true'
        ? s.isCurrentlyMounted
        : !s.isCurrentlyMounted;
    return matchesSearch && matchesCondition && matchesMounted;
  });

  const specColumns = React.useMemo(
    () =>
      createSpecificationColumns({
        mountForm,
        setMountForm,
        dismountForm,
        setDismountForm,
        damageForm,
        setDamageForm,
        setSelectedTire,
        setShowMountModal,
        setShowDismountModal,
        setShowDamageModal,
      }),
    [mountForm, dismountForm, damageForm]
  );

  const damageCols = React.useMemo(() => createDamageColumns(), []);
  const roadsideCols = React.useMemo(() => createRoadsideColumns(), []);
  const retreadCols = React.useMemo(() => createRetreadColumns(), []);

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as any)}
        tabs={[
          { id: 'especificaciones', label: `Fichas Técnicas y Monitor CPK (${specifications.length})`, icon: Disc },
          { id: 'posiciones', label: `Esquemas de Ejes (${axlePositions.length})`, icon: Layers },
          { id: 'danios', label: `Dictámenes de Daño & Scrap (${damageDiagnoses.length})`, icon: AlertTriangle },
          { id: 'talachas', label: `Servicios de Talacha en Ruta (${roadsideServices.length})`, icon: Wrench },
          { id: 'renovado', label: `Lotes de Renovado & Recauchutado (${retreadBatches.length})`, icon: RefreshCw },
        ]}
      />

      {activeTab === 'especificaciones' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
            <div className="flex items-center gap-2 flex-1 max-w-md">
              <VortexInput
                placeholder={t('Buscar por código, serie, marca o placa...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>

            <div className="flex items-center gap-2 flex-wrap">
              <VortexSelect
                value={conditionFilter}
                onChange={(val) => setConditionFilter(String(val))}
                options={[
                  { value: '', label: 'Todas las Condiciones' },
                  { value: 'ORIGINAL_NUEVA', label: 'Original Nueva' },
                  { value: 'EN_OPERACION_NORMAL', label: 'En Operación Normal' },
                  { value: 'RENOVADA_R1', label: 'Renovada R1' },
                  { value: 'RENOVADA_R2', label: 'Renovada R2' },
                  { value: 'SCRAP_DESECHO', label: 'Scrap / Desecho' },
                ]}
              />

              <VortexSelect
                value={mountedFilter}
                onChange={(val) => setMountedFilter(String(val))}
                options={[
                  { value: '', label: 'Todos los Estados' },
                  { value: 'true', label: 'Actualmente Montadas' },
                  { value: 'false', label: 'En Almacén / Inventario' },
                ]}
              />

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => setShowSpecModal(true)}
              >
                Registrar Neumático
              </VortexButton>
            </div>
          </div>

          <VortexDataTable<TireTechnicalSpecificationDto>
            columns={specColumns}
            data={filteredSpecs}
            emptyText="No se encontraron neumáticos con los filtros seleccionados."
          />
        </div>
      )}

      {activeTab === 'posiciones' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
              Esquemas Canónicos de Posiciones de Ejes y Ruedas
            </h3>
            <span className="text-xs text-[var(--vtx-textMuted)] font-mono">
              Configuraciones T3S2, T3S3, Camión C2, C3
            </span>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {axlePositions.map((pos) => (
              <div
                key={pos.id}
                className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm"
              >
                <div className="flex justify-between items-start mb-2">
                  <span className="font-mono font-bold text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] px-2 py-0.5 rounded">
                    {pos.positionCode}
                  </span>
                  <span className="text-[10px] font-semibold uppercase px-2 py-0.5 bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] rounded">
                    {pos.vehicleConfiguration}
                  </span>
                </div>
                <h4 className="font-semibold text-sm text-[var(--vtx-textPrimary)]">{pos.positionName}</h4>
                <div className="mt-2 text-xs text-[var(--vtx-textMuted)] space-y-1">
                  <p>Eje #{pos.axleNumber} — Función: <strong className="text-[var(--vtx-textPrimary)]">{pos.axleFunction}</strong></p>
                  <p>Lado: {pos.side} | Montaje: {pos.dualPlacement}</p>
                </div>
                <div className="mt-3 pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between text-[11px]">
                  <span className="text-[var(--vtx-textMuted)]">Orden secuencia: #{pos.sequenceOrder}</span>
                  <span className="text-[var(--vtx-semanticOkText)] font-semibold flex items-center gap-1">
                    <CheckCircle2 className="w-3 h-3" />  {t('Activo')}
                  </span>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'danios' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Dictámenes Técnicos Periciales de Daño y Scrap
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Registro de fallas, dictámenes técnicos y actas de desecho de neumáticos.
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowDamageModal(true)}
            >
              Nuevo Dictamen
            </VortexButton>
          </div>

          <VortexDataTable<TireDamageDiagnosisDto>
            columns={damageCols}
            data={damageDiagnoses}
            emptyText="No hay dictámenes periciales registrados actualmente."
          />
        </div>
      )}

      {activeTab === 'talachas' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Control de Auxilio Vial y Talachas en Carretera
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Registro de reparaciones de emergencia, vulcanizado en frío y calibración de presiones
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowRoadsideModal(true)}
            >
              Registrar Auxilio Vial
            </VortexButton>
          </div>

          <VortexDataTable<TireRoadsideEmergencyServiceDto>
            columns={roadsideCols}
            data={roadsideServices}
            emptyText="No hay servicios de talacha registrados en el período."
          />
        </div>
      )}

      {activeTab === 'renovado' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Gestión de Cascos y Lotes de Renovado
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Inspección por ultrasonido/shearography en plantas autorizadas (Bandag, MRT, Galgo)
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowRetreadModal(true)}
            >
              Enviar Casco a Planta
            </VortexButton>
          </div>

          <VortexDataTable<TireRetreadBatchItemDto>
            columns={retreadCols}
            data={retreadBatches}
            emptyText="No hay cascos en proceso de renovado actualmente."
          />
        </div>
      )}
    </div>
  );
};
