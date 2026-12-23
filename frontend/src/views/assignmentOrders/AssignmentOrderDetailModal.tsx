import React, { useState } from 'react';
import {
  Truck,
  User,
  Calendar,
  FileCheck,
  AlertCircle,
  ShieldCheck,
} from 'lucide-react';
import { api } from '../../api/client';
import { AssignmentOrderDetails } from '../../types/modular-engine';
import { useVortexTheme, VortexModal, VortexButton, useVortexI18n } from '../../components/vortex';

export interface AssignmentOrderDetailModalProps {
  order: AssignmentOrderDetails | null;
  onClose: () => void;
  onUpdated: () => Promise<void>;
  getStatusBadge: (status: string) => React.ReactNode;
}

export const AssignmentOrderDetailModal: React.FC<AssignmentOrderDetailModalProps> = ({
  order,
  onClose,
  onUpdated,
  getStatusBadge,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [policyError, setPolicyError] = useState<string | null>(null);
  const [currentOrder, setCurrentOrder] = useState<AssignmentOrderDetails | null>(order);

  React.useEffect(() => {
    setCurrentOrder(order);
    setPolicyError(null);
  }, [order]);

  if (!currentOrder) return null;

  const handleDispatchOrder = async (id: number) => {
    setPolicyError(null);
    try {
      await api.dispatchAssignmentOrder(id);
      setCurrentOrder((prev: AssignmentOrderDetails | null) =>
        prev ? { ...prev, status: 'EN_RUTA' as AssignmentOrderDetails['status'] } : null
      );
      await onUpdated();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error de validación al despachar orden';
      setPolicyError(msg);
    }
  };

  const handleUpdateStatus = async (id: number, newStatus: string) => {
    try {
      await api.updateAssignmentOrderStatus(id, newStatus, 'Actualización de estatus desde consola de despacho');
      setCurrentOrder((prev: AssignmentOrderDetails | null) =>
        prev ? { ...prev, status: newStatus as AssignmentOrderDetails['status'] } : null
      );
      await onUpdated();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo actualizar el estatus de la orden';
      setPolicyError(msg);
    }
  };

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Orden de Asignación: ${currentOrder.folio}`}
      subtitle={`Orden #${currentOrder.id} • Creada por ${currentOrder.createdBy} el ${new Date(currentOrder.createdAtUtc).toLocaleString()}`}
      maxWidthClass="max-w-2xl"
      footer={
        <div className="flex justify-end">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onClose}
          >
            Cerrar Detalles
          </VortexButton>
        </div>
      }
    >
      <div className="p-6 space-y-5 text-xs font-mono">
        <div className="flex items-center gap-2">
          <span style={{ color: tokens.textMuted }}>Estatus Actual:</span>
          {getStatusBadge(currentOrder.status)}
        </div>

        <div
          className="p-4 rounded-[6px] border space-y-2"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
            style={{ color: tokens.textSecondary }}
          >
            <User className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span>Cliente Comercial y Tipo de Servicio</span>
          </h4>
          <div className="grid grid-cols-2 gap-3 text-xs">
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Nombre del Cliente:
              </span>
              <strong className="text-sm">
                {currentOrder.clientName || (currentOrder.clientId ? `ID Cliente: ${currentOrder.clientId}` : 'Cuenta Comercial General')}
              </strong>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Configuración de Viaje:
              </span>
              <strong className="text-sm font-mono">{currentOrder.tripType}</strong>
            </div>
          </div>
        </div>

        <div
          className="p-4 rounded-[6px] border space-y-2"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
            style={{ color: tokens.textSecondary }}
          >
            <Truck className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span>Recursos de Flota Asignados</span>
          </h4>
          <div className="grid grid-cols-2 gap-3 text-xs">
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Unidad Tractocamión:
              </span>
              <strong className="text-sm font-mono">
                {currentOrder.unitEconomicNumber || 'Sin asignar'} {currentOrder.unitId ? `(ID: ${currentOrder.unitId})` : ''}
              </strong>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Operador de Flete:
              </span>
              <strong className="text-sm">
                {currentOrder.driverFullName || 'Sin asignar'} {currentOrder.driverId ? `(ID: ${currentOrder.driverId})` : ''}
              </strong>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Remolque 1:
              </span>
              <strong className="font-mono">{currentOrder.trailer1Number || '—'}</strong>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Remolque 2:
              </span>
              <strong className="font-mono">{currentOrder.trailer2Number || '—'}</strong>
            </div>
          </div>
        </div>

        <div
          className="p-4 rounded-[6px] border space-y-2"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
            style={{ color: tokens.textSecondary }}
          >
            <Calendar className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span>Itinerario Programado</span>
          </h4>
          <div className="grid grid-cols-2 gap-3 text-xs">
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Salida Estimada:
              </span>
              <span className="font-mono">
                {currentOrder.scheduledDepartureUtc
                  ? new Date(currentOrder.scheduledDepartureUtc).toLocaleString()
                  : '—'}
              </span>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Llegada Estimada:
              </span>
              <span className="font-mono">
                {currentOrder.scheduledArrivalUtc
                  ? new Date(currentOrder.scheduledArrivalUtc).toLocaleString()
                  : '—'}
              </span>
            </div>
          </div>
        </div>

        <div
          className="p-4 rounded-[6px] border space-y-2"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <h4
            className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
            style={{ color: tokens.textSecondary }}
          >
            <FileCheck className="w-4 h-4" style={{ color: tokens.semanticOkText }} />
            <span>Cumplimiento SAT Carta Porte</span>
          </h4>
          <div className="grid grid-cols-3 gap-3 text-xs">
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Folio Carta Porte:
              </span>
              <strong className="font-mono">{currentOrder.cartaPorteFolio || '—'}</strong>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Estatus de Timbrado:
              </span>
              <span className="font-semibold" style={{ color: tokens.semanticOkText }}>
                {currentOrder.cartaPorteStatus || '—'}
              </span>
            </div>
            <div>
              <span className="block text-[11px]" style={{ color: tokens.textMuted }}>
                Evidencias Digitales:
              </span>
              <span className="font-semibold" style={{ color: tokens.semanticWarnText }}>
                {currentOrder.evidencesStatus || '—'}
              </span>
            </div>
          </div>
        </div>

        {policyError && (
          <div
            className="p-3.5 rounded-[6px] border flex items-start gap-2.5 text-xs"
            style={{
              backgroundColor: tokens.semanticCritBg,
              borderColor: tokens.semanticCritBorder,
              color: tokens.semanticCritText,
            }}
          >
            <AlertCircle className="w-4 h-4 shrink-0 mt-0.5" />
            <div>
              <strong className="block font-bold">{t('Rechazo de Política:')}</strong>
              <span>{policyError}</span>
            </div>
          </div>
        )}

        <div
          className="pt-3 flex flex-wrap items-center justify-between gap-2 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <span className="text-xs" style={{ color: tokens.textMuted }}>
            Avanzar Flujo de Viaje:
          </span>
          <div className="flex flex-wrap gap-2">
            {currentOrder.status !== 'EN_RUTA' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleDispatchOrder(currentOrder.id)}
                icon={ShieldCheck}
              >
                Despachar Orden
              </VortexButton>
            )}
            {currentOrder.status !== 'EN_RUTA' && (
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => handleUpdateStatus(currentOrder.id, 'EN_RUTA')}
              >
                Forzar EN RUTA
              </VortexButton>
            )}
            {currentOrder.status !== 'ENTREGADO' && (
              <VortexButton
                variant="cryo"
                size="sm"
                onClick={() => handleUpdateStatus(currentOrder.id, 'ENTREGADO')}
              >
                Marcar ENTREGADO
              </VortexButton>
            )}
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
