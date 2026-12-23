import { useMemo } from 'react';
import { VortexButton } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  DrayageTransferTripDto,
  InterchangeContractTirDto,
  CustomsPedimentoRegistrationDto,
  CrossBorderBridgeTollRecordDto,
  InternationalFreightInvoiceDto
} from '../../types/modular-engine';

export const getStatusBadge = (status: string) => {
  switch (status) {
    case 'CRUCE_EXITOSO':
    case 'VALIDADO_SAT':
    case 'PAGADA':
      return 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]';
    case 'EN_MODULO_ADUANAL':
    case 'EN_TRANSITO':
      return 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]';
    case 'DESADUANADO_VERDE':
      return 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]';
    case 'RECONOCIMIENTO_ROJO':
      return 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]';
    case 'FALSO_FLETE':
    case 'CANCELADO':
      return 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]';
    default:
      return 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)] border-[var(--vtx-borderDefault)]';
  }
};

interface ColumnsProps {
  onOpenStatusModal: (trip: DrayageTransferTripDto) => void;
}

export function useInternationalDrayageColumns({ onOpenStatusModal }: ColumnsProps) {
  const tripColumns = useMemo<VortexDataTableColumn<DrayageTransferTripDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio',
      render: (trip) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{trip.folio}</span>,
    },
    {
      id: 'type',
      header: 'Tipo',
      render: (trip) => (
        <span className="text-xs font-medium px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {trip.transferType}
        </span>
      ),
    },
    {
      id: 'trailer',
      header: 'Caja / Línea',
      render: (trip) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trip.trailerEconomicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{trip.trailerLine} ({trip.cargoType})</div>
        </div>
      ),
    },
    {
      id: 'tractor',
      header: 'Tractor / Operador',
      render: (trip) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trip.tractorEconomicNumber}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{trip.driverFullName}</div>
        </div>
      ),
    },
    {
      id: 'customer',
      header: 'Cliente',
      render: (trip) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{trip.customerName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{trip.originFacilityName} &rarr; {trip.destinationFacilityName}</div>
        </div>
      ),
    },
    {
      id: 'customs',
      header: 'Aduana / Puente',
      render: (trip) => (
        <div>
          <div className="text-[var(--vtx-textPrimary)] font-medium">{trip.customsPort}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{trip.internationalBridgeName}</div>
        </div>
      ),
    },
    {
      id: 'rate',
      header: 'Tarifa USD',
      align: 'right',
      render: (trip) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${trip.rateAmount.toFixed(2)} {trip.currency}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (trip) => (
        <span className={`inline-block px-2.5 py-1 text-xs font-semibold rounded-full border ${getStatusBadge(trip.tripStatus)}`}>
          {trip.tripStatus}
        </span>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (trip) => (
        <VortexButton
          size="xs"
          variant="secondary"
          onClick={() => onOpenStatusModal(trip)}
        >
          Estatus
        </VortexButton>
      ),
    },
  ], [onOpenStatusModal]);

  const interchangeColumns = useMemo<VortexDataTableColumn<InterchangeContractTirDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio TIR',
      render: (tir) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{tir.contractFolio}</span>,
    },
    {
      id: 'type',
      header: 'Tipo',
      render: (tir) => (
        <span className={`text-xs font-semibold px-2 py-0.5 rounded border ${tir.interchangeType === 'RECEPCION' ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]' : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'}`}>
          {tir.interchangeType}
        </span>
      ),
    },
    {
      id: 'trailer',
      header: 'Propietario / Remolque',
      render: (tir) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{tir.trailerEconomicNumber} ({tir.boxType})</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{tir.boxOwnerName}</div>
        </div>
      ),
    },
    {
      id: 'ctpat',
      header: 'Sello de Seguridad',
      render: (tir) => <span className="font-mono text-xs text-[var(--vtx-textPrimary)]">{tir.ctpatSecuritySealNumber1}</span>,
    },
    {
      id: 'condition',
      header: 'Condición Física',
      render: (tir) => (
        <span className={`text-xs font-semibold px-2 py-0.5 rounded ${tir.physicalConditionAssessment === 'CON_DANOS' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'}`}>
          {tir.physicalConditionAssessment}
        </span>
      ),
    },
    {
      id: 'yard',
      header: 'Patio Intercambio',
      render: (tir) => <span className="text-[var(--vtx-textSecondary)]">{tir.interchangeYardLocation}</span>,
    },
    {
      id: 'days',
      header: 'Días Demora',
      align: 'right',
      render: (tir) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{tir.demurrageDaysIncurred} días</span>,
    },
    {
      id: 'charge',
      header: 'Cobro Demora (USD)',
      align: 'right',
      render: (tir) => <span className="font-bold text-[var(--vtx-textPrimary)]">${tir.demurrageTotalChargedUsd.toFixed(2)}</span>,
    },
  ], []);

  const pedimentoColumns = useMemo<VortexDataTableColumn<CustomsPedimentoRegistrationDto>[]>(() => [
    {
      id: 'number',
      header: 'No. Pedimento',
      render: (ped) => <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{ped.pedimentoNumber}</span>,
    },
    {
      id: 'key',
      header: 'Clave',
      render: (ped) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{ped.customsKey}</span>,
    },
    {
      id: 'customs',
      header: 'Aduana / Patente',
      render: (ped) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">Aduana {ped.customsPortCode}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Patente: {ped.customsBrokerPatent}</div>
        </div>
      ),
    },
    {
      id: 'invoice',
      header: 'Invoice Comercial',
      render: (ped) => <span className="font-mono text-[var(--vtx-textSecondary)]">{ped.commercialInvoiceNumber}</span>,
    },
    {
      id: 'company',
      header: 'Empresa / RFC',
      render: (ped) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{ped.importerExporterName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{ped.importerExporterRfcOrTaxId}</div>
        </div>
      ),
    },
    {
      id: 'valUsd',
      header: 'Valor USD',
      align: 'right',
      render: (ped) => <span className="font-bold text-[var(--vtx-textPrimary)]">${ped.commercialValueUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })}</span>,
    },
    {
      id: 'valMxn',
      header: 'Valor MXN',
      align: 'right',
      render: (ped) => <span className="text-[var(--vtx-textSecondary)]">${ped.commercialValueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
    },
    {
      id: 'status',
      header: 'Estatus SAT',
      align: 'center',
      render: (ped) => (
        <span className={`inline-block px-2.5 py-1 text-xs font-semibold rounded-full border ${getStatusBadge(ped.validationStatus)}`}>
          {ped.validationStatus}
        </span>
      ),
    },
  ], []);

  const tollColumns = useMemo<VortexDataTableColumn<CrossBorderBridgeTollRecordDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio Peaje',
      render: (toll) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{toll.tollFolio}</span>,
    },
    {
      id: 'bridge',
      header: 'Puente Internacional',
      render: (toll) => <span className="font-medium text-[var(--vtx-textPrimary)]">{toll.bridgeName}</span>,
    },
    {
      id: 'direction',
      header: 'Sentido de Cruce',
      render: (toll) => (
        <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          {toll.crossingDirection}
        </span>
      ),
    },
    {
      id: 'tag',
      header: 'Transponder / Tag',
      render: (toll) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{toll.transponderTagNumber}</span>,
    },
    {
      id: 'axles',
      header: 'Ejes',
      align: 'center',
      render: (toll) => <span className="font-semibold">{toll.axlesCount} ejes</span>,
    },
    {
      id: 'method',
      header: 'Método de Pago',
      render: (toll) => <span className="text-[var(--vtx-textSecondary)]">{toll.paymentMethod}</span>,
    },
    {
      id: 'costUsd',
      header: 'Costo USD',
      align: 'right',
      render: (toll) => <span className="font-bold text-[var(--vtx-textPrimary)]">${toll.tollCostUsd.toFixed(2)}</span>,
    },
    {
      id: 'costMxn',
      header: 'Costo MXN',
      align: 'right',
      render: (toll) => <span className="text-[var(--vtx-textSecondary)]">${toll.tollCostMxn.toFixed(2)}</span>,
    },
  ], []);

  const invoiceColumns = useMemo<VortexDataTableColumn<InternationalFreightInvoiceDto>[]>(() => [
    {
      id: 'folio',
      header: 'Folio Factura',
      render: (inv) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{inv.invoiceFolio}</span>,
    },
    {
      id: 'customer',
      header: 'Cliente',
      render: (inv) => <span className="font-medium text-[var(--vtx-textPrimary)]">{inv.customerName}</span>,
    },
    {
      id: 'rfc',
      header: 'RFC / Tax ID',
      render: (inv) => <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{inv.customerRfcOrTaxId}</span>,
    },
    {
      id: 'subtotal',
      header: 'Subtotal USD',
      align: 'right',
      render: (inv) => <span className="font-medium">${inv.subtotalUsd.toFixed(2)}</span>,
    },
    {
      id: 'vat',
      header: '% IVA (Art. 29)',
      align: 'center',
      render: (inv) => (
        <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          {inv.vatRatePercent.toFixed(1)}% (Exportación)
        </span>
      ),
    },
    {
      id: 'total',
      header: 'Total USD',
      align: 'right',
      render: (inv) => <span className="font-bold text-[var(--vtx-textPrimary)]">${inv.totalUsd.toFixed(2)}</span>,
    },
    {
      id: 'uuid',
      header: 'UUID SAT',
      render: (inv) => <span className="font-mono text-xs text-[var(--vtx-textMuted)] truncate max-w-xs">{inv.fiscalStampUuid}</span>,
    },
    {
      id: 'status',
      header: 'Estatus',
      align: 'center',
      render: (inv) => (
        <span className={`inline-block px-2.5 py-1 text-xs font-semibold rounded-full border ${getStatusBadge(inv.paymentStatus)}`}>
          {inv.paymentStatus}
        </span>
      ),
    },
  ], []);

  return {
    tripColumns,
    interchangeColumns,
    pedimentoColumns,
    tollColumns,
    invoiceColumns
  };
}
