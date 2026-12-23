import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type {
  MobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  MobileTelephonyDashboardSummaryDto,
} from '../../types/modular-engine';

interface MobileTelephonySummaryCardsProps {
  summary: MobileTelephonyDashboardSummaryDto | null;
  devices: MobileTelephonyDeviceDto[];
  chips: MobileTelephonySimChipDto[];
}

export const MobileTelephonySummaryCards: React.FC<MobileTelephonySummaryCardsProps> = ({
  summary,
  devices,
  chips,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="DEV-TOT"
        title={t('Equipos Totales')}
        value={summary?.totalDevices ?? devices.length}
        unit="Smartphones & Tablets"
      />
      <VortexKpiCard
        code="DEV-DISP"
        title="Disponibles"
        value={summary?.availableDevices ?? devices.filter(d => d.status === 'DISPONIBLE').length}
        unit="Listos entrega"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DEV-ASIG"
        title="Asignados"
        value={summary?.assignedDevices ?? devices.filter(d => d.status === 'ASIGNADO').length}
        unit="En ruta"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="DEV-TALL"
        title={t('En Taller / Daño')}
        value={summary?.devicesInRepair ?? devices.filter(d => d.status === 'EN_REPARACION' || d.status === 'EXTRAVIO_ROBO').length}
        unit="Garantía"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="SIM-ACT"
        title="SIMs Activas"
        value={summary?.activeChips ?? chips.filter(c => c.status === 'ASIGNADO' || c.status === 'DISPONIBLE').length}
        unit="Líneas 5G"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="VAL-ACT"
        title="Valor Activos"
        value={`$${(summary?.totalCommercialAssetValue ?? devices.reduce((acc, d) => acc + (d.commercialValue || 0), 0)).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        unit="MXN"
        deltaStatus="ok"
      />
    </div>
  );
};
