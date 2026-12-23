import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import { CfdiPaymentComplementRepDto } from '../../types/modular-engine';

export function getCfdiPaymentComplementColumns(
  handleOpenCancelComp: (compId: number) => void
): VortexDataTableColumn<CfdiPaymentComplementRepDto>[] {
  return [
    {
      id: 'folio',
      header: 'Folio Fiscal / Serie',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <span className="font-semibold text-[var(--vtx-semanticCritText)]">{comp.folio}</span>
      ),
    },
    {
      id: 'uuidSat',
      header: 'UUID SAT CFDI 4.0',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <div>
          <div className="font-mono text-xs font-semibold text-[var(--vtx-textPrimary)]">
            {comp.uuidSat ? <VortexCopyChip value={comp.uuidSat} /> : <span className="text-[var(--vtx-textMuted)]">Sin timbrar</span>}
          </div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            Certificado: {comp.noCertificadoSat || '30001000000500003416'}
          </div>
        </div>
      ),
    },
    {
      id: 'nombreReceptor',
      header: 'Receptor / Cliente',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{comp.nombreReceptor}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{comp.rfcReceptor}</div>
        </div>
      ),
    },
    {
      id: 'fechaPago',
      header: 'Fecha Pago SAT',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          {new Date(comp.fechaPago).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'montoTotal',
      header: 'Monto Total',
      align: 'right',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">
          ${comp.montoTotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'impuestos',
      header: 'IVA 16% / Ret 4%',
      align: 'right',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <div>
          <div className="text-[var(--vtx-semanticOkText)] font-semibold">
            +IVA: ${comp.totalTrasladosIva16.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
          <div className="text-[var(--vtx-semanticCritText)] font-semibold">
            -Ret: ${comp.totalRetencionesIva.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </div>
        </div>
      ),
    },
    {
      id: 'estatusTimbrado',
      header: 'Estatus Timbrado',
      align: 'center',
      render: (comp: CfdiPaymentComplementRepDto) => (
        <VortexStatusBadge
          status={comp.estatusTimbrado === 'Timbrado' ? 'success' : 'danger'}
          labelOverride={comp.estatusTimbrado}
        />
      ),
    },
    {
      id: 'acciones',
      header: 'Acciones',
      align: 'right',
      render: (comp: CfdiPaymentComplementRepDto) =>
        comp.estatusTimbrado === 'Timbrado' ? (
          <VortexButton
            size="xs"
            variant="danger"
            onClick={() => handleOpenCancelComp(comp.id)}
          >
            Cancelar SAT
          </VortexButton>
        ) : null,
    },
  ];
}
