import { VortexButton } from '../../components/vortex';
import {
  SatDownloadRequestDto,
  SatBlacklistRecordDto,
  FiscalReconciliationItemDto,
} from '../../types/modular-engine';
import { AlertTriangle, Eye } from 'lucide-react';

export const getReconciliationItemColumns = (
  onSelectDetail: (item: FiscalReconciliationItemDto) => void
) => [
  {
    key: 'uuid',
    header: 'UUID',
    render: (item: FiscalReconciliationItemDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{item.uuid.substring(0, 13)}...</span>
    ),
  },
  {
    key: 'issuerRfc',
    header: 'RFC Emisor',
    render: (item: FiscalReconciliationItemDto) => <span className="font-mono">{item.issuerRfc}</span>,
  },
  {
    key: 'issuerName',
    header: 'Razón Social',
    render: (item: FiscalReconciliationItemDto) => (
      <span className="truncate max-w-[180px] inline-block">{item.issuerName}</span>
    ),
  },
  {
    key: 'satAmount',
    header: 'Monto SAT',
    align: 'right' as const,
    render: (item: FiscalReconciliationItemDto) =>
      `$${item.satAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'erpAmount',
    header: 'Monto ERP',
    align: 'right' as const,
    render: (item: FiscalReconciliationItemDto) =>
      `$${item.erpAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`,
  },
  {
    key: 'satStatus',
    header: 'Estatus SAT',
    align: 'center' as const,
    render: (item: FiscalReconciliationItemDto) => (
      <span
        className={`px-2 py-0.5 rounded text-[10px] font-bold ${
          item.satStatus === 'CANCELADO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
            : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
        }`}
      >
        {item.satStatus}
      </span>
    ),
  },
  {
    key: 'riskLevel',
    header: 'Riesgo',
    align: 'center' as const,
    render: (item: FiscalReconciliationItemDto) => (
      <span
        className={`px-2 py-0.5 rounded border text-[10px] font-bold ${
          item.riskLevel === 'CRITICO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
            : item.riskLevel === 'ALTO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border-[var(--vtx-borderDefault)]'
        }`}
      >
        {item.riskLevel}
      </span>
    ),
  },
  {
    key: 'actions',
    header: 'Acción',
    align: 'right' as const,
    render: (item: FiscalReconciliationItemDto) => (
      <VortexButton
        variant="ghost"
        size="xs"
        icon={Eye}
        onClick={() => onSelectDetail(item)}
      >
        Ver Detalle
      </VortexButton>
    ),
  },
];

export const getSatDownloadRequestColumns = () => [
  {
    key: 'requestSatId',
    header: 'ID Solicitud',
    render: (req: SatDownloadRequestDto) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{req.requestSatId || `SOL-${req.id}`}</span>
    ),
  },
  {
    key: 'requestType',
    header: 'Tipo',
    render: (req: SatDownloadRequestDto) => <span className="font-semibold">{req.requestType}</span>,
  },
  {
    key: 'direction',
    header: 'Sentido',
    render: (req: SatDownloadRequestDto) => req.direction,
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (req: SatDownloadRequestDto) => (
      <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
        {req.status}
      </span>
    ),
  },
  {
    key: 'packagesCount',
    header: 'Paquetes',
    render: (req: SatDownloadRequestDto) => <span className="font-semibold">{req.packagesCount}</span>,
  },
  {
    key: 'createdAtUtc',
    header: 'Fecha Solicitud',
    render: (req: SatDownloadRequestDto) => new Date(req.createdAtUtc).toLocaleDateString(),
  },
];

export const getSatBlacklistColumns = () => [
  {
    key: 'rfc',
    header: 'RFC',
    render: (b: SatBlacklistRecordDto) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{b.rfc}</span>,
  },
  {
    key: 'legalName',
    header: 'Razón Social',
    render: (b: SatBlacklistRecordDto) => b.legalName,
  },
  {
    key: 'listType',
    header: 'Tipo Supuesto',
    render: (b: SatBlacklistRecordDto) => <span className="font-medium">{b.listType}</span>,
  },
  {
    key: 'taxpayerSituation',
    header: 'Situación Jurídica',
    render: (b: SatBlacklistRecordDto) => (
      <span
        className={`px-2 py-0.5 rounded border text-[10px] font-bold ${
          b.taxpayerSituation === 'DEFINITIVO'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
            : b.taxpayerSituation === 'PRESUNTO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
            : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
        }`}
      >
        {b.taxpayerSituation}
      </span>
    ),
  },
  {
    key: 'dofPublicationDateUtc',
    header: 'Publicación DOF',
    render: (b: SatBlacklistRecordDto) => new Date(b.dofPublicationDateUtc).toLocaleDateString(),
  },
  {
    key: 'isActiveRisk',
    header: 'Riesgo Activo',
    render: (b: SatBlacklistRecordDto) =>
      b.isActiveRisk ? (
        <span className="text-[var(--vtx-semanticCritText)] font-bold flex items-center gap-1">
          <AlertTriangle className="w-3.5 h-3.5" /> Sí
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)]">No</span>
      ),
  },
];
