import { Camera, Check } from 'lucide-react';
import { VortexButton, VortexStatusBadge, VortexDataTableColumn } from '../../components/vortex';
import {
  TollBoothDto,
  TollCrossingTransactionDto,
  LoadingUnloadingManeuverVoucherDto,
  TollInvoiceReconciliationDto,
} from '../../types/modular-engine';

export const getBoothColumns = (selectedAxleConfig: number): VortexDataTableColumn<TollBoothDto>[] => [
  {
    header: 'Clave / Caseta',
    id: 'booth',
    render: (b) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{b.boothName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{b.boothCode}</div>
      </div>
    ),
  },
  {
    header: 'Ruta & Concesionaria',
    id: 'route',
    render: (b) => (
      <div>
        <div className="text-sm text-[var(--vtx-textPrimary)]">{b.highwayRoute}</div>
        <div className="text-xs text-[var(--vtx-semanticCryoText)] font-medium">{b.concessionaireName}</div>
      </div>
    ),
  },
  {
    header: 'Km / Coordenadas',
    id: 'location',
    align: 'center',
    render: (b) => (
      <div>
        <span className="text-xs font-mono bg-[var(--vtx-bgElevated)] px-2 py-0.5 rounded text-[var(--vtx-textSecondary)]">
          Km {b.kilometerMarker}
        </span>
        <div className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
          {b.latitude.toFixed(3)}, {b.longitude.toFixed(3)}
        </div>
      </div>
    ),
  },
  {
    header: `Tarifa (${selectedAxleConfig} Ejes)`,
    id: 'rate',
    align: 'right',
    render: (b) => {
      const axleRate =
        selectedAxleConfig === 2 ? b.rateAxles2 :
        selectedAxleConfig === 3 ? b.rateAxles3 :
        selectedAxleConfig === 5 ? b.rateAxles5 :
        selectedAxleConfig === 6 ? b.rateAxles6 :
        selectedAxleConfig === 8 ? b.rateAxles8 : b.rateAxles9;
      return (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          ${axleRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
        </span>
      );
    },
  },
  {
    header: 'SCT / IAVE',
    id: 'sct',
    align: 'center',
    render: (b) => (
      <span className="text-xs font-mono text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgElevated)] px-2 py-1 rounded border border-[var(--vtx-borderDefault)]">
        {b.iaveSctCode || 'SCT-STD'}
      </span>
    ),
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (b) => <VortexStatusBadge status={b.status} />,
  },
];

export const getCrossingColumns = (): VortexDataTableColumn<TollCrossingTransactionDto>[] => [
  {
    header: 'Folio / Tag',
    id: 'folio',
    render: (c) => (
      <div className="font-mono">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{c.transactionFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.tagCardNumber}</div>
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    id: 'unit',
    render: (c) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{c.economicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{c.operatorName || 'Asignado'}</div>
      </div>
    ),
  },
  {
    header: 'Plaza de Cobro / Carril',
    id: 'booth',
    render: (c) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)]">{c.boothName}</div>
        <div className="text-xs text-[var(--vtx-semanticCryoText)] font-mono">{c.laneNumber} • {c.billedAxlesCount} Ejes</div>
      </div>
    ),
  },
  {
    header: 'Fecha / Hora',
    id: 'date',
    align: 'center',
    render: (c) => (
      <span className="text-xs text-[var(--vtx-textSecondary)] font-mono">
        {new Date(c.crossingTimestampUtc).toLocaleString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Importe',
    id: 'amount',
    align: 'right',
    render: (c) => (
      <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
        ${c.chargedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Auditoría & Conciliación',
    id: 'audit',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.auditStatus} />,
  },
];

export const getManeuverColumns = (
  onAuthorize: (id: number) => void
): VortexDataTableColumn<LoadingUnloadingManeuverVoucherDto>[] => [
  {
    header: 'Folio / Viaje',
    id: 'folio',
    render: (m) => (
      <div className="font-mono">
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{m.voucherFolio}</div>
        <div className="text-xs text-[var(--vtx-semanticCryoText)]">{m.tripAssignmentFolio || 'Sin asignación'}</div>
      </div>
    ),
  },
  {
    header: 'Tipo Maniobra / Ubicación',
    id: 'type',
    render: (m) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{m.maneuverType}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{m.locationFacilityName} ({m.cityAndState})</div>
        {m.intermodalContainerNumber && (
          <span className="inline-block mt-0.5 px-2 py-0.5 text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-mono rounded">
            Contenedor: {m.intermodalContainerNumber}
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Unidad / Operador',
    id: 'unit',
    render: (m) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)] font-medium">{m.economicNumber}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{m.operatorName}</div>
      </div>
    ),
  },
  {
    header: 'Maniobrista / RFC',
    id: 'vendor',
    render: (m) => (
      <div>
        <div className="text-[var(--vtx-textPrimary)] text-xs font-medium">{m.vendorName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{m.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'Total Neto (c/ Ret. 4%)',
    id: 'amount',
    align: 'right',
    render: (m) => (
      <div className="font-mono">
        <div className="font-bold text-[var(--vtx-textPrimary)]">
          ${m.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        <div className="text-xs text-[var(--vtx-semanticOkText)]">
          Ret. 4%: -${m.vatWithholdingAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
      </div>
    ),
  },
  {
    header: 'Estatus / Evidencia',
    id: 'status',
    align: 'center',
    render: (m) => (
      <div>
        <VortexStatusBadge status={m.status} />
        {m.evidencePhotoUrl && (
          <div className="mt-1 flex items-center justify-center gap-1 text-xs text-[var(--vtx-semanticCryoText)] hover:underline">
            <Camera className="w-3 h-3" />
            Talón adjunto
          </div>
        )}
      </div>
    ),
  },
  {
    header: 'Acciones',
    id: 'actions',
    align: 'center',
    render: (m) => (
      m.status !== 'AUTORIZADO' ? (
        <VortexButton
          size="sm"
          variant="primary"
          onClick={() => onAuthorize(m.id)}
        >
          Autorizar
        </VortexButton>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)] flex items-center justify-center gap-1">
          <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Aprobado
        </span>
      )
    ),
  },
];

export const getReconciliationColumns = (): VortexDataTableColumn<TollInvoiceReconciliationDto>[] => [
  {
    header: 'Folio Conciliación',
    id: 'folio',
    render: (r) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
        {r.reconciliationFolio}
      </span>
    ),
  },
  {
    header: 'Proveedor / Factura CFDI',
    id: 'provider',
    render: (r) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{r.tagProvider}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Folio: {r.supplierInvoiceFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono truncate max-w-xs">{r.supplierInvoiceUuid}</div>
      </div>
    ),
  },
  {
    header: 'Periodo / Cruces',
    id: 'period',
    align: 'center',
    render: (r) => (
      <div>
        <div className="text-xs text-[var(--vtx-textSecondary)]">
          {new Date(r.periodStartDateUtc).toLocaleDateString('es-MX')} al{' '}
          {new Date(r.periodEndDateUtc).toLocaleDateString('es-MX')}
        </div>
        <div className="font-bold text-[var(--vtx-semanticCryoText)] mt-0.5 text-xs">{r.totalCrossingsCount} cruces conciliados</div>
      </div>
    ),
  },
  {
    header: 'Factura vs Esperado',
    id: 'amounts',
    align: 'right',
    render: (r) => (
      <div className="font-mono">
        <div className="font-bold text-[var(--vtx-textPrimary)]">
          ${r.totalInvoiceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          Esp: ${r.totalExpectedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
      </div>
    ),
  },
  {
    header: 'Diferencia',
    id: 'diff',
    align: 'right',
    render: (r) => (
      <span className={`font-mono font-bold ${
        Math.abs(r.discrepancyAmount) <= 1.0 ? 'text-[var(--vtx-semanticOkText)]' : 'text-[var(--vtx-semanticCritText)]'
      }`}>
        ${r.discrepancyAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    id: 'status',
    align: 'center',
    render: (r) => <VortexStatusBadge status={r.status} />,
  },
];
