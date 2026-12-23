import {
  VortexTabs,
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  Wrench,
  Disc,
  Gauge,
  ShieldCheck,
  Plus,
  Sliders,
} from 'lucide-react';
import { useTrailerAirBrakeState } from './useTrailerAirBrakeState';
import { useTrailerAirBrakeOperations } from './useTrailerAirBrakeOperations';
import {
  getOrderColumns,
  getInspectionColumns,
  getSuspensionColumns,
} from './trailerAirBrakeColumns';
import {
  getValveColumns,
  getCertificationColumns,
} from './trailerAirBrakeSecondaryColumns';
import {
  TrailerBrakeOrderDto,
  AirBrakeInspectionDto,
  SuspensionCalibrationDto,
  PneumaticValveConfigDto,
  TrailerNom068CertificationDto,
} from '../../types/modular-engine';

interface TrailerAirBrakeTabsProps {
  state: ReturnType<typeof useTrailerAirBrakeState>;
  ops: ReturnType<typeof useTrailerAirBrakeOperations>;
}

export function TrailerAirBrakeTabs({ state, ops }: TrailerAirBrakeTabsProps) {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    orders,
    inspections,
    suspensions,
    valves,
    certifications,
    setShowOrderModal,
    setShowInspectionModal,
    setShowSuspensionModal,
    setShowValveModal,
    setShowCertModal,
  } = state;

  return (
    <>
      <VortexTabs
        tabs={[
          { id: 'orders', label: `Órdenes de Servicio Remolque (${orders.length})`, icon: Wrench },
          { id: 'brakes', label: `Inspección de Frenos de Aire (${inspections.length})`, icon: Disc },
          { id: 'suspensions', label: `Calibración de Suspensión (${suspensions.length})`, icon: Sliders },
          { id: 'valves', label: `Válvulas Neumáticas & Relay (${valves.length})`, icon: Gauge },
          { id: 'certifications', label: `Certificación Físico-Mecánica-SCT (${certifications.length})`, icon: ShieldCheck },
        ]}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as any)}
      />

      <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden">
        <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex flex-col sm:flex-row gap-3 justify-between items-center bg-[var(--vtx-bgSurface)]">
          <div className="flex items-center gap-3 w-full sm:w-auto">
            <div className="w-full sm:w-64">
              <VortexInput
                placeholder={t('Buscar por remolque o folio...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            {activeTab === 'orders' && (
              <div className="w-48">
                <VortexSelect
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'PROGRAMADA', label: 'PROGRAMADA' },
                    { value: 'EN_PROCESO', label: 'EN_PROCESO' },
                    { value: 'COMPLETADA', label: 'COMPLETADA' },
                  ]}
                />
              </div>
            )}
          </div>

          <div className="flex items-center gap-2 w-full sm:w-auto justify-end">
            {activeTab === 'orders' && (
              <VortexButton
                variant="primary"
                onClick={() => setShowOrderModal(true)}
                icon={Plus}
              >
                Nueva Orden Mtto
              </VortexButton>
            )}
            {activeTab === 'brakes' && (
              <VortexButton
                variant="primary"
                onClick={() => setShowInspectionModal(true)}
                icon={Plus}
              >
                Nueva Inspección Frenos
              </VortexButton>
            )}
            {activeTab === 'suspensions' && (
              <VortexButton
                variant="primary"
                onClick={() => setShowSuspensionModal(true)}
                icon={Plus}
              >
                Nueva Calibración
              </VortexButton>
            )}
            {activeTab === 'valves' && (
              <VortexButton
                variant="primary"
                onClick={() => setShowValveModal(true)}
                icon={Plus}
              >
                Registrar Válvula
              </VortexButton>
            )}
            {activeTab === 'certifications' && (
              <VortexButton
                variant="primary"
                onClick={() => setShowCertModal(true)}
                icon={Plus}
              >
                Nueva Certificación Físico-Mecánica
              </VortexButton>
            )}
          </div>
        </div>

        {activeTab === 'orders' && (
          <VortexDataTable<TrailerBrakeOrderDto>
            data={orders.filter(
              (o) =>
                (!searchTerm ||
                  o.trailerNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
                  o.folio.toLowerCase().includes(searchTerm.toLowerCase())) &&
                (!statusFilter || o.status === statusFilter)
            )}
            keyExtractor={(order) => String(order.id)}
            emptyText="No hay órdenes de mantenimiento de remolques registradas."
            columns={getOrderColumns(ops.handleCompleteOrder)}
          />
        )}

        {activeTab === 'brakes' && (
          <VortexDataTable<AirBrakeInspectionDto>
            data={inspections.filter(
              (i) =>
                !searchTerm ||
                i.trailerNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
                i.folio.toLowerCase().includes(searchTerm.toLowerCase())
            )}
            keyExtractor={(item) => String(item.id)}
            emptyText="No hay inspecciones de frenos de aire registradas."
            columns={getInspectionColumns()}
          />
        )}

        {activeTab === 'suspensions' && (
          <VortexDataTable<SuspensionCalibrationDto>
            data={suspensions.filter(
              (s) =>
                !searchTerm ||
                s.trailerNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
                s.folio.toLowerCase().includes(searchTerm.toLowerCase())
            )}
            keyExtractor={(item) => String(item.id)}
            emptyText="No hay registros de calibración de suspensión."
            columns={getSuspensionColumns()}
          />
        )}

        {activeTab === 'valves' && (
          <VortexDataTable<PneumaticValveConfigDto>
            data={valves.filter(
              (v) =>
                !searchTerm ||
                v.valveCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
                v.partNumber.toLowerCase().includes(searchTerm.toLowerCase())
            )}
            keyExtractor={(valve) => String(valve.id)}
            emptyText="No hay válvulas neumáticas configuradas en el catálogo."
            columns={getValveColumns()}
          />
        )}

        {activeTab === 'certifications' && (
          <VortexDataTable<TrailerNom068CertificationDto>
            data={certifications.filter(
              (c) =>
                !searchTerm ||
                c.trailerNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
                c.certificateFolio.toLowerCase().includes(searchTerm.toLowerCase())
            )}
            keyExtractor={(cert) => String(cert.id)}
            emptyText="No hay dictámenes técnicos Físico-Mecánica-SCT registrados."
            columns={getCertificationColumns()}
          />
        )}
      </div>
    </>
  );
}
