import React from 'react';
import { Disc } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';

export interface TireManagementInventoryModalProps {
  state: TireManagementState;
  onSubmit: (e: React.FormEvent) => void;
}

export const TireManagementInventoryModal = ({
  state,
  onSubmit,
}: TireManagementInventoryModalProps) => {
  const { t } = useVortexI18n();
  const { showCreateTireModal, setShowCreateTireModal, newTireForm, setNewTireForm } = state;

  if (!showCreateTireModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowCreateTireModal(false)}
      title={
        <span className="flex items-center gap-2">
          <Disc className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Registrar Nuevo Neumático en Catálogo
        </span>
      }
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Código Interno</label>
            <VortexInput
              value={newTireForm.tireCode}
              onChange={(val) => setNewTireForm({ ...newTireForm, tireCode: val.toUpperCase() })}
              placeholder="LL-10025"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Serie DOT</label>
            <VortexInput
              value={newTireForm.dotSerialNumber}
              onChange={(val) => setNewTireForm({ ...newTireForm, dotSerialNumber: val.toUpperCase() })}
              placeholder="1DOT B99R 1226"
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Marca')}</label>
            <VortexInput
              value={newTireForm.brand}
              onChange={(val) => setNewTireForm({ ...newTireForm, brand: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">{t('Modelo')}</label>
            <VortexInput
              value={newTireForm.model}
              onChange={(val) => setNewTireForm({ ...newTireForm, model: val })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Medida / Especificación</label>
            <VortexInput
              value={newTireForm.sizeSpecification}
              onChange={(val) => setNewTireForm({ ...newTireForm, sizeSpecification: val })}
              placeholder="295/75R22.5"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Eje Recomendado</label>
            <VortexSelect
              value={newTireForm.recommendedAxleType}
              onChange={(val) => setNewTireForm({ ...newTireForm, recommendedAxleType: val })}
              options={[
                { value: 'DIRECCIONAL', label: 'DIRECCIONAL (Eje 1)' },
                { value: 'TRACCION', label: 'TRACCION (Ejes 2-3)' },
                { value: 'REMOLQUE', label: 'REMOLQUE / CAJA' },
                { value: 'TODA_POSICION', label: 'TODA POSICION' },
              ]}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Costo Compra (MXN)</label>
            <VortexInput
              type="number"
              step="0.01"
              value={newTireForm.purchaseCost}
              onChange={(val) => setNewTireForm({ ...newTireForm, purchaseCost: parseFloat(val) })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Profundidad Original (mm)</label>
            <VortexInput
              type="number"
              step="0.1"
              value={newTireForm.originalTreadDepthMm}
              onChange={(val) => setNewTireForm({ ...newTireForm, originalTreadDepthMm: parseFloat(val) })}
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Folio Factura Compra</label>
            <VortexInput
              value={newTireForm.purchaseInvoiceFolio || ''}
              onChange={(val) => setNewTireForm({ ...newTireForm, purchaseInvoiceFolio: val })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Proveedor Autorizado</label>
            <VortexInput
              value={newTireForm.supplierName || ''}
              onChange={(val) => setNewTireForm({ ...newTireForm, supplierName: val })}
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t">
          <VortexButton
            variant="ghost"
            type="button"
            onClick={() => setShowCreateTireModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Guardar Neumático
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
