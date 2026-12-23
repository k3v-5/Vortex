import { Dispatch, SetStateAction } from 'react';
import {
  VortexDataTableColumn,
  VortexButton,
} from '../../components/vortex';
import {
  CartaPorte31ComprobanteDto,
  CartaPorteCancellationLogDto,
  CartaPorte31Status,
  StampCartaPorte31Dto,
  CancelCartaPorte31Dto,
} from './cartaPorte31Types';

export const getStatusBadge = (status: CartaPorte31Status) => {
  switch (status) {
    case 'Borrador':
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textPrimary)]">
          Borrador
        </span>
      );
    case 'ValidadoListoTimbrar':
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)]">
          Validado / Listo PAC
        </span>
      );
    case 'TimbradoSat':
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
          Timbrado SAT
        </span>
      );
    case 'ErrorTimbrado':
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
          Error PAC
        </span>
      );
    case 'Cancelado':
      return (
        <span className="inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]">
          Cancelado SAT
        </span>
      );
    default:
      return <span>{status}</span>;
  }
};

interface ComprobantesColumnsOptions {
  handleValidateForStamping: (id: number) => void;
  setStampForm: Dispatch<SetStateAction<StampCartaPorte31Dto>>;
  setShowStampModal: (open: boolean) => void;
  setCancelForm: Dispatch<SetStateAction<CancelCartaPorte31Dto>>;
  setShowCancelModal: (open: boolean) => void;
}

export const getComprobantesColumns = ({
  handleValidateForStamping,
  setStampForm,
  setShowStampModal,
  setCancelForm,
  setShowCancelModal,
}: ComprobantesColumnsOptions): VortexDataTableColumn<CartaPorte31ComprobanteDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (c) => (
      <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">
        {c.folio}
        {c.assignmentOrderFolio && (
          <span className="block text-xs font-normal text-[color:var(--vtx-textMuted)]">
            Ref: {c.assignmentOrderFolio}
          </span>
        )}
      </span>
    ),
  },
  {
    key: 'tipoComprobante',
    header: 'Tipo / IdCCP',
    render: (c) => (
      <div>
        <span className="inline-block px-1.5 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-bgSubtle)] mr-1.5">
          {c.tipoComprobante === 'I' ? 'Ingreso' : 'Traslado'}
        </span>
        <span className="font-mono text-xs text-[color:var(--vtx-textMuted)] block truncate max-w-[130px]" title={c.idCCP}>
          {c.idCCP}
        </span>
      </div>
    ),
  },
  {
    key: 'customerLegalName',
    header: 'Cliente',
    render: (c) => (
      <div>
        <div className="font-medium truncate max-w-[180px]">{c.customerLegalName}</div>
        <span className="text-xs text-[color:var(--vtx-textMuted)] font-mono">{c.customerRfc}</span>
      </div>
    ),
  },
  {
    key: 'originLocationName',
    header: 'Ruta (Origen → Destino)',
    render: (c) => (
      <div>
        <div className="truncate max-w-[200px]">
          {c.originLocationName} &rarr; {c.destinationLocationName}
        </div>
        {c.isInternationalTransport && (
          <span className="inline-flex items-center text-[10px] text-[color:var(--vtx-semanticWarnText)] font-bold uppercase">
            Internacional ({c.customsRegimeSat || 'EXP'})
          </span>
        )}
      </div>
    ),
  },
  {
    key: 'tractorUnitCode',
    header: 'Unidad / Config',
    render: (c) => (
      <div>
        <span className="font-medium">{c.tractorUnitCode}</span>
        <span className="text-xs text-[color:var(--vtx-textMuted)] block font-mono">
          {c.vehicleConfigurationSat} {c.trailer1Code ? `+ ${c.trailer1Code}` : ''} {c.trailer2Code ? `+ ${c.trailer2Code}` : ''}
        </span>
      </div>
    ),
  },
  {
    key: 'totalDistanceKm',
    header: 'Distancia',
    align: 'right',
    render: (c) => `${c.totalDistanceKm.toLocaleString('es-MX')} km`,
  },
  {
    key: 'totalAmount',
    header: 'Total Facturado',
    align: 'right',
    render: (c) => (
      <span className="font-bold text-[color:var(--vtx-textPrimary)]">
        ${c.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (c) => getStatusBadge(c.status),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'center',
    render: (c) => (
      <div className="flex items-center justify-center gap-1.5" onClick={(e) => e.stopPropagation()}>
        {c.status === 'Borrador' && (
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => handleValidateForStamping(c.id)}
            title="Validar reglas fiscales SAT"
          >
            Validar
          </VortexButton>
        )}

        {c.status === 'ValidadoListoTimbrar' && (
          <VortexButton
            size="xs"
            onClick={() => {
              setStampForm((prev) => ({ ...prev, id: c.id }));
              setShowStampModal(true);
            }}
            title="Timbrar comprobante con PAC"
          >
            Timbrar PAC
          </VortexButton>
        )}

        {c.status === 'TimbradoSat' && (
          <VortexButton
            size="xs"
            variant="danger"
            onClick={() => {
              setCancelForm((prev) => ({ ...prev, id: c.id }));
              setShowCancelModal(true);
            }}
            title="Cancelar comprobante ante el SAT"
          >
            Cancelar SAT
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const cancellationsColumns: VortexDataTableColumn<CartaPorteCancellationLogDto>[] = [
  {
    key: 'folio',
    header: 'Folio Comprobante',
    render: (log) => <span className="font-semibold text-[color:var(--vtx-semanticCryoText)]">{log.folio}</span>,
  },
  {
    key: 'uuid',
    header: 'UUID Fiscal Cancelado',
    render: (log) => <span className="font-mono text-[color:var(--vtx-textSecondary)]">{log.uuid}</span>,
  },
  {
    key: 'cancellationReasonCode',
    header: 'Motivo SAT',
    align: 'center',
    render: (log) => (
      <span className="inline-block px-2 py-0.5 rounded font-bold bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
        Motivo {log.cancellationReasonCode}
      </span>
    ),
  },
  {
    key: 'replacementUuid',
    header: 'UUID Sustituto',
    render: (log) => <span className="font-mono text-[color:var(--vtx-textMuted)]">{log.replacementUuid || 'No aplica'}</span>,
  },
  {
    key: 'requestedByUser',
    header: 'Usuario Solicitante',
  },
  {
    key: 'requestedAtUtc',
    header: 'Fecha Solicitud',
    render: (log) => new Date(log.requestedAtUtc).toLocaleString('es-MX'),
  },
  {
    key: 'satAcknowledgementHash',
    header: 'Hash Acuse SAT (Control)',
    render: (log) => (
      <span className="font-mono text-[10px] truncate max-w-[200px] block" title={log.satAcknowledgementHash}>
        {log.satAcknowledgementHash}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Estatus',
    align: 'center',
    render: () => (
      <span className="inline-block px-2 py-0.5 rounded font-semibold bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]">
        Cancelado
      </span>
    ),
  },
];
