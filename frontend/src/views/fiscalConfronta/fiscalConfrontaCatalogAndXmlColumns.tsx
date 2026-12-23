import {
  GenericLayoutMasterDto,
  FiscalVoucherConceptDto,
  FiscalTaxMasterDto,
  XmlCfdiAuditRecordDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexStatusBadge,
  VortexButton,
} from '../../components/vortex';
import { XCircle } from 'lucide-react';

export const getLayoutsColumns = (): VortexDataTableColumn<GenericLayoutMasterDto>[] => [
  {
    header: 'Código',
    key: 'layoutCode',
    render: (l) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{l.layoutCode}</span>,
  },
  {
    header: 'Nombre',
    key: 'name',
    render: (l) => <span className="font-medium">{l.name}</span>,
  },
  {
    header: 'Categoría',
    key: 'category',
  },
  {
    header: 'Entidad Destino',
    key: 'targetEntity',
    render: (l) => <span className="font-mono">{l.targetEntity}</span>,
  },
  {
    header: 'Formato',
    key: 'fileFormat',
    render: (l) => <span className="font-semibold">{l.fileFormat}</span>,
  },
  {
    header: 'Delimitador',
    key: 'delimiter',
    render: (l) => <span className="font-mono">{l.delimiter === '\t' ? 'TAB' : l.delimiter}</span>,
  },
  {
    header: 'Campos Configurados',
    key: 'totalFieldsConfigured',
    align: 'right',
    render: (l) => <span className="font-medium">{l.totalFieldsConfigured}</span>,
  },
  {
    header: 'Encabezado',
    key: 'hasHeaderRow',
    render: (l) => <span>{l.hasHeaderRow ? 'Sí' : 'No'}</span>,
  },
  {
    header: 'Estatus',
    key: 'isActive',
    render: (l) => <VortexStatusBadge status={l.isActive ? 'ok' : 'neutral'} labelOverride={l.isActive ? 'ACTIVO' : 'INACTIVO'} />,
  },
];

export const getConceptsColumns = (): VortexDataTableColumn<FiscalVoucherConceptDto>[] => [
  {
    header: 'Código',
    key: 'conceptCode',
    render: (c) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{c.conceptCode}</span>,
  },
  {
    header: 'Clave SAT',
    key: 'satClaveProdServ',
    render: (c) => <span className="font-mono font-semibold">{c.satClaveProdServ}</span>,
  },
  {
    header: 'Unidad SAT',
    key: 'satClaveUnidad',
    render: (c) => <span className="font-mono">{c.satClaveUnidad}</span>,
  },
  {
    header: 'Nombre Concepto',
    key: 'name',
    render: (c) => <span className="font-medium">{c.name}</span>,
  },
  {
    header: 'Precio Ref.',
    key: 'defaultUnitPriceMxn',
    align: 'right',
    render: (c) => <span>${c.defaultUnitPriceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'IVA %',
    key: 'defaultVatRate',
    align: 'right',
    render: (c) => <span>{c.defaultVatRate}%</span>,
  },
  {
    header: 'Ret. IVA %',
    key: 'defaultRetentionVatRate',
    align: 'right',
    render: (c) => <span>{c.defaultRetentionVatRate}%</span>,
  },
  {
    header: 'Ret. ISR %',
    key: 'defaultRetentionIsrRate',
    align: 'right',
    render: (c) => <span>{c.defaultRetentionIsrRate}%</span>,
  },
  {
    header: 'Flete',
    key: 'appliesToFreight',
    render: (c) => <span>{c.appliesToFreight ? 'Sí' : 'No'}</span>,
  },
  {
    header: 'Estatus',
    key: 'isActive',
    render: (c) => <VortexStatusBadge status={c.isActive ? 'ok' : 'neutral'} labelOverride={c.isActive ? 'ACTIVO' : 'INACTIVO'} />,
  },
];

export const getTaxesColumns = (): VortexDataTableColumn<FiscalTaxMasterDto>[] => [
  {
    header: 'Código',
    key: 'taxCode',
    render: (t) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.taxCode}</span>,
  },
  {
    header: 'Nombre',
    key: 'name',
    render: (t) => <span className="font-medium">{t.name}</span>,
  },
  {
    header: 'Tipo',
    key: 'taxType',
  },
  {
    header: 'Clave SAT',
    key: 'satTaxCode',
    render: (t) => <span className="font-mono">{t.satTaxCode}</span>,
  },
  {
    header: 'Tasa %',
    key: 'ratePercentage',
    align: 'right',
    render: (t) => <span className="font-bold">{t.ratePercentage}%</span>,
  },
  {
    header: 'Aplica Flete',
    key: 'appliesToFreight',
    render: (t) => <span>{t.appliesToFreight ? 'Sí' : 'No'}</span>,
  },
  {
    header: 'Descripción',
    key: 'description',
    render: (t) => <span className="truncate max-w-[200px] inline-block">{t.description}</span>,
  },
  {
    header: 'Estatus',
    key: 'isActive',
    render: (t) => <VortexStatusBadge status={t.isActive ? 'ok' : 'neutral'} labelOverride={t.isActive ? 'ACTIVO' : 'INACTIVO'} />,
  },
];

export const getXmlAuditsColumns = (
  onCancel: (x: XmlCfdiAuditRecordDto) => void
): VortexDataTableColumn<XmlCfdiAuditRecordDto>[] => [
  {
    header: 'UUID',
    key: 'uuid',
    render: (x) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{x.uuid.substring(0, 13)}...</span>,
  },
  {
    header: 'Folio',
    key: 'folio',
    render: (x) => <span className="font-mono">{x.series}{x.folio}</span>,
  },
  {
    header: 'Tipo',
    key: 'cfdiType',
    render: (x) => <span className="font-semibold">{x.cfdiType}</span>,
  },
  {
    header: 'Emisor',
    key: 'issuerRfc',
    render: (x) => <span className="font-mono">{x.issuerRfc}</span>,
  },
  {
    header: 'Receptor',
    key: 'receiverRfc',
    render: (x) => <span className="font-mono">{x.receiverRfc}</span>,
  },
  {
    header: 'Subtotal',
    key: 'subtotalMxn',
    align: 'right',
    render: (x) => <span>${x.subtotalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Impuestos',
    key: 'totalTaxesMxn',
    align: 'right',
    render: (x) => <span>${x.totalTaxesMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Total',
    key: 'totalAmountMxn',
    align: 'right',
    render: (x) => <span className="font-bold text-[var(--vtx-accentPrimary)]">${x.totalAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Sello',
    key: 'hasValidDigitalStamp',
    render: (x) => (
      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${x.hasValidDigitalStamp ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
        {x.hasValidDigitalStamp ? 'Válido' : 'Inválido'}
      </span>
    ),
  },
  {
    header: 'Esquema',
    key: 'hasValidXmlSchema',
    render: (x) => (
      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${x.hasValidXmlSchema ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
        {x.hasValidXmlSchema ? 'XSD OK' : 'Error'}
      </span>
    ),
  },
  {
    header: 'Estatus SAT',
    key: 'satStatus',
    render: (x) => <VortexStatusBadge status={x.satStatus === 'CANCELADO' ? 'crit' : 'ok'} labelOverride={x.satStatus} />,
  },
  {
    header: 'Acción',
    key: 'action',
    align: 'right',
    render: (x) =>
      x.satStatus !== 'CANCELADO' ? (
        <VortexButton
          variant="secondary"
          size="sm"
          icon={XCircle}
          onClick={() => onCancel(x)}
        >
          Cancelar SAT
        </VortexButton>
      ) : null,
  },
];
