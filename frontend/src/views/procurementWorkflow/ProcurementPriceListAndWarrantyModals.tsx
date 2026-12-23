import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexModal,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import type { NewPriceListFormState, NewWarrantyFormState } from './types';

interface PriceListAndWarrantyModalsProps {
  isPriceListModalOpen: boolean;
  setIsPriceListModalOpen: (val: boolean) => void;
  newPriceList: NewPriceListFormState;
  setNewPriceList: React.Dispatch<React.SetStateAction<NewPriceListFormState>>;
  handleCreatePriceList: (e: React.FormEvent) => Promise<void>;

  isWarrantyModalOpen: boolean;
  setIsWarrantyModalOpen: (val: boolean) => void;
  newWarranty: NewWarrantyFormState;
  setNewWarranty: React.Dispatch<React.SetStateAction<NewWarrantyFormState>>;
  handleRegisterWarranty: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementPriceListAndWarrantyModals: React.FC<PriceListAndWarrantyModalsProps> = ({
  isPriceListModalOpen,
  setIsPriceListModalOpen,
  newPriceList,
  setNewPriceList,
  handleCreatePriceList,
  isWarrantyModalOpen,
  setIsWarrantyModalOpen,
  newWarranty,
  setNewWarranty,
  handleRegisterWarranty,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      <VortexModal
        isOpen={isPriceListModalOpen}
        onClose={() => setIsPriceListModalOpen(false)}
        title={t('Catálogo de Precios y Convenios con Proveedor')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleCreatePriceList} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código de Lista / Convenio</label>
            <VortexInput
              tokens={tokens}
              type="text"
              required
              value={newPriceList.listCode}
              onChange={(val) => setNewPriceList({ ...newPriceList, listCode: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Proveedor')}</label>
            <VortexInput
              tokens={tokens}
              type="text"
              required
              value={newPriceList.vendorName}
              onChange={(val) => setNewPriceList({ ...newPriceList, vendorName: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsPriceListModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Convenio')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isWarrantyModalOpen}
        onClose={() => setIsWarrantyModalOpen(false)}
        title="Registro de Póliza y Proveedor de Garantía"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleRegisterWarranty} className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Folio de Póliza</label>
            <VortexInput
              tokens={tokens}
              type="text"
              required
              value={newWarranty.warrantyPolicyFolio}
              onChange={(val) => setNewWarranty({ ...newWarranty, warrantyPolicyFolio: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Proveedor Autorizado</label>
            <VortexInput
              tokens={tokens}
              type="text"
              required
              value={newWarranty.vendorName}
              onChange={(val) => setNewWarranty({ ...newWarranty, vendorName: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Monto Máximo de Cobertura ($)</label>
            <VortexInput
              tokens={tokens}
              type="number"
              value={newWarranty.maxCoverageAmount}
              onChange={(val) => setNewWarranty({ ...newWarranty, maxCoverageAmount: Number(val) || 0 })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" size="sm" onClick={() => setIsWarrantyModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Registrar Póliza
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
