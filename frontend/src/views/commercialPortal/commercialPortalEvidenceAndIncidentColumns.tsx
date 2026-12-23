import { CheckCircle, Clock } from 'lucide-react';
import {
  DeliveryEvidenceDto,
  CommercialIncidentDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexCopyChip,
  VortexButton,
} from '../../components/vortex';

export function getEvidencesColumns(tokens: any): VortexDataTableColumn<DeliveryEvidenceDto>[] {
  return [
    {
      header: 'Folio e-POD',
      render: (ev) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {ev.evidenceFolio}
        </span>
      ),
    },
    {
      header: 'Orden de Embarque',
      render: (ev) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          {ev.shippingOrderFolio}
        </span>
      ),
    },
    {
      header: 'Factura Relacionada',
      render: (ev) => (
        <span className="font-mono" style={{ color: tokens.textMuted }}>
          {ev.invoiceFolio || 'Pendiente'}
        </span>
      ),
    },
    {
      header: 'Tipo Evidencia',
      render: (ev) => <VortexStatusBadge status="CRYO" labelOverride={String(ev.evidenceType)} />,
    },
    {
      header: 'Receptor / Bodega',
      render: (ev) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>
            {ev.receiverPersonName}
          </div>
          {ev.deliveryLocationAddress && (
            <div className="text-xs" style={{ color: tokens.textMuted }}>
              {ev.deliveryLocationAddress}
            </div>
          )}
        </div>
      ),
    },
    {
      header: 'Fecha Entrega',
      render: (ev) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {new Date(ev.deliveryTimestampUtc).toLocaleDateString('es-MX', {
            day: '2-digit',
            month: 'short',
            year: 'numeric',
            hour: '2-digit',
            minute: '2-digit',
          })}
        </span>
      ),
    },
    {
      header: 'Hash Criptográfico Control',
      render: (ev) => (
        <VortexCopyChip
          value={ev.fileSha256Hash}
          label={`${ev.fileSha256Hash.substring(0, 12)}...`}
        />
      ),
    },
    {
      header: 'Verificación',
      align: 'center',
      render: (ev) => (
        ev.isVerified ? (
          <span className="inline-flex items-center text-xs font-semibold" style={{ color: tokens.semanticOkText }}>
            <CheckCircle className="w-4 h-4 mr-1" /> Validada
          </span>
        ) : (
          <span className="inline-flex items-center text-xs font-semibold" style={{ color: tokens.semanticWarnText }}>
            <Clock className="w-4 h-4 mr-1" /> En Revisión
          </span>
        )
      ),
    },
  ];
}

export function getIncidentsColumns(
  tokens: any,
  onResolve: (inc: CommercialIncidentDto) => void,
): VortexDataTableColumn<CommercialIncidentDto>[] {
  return [
    {
      header: 'Folio',
      render: (inc) => (
        <span className="font-mono font-bold" style={{ color: tokens.semanticWarnText }}>
          {inc.folio}
        </span>
      ),
    },
    {
      header: 'Título / Asunto',
      render: (inc) => (
        <div>
          <div className="font-semibold" style={{ color: tokens.textPrimary }}>
            {inc.title}
          </div>
          <div className="text-xs line-clamp-1" style={{ color: tokens.textMuted }}>
            {inc.incidentDescription}
          </div>
        </div>
      ),
    },
    {
      header: 'Categoría',
      render: (inc) => <VortexStatusBadge status="CRYO" labelOverride={inc.incidentCategory} />,
    },
    {
      header: 'Severidad',
      align: 'center',
      render: (inc) => {
        const isCrit = inc.severity === 'Critical' || inc.severity === 4;
        const isHigh = inc.severity === 'High' || inc.severity === 3;
        return (
          <VortexStatusBadge
            status={isCrit ? 'CRIT' : isHigh ? 'WARN' : 'INFO'}
            labelOverride={String(inc.severity)}
          />
        );
      },
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (inc) => (
        <VortexStatusBadge
          status={inc.status === 'Resolved' || inc.status === 3 ? 'OK' : 'WARN'}
          labelOverride={inc.status.toString()}
        />
      ),
    },
    {
      header: 'Impacto ($)',
      align: 'right',
      render: (inc) => (
        <span className="font-mono" style={{ color: tokens.textPrimary }}>
          {inc.financialImpactAmount
            ? `$${inc.financialImpactAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : '-'}
        </span>
      ),
    },
    {
      header: 'Reportado Por',
      render: (inc) => <span className="text-xs" style={{ color: tokens.textMuted }}>{inc.reportedBy}</span>,
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (inc) => (
        inc.status !== 'Resolved' && inc.status !== 3 && inc.status !== 'Rejected' && inc.status !== 4 ? (
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onResolve(inc)}
          >
            Resolver
          </VortexButton>
        ) : null
      ),
    },
  ];
}
