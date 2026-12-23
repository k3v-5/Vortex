import { QrCode } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  FuelVoucherSummary,
  FuelDispensationSummary,
} from '../../types/modular-engine';
import type { FuelDieselAuditState } from './useFuelDieselAuditState';

export const getVoucherColumns = (
  state: FuelDieselAuditState
): VortexDataTableColumn<FuelVoucherSummary>[] => [
  {
    key: 'folio',
    header: 'Folio Vale',
    render: (v: FuelVoucherSummary) => (
      <div className="flex items-center gap-2 font-semibold text-[var(--vtx-textPrimary)]">
        <QrCode className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
        <span>{v.voucherFolio}</span>
      </div>
    ),
  },
  {
    key: 'unit',
    header: 'Unidad / Placa',
    render: (v: FuelVoucherSummary) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{v.tractorEconomicNumber}</span> ({v.tractorPlate})
      </span>
    ),
  },
  {
    key: 'operator',
    header: 'Operador',
    render: (v: FuelVoucherSummary) => <span className="text-[var(--vtx-textSecondary)]">{v.driverFullName}</span>,
  },
  {
    key: 'route',
    header: 'Ruta',
    render: (v: FuelVoucherSummary) => <span className="text-[var(--vtx-textSecondary)]">{v.routeName}</span>,
  },
  {
    key: 'station',
    header: 'Estación',
    render: (v: FuelVoucherSummary) => (
      <span className="text-[var(--vtx-textSecondary)]">
        <span className="text-xs bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded border border-[var(--vtx-borderDefault)] font-medium">
          {v.stationType}
        </span>{' '}
        {v.fuelStationName}
      </span>
    ),
  },
  {
    key: 'liters',
    header: 'Litros Aut.',
    align: 'right',
    render: (v: FuelVoucherSummary) => <span className="font-bold text-[var(--vtx-textPrimary)]">{v.authorizedLiters} L</span>,
  },
  {
    key: 'maxAmount',
    header: 'Importe Máx.',
    align: 'right',
    render: (v: FuelVoucherSummary) => (
      <span className="font-medium text-[var(--vtx-textSecondary)]">
        ${v.maxAllowedAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (v: FuelVoucherSummary) => <VortexStatusBadge status={v.status} />,
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (v: FuelVoucherSummary) =>
      v.status === 'EMITIDO' ? (
        <VortexButton
          variant="success"
          size="xs"
          onClick={() => {
            state.setSelectedVoucherForDispense(v);
            state.setDispensationForm((prev) => ({
              ...prev,
              companyId: state.selectedCompanyId,
              fuelVoucherId: v.id,
              dispensedLiters: v.authorizedLiters,
              pricePerLiter: v.estimatedPricePerLiter,
              currentOdometerKm: v.previousOdometerKm + 850,
            }));
            state.setShowDispensationModal(true);
          }}
        >
          Surtir Bomba
        </VortexButton>
      ) : v.status === 'DESPACHADO' ? (
        <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Surtido OK</span>
      ) : null,
  },
];

export const getDispensationColumns = (): VortexDataTableColumn<FuelDispensationSummary>[] => [
  {
    key: 'ticket',
    header: 'Ticket / Folio',
    render: (d: FuelDispensationSummary) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)]">{d.dispensationTicketFolio}</span>
    ),
  },
  {
    key: 'voucher',
    header: 'Vale Ref.',
    render: (d: FuelDispensationSummary) => <span className="text-[var(--vtx-textSecondary)]">{d.voucherFolio}</span>,
  },
  {
    key: 'date',
    header: 'Fecha Carga',
    render: (d: FuelDispensationSummary) => (
      <span className="text-[var(--vtx-textSecondary)]">{new Date(d.dispensedAtUtc).toLocaleDateString()}</span>
    ),
  },
  {
    key: 'liters',
    header: 'Litros Surtidos',
    align: 'right',
    render: (d: FuelDispensationSummary) => <span className="font-bold text-[var(--vtx-textPrimary)]">{d.dispensedLiters} L</span>,
  },
  {
    key: 'total',
    header: 'Total ($)',
    align: 'right',
    render: (d: FuelDispensationSummary) => (
      <span className="font-semibold text-[var(--vtx-textSecondary)]">
        ${d.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'odometer',
    header: 'Odómetro',
    align: 'right',
    render: (d: FuelDispensationSummary) => (
      <span className="text-[var(--vtx-textSecondary)]">{d.currentOdometerKm.toLocaleString()} km</span>
    ),
  },
  {
    key: 'yield',
    header: 'Km/L Calculado',
    align: 'right',
    render: (d: FuelDispensationSummary) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        {d.calculatedKmPerLiter > 0 ? `${d.calculatedKmPerLiter} km/L` : 'N/A'}
      </span>
    ),
  },
  {
    key: 'geofence',
    header: 'Geocerca GPS',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <VortexStatusBadge status={d.isInsideAuthorizedGeofence ? 'DENTRO' : 'FUERA'} />
    ),
  },
  {
    key: 'seal',
    header: 'Folio de Control',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <span className="font-mono text-xs text-[var(--vtx-textMuted)]" title={d.digitalSealSha256}>
        {d.digitalSealSha256 ? `${d.digitalSealSha256.substring(0, 10)}...` : 'N/A'}
      </span>
    ),
  },
  {
    key: 'reconciled',
    header: 'Conciliado CXP',
    align: 'center',
    render: (d: FuelDispensationSummary) => (
      <VortexStatusBadge status={d.isReconciledWithVendorInvoice ? 'CONCILIADO' : 'PENDIENTE'} />
    ),
  },
];
