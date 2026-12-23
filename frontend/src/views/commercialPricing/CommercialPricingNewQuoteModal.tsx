import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateCommercialPricingQuotationDto,
  PricingVehicleConfig,
} from '../../types/modular-engine';

interface CommercialPricingNewQuoteModalProps {
  tokens: any;
  loading: boolean;
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: CreateCommercialPricingQuotationDto;
  setForm: React.Dispatch<React.SetStateAction<CreateCommercialPricingQuotationDto>>;
}

export const CommercialPricingNewQuoteModal: React.FC<CommercialPricingNewQuoteModalProps> = ({
  tokens,
  loading,
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Emisión de Cotización Comercial')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Código Cliente
            </label>
            <VortexInput
              required
              value={form.customerCode}
              onChange={(val) => setForm({ ...form, customerCode: val })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Nombre / Razón Social
            </label>
            <VortexInput
              required
              value={form.customerName}
              onChange={(val) => setForm({ ...form, customerName: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Origen')}
            </label>
            <VortexInput
              required
              value={form.originLocationName}
              onChange={(val) => setForm({ ...form, originLocationName: val })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Destino')}
            </label>
            <VortexInput
              required
              value={form.destinationLocationName}
              onChange={(val) => setForm({ ...form, destinationLocationName: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Distancia (KM)
            </label>
            <VortexInput
              type="number"
              required
              value={form.distanceKm}
              onChange={(val) => setForm({ ...form, distanceKm: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Configuración Unidad
            </label>
            <VortexSelect
              value={form.vehicleConfigurationType}
              onChange={(val) => setForm({ ...form, vehicleConfigurationType: val as PricingVehicleConfig })}
              options={[
                { value: 'TractorSingleTrailer', label: 'Sencillo 53ft' },
                { value: 'TractorDoubleTrailerFull', label: 'Full Doble Articulado' },
                { value: 'StraightTruckTorton', label: 'Torton' },
                { value: 'Rabon', label: 'Rabón' },
                { value: 'ReeferRefrigerated', label: 'Reefer Refrigerado' },
                { value: 'HazmatIsoTank', label: 'HazMat Isotanque' },
                { value: 'PlatformFlatbed', label: 'Plataforma' },
              ]}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Peso (Toneladas)
            </label>
            <VortexInput
              type="number"
              value={form.weightTons}
              onChange={(val) => setForm({ ...form, weightTons: parseFloat(val) || 0 })}
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Flete Base ($)
            </label>
            <VortexInput
              type="number"
              required
              value={form.baseFreightPrice}
              onChange={(val) => setForm({ ...form, baseFreightPrice: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Costo Estimado ($)')}
            </label>
            <VortexInput
              type="number"
              required
              value={form.estimatedTotalCost}
              onChange={(val) => setForm({ ...form, estimatedTotalCost: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Vigencia (Días)
            </label>
            <VortexInput
              type="number"
              value={form.validityDays}
              onChange={(val) => setForm({ ...form, validityDays: parseInt(val) || 30 })}
            />
          </div>
        </div>

        <div className="flex justify-end space-x-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
            loading={loading} disabled={loading}
          >
            {loading ? 'Emitiendo...' : 'Emitir Cotización Formal'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
