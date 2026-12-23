import { TowingEquipmentDto } from '../../types/modular-engine';
import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';

export const renderEquipmentStatusBadge = (status: string) => {
  const badgeStatus =
    status === 'ActiveAvailable'
      ? 'success'
      : status === 'InMaintenanceWorkshop'
      ? 'warning'
      : 'danger';
  return <VortexStatusBadge status={badgeStatus}>{status}</VortexStatusBadge>;
};

export const getEquipmentColumns = (): VortexDataTableColumn<TowingEquipmentDto>[] => [
  {
    header: 'No. Económico',
    render: (eq: TowingEquipmentDto) => (
      <span className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
        {eq.equipmentType.includes('Dolly') ? '🚜' : eq.hasReeferUnit ? '❄️' : '🚛'} {eq.equipmentCode}
      </span>
    ),
  },
  {
    header: 'Tipo',
    render: (eq: TowingEquipmentDto) => <span className="text-xs">{eq.equipmentType}</span>,
  },
  {
    header: 'Marca / Año',
    render: (eq: TowingEquipmentDto) => <span className="text-xs">{eq.brand} ({eq.modelYear})</span>,
  },
  {
    header: 'Placas',
    render: (eq: TowingEquipmentDto) => <span className="font-mono text-xs text-[var(--vtx-semanticWarnText)]">{eq.licensePlate}</span>,
  },
  {
    header: 'Patio',
    render: (eq: TowingEquipmentDto) => <span className="text-xs">{eq.currentLocationYard}</span>,
  },
  {
    header: 'Refrigerado',
    render: (eq: TowingEquipmentDto) => (
      eq.hasReeferUnit ? (
        <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {eq.reeferBrand} {eq.targetSetPointTemperatureCelsius}°C
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">Seco</span>
      )
    ),
  },
  {
    header: 'Estatus',
    render: (eq: TowingEquipmentDto) => renderEquipmentStatusBadge(eq.status),
  },
];
