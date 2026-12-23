import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexCheckbox,
  VortexButton,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import type { CreateBeneficiaryMasterRequest } from '../../types/modular-engine';

interface BeneficiaryCreateModalProps {
  tokens: any;
  isOpen: boolean;
  onClose: () => void;
  newBeneficiary: CreateBeneficiaryMasterRequest;
  setNewBeneficiary: React.Dispatch<React.SetStateAction<CreateBeneficiaryMasterRequest>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
  actionLoading: boolean;
}

export const BeneficiaryCreateModal: React.FC<BeneficiaryCreateModalProps> = ({
  tokens,
  isOpen,
  onClose,
  newBeneficiary,
  setNewBeneficiary,
  onSubmit,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      tokens={tokens}
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Nuevo Beneficiario"
      subtitle={t('Alta integral de contratista, proveedor o permisionario en el padrón central de cuentas por pagar.')}
      maxWidthClass="max-w-4xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código (Opcional)</label>
            <VortexInput
              placeholder="BEN-0004"
              value={newBeneficiary.beneficiaryCode}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, beneficiaryCode: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">RFC / Tax ID *</label>
            <VortexInput
              required
              placeholder="ABC010101XYZ"
              className="font-mono"
              value={newBeneficiary.taxId}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, taxId: v.toUpperCase() })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código Postal Fiscal *</label>
            <VortexInput
              required
              maxLength={5}
              placeholder="64000"
              className="font-mono"
              value={newBeneficiary.postalCode}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, postalCode: v })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Razón Social Legal *</label>
            <VortexInput
              required
              placeholder={t('Empresa o Contratista S.A. de C.V.')}
              value={newBeneficiary.legalName}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, legalName: v })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Nombre Comercial')}</label>
            <VortexInput
              placeholder={t('Marca o Nombre Operativo')}
              value={newBeneficiary.commercialName}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, commercialName: v })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Días de Crédito')}</label>
            <VortexInput
              type="number"
              min={0}
              value={newBeneficiary.creditDays}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, creditDays: Number(v) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Límite de Crédito ($)</label>
            <VortexInput
              type="number"
              min={0}
              value={newBeneficiary.creditLimitAmount}
              onChange={(v) => setNewBeneficiary({ ...newBeneficiary, creditLimitAmount: Number(v) || 0 })}
            />
          </div>
          <div className="flex items-center gap-4 pt-5">
            <VortexCheckbox
              checked={newBeneficiary.isVendor}
              onChange={(c) => setNewBeneficiary({ ...newBeneficiary, isVendor: c })}
              label="Es Proveedor"
            />
            <VortexCheckbox
              checked={newBeneficiary.isCarrierPartner}
              onChange={(c) => setNewBeneficiary({ ...newBeneficiary, isCarrierPartner: c })}
              label="Línea Fletera"
            />
          </div>
        </div>

        <div className="border-t border-[var(--vtx-borderDefault)] pt-3">
          <h4 className="text-xs font-semibold text-[var(--vtx-textSecondary)] mb-2">Cuenta Bancaria Inicial (Opcional)</h4>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textMuted)] mb-1">{t('Banco Receptor')}</label>
              <VortexInput
                placeholder="BBVA, Banorte, Santander"
                value={newBeneficiary.initialBankName}
                onChange={(v) => setNewBeneficiary({ ...newBeneficiary, initialBankName: v })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textMuted)] mb-1">Clave SAT Banco</label>
              <VortexInput
                placeholder="012"
                className="font-mono"
                value={newBeneficiary.initialBankCodeSat}
                onChange={(v) => setNewBeneficiary({ ...newBeneficiary, initialBankCodeSat: v })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textMuted)] mb-1">{t('CLABE Interbancaria (18 dígitos)')}</label>
              <VortexInput
                maxLength={18}
                placeholder="012180001234567890"
                className="font-mono"
                value={newBeneficiary.initialClabeNumber}
                onChange={(v) => setNewBeneficiary({ ...newBeneficiary, initialClabeNumber: v })}
              />
            </div>
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner /> : 'Guardar Beneficiario'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
