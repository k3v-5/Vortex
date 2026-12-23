import React from 'react';
import { Check, Clock } from 'lucide-react';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  ColdChainTripOrderDto,
  ReeferUnitAssetDto,
  ReeferTemperatureTelemetryDto,
  IngestReeferTelemetryDto,
} from '../../types/modular-engine';

interface CreateTripColumnsParams {
  handleCertifyTrip: (tripId: number) => void;
  setNewTelemetry: React.Dispatch<React.SetStateAction<IngestReeferTelemetryDto>>;
  setIsTelemetryModalOpen: (open: boolean) => void;
}

export function createTripColumns({
  handleCertifyTrip,
  setNewTelemetry,
  setIsTelemetryModalOpen,
}: CreateTripColumnsParams): VortexDataTableColumn<ColdChainTripOrderDto>[] {
  return [
    {
      header: 'Folio / Viaje',
      render: (trip) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)]">{trip.assignmentOrderFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{trip.operatorName}</div>
        </div>
      ),
    },
    {
      header: 'Equipo / Caja',
      render: (trip) => (
        <div>
          <span className="font-semibold text-[var(--vtx-accentPrimary)]">{trip.reeferEquipmentCode}</span>
          <span className="text-xs text-[var(--vtx-textMuted)] block">Caja: {trip.trailerEconomicNumber} ({trip.unitEconomicNumber})</span>
        </div>
      ),
    },
    {
      header: 'Carga / Zona',
      render: (trip) => (
        <div>
          <span className="inline-block px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)]">
            {trip.cargoType}
          </span>
          <div className="text-[11px] text-[var(--vtx-textMuted)]">{trip.temperatureZone}</div>
        </div>
      ),
    },
    {
      header: 'Consigna (SetPoint)',
      align: 'center',
      render: (trip) => (
        <div className="font-bold text-[var(--vtx-textPrimary)]">
          {trip.targetSetPointCelsius} °C
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-normal">
            [{trip.minAllowedTemperatureCelsius}° a {trip.maxAllowedTemperatureCelsius}°]
          </div>
        </div>
      ),
    },
    {
      header: 'Temp. Retorno',
      align: 'center',
      render: (trip) => {
        const isExcursion = trip.hasActiveThermalExcursion || trip.coldChainStatus === 'EXCURSION_TERMICA_CRITICA';
        return (
          <span className={`font-mono font-bold text-sm px-2.5 py-1 rounded-md ${
            isExcursion 
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] animate-pulse border border-[var(--vtx-semanticCritBorder)]' 
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          }`}>
            {trip.currentReturnAirTempCelsius} °C
          </span>
        );
      },
    },
    {
      header: 'Temp. Descarga',
      align: 'center',
      render: (trip) => (
        <span className="font-mono text-xs">{trip.currentSupplyAirTempCelsius} °C</span>
      ),
    },
    {
      header: 'Modo Termo',
      align: 'center',
      render: (trip) => (
        <span className="text-xs font-semibold text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded border border-[var(--vtx-borderDefault)]">
          {trip.currentReeferOperatingMode} ({trip.requiredReeferMode})
        </span>
      ),
    },
    {
      header: 'Pre-Enfriado',
      align: 'center',
      render: (trip) => (
        trip.isPreCoolingCertified ? (
          <span className="inline-flex items-center gap-1 text-xs font-semibold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded-full border border-[var(--vtx-semanticOkBorder)]">
            <Check className="w-3 h-3" /> Certificado
          </span>
        ) : (
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Clock}
            onClick={() => handleCertifyTrip(trip.id)}
            className="text-[var(--vtx-semanticWarnText)] hover:text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)]"
          >
            Pendiente (Aprobar)
          </VortexButton>
        )
      ),
    },
    {
      header: 'Estatus Cadena Frío',
      align: 'center',
      render: (trip) => {
        const statusType = trip.coldChainStatus === 'OPTIMA' 
          ? 'success' 
          : trip.coldChainStatus === 'ALERTA_PREVENTIVA'
          ? 'warning'
          : trip.coldChainStatus === 'EXCURSION_TERMICA_CRITICA'
          ? 'critical'
          : 'info';
        return <VortexStatusBadge status={statusType} labelOverride={trip.coldChainStatus} />;
      },
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (trip) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={() => {
            setNewTelemetry(prev => ({
              ...prev,
              coldChainTripOrderId: trip.id,
              reeferUnitAssetId: trip.reeferUnitAssetId,
              setPointCelsius: trip.targetSetPointCelsius,
              returnAirTempCelsius: trip.currentReturnAirTempCelsius,
            }));
            setIsTelemetryModalOpen(true);
          }}
        >
          Simular Telemetría
        </VortexButton>
      ),
    },
  ];
}

export const assetColumns: VortexDataTableColumn<ReeferUnitAssetDto>[] = [
  {
    header: 'Código Equipo',
    render: (asset) => <span className="font-bold text-[var(--vtx-textPrimary)]">{asset.equipmentCode}</span>,
  },
  {
    header: 'Marca & Modelo',
    render: (asset) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{asset.brand}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{asset.model} (SN: {asset.serialNumber})</div>
      </div>
    ),
  },
  {
    header: 'Año',
    render: (asset) => <span>{asset.modelYear}</span>,
  },
  {
    header: 'Refrigerante',
    render: (asset) => <span className="font-mono text-xs">{asset.refrigerantType}</span>,
  },
  {
    header: 'Zonas',
    align: 'center',
    render: (asset) => <span className="font-bold">{asset.supportedZonesCount}</span>,
  },
  {
    header: 'Horómetro Motor',
    align: 'right',
    render: (asset) => <span className="font-mono font-semibold">{asset.engineHoursAccumulated.toLocaleString()} hrs</span>,
  },
  {
    header: 'Remolque Asignado',
    render: (asset) => <span className="font-semibold text-[var(--vtx-accentPrimary)]">{asset.assignedTrailerEconomicNumber || 'Sin Asignar'}</span>,
  },
  {
    header: 'Tanque Auxiliar',
    align: 'right',
    render: (asset) => <span className="font-mono">{asset.auxiliaryTankCapacityLiters} L</span>,
  },
  {
    header: 'Módem IoT IMEI',
    render: (asset) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{asset.telematicsModemImei}</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (asset) => {
      const statusType = asset.operationalStatus === 'DISPONIBLE' ? 'success' : asset.operationalStatus === 'EN_RUTA' ? 'info' : 'warning';
      return <VortexStatusBadge status={statusType} labelOverride={asset.operationalStatus} />;
    },
  },
];

export const telemetryColumns: VortexDataTableColumn<ReeferTemperatureTelemetryDto>[] = [
  {
    header: 'Fecha / Hora (UTC)',
    render: (t) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{new Date(t.telemetryTimestampUtc).toLocaleString()}</span>,
  },
  {
    header: 'Equipo Reefer',
    render: (t) => <span className="font-bold text-[var(--vtx-textPrimary)]">{t.reeferEquipmentCode}</span>,
  },
  {
    header: 'Consigna (SetPoint)',
    align: 'center',
    render: (t) => <span className="font-bold">{t.setPointCelsius} °C</span>,
  },
  {
    header: 'Aire Retorno',
    align: 'center',
    render: (t) => <span className="font-bold font-mono text-[var(--vtx-accentPrimary)]">{t.returnAirTempCelsius} °C</span>,
  },
  {
    header: 'Aire Descarga',
    align: 'center',
    render: (t) => <span className="font-mono">{t.dischargeAirTempCelsius} °C</span>,
  },
  {
    header: 'Temp Ambiente',
    align: 'center',
    render: (t) => <span className="font-mono">{t.ambientTempCelsius} °C</span>,
  },
  {
    header: 'Modo / Velocidad',
    align: 'center',
    render: (t) => (
      <div className="text-xs">
        <span className="font-semibold">{t.operatingMode}</span>
        <span className="text-[10px] text-[var(--vtx-textMuted)] block">{t.engineSpeedMode}</span>
      </div>
    ),
  },
  {
    header: 'Tanque Diésel',
    align: 'center',
    render: (t) => <span className="font-mono font-semibold text-[var(--vtx-semanticWarnText)]">{t.fuelLevelPercent}%</span>,
  },
  {
    header: 'Sensor Puerta',
    align: 'center',
    render: (t) => (
      t.isDoorOpen ? (
        <span className="px-2 py-0.5 text-xs font-bold text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] rounded-full animate-pulse border border-[var(--vtx-semanticCritBorder)]">
          ABIERTA
        </span>
      ) : (
        <span className="px-2 py-0.5 text-xs font-semibold text-[var(--vtx-semanticOkText)] bg-[var(--vtx-semanticOkBg)] rounded-full border border-[var(--vtx-semanticOkBorder)]">
          Cerrada
        </span>
      )
    ),
  },
  {
    header: 'Alarma',
    align: 'center',
    render: (t) => (
      t.isAlarmActive ? (
        <span className="px-2 py-0.5 text-xs font-bold text-[var(--vtx-semanticCritText)] bg-[var(--vtx-semanticCritBg)] rounded-full border border-[var(--vtx-semanticCritBorder)]">
          {t.activeAlarmCodes || 'ALARMA'}
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Normal</span>
      )
    ),
  },
];
