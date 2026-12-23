import React from 'react';
import { Plus } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  CreatePurchaseOrderPayload,
  LookupItem,
} from './types';

interface CreatePurchaseOrderModalProps {
  isOpen: boolean;
  onClose: () => void;
  isSubmitting: boolean;
  companyId: number;
  createForm: CreatePurchaseOrderPayload;
  setCreateForm: React.Dispatch<React.SetStateAction<CreatePurchaseOrderPayload>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CreatePurchaseOrderModal: React.FC<CreatePurchaseOrderModalProps> = ({
  isOpen,
  onClose,
  isSubmitting,
  companyId,
  createForm,
  setCreateForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Nueva Orden de Compra"
      subtitle={t('Apertura de orden de abastecimiento con catálogo de proveedores y políticas presupuestales corporativas.')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              
              {t('Folio')}
            </label>
            <VortexInput
              size="sm"
              type="text"
              value={createForm.folio}
              onChange={(val) => setCreateForm({ ...createForm, folio: val })}
              required
              className="w-full font-mono"
            />
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              
              {t('Moneda')}
            </label>
            <VortexSelect
              size="sm"
              value={createForm.currency}
              onChange={(val) => setCreateForm({ ...createForm, currency: val })}
              className="w-full"
            >
              <option value="MXN">MXN - Peso Mexicano</option>
              <option value="USD">USD - Dólar Americano</option>
            </VortexSelect>
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              
              {t('Proveedor')} <span style={{ color: tokens.semanticCritText }}>*</span>
            </label>
            <LookupPicker
              lookupKey="proveedores"
              companyId={companyId}
              placeholder={t('Buscar proveedor...')}
              onSelect={(item: LookupItem | null) => {
                setCreateForm({
                  ...createForm,
                  supplierId: item ? parseInt(item.id, 10) : 0,
                  supplierName: item ? item.description : '',
                });
              }}
            />
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              Almacén de Destino <span style={{ color: tokens.semanticCritText }}>*</span>
            </label>
            <LookupPicker
              lookupKey="almacenes"
              companyId={companyId}
              placeholder={t('Buscar almacén...')}
              onSelect={(item: LookupItem | null) => {
                setCreateForm({
                  ...createForm,
                  warehouseId: item ? parseInt(item.id, 10) : 0,
                  warehouseName: item ? item.description : '',
                });
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              Fecha Promesa de Entrega
            </label>
            <VortexInput
              size="sm"
              type="datetime-local"
              value={createForm.promisedDeliveryDate}
              onChange={(val) => setCreateForm({ ...createForm, promisedDeliveryDate: val })}
              required
              className="w-full font-mono"
            />
          </div>

          <div>
            <label
              style={{ color: tokens.textSecondary }}
              className="block text-xs font-semibold mb-1"
            >
              
              {t('Destino')}
            </label>
            <VortexInput
              size="sm"
              type="text"
              value={createForm.destination}
              onChange={(val) => setCreateForm({ ...createForm, destination: val })}
              required
              className="w-full"
            />
          </div>
        </div>

        <div>
          <label
            style={{ color: tokens.textSecondary }}
            className="block text-xs font-semibold mb-1"
          >
            Notas e Instrucciones de Compra
          </label>
          <VortexTextarea
            size="sm"
            rows={2}
            placeholder={t('Condiciones comerciales, instrucciones de entrega o notas...')}
            value={createForm.notes || ''}
            onChange={(val) => setCreateForm({ ...createForm, notes: val })}
            className="w-full"
          />
        </div>

        <div
          style={{ borderColor: tokens.borderDefault }}
          className="pt-4 border-t flex items-center justify-end gap-3"
        >
          <VortexButton
            type="button"
            variant="ghost"
            size="sm"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            size="sm"
            disabled={isSubmitting}
            loading={isSubmitting}
            icon={Plus}
          >
            Emitir Orden de Compra
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
