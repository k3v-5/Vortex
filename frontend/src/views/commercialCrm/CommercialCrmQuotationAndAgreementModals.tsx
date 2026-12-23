import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  CreateFreightQuotationRequest,
  CreateSalesAgreementRequest,
  CommercialFreightQuotationDto,
  CommercialSalesAgreementDto,
} from '../../types/modular-engine';

interface QuotationModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateFreightQuotationRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateFreightQuotationRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const QuotationModal: React.FC<QuotationModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Generar Cotización de Flete')}>
      <div className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexValidatedInput
            label={t('Ciudad Origen')}
            value={form.originCity}
            onChange={(v) => setForm((prev) => ({ ...prev, originCity: v }))}
            placeholder="Monterrey, NL"
          />
          <VortexValidatedInput
            label={t('Ciudad Destino')}
            value={form.destinationCity}
            onChange={(v) => setForm((prev) => ({ ...prev, destinationCity: v }))}
            placeholder={t('Ciudad de México, CDMX')}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Distancia (KM)
            </label>
            <VortexInput
              type="number"
              value={String(form.distanceKm)}
              onChange={(val) => setForm((prev) => ({ ...prev, distanceKm: Number(val) || 0 }))}
              placeholder="920"
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Flete Base (MXN)
            </label>
            <VortexInput
              type="number"
              value={String(form.baseFreightCharge)}
              onChange={(val) => setForm((prev) => ({ ...prev, baseFreightCharge: Number(val) || 0 }))}
              placeholder="38500"
              size="sm"
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Costo Estimado Diésel
            </label>
            <VortexInput
              type="number"
              value={String(form.estimatedDieselCost)}
              onChange={(val) => setForm((prev) => ({ ...prev, estimatedDieselCost: Number(val) || 0 }))}
              placeholder="14500"
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Costo Estimado Casetas
            </label>
            <VortexInput
              type="number"
              value={String(form.estimatedTollsCost)}
              onChange={(val) => setForm((prev) => ({ ...prev, estimatedTollsCost: Number(val) || 0 }))}
              placeholder="4200"
              size="sm"
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
            Margen de Utilidad Objetivo (%)
          </label>
          <VortexInput
            type="number"
            value={String(form.marginPercentage)}
            onChange={(val) => setForm((prev) => ({ ...prev, marginPercentage: Number(val) || 0 }))}
            placeholder="25.0"
            size="sm"
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Emitir Cotización
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface AgreementModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateSalesAgreementRequest;
  setForm: React.Dispatch<React.SetStateAction<CreateSalesAgreementRequest>>;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const AgreementModal: React.FC<AgreementModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Crear Convenio de Venta y Validación COFEPRIS')}>
      <div className="space-y-3">
        <VortexValidatedInput
          label="Título del Convenio"
          value={form.agreementTitle}
          onChange={(v) => setForm((prev) => ({ ...prev, agreementTitle: v }))}
          placeholder={t('Convenio Marco Transporte 2026')}
        />
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Vigencia Desde
            </label>
            <VortexInput
              type="date"
              value={form.validFrom}
              onChange={(val) => setForm((prev) => ({ ...prev, validFrom: val }))}
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Vigencia Hasta
            </label>
            <VortexInput
              type="date"
              value={form.validTo}
              onChange={(val) => setForm((prev) => ({ ...prev, validTo: val }))}
              size="sm"
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Tarifa Pactada (MXN)
            </label>
            <VortexInput
              type="number"
              value={String(form.agreedFreightRate)}
              onChange={(val) => setForm((prev) => ({ ...prev, agreedFreightRate: Number(val) || 0 }))}
              placeholder="36000"
              size="sm"
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
              Tipo de Tarifa
            </label>
            <VortexSelect
              value={form.rateType}
              onChange={(val) => setForm((prev) => ({ ...prev, rateType: val }))}
              size="sm"
              options={[
                { value: 'POR_VIAJE_COMPLETO', label: 'Por Viaje Completo' },
                { value: 'POR_KILOMETRO', label: 'Por Kilómetro Recorrido' },
                { value: 'POR_TONELADA', label: 'Por Tonelada Métrica' },
              ]}
            />
          </div>
        </div>
        <div className="pt-2 border-t border-[var(--vtx-borderDefault)] space-y-2">
          <VortexCheckbox
            label="Requiere Validación de Registro Sanitario COFEPRIS"
            checked={form.requiresCofeprisValidation}
            onChange={(checked) => setForm((prev) => ({ ...prev, requiresCofeprisValidation: checked }))}
          />

          {form.requiresCofeprisValidation && (
            <div className="grid grid-cols-2 gap-3 pt-2">
              <VortexValidatedInput
                label="Sector COFEPRIS"
                value={form.cofeprisSector || ''}
                onChange={(v) => setForm((prev) => ({ ...prev, cofeprisSector: v }))}
                placeholder="FARMACO_MEDICO"
              />
              <VortexValidatedInput
                label="Folio Registro Sanitario"
                value={form.sanitaryRegistrationNumber || ''}
                onChange={(v) => setForm((prev) => ({ ...prev, sanitaryRegistrationNumber: v }))}
                placeholder="COFEPRIS-2026-XYZ"
              />
            </div>
          )}
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            
            {t('Guardar Convenio')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface AuthorizeQuoteModalProps {
  isOpen: boolean;
  onClose: () => void;
  quotation: CommercialFreightQuotationDto | null;
  authComment: string;
  setAuthComment: (v: string) => void;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const AuthorizeQuoteModal: React.FC<AuthorizeQuoteModalProps> = ({
  isOpen,
  onClose,
  quotation,
  authComment,
  setAuthComment,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Autorizar Cotización: ${quotation?.folioNumber || ''}`}
    >
      <div className="space-y-3">
        <div className="text-xs text-[var(--vtx-textSecondary)]">
          Confirme la autorización gerencial para emitir formalmente la cotización al cliente con los términos económicos establecidos.
        </div>
        <VortexValidatedInput
          label="Comentarios de Autorización"
          value={authComment}
          onChange={(v) => setAuthComment(v)}
          placeholder="Rentabilidad y disponibilidad de flota validadas."
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Firmar y Autorizar
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};

interface AuthorizeAgreeModalProps {
  isOpen: boolean;
  onClose: () => void;
  agreement: CommercialSalesAgreementDto | null;
  authComment: string;
  setAuthComment: (v: string) => void;
  isSubmitting: boolean;
  onSubmit: () => void;
}

export const AuthorizeAgreeModal: React.FC<AuthorizeAgreeModalProps> = ({
  isOpen,
  onClose,
  agreement,
  authComment,
  setAuthComment,
  isSubmitting,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Aprobar Convenio de Venta: ${agreement?.agreementFolio || ''}`}
    >
      <div className="space-y-3">
        <div className="text-xs text-[var(--vtx-textSecondary)]">
          Aprobación final de Dirección Comercial para la entrada en vigor del convenio y tarifas pactadas.
        </div>
        <VortexValidatedInput
          label="Comentarios de Aprobación"
          value={authComment}
          onChange={(v) => setAuthComment(v)}
          placeholder={t('Aprobado por Dirección General.')}
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSubmit} loading={isSubmitting}>
            Aprobar Convenio
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
