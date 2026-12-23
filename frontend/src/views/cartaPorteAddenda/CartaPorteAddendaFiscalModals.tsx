import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  AttachCorporateAddendaDto,
  CorporateAddendaType,
  CancelCartaPorteDto,
  ValidateThirdPartyCartaPorteDto,
  MassDownloadRequestDto,
} from '../../types/modular-engine';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface AddendaModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: AttachCorporateAddendaDto;
  setForm: React.Dispatch<React.SetStateAction<AttachCorporateAddendaDto>>;
  onSubmit: () => void;
}

export const AddendaModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: AddendaModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Inyectar Addenda Corporativa')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            Inyectar y Validar
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <VortexSelect
          label="Tipo de Addenda"
          value={form.addendaType}
          onChange={(val) => setForm({ ...form, addendaType: val as CorporateAddendaType })}
          options={[
            { value: 'WalmartAmece', label: 'Walmart (AMECE / Delivery Notice)' },
            { value: 'SorianaCedis', label: 'Soriana (Tienda / CEDIS)' },
            { value: 'TerniumSteel', label: 'Ternium (Recepción de Acero B2B)' },
            { value: 'FordAutomotive', label: 'Ford (ASN / Dock Code)' },
            { value: 'GeneralMotorsMgo', label: 'General Motors (MGO)' },
            { value: 'PemexLogistics', label: 'Pemex (Logística y Refinación)' },
          ]}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Proveedor"
            required
            placeholder="Ej. PROV-001"
            value={form.vendorNumber}
            onChange={(val) => setForm({ ...form, vendorNumber: val })}
          />
          <VortexInput
            label="Orden de Compra (P.O.)"
            required
            placeholder="Ej. PO-998821"
            value={form.purchaseOrderNumber}
            onChange={(val) => setForm({ ...form, purchaseOrderNumber: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Remisión / Entrega"
            placeholder="Ej. REM-102"
            value={form.deliveryRemisionNumber || ''}
            onChange={(val) => setForm({ ...form, deliveryRemisionNumber: val })}
          />
          <VortexInput
            label="CEDIS / Tienda"
            placeholder={t('Ej. CEDIS-01')}
            value={form.distributionCenterCedis || ''}
            onChange={(val) => setForm({ ...form, distributionCenterCedis: val })}
          />
        </div>
      </div>
    </VortexModal>
  );
};

interface CancelModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CancelCartaPorteDto;
  setForm: React.Dispatch<React.SetStateAction<CancelCartaPorteDto>>;
  onSubmit: () => void;
}

export const CancelModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: CancelModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Cancelación Fiscal ante el SAT')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            Regresar
          </VortexButton>
          <VortexButton variant="danger" onClick={onSubmit}>
            
            {t('Confirmar Cancelación')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <VortexSelect
          label={t('Motivo de Cancelación SAT')}
          value={form.cancellationReasonCode}
          onChange={(val) => setForm({ ...form, cancellationReasonCode: val })}
          options={[
            { value: '01', label: '01 - Comprobante emitido con errores con relación' },
            { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
            { value: '03', label: '03 - No se llevó a cabo la operación' },
            { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
          ]}
        />

        {form.cancellationReasonCode === '01' && (
          <VortexInput
            label="UUID del Comprobante que Sustituye"
            required
            placeholder={t('36 caracteres alfanuméricos')}
            value={form.replacementUuid || ''}
            onChange={(val) => setForm({ ...form, replacementUuid: val.toUpperCase() })}
          />
        )}

        <VortexInput
          label="Usuario que Autoriza Cancelación"
          required
          value={form.cancelledBy}
          onChange={(val) => setForm({ ...form, cancelledBy: val })}
        />
      </div>
    </VortexModal>
  );
};

interface ValidateThirdPartyModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: ValidateThirdPartyCartaPorteDto;
  setForm: React.Dispatch<React.SetStateAction<ValidateThirdPartyCartaPorteDto>>;
  onSubmit: () => void;
}

export const ValidateThirdPartyModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: ValidateThirdPartyModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Validar Carta Porte de Transportista Proveedor"
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            Validar ante SAT
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Razón Social Proveedor')}
            required
            value={form.providerBusinessName}
            onChange={(val) => setForm({ ...form, providerBusinessName: val })}
          />
          <VortexInput
            label={t('RFC Proveedor')}
            required
            value={form.providerRfc}
            onChange={(val) => setForm({ ...form, providerRfc: val.toUpperCase() })}
          />
        </div>

        <VortexInput
          label="UUID Fiscal SAT del Proveedor"
          required
          placeholder="88219922-A1B2-4C3D-8E9F-112233445566"
          value={form.satUuid}
          onChange={(val) => setForm({ ...form, satUuid: val.toUpperCase() })}
        />

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Subtotal Flete ($)"
            type="number"
            required
            value={String(form.subtotalFreight)}
            onChange={(val) => {
              const sub = Number(val);
              const iva = computeVatAmount(sub);
              const ret = computeFreightRetentionAmount(sub);
              setForm({
                ...form,
                subtotalFreight: sub,
                vatTransferred16: iva,
                vatRetained4: ret,
              });
            }}
          />
          <VortexInput
            label="IVA 16% ($)"
            type="number"
            value={String(form.vatTransferred16)}
            onChange={(val) => setForm({ ...form, vatTransferred16: Number(val) })}
          />
          <VortexInput
            label="Retención 4% LIVA ($)"
            type="number"
            value={String(form.vatRetained4)}
            onChange={(val) => setForm({ ...form, vatRetained4: Number(val) })}
          />
        </div>
      </div>
    </VortexModal>
  );
};

interface MassDownloadModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: MassDownloadRequestDto;
  setForm: React.Dispatch<React.SetStateAction<MassDownloadRequestDto>>;
  onSubmit: () => void;
}

export const MassDownloadModal = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}: MassDownloadModalProps) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Descarga Masiva de Paquetes SAT 3.1')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
          <VortexButton onClick={onSubmit}>
            Empaquetar ZIP
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Fecha Desde"
            type="date"
            required
            value={form.startDateUtc.substring(0, 10)}
            onChange={(val) => setForm({ ...form, startDateUtc: new Date(val).toISOString() })}
          />
          <VortexInput
            label="Fecha Hasta"
            type="date"
            required
            value={form.endDateUtc.substring(0, 10)}
            onChange={(val) => setForm({ ...form, endDateUtc: new Date(val).toISOString() })}
          />
        </div>

        <VortexInput
          label="Filtrar por RFC Cliente (Opcional)"
          placeholder={t('Dejar en blanco para todos')}
          value={form.customerRfc || ''}
          onChange={(val) => setForm({ ...form, customerRfc: val.toUpperCase() })}
        />
      </div>
    </VortexModal>
  );
};
