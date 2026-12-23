import { Gauge, Fuel } from 'lucide-react';
import { VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import type { YardGateAccessDto, YardManeuverRateDto } from '../../types/modular-engine';

export const gateColumns: VortexDataTableColumn<YardGateAccessDto>[] = [
  {
    id: 'accessFolio',
    header: 'Folio Acceso',
    accessor: 'accessFolio',
    render: (g: YardGateAccessDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{g.accessFolio}</span>,
  },
  {
    id: 'accessType',
    header: 'Tipo',
    render: (g: YardGateAccessDto) => {
      const variant = g.accessType === 'ENTRADA' ? 'success' : 'cryo';
      return <VortexStatusBadge status={variant} labelOverride={g.accessType} />;
    },
  },
  {
    id: 'units',
    header: 'Unidades & Remolques',
    render: (g: YardGateAccessDto) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">Tracto: {g.unitEconomicNumber}</div>
        {g.trailer1EconomicNumber && (
          <div className="text-xs text-[var(--vtx-textSecondary)]">R1: {g.trailer1EconomicNumber}</div>
        )}
        {g.trailer2EconomicNumber && (
          <div className="text-xs text-[var(--vtx-textSecondary)]">R2: {g.trailer2EconomicNumber}</div>
        )}
      </div>
    ),
  },
  {
    id: 'driver',
    header: 'Operador Conductor',
    render: (g: YardGateAccessDto) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{g.driverFullName}</div>
        {g.driverLicenseNumber && (
          <div className="text-xs text-[var(--vtx-textMuted)]">{g.driverLicenseNumber}</div>
        )}
      </div>
    ),
  },
  {
    id: 'odometerFuel',
    header: 'Odómetro & Combustible',
    render: (g: YardGateAccessDto) => (
      <div>
        <div className="text-xs font-medium text-[var(--vtx-textPrimary)] flex items-center gap-1">
          <Gauge className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
          {g.odometerKm.toLocaleString()} km
        </div>
        <div className="text-xs text-[var(--vtx-textSecondary)] flex items-center gap-1">
          <Fuel className="w-3.5 h-3.5 text-[var(--vtx-semanticWarnText)]" />
          {g.fuelLevelPercentage}% tanque
        </div>
      </div>
    ),
  },
  {
    id: 'sealCtpat',
    header: 'Sello & Seguridad',
    render: (g: YardGateAccessDto) => (
      <div>
        <div className="text-xs font-mono font-medium text-[var(--vtx-textPrimary)]">
          {g.securitySealNumber || 'Sin sello'}
        </div>
        <div className="mt-1">
          {g.inspection17PointsPassed ? (
            <VortexStatusBadge status="success" labelOverride="17 Puntos OK" />
          ) : (
            <VortexStatusBadge status="danger" labelOverride="Seguridad Fallido" />
          )}
        </div>
      </div>
    ),
  },
  {
    id: 'guardDate',
    header: 'Fecha / Guardia',
    render: (g: YardGateAccessDto) => (
      <div className="text-xs text-[var(--vtx-textSecondary)]">
        <div>{new Date(g.accessDateUtc).toLocaleString()}</div>
        <div className="text-[var(--vtx-textMuted)]">Guardia: {g.gateGuardUser}</div>
      </div>
    ),
  },
];

export const rateColumns: VortexDataTableColumn<YardManeuverRateDto>[] = [
  {
    id: 'rateCode',
    header: 'Código Tarifa',
    accessor: 'rateCode',
    render: (r: YardManeuverRateDto) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{r.rateCode}</span>,
  },
  {
    id: 'serviceDescription',
    header: 'Descripción Servicio',
    accessor: 'serviceDescription',
    render: (r: YardManeuverRateDto) => <span className="font-medium text-[var(--vtx-textPrimary)]">{r.serviceDescription}</span>,
  },
  {
    id: 'baseAmount',
    header: 'Importe Base',
    render: (r: YardManeuverRateDto) => <span className="text-[var(--vtx-textSecondary)]">${r.baseAmount.toFixed(2)} {r.currency}</span>,
  },
  {
    id: 'vat',
    header: 'IVA (16%)',
    render: (r: YardManeuverRateDto) => <span className="text-[var(--vtx-textSecondary)]">${r.taxVatAmount.toFixed(2)}</span>,
  },
  {
    id: 'total',
    header: 'Total',
    render: (r: YardManeuverRateDto) => <span className="font-bold text-[var(--vtx-textPrimary)]">${r.totalAmount.toFixed(2)} {r.currency}</span>,
  },
  {
    id: 'billable',
    header: 'Facturable Cliente',
    render: (r: YardManeuverRateDto) => (
      r.isCustomerBillable ? (
        <VortexStatusBadge status="success" labelOverride="Sí - Facturable" />
      ) : (
        <VortexStatusBadge status="neutral" labelOverride="No - Interno" />
      )
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    render: (r: YardManeuverRateDto) => <VortexStatusBadge status="success" labelOverride={r.status} />,
  },
];
