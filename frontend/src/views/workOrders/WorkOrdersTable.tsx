import React from 'react';
import {
  Eye,
  CheckCircle,
  AlertTriangle,
} from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import type { WorkOrderSummary } from './types';
import { getStatusBadge, getOrderTypeBadge } from './workOrdersBadges';

interface WorkOrdersTableProps {
  orders: WorkOrderSummary[];
  onOpenDetail: (id: number) => void;
}

export const WorkOrdersTable: React.FC<WorkOrdersTableProps> = ({
  orders,
  onOpenDetail,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  return (
    <VortexDataTable>
      <thead>
        <tr
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textSecondary,
          }}
          className="border-b font-semibold uppercase tracking-wider"
        >
          <th className="py-3.5 px-4">{t('common.folio', 'Folio')}</th>
          <th className="py-3.5 px-4">{t('common.type', 'Tipo')}</th>
          <th className="py-3.5 px-4">{t('common.status', 'Estado')}</th>
          <th className="py-3.5 px-4">{t('workOrders.unit', 'Unidad')}</th>
          <th className="py-3.5 px-4">{t('workOrders.workshop', 'Taller')}</th>
          <th className="py-3.5 px-4">{t('workOrders.odometer', 'Odómetro')}</th>
          <th className="py-3.5 px-4">{t('workOrders.totalCost', 'Costo Total')}</th>
          <th className="py-3.5 px-4">{t('workOrders.authorization', 'Autorización')}</th>
          <th className="py-3.5 px-4">{t('workOrders.scheduledDate', 'Fecha Programada')}</th>
          <th className="py-3.5 px-4 text-center">{t('common.actions', 'Acción')}</th>
        </tr>
      </thead>
      <tbody style={{ borderColor: tokens.borderDefault }} className="divide-y">
        {orders.map((order) => (
          <tr
            key={order.id}
            style={{ borderColor: tokens.borderDefault }}
            className="hover:opacity-90 transition-colors group cursor-pointer"
            onClick={() => onOpenDetail(order.id)}
          >
            <td
              style={{ color: tokens.textPrimary }}
              className="py-3 px-4 font-mono font-bold"
            >
              {order.folio}
            </td>
            <td className="py-3 px-4">{getOrderTypeBadge(order.orderType)}</td>
            <td className="py-3 px-4">{getStatusBadge(order.status)}</td>
            <td
              style={{ color: tokens.textPrimary }}
              className="py-3 px-4 font-semibold"
            >
              {order.unitEconomicNumber}
            </td>
            <td style={{ color: tokens.textSecondary }} className="py-3 px-4">
              {order.workshopName}
            </td>
            <td
              style={{ color: tokens.textMuted }}
              className="py-3 px-4 font-mono"
            >
              {order.mileage.toLocaleString()} km
            </td>
            <td
              style={{ color: tokens.semanticOkText }}
              className="py-3 px-4 font-mono font-semibold"
            >
              ${order.totalCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
            </td>
            <td className="py-3 px-4">
              {order.requiresApproval ? (
                order.isApproved ? (
                  <span
                    style={{ color: tokens.semanticOkText }}
                    className="inline-flex items-center gap-1 text-[11px] font-semibold"
                  >
                    <CheckCircle className="w-3 h-3" />  {t('Aprobada')}
                  </span>
                ) : (
                  <span
                    style={{ color: tokens.semanticWarnText }}
                    className="inline-flex items-center gap-1 text-[11px] font-semibold"
                  >
                    <AlertTriangle className="w-3 h-3" /> Requiere Autorización
                  </span>
                )
              ) : (
                <span style={{ color: tokens.textMuted }} className="text-[11px]">
                  Dentro de Presupuesto
                </span>
              )}
            </td>
            <td style={{ color: tokens.textSecondary }} className="py-3 px-4">
              {new Date(order.scheduledDate).toLocaleDateString()}
            </td>
            <td className="py-3 px-4 text-center">
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={(e) => {
                  e?.stopPropagation();
                  onOpenDetail(order.id);
                }}
                icon={Eye}
              >
                
                {t('Detalle')}
              </VortexButton>
            </td>
          </tr>
        ))}
      </tbody>
    </VortexDataTable>
  );
};
