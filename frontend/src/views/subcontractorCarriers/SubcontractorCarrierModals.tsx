import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  SubcontractorCarrierDto,
  SubcontractorTripAgreementDto,
  CreateSubcontractorCarrierRequest,
  CreateSubcontractorTripAgreementRequest,
  RequestSubcontractorAdvanceRequest,
} from '../../types/modular-engine';
import { formatCurrency } from './types';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface CarrierModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateSubcontractorCarrierRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateSubcontractorCarrierRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CarrierModal: React.FC<CarrierModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Nuevo Transportista Permisionario</>}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <VortexInput
            label="Código Permisionario"
            required
            value={form.code}
            onChange={(val) => setForm({ ...form, code: val })}
            placeholder="PERM-001"
          />
          <VortexInput
            label="RFC SAT (12-13 caracteres)"
            required
            value={form.rfc}
            onChange={(val) => setForm({ ...form, rfc: val.toUpperCase() })}
            placeholder="THC210815AA1"
          />
        </div>

        <VortexInput
          label={t('Razón Social')}
          required
          value={form.legalName}
          onChange={(val) => setForm({ ...form, legalName: val })}
          placeholder="Transportes Hombre Camión del Norte SA de CV"
        />

        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          <VortexInput
            label="Tipo Permiso SICT"
            required
            value={form.sctPermitType}
            onChange={(val) => setForm({ ...form, sctPermitType: val })}
            placeholder="TPAF01"
          />
          <VortexInput
            label="Número Permiso SICT"
            required
            value={form.sctPermitNumber}
            onChange={(val) => setForm({ ...form, sctPermitNumber: val })}
            placeholder="SCT-001928"
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
          <VortexInput
            label={t('Código Postal')}
            required
            value={form.postalCode}
            onChange={(val) => setForm({ ...form, postalCode: val })}
            placeholder="64000"
          />
          <VortexInput
            label="Municipio"
            required
            value={form.municipality}
            onChange={(val) => setForm({ ...form, municipality: val })}
            placeholder="Monterrey"
          />
          <VortexInput
            label={t('Estado')}
            required
            value={form.state}
            onChange={(val) => setForm({ ...form, state: val })}
            placeholder="Nuevo León"
          />
        </div>

        <div className="grid grid-cols-3 gap-2">
          <div className="col-span-2">
            <VortexInput
              label="Calle"
              required
              value={form.street}
              onChange={(val) => setForm({ ...form, street: val })}
              placeholder="Av. Universidad"
            />
          </div>
          <VortexInput
            label="No. Exterior"
            required
            value={form.exteriorNumber}
            onChange={(val) => setForm({ ...form, exteriorNumber: val })}
            placeholder="No. 123"
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Permisionario
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AgreementModalProps {
  isOpen: boolean;
  onClose: () => void;
  carriers: SubcontractorCarrierDto[];
  form: CreateSubcontractorTripAgreementRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateSubcontractorTripAgreementRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const AgreementModal: React.FC<AgreementModalProps> = ({
  isOpen,
  onClose,
  carriers,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Pactar Convenio de Flete Subcontratado</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexSelect
          label="Permisionario Contratado"
          value={form.subcontractorCarrierId}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, subcontractorCarrierId: Number(val) }))
          }
          options={[
            { value: 0, label: 'Seleccione un permisionario...' },
            ...carriers.map((c) => ({
              value: c.id,
              label: `${c.code} - ${c.legalName} (${c.rfc})`,
            })),
          ]}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Pedido / Embarque"
            required
            value={form.orderFolio}
            onChange={(val) => setForm((prev) => ({ ...prev, orderFolio: val }))}
            placeholder="PED-2026-001"
          />
          <VortexInput
            label="Subtotal Flete ($)"
            type="number"
            step="0.01"
            required
            value={String(form.freightSubtotal)}
            onChange={(val) =>
              setForm((prev) => ({ ...prev, freightSubtotal: parseFloat(val) || 0 }))
            }
            placeholder="45000"
          />
        </div>

        <VortexInput
          label="Ruta de Transporte Pactada"
          required
          value={form.routeDescription}
          onChange={(val) => setForm((prev) => ({ ...prev, routeDescription: val }))}
          placeholder={t('Monterrey -> Laredo TX (Cruce Internacional)')}
        />

        <div className="bg-[var(--vtx-bgSurface)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] space-y-1 font-mono text-xs">
          <div className="flex justify-between">
            <span className="text-[var(--vtx-textMuted)]">Subtotal Flete:</span>
            <span className="text-[var(--vtx-textPrimary)]">{formatCurrency(form.freightSubtotal)}</span>
          </div>
          <div className="flex justify-between text-[var(--vtx-textMuted)]">
            <span>IVA Trasladado (16%):</span>
            <span>+{formatCurrency(computeVatAmount(form.freightSubtotal))}</span>
          </div>
          <div className="flex justify-between text-[var(--vtx-semanticCritText)] font-semibold">
            <span>Retención Fiscal (4% LIVA Art. 1-A):</span>
            <span>-{formatCurrency(computeFreightRetentionAmount(form.freightSubtotal))}</span>
          </div>
          <div className="flex justify-between font-bold text-[var(--vtx-textPrimary)] border-t border-[var(--vtx-borderDefault)] pt-1">
            <span>Total Neto Pactado:</span>
            <span>{formatCurrency(form.freightSubtotal * 1.12)}</span>
          </div>
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Confirmar Convenio
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AdvanceModalProps {
  isOpen: boolean;
  onClose: () => void;
  agreements: SubcontractorTripAgreementDto[];
  form: RequestSubcontractorAdvanceRequest;
  setForm: React.Dispatch<React.SetStateAction<RequestSubcontractorAdvanceRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const AdvanceModal: React.FC<AdvanceModalProps> = ({
  isOpen,
  onClose,
  agreements,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Solicitar Anticipo en Ruta</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <VortexSelect
          label="Convenio de Flete"
          value={form.subcontractorTripAgreementId}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, subcontractorTripAgreementId: Number(val) }))
          }
          options={[
            { value: 0, label: 'Seleccione un convenio...' },
            ...agreements.map((a) => ({
              value: a.id,
              label: `${a.orderFolio} - ${a.carrierName} (Subtotal: ${formatCurrency(a.freightSubtotal)})`,
            })),
          ]}
        />

        <VortexInput
          label="Importe Solicitado ($)"
          type="number"
          step="0.01"
          required
          value={String(form.amount)}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, amount: parseFloat(val) || 0 }))
          }
          placeholder="15000"
        />

        <VortexInput
          label="Concepto del Anticipo"
          required
          value={form.concept}
          onChange={(val) => setForm((prev) => ({ ...prev, concept: val }))}
          placeholder={t('Casetas, combustible y viáticos autorizados en ruta...')}
        />

        <VortexSelect
          label={t('Método de Dispersión')}
          value={form.disbursementMethod}
          onChange={(val) =>
            setForm((prev) => ({ ...prev, disbursementMethod: String(val) }))
          }
          options={[
            { value: 'SPEI', label: 'Transferencia Bancaria SPEI' },
            { value: 'VALE_DIESEL', label: 'Vale de Combustible Diésel' },
            { value: 'EFECTIVO', label: 'Efectivo en Ventanilla' },
          ]}
        />

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Solicitar Anticipo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
