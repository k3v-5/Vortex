import React from 'react';
import {
  Snowflake,
  Radio,
  Activity,
  Fuel,
  FileCheck,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexButton,
  VortexEmptyState,
  VortexDataTable,
} from '../../components/vortex';
import { useReeferColdChainState } from './useReeferColdChainState';
import { useReeferColdChainOperations } from './useReeferColdChainOperations';
import {
  createTripColumns,
  assetColumns,
  telemetryColumns,
} from './reeferColdChainColumns';
import {
  fuelColumns,
  precoolColumns,
} from './reeferColdChainSecondaryColumns';

interface ReeferColdChainTabsProps {
  state: ReturnType<typeof useReeferColdChainState>;
  operations: ReturnType<typeof useReeferColdChainOperations>;
}

export const ReeferColdChainTabs: React.FC<ReeferColdChainTabsProps> = ({
  state,
  operations,
}) => {
  const {
    activeTab,
    setActiveTab,
    trips,
    assets,
    telemetry,
    fuelVouchers,
    preCoolings,
    setIsTripModalOpen,
    setIsAssetModalOpen,
    setIsTelemetryModalOpen,
    setIsFuelModalOpen,
    setIsPreCoolModalOpen,
    setNewTelemetry,
  } = state;

  const { handleCertifyTrip } = operations;

  const tripColumns = createTripColumns({
    handleCertifyTrip,
    setNewTelemetry,
    setIsTelemetryModalOpen,
  });

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'monitoring', label: `Monitoreo en Tiempo Real (${trips.length})`, icon: Snowflake },
          { id: 'assets', label: `Catálogo Termógrafos (${assets.length})`, icon: Radio },
          { id: 'telemetry', label: `Telemetría IoT en Vivo (${telemetry.length})`, icon: Activity },
          { id: 'fuel', label: `Control de Diésel & Horómetros (${fuelVouchers.length})`, icon: Fuel },
          { id: 'precooling', label: `Inspección Pre-Enfriado Patio (${preCoolings.length})`, icon: FileCheck },
        ]}
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id as any)}
      />

      {activeTab === 'monitoring' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Órdenes de Cadena de Frío Activas</h2>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Supervisión continua de temperatura consigna, retorno y alertas de excursión térmica.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setIsTripModalOpen(true)}
            >
              Nuevo Viaje Refrigerado
            </VortexButton>
          </div>

          {trips.length === 0 ? (
            <VortexEmptyState
              title="Sin viajes refrigerados"
              description="No hay viajes de carga refrigerada activos en este momento."
              actionLabel="Nuevo Viaje Refrigerado"
              onAction={() => setIsTripModalOpen(true)}
            />
          ) : (
            <VortexDataTable columns={tripColumns} data={trips} rowKey="id" />
          )}
        </div>
      )}

      {activeTab === 'assets' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Catálogo de Termógrafos & Cajas Refrigeradas</h2>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Unidades de enfriamiento Thermo King, Carrier Transicold con horómetros y módems AVL.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setIsAssetModalOpen(true)}
            >
              Nuevo Termógrafo
            </VortexButton>
          </div>

          {assets.length === 0 ? (
            <VortexEmptyState
              title="Sin termógrafos"
              description="No hay termógrafos registrados en el catálogo."
              actionLabel="Nuevo Termógrafo"
              onAction={() => setIsAssetModalOpen(true)}
            />
          ) : (
            <VortexDataTable columns={assetColumns} data={assets} rowKey="id" />
          )}
        </div>
      )}

      {activeTab === 'telemetry' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Bitácora de Telemetría IoT en Vivo</h2>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Muestreo telemático de aire de retorno, descarga, nivel de combustible y sensores magnéticos de puerta.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Radio}
              onClick={() => setIsTelemetryModalOpen(true)}
            >
              Ingestar Telemetría Manual
            </VortexButton>
          </div>

          {telemetry.length === 0 ? (
            <VortexEmptyState
              title="Sin datos telemáticos"
              description="No hay registros de telemetría recientes."
              actionLabel="Ingestar Telemetría"
              onAction={() => setIsTelemetryModalOpen(true)}
            />
          ) : (
            <VortexDataTable columns={telemetryColumns} data={telemetry} rowKey="id" />
          )}
        </div>
      )}

      {activeTab === 'fuel' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Liquidación de Diésel de Refrigeración (Thermo)</h2>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Cálculo de horas netas de enfriamiento vs litros cargados, rendimiento Lts/Hr y penalización por sobreconsumo.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setIsFuelModalOpen(true)}
            >
              Liquidar Vale Diésel Thermo
            </VortexButton>
          </div>

          {fuelVouchers.length === 0 ? (
            <VortexEmptyState
              title="Sin vales de combustible"
              description="No hay registros de liquidación de combustible para termógrafos."
              actionLabel="Liquidar Vale"
              onAction={() => setIsFuelModalOpen(true)}
            />
          ) : (
            <VortexDataTable columns={fuelColumns} data={fuelVouchers} rowKey="id" />
          )}
        </div>
      )}

      {activeTab === 'precooling' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Certificados de Pre-Enfriado & Hermeticidad en Patio</h2>
              <p className="text-xs text-[var(--vtx-textSecondary)]">Acreditación obligatoria previa al estibado de mercancías refrigeradas (cortinas hawaianas, drenes, sellos).</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setIsPreCoolModalOpen(true)}
            >
              Nuevo Certificado de Pre-Enfriado
            </VortexButton>
          </div>

          {preCoolings.length === 0 ? (
            <VortexEmptyState
              title="Sin certificados de pre-enfriado"
              description="No hay certificados emitidos el día de hoy."
              actionLabel="Nuevo Certificado"
              onAction={() => setIsPreCoolModalOpen(true)}
            />
          ) : (
            <VortexDataTable columns={precoolColumns} data={preCoolings} rowKey="id" />
          )}
        </div>
      )}
    </div>
  );
};
