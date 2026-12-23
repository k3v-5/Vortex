import {
  VortexButton,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  CartaPorteDocumentDto,
  ThirdPartyCartaPorteValidationDto,
} from '../../types/modular-engine';
import { Flame } from 'lucide-react';

export const getDocumentsColumns = (
  handleStamp: (id: number) => void,
  handleOpenCancel: (doc: CartaPorteDocumentDto) => void
): VortexDataTableColumn<CartaPorteDocumentDto>[] => [
  {
    key: 'folio',
    header: 'Folio',
    render: (doc) => (
      <div>
        <span className="font-semibold text-[var(--vtx-textPrimary)]">{doc.series}-{doc.folio}</span>
        <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono truncate max-w-[120px]">
          {doc.idCCP}
        </div>
      </div>
    ),
  },
  {
    key: 'cfdiType',
    header: 'Tipo CFDI',
    render: (doc) => (
      <span
        className={`px-2 py-0.5 rounded-full text-[10px] font-semibold border ${
          doc.cfdiType === 'Ingreso'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border-[var(--vtx-semanticCryoBorder)]'
            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border-[var(--vtx-semanticWarnBorder)]'
        }`}
      >
        {doc.cfdiType}
      </span>
    ),
  },
  {
    key: 'customerBusinessName',
    header: 'Cliente',
    render: (doc) => (
      <div className="text-[var(--vtx-textSecondary)] truncate max-w-[180px]">
        {doc.customerBusinessName}
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{doc.customerRfc}</div>
      </div>
    ),
  },
  {
    key: 'grossWeightTotalKg',
    header: 'Peso (Kg)',
    render: (doc) => `${doc.grossWeightTotalKg.toLocaleString('es-MX')} kg`,
  },
  {
    key: 'totalFreightAmount',
    header: 'Flete',
    render: (doc) => (
      <span className="font-medium text-[var(--vtx-semanticOkText)]">
        ${doc.totalFreightAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    render: (doc) => (
      <span
        className={`px-2 py-0.5 rounded-full text-[10px] font-semibold border ${
          doc.status === 'Timbrada'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
            : doc.status === 'Cancelada'
            ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] border-[var(--vtx-borderStrong)]'
        }`}
      >
        {doc.status}
      </span>
    ),
  },
  {
    key: 'id',
    header: 'Acciones',
    align: 'right',
    render: (doc) => (
      <div onClick={(e) => e.stopPropagation()} className="flex justify-end gap-1">
        {doc.status === 'Borrador' && (
          <VortexButton
            size="xs"
            onClick={() => handleStamp(doc.id)}
          >
            Timbrar SAT
          </VortexButton>
        )}
        {doc.status === 'Timbrada' && (
          <VortexButton
            size="xs"
            variant="danger"
            onClick={() => handleOpenCancel(doc)}
          >
            Cancelar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const cargoItemsColumns: VortexDataTableColumn<CartaPorteDocumentDto['cargoItems'][0]>[] = [
  {
    key: 'satProductServiceCode',
    header: 'Clave SAT',
    render: (item) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{item.satProductServiceCode}</span>,
  },
  {
    key: 'stccCode',
    header: 'Clave STCC',
    render: (item) => <span className="font-mono text-[var(--vtx-textMuted)]">{item.stccCode || 'N/A'}</span>,
  },
  {
    key: 'description',
    header: 'Descripción',
    render: (item) => <span className="text-[var(--vtx-textPrimary)]">{item.description}</span>,
  },
  {
    key: 'quantity',
    header: 'Cantidad',
    render: (item) => <span className="font-medium text-[var(--vtx-textSecondary)]">{item.quantity}</span>,
  },
  {
    key: 'satUnitCode',
    header: 'Unidad SAT',
    render: (item) => <span className="text-[var(--vtx-textMuted)]">{item.satUnitCode} ({item.unitMeasurementDescription})</span>,
  },
  {
    key: 'weightInKg',
    header: 'Peso (Kg)',
    render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.weightInKg.toLocaleString('es-MX')} kg</span>,
  },
  {
    key: 'isHazardousMaterial',
    header: 'HazMat NOM-002',
    render: (item) => (
      item.isHazardousMaterial ? (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] flex items-center gap-1 w-max">
          <Flame className="w-3 h-3 text-[var(--vtx-semanticCritText)]" />
          ONU {item.hazardousMaterialKey}
        </span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-[10px]">No Peligroso</span>
      )
    ),
  },
  {
    key: 'packagingTypeKey',
    header: 'Embalaje',
    render: (item) => <span className="text-[var(--vtx-textMuted)]">{item.packagingTypeKey || 'N/A'}</span>,
  },
  {
    key: 'estimatedCommercialValue',
    header: 'Valor Estimado',
    render: (item) => (
      <span className="font-medium text-[var(--vtx-semanticOkText)]">
        ${item.estimatedCommercialValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const getThirdPartyColumns = (
  handleApproveThirdParty: (id: number) => void
): VortexDataTableColumn<ThirdPartyCartaPorteValidationDto>[] => [
  {
    key: 'providerBusinessName',
    header: 'Proveedor / Permisionario',
    render: (val) => (
      <div>
        <span className="text-[var(--vtx-textPrimary)] font-semibold">{val.providerBusinessName}</span>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">{val.providerRfc}</div>
      </div>
    ),
  },
  {
    key: 'satUuid',
    header: 'UUID SAT',
    render: (val) => (
      <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)] truncate max-w-[150px] block" title={val.satUuid}>
        {val.satUuid}
      </span>
    ),
  },
  {
    key: 'subtotalFreight',
    header: 'Subtotal',
    render: (val) => <span className="font-medium text-[var(--vtx-textSecondary)]">${val.subtotalFreight.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    key: 'vatTransferred16',
    header: 'IVA (16%)',
    render: (val) => <span className="text-[var(--vtx-textMuted)]">${val.vatTransferred16.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    key: 'vatRetained4',
    header: 'Retención (4%)',
    render: (val) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">${val.vatRetained4.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    key: 'totalAmount',
    header: 'Total a Pagar',
    render: (val) => <span className="font-bold text-[var(--vtx-semanticOkText)]">${val.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    key: 'isRetention4PercentCompliant',
    header: 'Cumplimiento LIVA',
    render: (val) => (
      val.isRetention4PercentCompliant ? (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]">
          Cumple 4%
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]">
          Discrepancia
        </span>
      )
    ),
  },
  {
    key: 'isApprovedForPayment',
    header: 'Estatus CxP',
    render: (val) => (
      val.isApprovedForPayment ? (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
          Aprobado Pago
        </span>
      ) : (
        <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]">
          Pendiente
        </span>
      )
    ),
  },
  {
    key: 'id',
    header: 'Acción',
    align: 'right',
    render: (val) => (
      !val.isApprovedForPayment && val.isRetention4PercentCompliant ? (
        <VortexButton
          size="xs"
          onClick={() => handleApproveThirdParty(val.id)}
        >
          Aprobar CxP
        </VortexButton>
      ) : null
    ),
  },
];
