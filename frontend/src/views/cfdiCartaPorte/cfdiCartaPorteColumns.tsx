import { CheckCircle2, XCircle, Printer } from 'lucide-react';
import type { VortexThemeTokens, VortexDataGridColumn } from '../../components/vortex';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type {
  CfdiCartaPorteDocumentDto,
  CartaPorteInstructionLetterDto,
  TransitDamageRecordDto,
} from '../../types/modular-engine';

interface ColumnOptions {
  tokens: VortexThemeTokens;
  actionLoading: boolean;
  onStamp: (doc: CfdiCartaPorteDocumentDto) => void;
  onOpenCancel: (doc: CfdiCartaPorteDocumentDto) => void;
  onPrint: (doc: CfdiCartaPorteDocumentDto) => void;
}

export const getDocumentColumns = ({
  tokens,
  actionLoading,
  onStamp,
  onOpenCancel,
  onPrint,
}: ColumnOptions): VortexDataGridColumn<CfdiCartaPorteDocumentDto>[] => [
  {
    key: 'folio',
    header: 'Folio / Serie',
    width: 140,
    render: (row) => (
      <div>
        <span className="font-mono font-bold">{row.folio}</span>
        <span className="text-[11px] block font-mono text-[var(--vtx-textMuted)]">
          {row.series} · CCP {row.ccpVersion}
        </span>
      </div>
    ),
  },
  {
    key: 'documentType',
    header: 'Tipo',
    width: 100,
    render: (row) => (
      <VortexStatusBadge
        tokens={tokens}
        status={row.documentType === 'Ingreso' ? 'APPROVED' : 'PENDING'}
        labelOverride={row.documentType}
        size="sm"
      />
    ),
  },
  {
    key: 'clientName',
    header: 'Cliente / Receptor',
    width: 220,
    render: (row) => (
      <div>
        <div className="font-semibold text-xs truncate">{row.clientName}</div>
        <div className="text-[10px] font-mono text-[var(--vtx-textMuted)]">{row.clientTaxId}</div>
      </div>
    ),
  },
  {
    key: 'transport',
    header: 'Recursos de Transporte',
    width: 200,
    render: (row) => (
      <div>
        <div className="text-xs truncate">{row.operatorName}</div>
        <div className="text-[10px] font-mono text-[var(--vtx-textMuted)]">
          {row.economicNumber} · Placas: {row.vehiclePlates}
        </div>
      </div>
    ),
  },
  {
    key: 'totalAmount',
    header: 'Importe Total',
    width: 120,
    render: (row) => (
      <span className="font-mono font-bold text-xs">
        ${row.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'stampingStatus',
    header: 'Estado Timbrado',
    width: 130,
    render: (row) => {
      const statusMap: Record<string, 'APPROVED' | 'PENDING' | 'REJECTED' | 'WARNING'> = {
        TIMBRADO: 'APPROVED',
        BORRADOR: 'PENDING',
        CANCELADO: 'REJECTED',
        RECHAZADO: 'WARNING',
      };
      return (
        <VortexStatusBadge
          tokens={tokens}
          status={statusMap[row.stampingStatus] || 'PENDING'}
          labelOverride={row.stampingStatus}
          size="sm"
        />
      );
    },
  },
  {
    key: 'actions',
    header: 'Acciones Fiscales',
    width: 220,
    render: (row) => (
      <div className="flex items-center gap-1.5">
        {row.stampingStatus === 'BORRADOR' && (
          <VortexButton
            tokens={tokens}
            variant="primary"
            size="sm"
            onClick={() => onStamp(row)}
            loading={actionLoading} disabled={actionLoading}
          >
            <CheckCircle2 className="w-3 h-3 mr-1" />
            Timbrar
          </VortexButton>
        )}

        {row.stampingStatus === 'TIMBRADO' && (
          <VortexButton
            tokens={tokens}
            variant="danger"
            size="sm"
            onClick={() => onOpenCancel(row)}
            loading={actionLoading} disabled={actionLoading}
          >
            <XCircle className="w-3 h-3 mr-1" />
            Cancelar
          </VortexButton>
        )}

        <VortexButton
          tokens={tokens}
          variant="ghost"
          size="sm"
          onClick={() => onPrint(row)}
          loading={actionLoading} disabled={actionLoading}
          title="Ver Representación Impresa y QR"
        >
          <Printer className="w-3.5 h-3.5" />
        </VortexButton>
      </div>
    ),
  },
];

export const getInstructionColumns = (
  tokens: VortexThemeTokens
): VortexDataGridColumn<CartaPorteInstructionLetterDto>[] => [
  {
    key: 'instructionFolio',
    header: 'Folio Instrucción',
    width: 150,
    render: (row) => <span className="font-mono font-bold text-xs">{row.instructionFolio}</span>,
  },
  {
    key: 'clientName',
    header: 'Cliente Solicitante',
    width: 220,
    render: (row) => <span className="text-xs font-semibold">{row.clientName}</span>,
  },
  {
    key: 'commodityType',
    header: 'Tipo de Carga',
    width: 180,
    render: (row) => <span className="text-xs text-[var(--vtx-textSecondary)]">{row.commodityType}</span>,
  },
  {
    key: 'authorizedRouteCorridor',
    header: 'Corredor Carretero',
    width: 220,
    render: (row) => <span className="text-xs font-mono">{row.authorizedRouteCorridor}</span>,
  },
  {
    key: 'handlingInstructions',
    header: 'Instrucciones Especiales',
    width: 260,
    render: (row) => <span className="text-xs text-[var(--vtx-textMuted)] truncate block">{row.handlingInstructions}</span>,
  },
  {
    key: 'requiresArmedEscort',
    header: 'Custodia Armada',
    width: 120,
    render: (row) => (
      <VortexStatusBadge
        tokens={tokens}
        status={row.requiresArmedEscort ? 'WARNING' : 'APPROVED'}
        labelOverride={row.requiresArmedEscort ? 'REQUERIDA' : 'NO APLICA'}
        size="sm"
      />
    ),
  },
];

export const getDamageColumns = (
  tokens: VortexThemeTokens
): VortexDataGridColumn<TransitDamageRecordDto>[] => [
  {
    key: 'damageFolio',
    header: 'Folio Siniestro',
    width: 140,
    render: (row) => <span className="font-mono font-bold text-xs">{row.damageFolio}</span>,
  },
  {
    key: 'economicNumber',
    header: 'Unidad / VIN',
    width: 180,
    render: (row) => (
      <div>
        <span className="font-mono text-xs font-semibold">{row.economicNumber}</span>
        <span className="text-[10px] block font-mono text-[var(--vtx-textMuted)]">{row.vehicleVin || 'N/A'}</span>
      </div>
    ),
  },
  {
    key: 'damageCodeVw',
    header: 'Código / Severidad',
    width: 140,
    render: (row) => (
      <div className="flex items-center gap-1.5">
        <span className="font-mono font-bold text-xs bg-[var(--vtx-bgElevated)] px-1.5 py-0.5 rounded">{row.damageCodeVw}</span>
        <VortexStatusBadge
          tokens={tokens}
          status={row.severityLevel === 'Grave' ? 'REJECTED' : row.severityLevel === 'Menor' ? 'WARNING' : 'PENDING'}
          labelOverride={row.severityLevel}
          size="sm"
        />
      </div>
    ),
  },
  {
    key: 'damageDescription',
    header: 'Descripción del Daño',
    width: 240,
    render: (row) => <span className="text-xs text-[var(--vtx-textSecondary)] truncate block">{row.damageDescription}</span>,
  },
  {
    key: 'estimatedRepairCost',
    header: 'Costo Estimado',
    width: 130,
    render: (row) => (
      <span className="font-mono font-bold text-xs text-[var(--vtx-semanticCritText)]">
        ${row.estimatedRepairCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'claimStatus',
    header: 'Estado Reclamo',
    width: 140,
    render: (row) => (
      <VortexStatusBadge
        tokens={tokens}
        status={row.claimStatus === 'Cerrado' ? 'APPROVED' : row.claimStatus === 'Reclamado Aseguradora' ? 'WARNING' : 'PENDING'}
        labelOverride={row.claimStatus}
        size="sm"
      />
    ),
  },
];
