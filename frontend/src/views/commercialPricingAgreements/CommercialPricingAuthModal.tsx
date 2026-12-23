import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { ConfigureCommercialPricingAuthorizationPayload } from '../../types/modular-engine';

interface AuthModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: ConfigureCommercialPricingAuthorizationPayload;
  setForm: React.Dispatch<
    React.SetStateAction<ConfigureCommercialPricingAuthorizationPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialAuthorizationModal: React.FC<AuthModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title={t('Configurar Permiso y Gobernanza de Pricing')}>
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Nombre Usuario
            </label>
            <VortexInput
              required
              value={form.userName}
              onChange={(val) => setForm({ ...form, userName: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Rol Corporativo
            </label>
            <VortexSelect
              value={form.userRole}
              onChange={(val) => setForm({ ...form, userRole: val })}
              options={[
                { value: 'GERENTE_PRICING', label: 'Gerente de Pricing' },
                { value: 'DIRECTOR_COMERCIAL', label: 'Director Comercial' },
                { value: 'DIRECTOR_FINANZAS', label: 'Director de Finanzas' },
                { value: 'EJECUTIVO_CUENTA', label: 'Ejecutivo de Cuenta' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Descuento Máx Permitido (%)
            </label>
            <VortexInput
              type="number"
              step="0.5"
              value={form.maxDiscountPercentageAllowed}
              onChange={(val) =>
                setForm({ ...form, maxDiscountPercentageAllowed: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Margen Mín Requerido (%)
            </label>
            <VortexInput
              type="number"
              step="0.5"
              value={form.minProfitMarginPercentageRequired}
              onChange={(val) =>
                setForm({ ...form, minProfitMarginPercentageRequired: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Días Crédito Máximos
            </label>
            <VortexInput
              type="number"
              value={form.maxCreditDaysAllowed}
              onChange={(val) =>
                setForm({ ...form, maxCreditDaysAllowed: parseInt(val) || 0 })
              }
            />
          </div>
        </div>
        <div>
          <VortexCheckbox
            label="Requiere Doble Aprobación Corporativa"
            checked={form.requiresDualApproval}
            onChange={(checked) => setForm({ ...form, requiresDualApproval: checked })}
          />
        </div>
        <div>
          <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
            
            {t('Observaciones')}
          </label>
          <VortexInput
            value={form.observations}
            onChange={(val) => setForm({ ...form, observations: val })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Permiso
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
