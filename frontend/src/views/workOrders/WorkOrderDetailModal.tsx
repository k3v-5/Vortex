import React from 'react';
import {
  ShieldCheck,
  AlertTriangle,
  DollarSign,
  Calendar,
  Play,
} from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexModal,
} from '../../components/vortex';
import type { WorkOrderDetails } from './types';
import type { WorkOrdersFormsReturn } from './useWorkOrdersForms';
import { getStatusBadge, getOrderTypeBadge } from './workOrdersBadges';
import { WorkOrderTasksSection } from './WorkOrderTasksSection';
import { WorkOrderPartsSection } from './WorkOrderPartsSection';

interface WorkOrderDetailModalProps {
  order: WorkOrderDetails | null;
  companyId: number;
  forms: WorkOrdersFormsReturn;
  onClose: () => void;
  onAuthorize: (id: number) => void;
  onStartExecution: (id: number) => void;
  onUpdateStatus: (id: number, newStatus: string) => void;
  onAddTask: (e: React.FormEvent) => void;
  onAddPart: (e: React.FormEvent) => void;
}

export const WorkOrderDetailModal: React.FC<WorkOrderDetailModalProps> = ({
  order,
  companyId,
  forms,
  onClose,
  onAuthorize,
  onStartExecution,
  onUpdateStatus,
  onAddTask,
  onAddPart,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  if (!order) return null;

  return (
    <VortexModal
      isOpen={!!order}
      onClose={onClose}
      title={`${t('workOrders.orderDetail', 'Orden de Trabajo')} ${order.folio}`}
      subtitle={`${t('workOrders.unit', 'Unidad')}: ${order.unitEconomicNumber} • ${t(
        'workOrders.workshop',
        'Taller'
      )}: ${order.workshopName} • ${t('workOrders.odometer', 'Odómetro')}: ${order.mileage.toLocaleString()} km`}
      maxWidthClass="max-w-4xl"
    >
      <div className="space-y-6">
        <div className="flex items-center gap-2">
          <span style={{ color: tokens.textSecondary }} className="text-xs">
            {t('common.status', 'Estado')}:
          </span>
          {getOrderTypeBadge(order.orderType)}
          {getStatusBadge(order.status)}
        </div>

        {order.requiresApproval && !order.isApproved && (
          <div
            style={{
              backgroundColor: tokens.semanticWarnBg,
              borderColor: tokens.semanticWarnBorder,
            }}
            className="p-4 rounded-xl border flex items-center justify-between"
          >
            <div className="flex items-center gap-3">
              <AlertTriangle
                style={{ color: tokens.semanticWarnText }}
                className="w-5 h-5 shrink-0"
              />
              <div>
                <div
                  style={{ color: tokens.semanticWarnText }}
                  className="text-xs font-bold"
                >
                  {t(
                    'workOrders.requiresAuth',
                    'La Orden de Trabajo Requiere Autorización Presupuestal'
                  )}
                </div>
                <div style={{ color: tokens.textSecondary }} className="text-[11px]">
                  {t(
                    'workOrders.costExceeds',
                    'El costo excede el umbral de autorización presupuestal directa establecido en la política corporativa.'
                  )}
                </div>
              </div>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => onAuthorize(order.id)}
              disabled={forms.isActionLoading}
              loading={forms.isActionLoading}
              icon={ShieldCheck}
            >
              {t('workOrders.authorizeBudget', 'Autorizar Presupuesto')}
            </VortexButton>
          </div>
        )}

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-4 rounded-xl border space-y-3"
          >
            <div
              style={{ color: tokens.textPrimary }}
              className="flex items-center gap-2 text-xs font-bold"
            >
              <DollarSign style={{ color: tokens.semanticOkText }} className="w-4 h-4" />
              <span>{t('workOrders.costBreakdown', 'Desglose de Costos')}</span>
            </div>
            <div className="grid grid-cols-2 gap-2 text-xs">
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.laborCost', 'Mano de Obra')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono font-semibold">
                  ${order.laborCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.partsCost', 'Costo de Refacciones')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono font-semibold">
                  ${order.partsCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.estimatedCost', 'Costo Estimado')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono font-semibold">
                  ${order.estimatedCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div
                style={{
                  backgroundColor: tokens.semanticOkBg,
                  borderColor: tokens.semanticOkBorder,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.semanticOkText }} className="text-[10px] block">
                  {t('workOrders.totalCost', 'Costo Total')}
                </span>
                <span
                  style={{ color: tokens.semanticOkText }}
                  className="font-mono font-bold text-sm"
                >
                  ${order.totalCost.toLocaleString('en-US', { minimumFractionDigits: 2 })}
                </span>
              </div>
            </div>
          </div>

          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-4 rounded-xl border space-y-3"
          >
            <div
              style={{ color: tokens.textPrimary }}
              className="flex items-center gap-2 text-xs font-bold"
            >
              <Calendar style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
              <span>{t('workOrders.schedule', 'Programación de Mantenimiento')}</span>
            </div>
            <div className="grid grid-cols-2 gap-2 text-xs">
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.scheduledDate', 'Fecha Programada')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono">
                  {new Date(order.scheduledDate).toLocaleString()}
                </span>
              </div>
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.promisedDate', 'Fecha Promesa')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono">
                  {order.promisedDate ? new Date(order.promisedDate).toLocaleString() : 'N/A'}
                </span>
              </div>
              <div
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
                className="p-2.5 rounded-lg border col-span-2"
              >
                <span style={{ color: tokens.textMuted }} className="text-[10px] block">
                  {t('workOrders.completionDate', 'Fecha Real de Término')}
                </span>
                <span style={{ color: tokens.textPrimary }} className="font-mono">
                  {order.closedDate
                    ? new Date(order.closedDate).toLocaleString()
                    : t('workOrders.pendingCompletion', 'Pendiente de término')}
                </span>
              </div>
            </div>
          </div>
        </div>

        {(order.failureReported || order.comments) && (
          <div
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
            className="p-3.5 rounded-xl border text-xs space-y-1"
          >
            {order.failureReported && (
              <p style={{ color: tokens.textPrimary }}>
                <strong style={{ color: tokens.textSecondary }}>
                  {t('workOrders.reportedIssue', 'Falla Reportada:')}
                </strong>{' '}
                {order.failureReported}
              </p>
            )}
            {order.comments && (
              <p style={{ color: tokens.textSecondary }}>
                <strong>{t('workOrders.notes', 'Notas:')}</strong> {order.comments}
              </p>
            )}
          </div>
        )}

        <WorkOrderTasksSection
          order={order}
          companyId={companyId}
          forms={forms}
          onAddTask={onAddTask}
        />

        <WorkOrderPartsSection
          order={order}
          forms={forms}
          onAddPart={onAddPart}
        />

        <div
          style={{ borderColor: tokens.borderDefault }}
          className="pt-4 border-t flex flex-wrap items-center justify-between gap-3"
        >
          <div style={{ color: tokens.textMuted }} className="text-[10px]">
            {t('common.created', 'Creado')}: {new Date(order.createdAtUtc).toLocaleString()}{' '}
            {t('common.by', 'por')} {order.createdBy}
          </div>

          <div className="flex items-center gap-2">
            {(order.status === 'ABIERTA' ||
              (order.status === 'PENDIENTE_AUTORIZACION' && order.isApproved)) && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => onStartExecution(order.id)}
                disabled={forms.isActionLoading}
                loading={forms.isActionLoading}
                icon={Play}
              >
                {t('workOrders.startExecution', 'Iniciar Ejecución')}
              </VortexButton>
            )}

            {order.status === 'EN_PROCESO' && (
              <VortexButton
                variant="cryo"
                size="sm"
                onClick={() => onUpdateStatus(order.id, 'COMPLETADA')}
                disabled={forms.isActionLoading}
                loading={forms.isActionLoading}
                icon={ShieldCheck}
              >
                {t('workOrders.completeWork', 'Finalizar Trabajo')}
              </VortexButton>
            )}

            {order.status !== 'COMPLETADA' && order.status !== 'CANCELADA' && (
              <VortexButton
                variant="danger"
                size="sm"
                onClick={() => onUpdateStatus(order.id, 'CANCELADA')}
                disabled={forms.isActionLoading}
                loading={forms.isActionLoading}
              >
                {t('workOrders.cancelOrder', 'Cancelar Orden')}
              </VortexButton>
            )}

            <VortexButton variant="ghost" size="sm" onClick={onClose}>
              {t('common.close', 'Cerrar')}
            </VortexButton>
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
