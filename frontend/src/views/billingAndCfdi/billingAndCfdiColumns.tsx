import { VortexButton } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  CfdiBillingDocumentSummaryDto,
  CfdiCartaPorteSupplementDto,
  CfdiCancellationRequestDto,
  CfdiRetentionPaymentSummaryDto,
  CfdiCatalogUsoDto,
} from '../../types/modular-engine';

export function createCfdiColumns(
  onStamp: (id: number) => void,
  onOpenCancel: (doc: CfdiBillingDocumentSummaryDto) => void
): VortexDataTableColumn<CfdiBillingDocumentSummaryDto>[] {
  return [
    {
      header: 'Serie / Folio',
      render: (doc) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)]">
          {doc.serie}-{doc.folio}
        </span>
      ),
    },
    {
      header: 'Tipo',
      render: (doc) => (
        <span className="px-2 py-0.5 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          {doc.tipoComprobante === 'I' ? 'Ingreso' : doc.tipoComprobante === 'T' ? 'Traslado' : doc.tipoComprobante}
        </span>
      ),
    },
    {
      header: 'UUID SAT',
      render: (doc) => (
        <span className="font-mono text-xs text-[var(--vtx-textMuted)]">
          {doc.uuidSat ? doc.uuidSat.slice(0, 18) + '...' : <span className="text-[var(--vtx-textMuted)] italic">Sin timbrar</span>}
        </span>
      ),
    },
    {
      header: 'Fecha',
      render: (doc) => (
        <span className="text-xs">{doc.fechaEmision ? new Date(doc.fechaEmision).toLocaleDateString() : '-'}</span>
      ),
    },
    {
      header: 'Cliente / RFC',
      render: (doc) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)] text-xs">{doc.razonSocialReceptor}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{doc.rfcReceptor}</div>
        </div>
      ),
    },
    {
      header: 'Subtotal',
      align: 'right',
      render: (doc) => (
        <span className="font-mono text-xs">${doc.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Total',
      align: 'right',
      render: (doc) => (
        <span className="font-bold font-mono text-xs text-[var(--vtx-textPrimary)]">
          ${doc.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {doc.moneda}
        </span>
      ),
    },
    {
      header: 'Estado SAT',
      align: 'center',
      render: (doc) => (
        <span
          className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
            doc.estadoTimbrado === 'TimbradoSAT'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : doc.estadoTimbrado === 'CanceladoSAT'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : doc.estadoTimbrado === 'CanceladoPendiente'
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {doc.estadoTimbrado}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (doc) => (
        <div className="flex items-center justify-center gap-1">
          {doc.estadoTimbrado === 'Borrador' && (
            <VortexButton
              size="xs"
              variant="primary"
              onClick={() => onStamp(doc.id)}
            >
              Timbrar SAT
            </VortexButton>
          )}
          {doc.estadoTimbrado === 'TimbradoSAT' && (
            <VortexButton
              size="xs"
              variant="danger"
              onClick={() => onOpenCancel(doc)}
            >
              Cancelar SAT
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function createCartaPorteColumns(
  onStamp: (id: number) => void
): VortexDataTableColumn<CfdiCartaPorteSupplementDto>[] {
  return [
    {
      header: 'IdCCP (Carta Porte 3.1)',
      render: (cp) => (
        <span className="font-mono font-semibold text-xs text-[var(--vtx-semanticCryoText)]">{cp.idCcp}</span>
      ),
    },
    {
      header: 'Origen / Salida',
      render: (cp) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)] text-xs">{cp.origenNombre}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{cp.origenRfc}</div>
        </div>
      ),
    },
    {
      header: 'Destino / Llegada',
      render: (cp) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)] text-xs">{cp.destinoNombre}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{cp.destinoRfc}</div>
        </div>
      ),
    },
    {
      header: 'Distancia',
      align: 'right',
      render: (cp) => <span className="font-mono text-xs">{cp.totalDistRecKm} km</span>,
    },
    {
      header: 'Unidad / Placa',
      render: (cp) => (
        <div className="text-xs">
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{cp.placaTracto}</div>
          <div className="text-[var(--vtx-textMuted)]">{cp.configVehicular}</div>
        </div>
      ),
    },
    {
      header: 'Operador',
      render: (cp) => (
        <div className="text-xs">
          <div className="font-medium text-[var(--vtx-textPrimary)]">{cp.operadorNombre}</div>
          <div className="text-[var(--vtx-textMuted)]">{cp.operadorNumLicencia}</div>
        </div>
      ),
    },
    {
      header: 'Peso Bruto',
      align: 'right',
      render: (cp) => <span className="font-mono text-xs">{cp.pesoBrutoTotalKg.toLocaleString()} kg</span>,
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (cp) => (
        <div className="flex items-center justify-center">
          <VortexButton
            size="xs"
            variant="primary"
            onClick={() => onStamp(cp.id)}
          >
            Timbrar CP
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function createCancellationColumns(
  onProcessMock: (reqId: number, statusSat: string) => void
): VortexDataTableColumn<CfdiCancellationRequestDto>[] {
  return [
    {
      header: 'UUID Original',
      render: (c) => (
        <span className="font-mono text-xs font-semibold text-[var(--vtx-textPrimary)]">{c.uuidOriginal}</span>
      ),
    },
    {
      header: 'Motivo SAT',
      align: 'center',
      render: (c) => (
        <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-xs font-semibold text-[var(--vtx-textSecondary)]">
          {c.motivoCancelacion === '01' ? '01 (Con relación)' : c.motivoCancelacion === '02' ? '02 (Sin relación)' : c.motivoCancelacion}
        </span>
      ),
    },
    {
      header: 'UUID Sustituto',
      render: (c) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{c.folioSustitucionUuid || '-'}</span>,
    },
    {
      header: 'Fecha Solicitud',
      render: (c) => <span className="text-xs">{new Date(c.fechaSolicitud).toLocaleString()}</span>,
    },
    {
      header: 'Solicitante',
      render: (c) => <span className="text-xs">{c.solicitadoPor}</span>,
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (c) => (
        <span
          className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
            c.estatusCancelacion === 'Aceptada'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : c.estatusCancelacion === 'RechazadaPorReceptor'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          }`}
        >
          {c.estatusCancelacion}
        </span>
      ),
    },
    {
      header: 'Acciones SAT',
      align: 'center',
      render: (c) => (
        <div className="flex items-center justify-center gap-1">
          {c.estatusCancelacion === 'EnProceso' && (
            <>
              <VortexButton
                size="xs"
                variant="primary"
                onClick={() => onProcessMock(c.id, 'Aceptada')}
              >
                Aceptar (SAT)
              </VortexButton>
              <VortexButton
                size="xs"
                variant="danger"
                onClick={() => onProcessMock(c.id, 'RechazadaPorReceptor')}
              >
                Rechazar
              </VortexButton>
            </>
          )}
        </div>
      ),
    },
  ];
}

export function createRetentionColumns(
  onStamp: (id: number) => void
): VortexDataTableColumn<CfdiRetentionPaymentSummaryDto>[] {
  return [
    {
      header: 'Folio Interno',
      render: (r) => <span className="font-semibold text-[var(--vtx-textPrimary)] text-xs">{r.folioInt}</span>,
    },
    {
      header: 'UUID SAT',
      render: (r) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{r.uuidSat ? r.uuidSat.slice(0, 18) + '...' : '-'}</span>,
    },
    {
      header: 'Clave SAT',
      render: (r) => (
        <span className="text-xs">
          <span className="font-semibold text-[var(--vtx-textPrimary)]">{r.cveRetenc}</span> - {r.descRetenc}
        </span>
      ),
    },
    {
      header: 'Receptor / RFC',
      render: (r) => (
        <div className="text-xs">
          <div className="font-medium text-[var(--vtx-textPrimary)]">{r.nombreReceptor}</div>
          <div className="text-[var(--vtx-textMuted)]">{r.rfcReceptor}</div>
        </div>
      ),
    },
    {
      header: 'Monto Operación',
      align: 'right',
      render: (r) => (
        <span className="font-mono text-xs">${r.montoTotOperacion.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Retención (4% IVA)',
      align: 'right',
      render: (r) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCritText)] text-xs">
          ${r.montoTotRet.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Estado',
      align: 'center',
      render: (r) => (
        <span
          className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
            r.estadoTimbrado === 'TimbradoSAT'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {r.estadoTimbrado}
        </span>
      ),
    },
    {
      header: 'Acciones',
      align: 'center',
      render: (r) => (
        <div className="flex items-center justify-center">
          {r.estadoTimbrado === 'Borrador' && (
            <VortexButton
              size="xs"
              variant="primary"
              onClick={() => onStamp(r.id)}
            >
              Timbrar SAT
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function createUsoCfdiColumns(): VortexDataTableColumn<CfdiCatalogUsoDto>[] {
  return [
    {
      header: 'Clave SAT',
      render: (u) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{u.clave}</span>,
    },
    {
      header: 'Descripción',
      render: (u) => <span className="font-medium text-[var(--vtx-textPrimary)] text-xs">{u.descripcion}</span>,
    },
    {
      header: 'Persona Física',
      align: 'center',
      render: (u) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-semibold ${
            u.aplicaPersonaFisica
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {u.aplicaPersonaFisica ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Persona Moral',
      align: 'center',
      render: (u) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-semibold ${
            u.aplicaPersonaMoral
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textMuted)]'
          }`}
        >
          {u.aplicaPersonaMoral ? 'Sí' : 'No'}
        </span>
      ),
    },
    {
      header: 'Regímenes Fiscales SAT Permitidos',
      render: (u) => <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{u.regimenesFiscalesPermitidosCsv}</span>,
    },
  ];
}
