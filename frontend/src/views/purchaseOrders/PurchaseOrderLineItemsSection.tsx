import React from 'react';
import { Package, Plus } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  PurchaseOrderDetails,
  AddPurchaseOrderItemPayload,
} from './types';

interface PurchaseOrderLineItemsSectionProps {
  selectedOrder: PurchaseOrderDetails;
  isAddItemOpen: boolean;
  setIsAddItemOpen: (open: boolean) => void;
  itemForm: AddPurchaseOrderItemPayload;
  setItemForm: (form: AddPurchaseOrderItemPayload) => void;
  onAddItem: (e: React.FormEvent) => void;
}

export const PurchaseOrderLineItemsSection: React.FC<PurchaseOrderLineItemsSectionProps> = ({
  selectedOrder,
  isAddItemOpen,
  setIsAddItemOpen,
  itemForm,
  setItemForm,
  onAddItem,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-2">
      <div className="flex items-center justify-between">
        <div
          style={{ color: tokens.textPrimary }}
          className="flex items-center gap-2 text-xs font-bold"
        >
          <Package style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
          <span>Partidas y Productos ({selectedOrder.items.length})</span>
        </div>
        {selectedOrder.status !== 'RECIBIDA' && selectedOrder.status !== 'CANCELADA' && (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => setIsAddItemOpen(!isAddItemOpen)}
            icon={Plus}
          >
            
            {t('Agregar Partida')}
          </VortexButton>
        )}
      </div>

      {isAddItemOpen && (
        <form
          onSubmit={onAddItem}
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
          className="p-3 rounded-xl border space-y-2"
        >
          <div className="grid grid-cols-1 md:grid-cols-4 gap-2 text-xs">
            <VortexInput
              size="sm"
              type="text"
              placeholder={t('Código de Producto (ej. LL-295)')}
              value={itemForm.productCode}
              onChange={(val) => setItemForm({ ...itemForm, productCode: val })}
            />
            <VortexInput
              size="sm"
              type="text"
              placeholder={t('Descripción')}
              value={itemForm.description}
              onChange={(val) => setItemForm({ ...itemForm, description: val })}
              required
            />
            <VortexInput
              size="sm"
              type="number"
              placeholder={t('Cantidad')}
              value={itemForm.quantity}
              onChange={(val) =>
                setItemForm({ ...itemForm, quantity: parseFloat(val) || 1 })
              }
              required
              className="font-mono text-center"
            />
            <div className="flex items-center gap-2">
              <VortexInput
                size="sm"
                type="number"
                placeholder="Precio Unitario"
                value={itemForm.unitPrice}
                onChange={(val) =>
                  setItemForm({ ...itemForm, unitPrice: parseFloat(val) || 0 })
                }
                required
                className="w-24 font-mono text-center"
              />
              <VortexButton
                type="submit"
                variant="primary"
                size="xs"
                icon={Plus}
              >
                
                {t('Guardar')}
              </VortexButton>
            </div>
          </div>
        </form>
      )}

      {selectedOrder.items.length === 0 ? (
        <p
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textMuted,
          }}
          className="text-xs italic p-2 rounded border"
        >
          No se han registrado partidas aún.
        </p>
      ) : (
        <VortexDataTable>
          <thead
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textSecondary,
            }}
            className="font-semibold border-b text-xs"
          >
            <tr>
              <th className="py-2 px-3">{t('Código')}</th>
              <th className="py-2 px-3">{t('Descripción')}</th>
              <th className="py-2 px-3 text-center">{t('Cant.')}</th>
              <th className="py-2 px-3 text-right">Precio Unitario</th>
              <th className="py-2 px-3 text-right">{t('Total')}</th>
            </tr>
          </thead>
          <tbody style={{ borderColor: tokens.borderDefault }} className="divide-y text-xs">
            {selectedOrder.items.map((item) => (
              <tr key={item.id}>
                <td style={{ color: tokens.textMuted }} className="py-2 px-3 font-mono">
                  {item.productCode}
                </td>
                <td style={{ color: tokens.textPrimary }} className="py-2 px-3 font-medium">
                  {item.description}
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-center"
                >
                  {item.quantity}
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-right"
                >
                  ${item.unitPrice.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </td>
                <td
                  style={{ color: tokens.semanticOkText }}
                  className="py-2 px-3 font-mono text-right font-bold"
                >
                  ${item.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </td>
              </tr>
            ))}
          </tbody>
        </VortexDataTable>
      )}
    </div>
  );
};
