import React from 'react';
import { Plus, Package } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexInput,
  VortexDataTable,
} from '../../components/vortex';
import type { WorkOrderDetails } from './types';
import type { WorkOrdersFormsReturn } from './useWorkOrdersForms';

interface WorkOrderPartsSectionProps {
  order: WorkOrderDetails;
  forms: WorkOrdersFormsReturn;
  onAddPart: (e: React.FormEvent) => void;
}

export const WorkOrderPartsSection: React.FC<WorkOrderPartsSectionProps> = ({
  order,
  forms,
  onAddPart,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  return (
    <div className="space-y-2">
      <div className="flex items-center justify-between">
        <div
          style={{ color: tokens.textPrimary }}
          className="flex items-center gap-2 text-xs font-bold"
        >
          <Package style={{ color: tokens.semanticOkText }} className="w-4 h-4" />
          <span>
            {t('workOrders.parts', 'Refacciones y Materiales')} ({order.parts.length})
          </span>
        </div>
        {order.status !== 'COMPLETADA' && order.status !== 'CANCELADA' && (
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => forms.setIsAddPartOpen(!forms.isAddPartOpen)}
            icon={Plus}
          >
            {t('workOrders.addPart', 'Agregar Refacción')}
          </VortexButton>
        )}
      </div>

      {forms.isAddPartOpen && (
        <form
          onSubmit={onAddPart}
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
              placeholder={t('workOrders.partCodePlaceholder', 'Código de parte (ej. FLT-01)')}
              value={forms.partForm.partCode}
              onChange={(val) => forms.setPartForm({ ...forms.partForm, partCode: val })}
              required
            />
            <VortexInput
              size="sm"
              type="text"
              placeholder={t('workOrders.partDescPlaceholder', 'Descripción de la refacción')}
              value={forms.partForm.description}
              onChange={(val) => forms.setPartForm({ ...forms.partForm, description: val })}
              required
            />
            <VortexInput
              size="sm"
              type="number"
              placeholder={t('workOrders.qty', 'Cantidad')}
              value={forms.partForm.quantity}
              onChange={(val) =>
                forms.setPartForm({ ...forms.partForm, quantity: parseFloat(val) || 1 })
              }
              required
              className="font-mono text-center"
            />
            <div className="flex items-center gap-2">
              <VortexInput
                size="sm"
                type="number"
                placeholder={t('workOrders.unitPrice', 'Precio Unitario')}
                value={forms.partForm.unitPrice}
                onChange={(val) =>
                  forms.setPartForm({ ...forms.partForm, unitPrice: parseFloat(val) || 0 })
                }
                required
                className="w-24 font-mono text-center"
              />
              <VortexButton type="submit" variant="primary" size="xs" icon={Plus}>
                {t('common.save', 'Guardar')}
              </VortexButton>
            </div>
          </div>
        </form>
      )}

      {order.parts.length === 0 ? (
        <p
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textMuted,
          }}
          className="text-xs italic p-2 rounded border"
        >
          {t('workOrders.noParts', 'No se han registrado refacciones consumidas.')}
        </p>
      ) : (
        <VortexDataTable>
          <thead
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textSecondary,
            }}
            className="font-semibold border-b"
          >
            <tr>
              <th className="py-2 px-3">{t('workOrders.partCode', 'Código de Parte')}</th>
              <th className="py-2 px-3">{t('workOrders.description', 'Descripción')}</th>
              <th className="py-2 px-3 text-center">{t('workOrders.qty', 'Cant.')}</th>
              <th className="py-2 px-3 text-right">{t('workOrders.unitPrice', 'Precio Unitario')}</th>
              <th className="py-2 px-3 text-right">{t('workOrders.total', 'Total')}</th>
            </tr>
          </thead>
          <tbody style={{ borderColor: tokens.borderDefault }} className="divide-y">
            {order.parts.map((part) => (
              <tr key={part.id}>
                <td style={{ color: tokens.textMuted }} className="py-2 px-3 font-mono">
                  {part.partCode}
                </td>
                <td style={{ color: tokens.textPrimary }} className="py-2 px-3 font-medium">
                  {part.description}
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-center"
                >
                  {part.quantity}
                </td>
                <td
                  style={{ color: tokens.textSecondary }}
                  className="py-2 px-3 font-mono text-right"
                >
                  ${part.unitPrice.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </td>
                <td
                  style={{ color: tokens.semanticOkText }}
                  className="py-2 px-3 font-mono text-right font-bold"
                >
                  ${part.totalCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </td>
              </tr>
            ))}
          </tbody>
        </VortexDataTable>
      )}
    </div>
  );
};
