import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import {
  CommercialCustomerAgreementDto,
  CreateOrUpdateCommercialCustomerAgreementPayload,
  AddVehicleCategoryRatePayload,
  CreateOrUpdateCommercialPricingParameterPayload,
} from '../../types/modular-engine';

interface AgreementModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOrUpdateCommercialCustomerAgreementPayload;
  setForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialCustomerAgreementPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialAgreementModal: React.FC<AgreementModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Nuevo Convenio Comercial de Venta">
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Folio Convenio
            </label>
            <VortexInput
              required
              value={form.folio}
              onChange={(val) => setForm({ ...form, folio: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Nombre del Cliente
            </label>
            <VortexInput
              required
              value={form.customerName}
              onChange={(val) => setForm({ ...form, customerName: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('ID Cliente')}
            </label>
            <VortexInput
              type="number"
              min={1}
              required
              value={String(form.customerId)}
              onChange={(val) => setForm({ ...form, customerId: Number(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Categoría')}
            </label>
            <VortexInput
              value={form.agreementCategory}
              onChange={(val) => setForm({ ...form, agreementCategory: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Días de Crédito')}
            </label>
            <VortexInput
              type="number"
              value={form.paymentCreditDays}
              onChange={(val) => setForm({ ...form, paymentCreditDays: parseInt(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Vigencia Desde
            </label>
            <VortexInput
              type="date"
              value={form.effectiveFrom}
              onChange={(val) => setForm({ ...form, effectiveFrom: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Vigencia Hasta
            </label>
            <VortexInput
              type="date"
              value={form.effectiveTo}
              onChange={(val) => setForm({ ...form, effectiveTo: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Tarifa Base ($)
            </label>
            <VortexInput
              type="number"
              value={form.baseTariffAmount}
              onChange={(val) => setForm({ ...form, baseTariffAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              FSC Combustible (%)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={form.fuelSurchargePercentage}
              onChange={(val) => setForm({ ...form, fuelSurchargePercentage: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            Notas Contractuales
          </label>
          <VortexTextarea
            rows={2}
            value={form.notes}
            onChange={(val) => setForm({ ...form, notes: val })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            
            {t('Guardar Convenio')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface VehicleRateModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedAgreement: CommercialCustomerAgreementDto | null;
  form: AddVehicleCategoryRatePayload;
  setForm: React.Dispatch<React.SetStateAction<AddVehicleCategoryRatePayload>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialVehicleRateModal: React.FC<VehicleRateModalProps> = ({
  isOpen,
  onClose,
  selectedAgreement,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Tarifa por Categoría de Unidad - ${selectedAgreement?.folio || ''}`}
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Categoría Unidad
            </label>
            <VortexSelect
              value={form.vehicleCategory}
              onChange={(val) => setForm({ ...form, vehicleCategory: val })}
              options={[
                { value: 'TRACTOCAMION_SENCILLO', label: 'Tractocamión Sencillo' },
                { value: 'FULL_DOBLE_ARTICULADO', label: 'Full Doble Articulado' },
                { value: 'TORTON', label: 'Torton' },
                { value: 'RABON', label: 'Rabón' },
                { value: 'PLATAFORMA', label: 'Plataforma' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Sobrecargo / Km ($)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={form.surchargePerKm}
              onChange={(val) => setForm({ ...form, surchargePerKm: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Año Modelo Mínimo
            </label>
            <VortexInput
              type="number"
              value={form.modelYearMin}
              onChange={(val) => setForm({ ...form, modelYearMin: parseInt(val) || 2018 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Año Modelo Máximo
            </label>
            <VortexInput
              type="number"
              value={form.modelYearMax}
              onChange={(val) => setForm({ ...form, modelYearMax: parseInt(val) || 2026 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Rendimiento Garantizado (Km/L)
            </label>
            <VortexInput
              type="number"
              step="0.05"
              value={form.guaranteedPerformanceKmL}
              onChange={(val) =>
                setForm({ ...form, guaranteedPerformanceKmL: parseFloat(val) || 2.4 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Descuento Retorno Vacío (%)
            </label>
            <VortexInput
              type="number"
              value={form.emptyReturnDiscountPercentage}
              onChange={(val) =>
                setForm({ ...form, emptyReturnDiscountPercentage: parseFloat(val) || 0 })
              }
            />
          </div>
        </div>
        <div>
          <VortexCheckbox
            label="Requiere Rastreo GPS Obligatorio"
            checked={form.requiresGpsTracking}
            onChange={(checked) => setForm({ ...form, requiresGpsTracking: checked })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Asignar Tarifa
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ParamModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOrUpdateCommercialPricingParameterPayload;
  setForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialPricingParameterPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialParameterModal: React.FC<ParamModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Nuevo Parámetro de Costeo Operativo">
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Clave')}
            </label>
            <VortexInput
              required
              value={form.code}
              onChange={(val) => setForm({ ...form, code: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Nombre')}
            </label>
            <VortexInput
              required
              value={form.name}
              onChange={(val) => setForm({ ...form, name: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Unidad de Medida')}
            </label>
            <VortexInput
              value={form.unitOfMeasure}
              onChange={(val) => setForm({ ...form, unitOfMeasure: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Valor Actual ($)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={form.currentValue}
              onChange={(val) => setForm({ ...form, currentValue: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Costo Adicional Carga ($)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={form.addLoadingCost}
              onChange={(val) => setForm({ ...form, addLoadingCost: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Costo Adicional Descarga ($)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={form.addUnloadingCost}
              onChange={(val) => setForm({ ...form, addUnloadingCost: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Parámetro
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
