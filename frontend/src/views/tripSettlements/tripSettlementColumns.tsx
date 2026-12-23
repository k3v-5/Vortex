import { Download } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  type VortexDataGridColumn,
  type VortexThemeTokens,
} from '../../components/vortex';
import type {
  PartnerTripSettlementDto,
  CargoLasherReceiptDto,
  TreasurySettlementBankLayoutDto,
  PartnerTripSettlementDetailDto,
  PartnerSettlementDeductionExpenseDto,
} from '../../types/modular-engine';

export function getSettlementColumns(
  tokens: VortexThemeTokens,
  onViewDetail: (row: PartnerTripSettlementDto) => void,
  onOpenAuth: (row: PartnerTripSettlementDto) => void,
  onOpenCancel: (row: PartnerTripSettlementDto) => void
): VortexDataGridColumn<PartnerTripSettlementDto>[] {
  return [
    { key: 'folio', header: 'Folio Liquidación', width: 140 },
    {
      key: 'settlementDate',
      header: 'Fecha',
      width: 120,
      render: (row) => new Date(row.settlementDate).toLocaleDateString('es-MX'),
    },
    { key: 'partnerName', header: 'Socio Comercial / Permisionario', width: 220 },
    { key: 'partnerTaxId', header: 'RFC', width: 130 },
    {
      key: 'totalFreightRevenue',
      header: 'Flete Bruto',
      width: 130,
      render: (row) => `$${row.totalFreightRevenue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'totalDeductions',
      header: 'Deducciones',
      width: 120,
      render: (row) => `$${row.totalDeductions.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'netPayableAmount',
      header: 'Neto a Pagar',
      width: 140,
      render: (row) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${row.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      width: 130,
      render: (row) => {
        const statusMap: Record<string, 'APPROVED' | 'PENDING' | 'REJECTED'> = {
          AUTORIZADA: 'APPROVED',
          BORRADOR: 'PENDING',
          CANCELADA: 'REJECTED',
          RECHAZADA: 'REJECTED',
        };
        return (
          <VortexStatusBadge
            tokens={tokens}
            status={statusMap[row.status] || 'PENDING'}
            labelOverride={row.status}
            size="sm"
          />
        );
      },
    },
    {
      key: 'id',
      header: 'Acciones',
      width: 210,
      render: (row) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            size="sm"
            variant="ghost"
            onClick={() => onViewDetail(row)}
          >
            Detalle
          </VortexButton>
          {row.status === 'BORRADOR' && (
            <VortexButton
              size="sm"
              variant="secondary"
              onClick={() => onOpenAuth(row)}
            >
              Autorizar
            </VortexButton>
          )}
          {row.status !== 'CANCELADA' && (
            <VortexButton
              size="sm"
              variant="danger"
              onClick={() => onOpenCancel(row)}
            >
              Cancelar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getLasherColumns(tokens: VortexThemeTokens): VortexDataGridColumn<CargoLasherReceiptDto>[] {
  return [
    { key: 'receiptFolio', header: 'Folio Recibo', width: 140 },
    {
      key: 'maneuverDate',
      header: 'Fecha Maniobra',
      width: 130,
      render: (row) => new Date(row.maneuverDate).toLocaleDateString('es-MX'),
    },
    { key: 'lasherWorkerName', header: 'Amarrador / Maniobrista', width: 200 },
    { key: 'yardLocationName', header: 'Patio Operativo', width: 180 },
    { key: 'operationType', header: 'Tipo Maniobra', width: 130 },
    { key: 'economicNumber', header: 'Unidad', width: 100 },
    {
      key: 'grossPayAmount',
      header: 'Importe Bruto',
      width: 120,
      render: (row) => `$${row.grossPayAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'taxWithheld',
      header: 'Retención ISR',
      width: 120,
      render: (row) => `$${row.taxWithheld.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'netPayAmount',
      header: 'Neto a Pagar',
      width: 120,
      render: (row) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${row.netPayAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      width: 120,
      render: (row) => (
        <VortexStatusBadge
          tokens={tokens}
          status={row.status === 'AGRUPADO' ? 'APPROVED' : 'PENDING'}
          labelOverride={row.status}
          size="sm"
        />
      ),
    },
  ];
}

export function getLayoutColumns(tokens: VortexThemeTokens): VortexDataGridColumn<TreasurySettlementBankLayoutDto>[] {
  return [
    { key: 'layoutFolio', header: 'Folio Archivo', width: 150 },
    { key: 'bankEntity', header: 'Institución Bancaria', width: 130 },
    {
      key: 'generatedDateUtc',
      header: 'Fecha Emisión',
      width: 130,
      render: (row) => new Date(row.generatedDateUtc).toLocaleDateString('es-MX'),
    },
    { key: 'totalBeneficiariesCount', header: 'Beneficiarios', width: 120 },
    {
      key: 'totalDispersedAmount',
      header: 'Monto Dispersado',
      width: 140,
      render: (row) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${row.totalDispersedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'fileHashMd5',
      header: 'Hash MD5 de Integridad',
      width: 200,
      render: (row) => <code className="text-xs text-[var(--vtx-textMuted)] font-mono">{row.fileHashMd5}</code>,
    },
    {
      key: 'layoutStatus',
      header: 'Estado',
      width: 120,
      render: (row) => (
        <VortexStatusBadge
          tokens={tokens}
          status={row.layoutStatus === 'DISPERSADO' ? 'APPROVED' : 'PENDING'}
          labelOverride={row.layoutStatus}
          size="sm"
        />
      ),
    },
    {
      key: 'id',
      header: 'Descarga',
      width: 120,
      render: (row) => (
        <VortexButton
          size="sm"
          variant="secondary"
          onClick={() => {
            const blob = new Blob([`LAYOUT:${row.layoutFolio}\nTOKEN:${row.downloadToken}`], { type: 'text/plain' });
            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = `layout_${row.layoutFolio}.txt`;
            a.click();
            URL.revokeObjectURL(url);
          }}
        >
          <Download className="w-3.5 h-3.5 mr-1" />
          Layout
        </VortexButton>
      ),
    },
  ];
}

export function getDetailTripColumns(tokens: VortexThemeTokens) {
  return [
    {
      key: 'waybill',
      header: 'Carta Porte / Asignación',
      render: (d: PartnerTripSettlementDetailDto) => <span className="font-medium">{d.waybillFolio || d.assignmentOrderFolio}</span>,
    },
    {
      key: 'route',
      header: 'Ruta',
      render: (d: PartnerTripSettlementDetailDto) => (
        <span style={{ color: tokens.textMuted }} className="text-xs">
          {`${d.routeOrigin} -> ${d.routeDestination}`}
        </span>
      ),
    },
    {
      key: 'unit',
      header: 'Unidad',
      render: (d: PartnerTripSettlementDetailDto) => <span className="text-xs">{d.economicNumber}</span>,
    },
    {
      key: 'freightAmount',
      header: 'Flete Bruto',
      align: 'right' as const,
      render: (d: PartnerTripSettlementDetailDto) => `$${d.freightAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
    },
    {
      key: 'partnerCommissionRate',
      header: 'Comisión',
      align: 'right' as const,
      render: (d: PartnerTripSettlementDetailDto) => `${(d.partnerCommissionRate * 100).toFixed(0)}%`,
    },
    {
      key: 'operatorSalaryDeduction',
      header: 'Sueldo Operador',
      align: 'right' as const,
      render: (d: PartnerTripSettlementDetailDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">
          -${d.operatorSalaryDeduction.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'partnerGrossEarnings',
      header: 'Ganancia Socio',
      align: 'right' as const,
      render: (d: PartnerTripSettlementDetailDto) => (
        <span className="font-semibold text-[var(--vtx-semanticOkText)]">
          ${d.partnerGrossEarnings.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
  ];
}

export function getDetailDeductionColumns(tokens: VortexThemeTokens) {
  return [
    {
      key: 'expenseConceptName',
      header: 'Concepto',
      render: (ded: PartnerSettlementDeductionExpenseDto) => <span className="font-medium">{ded.expenseConceptName}</span>,
    },
    {
      key: 'voucherFolio',
      header: 'Folio Vale',
      render: (ded: PartnerSettlementDeductionExpenseDto) => <span className="text-xs">{ded.voucherFolio}</span>,
    },
    {
      key: 'taxVoucherUuid',
      header: 'UUID Fiscal SAT',
      render: (ded: PartnerSettlementDeductionExpenseDto) => (
        <span style={{ color: tokens.textMuted }} className="text-xs font-mono">
          {ded.taxVoucherUuid || 'Sin UUID (No Fiscal)'}
        </span>
      ),
    },
    {
      key: 'amount',
      header: 'Importe Deducible',
      align: 'right' as const,
      render: (ded: PartnerSettlementDeductionExpenseDto) => (
        <span className="text-[var(--vtx-semanticCritText)] font-medium">
          -${ded.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
  ];
}
