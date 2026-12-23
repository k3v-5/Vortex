import React from 'react';
import { CheckCircle, AlertTriangle, Eye } from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexSpinner,
  VortexErrorState,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PurchaseOrderSummary } from './types';
import { getStatusBadge } from './purchaseOrdersBadges';

interface PurchaseOrdersTableProps {
  orders: PurchaseOrderSummary[];
  isLoading: boolean;
  error: string | null;
  onRetry: () => void;
  onOpenDetail: (id: number) => void;
}

export const PurchaseOrdersTable: React.FC<PurchaseOrdersTableProps> = ({
  orders,
  isLoading,
  error,
  onRetry,
  onOpenDetail,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  if (isLoading) {
    return (
      <div
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
        className="flex flex-col items-center justify-center p-12 border rounded-xl"
      >
        <VortexSpinner size="md" />
        <p style={{ color: tokens.textSecondary }} className="text-sm mt-3">
          Cargando órdenes de compra...
        </p>
      </div>
    );
  }

  if (error) {
    return (
      <VortexErrorState
        code="ERR-PURCHASE-01"
        title={t('Error en Compras')}
        message={error}
        onRetry={onRetry}
      />
    );
  }

  if (orders.length === 0) {
    return (
      <VortexEmptyState
        title={t('No se encontraron órdenes de compra')}
        description={t('No existen registros que coincidan con la empresa y filtros seleccionados.')}
      />
    );
  }

  return (
    <VortexDataTable>
      <thead>
        <tr
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textSecondary,
          }}
          className="border-b font-semibold uppercase tracking-wider text-xs"
        >
          <th className="py-3.5 px-4">{t('Folio')}</th>
          <th className="py-3.5 px-4">{t('Estado')}</th>
          <th className="py-3.5 px-4">{t('Proveedor')}</th>
          <th className="py-3.5 px-4">{t('Almacén')}</th>
          <th className="py-3.5 px-4">{t('Solicitante')}</th>
          <th className="py-3.5 px-4 text-center">Partidas</th>
          <th className="py-3.5 px-4 text-right">Total Neto</th>
          <th className="py-3.5 px-4">Autorización</th>
          <th className="py-3.5 px-4">{t('Fecha')}</th>
          <th className="py-3.5 px-4 text-center">{t('Acciones')}</th>
        </tr>
      </thead>
      <tbody style={{ borderColor: tokens.borderDefault }} className="divide-y text-xs">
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
            <td className="py-3 px-4">{getStatusBadge(order.status)}</td>
            <td
              style={{ color: tokens.textPrimary }}
              className="py-3 px-4 font-semibold"
            >
              {order.supplierName}
            </td>
            <td style={{ color: tokens.textSecondary }} className="py-3 px-4">
              {order.warehouseName}
            </td>
            <td style={{ color: tokens.textSecondary }} className="py-3 px-4">
              {order.requesterName}
            </td>
            <td
              style={{ color: tokens.textSecondary }}
              className="py-3 px-4 text-center font-mono"
            >
              {order.itemCount}
            </td>
            <td
              style={{ color: tokens.semanticOkText }}
              className="py-3 px-4 font-mono font-semibold text-right"
            >
              ${order.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {order.currency}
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
                  Dentro de Límite
                </span>
              )}
            </td>
            <td style={{ color: tokens.textSecondary }} className="py-3 px-4">
              {new Date(order.orderDateUtc).toLocaleDateString()}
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
                
                {t('Detalles')}
              </VortexButton>
            </td>
          </tr>
        ))}
      </tbody>
    </VortexDataTable>
  );
};
