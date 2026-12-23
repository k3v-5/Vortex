import React, { useState, useEffect, useCallback } from 'react';
import {
  Plus,
  Truck,
  Calendar,
  MapPin,
  User,
  Eye,
  RefreshCw,
} from 'lucide-react';
import { api } from '../api/client';
import {
  AssignmentOrderSummary,
  AssignmentOrderDetails,
} from '../types/modular-engine';
import { useAuth } from '../contexts/AuthContext';
import {
  useVortexTheme,
  useVortexI18n,
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
  VortexEmptyState,
  VortexDataTable,
} from '../components/vortex';
import { AssignmentOrderCreateModal } from './assignmentOrders/AssignmentOrderCreateModal';
import { AssignmentOrderDetailModal } from './assignmentOrders/AssignmentOrderDetailModal';

export interface AssignmentOrdersViewProps {
  companyId?: number;
}

export const AssignmentOrdersView: React.FC<AssignmentOrdersViewProps> = ({ companyId: propCompanyId }) => {
  const { tokens } = useVortexTheme();
  const { user } = useAuth();
  const { t } = useVortexI18n();

  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;
  const [orders, setOrders] = useState<AssignmentOrderSummary[]>([]);
  const [selectedStatus, setSelectedStatus] = useState<string>('ALL');
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [selectedOrder, setSelectedOrder] = useState<AssignmentOrderDetails | null>(null);

  const fetchOrders = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const statusParam = selectedStatus === 'ALL' ? undefined : selectedStatus;
      const data = await api.getAssignmentOrders(companyId, statusParam);
      setOrders(data);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to retrieve assignment orders';
      setError(msg);
    } finally {
      setIsLoading(false);
    }
  }, [companyId, selectedStatus]);

  useEffect(() => {
    fetchOrders();
  }, [fetchOrders]);

  const handleOpenDetail = async (id: number) => {
    try {
      const details = await api.getAssignmentOrderById(id);
      setSelectedOrder(details);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : t('assignmentOrders.loadDetailError', 'No se pudo cargar el detalle de la orden.');
      setError(msg);
    }
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'PROGRAMADO':
        return <VortexStatusBadge status="INFO" labelOverride={t('assignmentOrders.status.scheduled', 'Programado')} />;
      case 'EN_RUTA':
        return <VortexStatusBadge status="ACTIVE" labelOverride={t('assignmentOrders.status.inTransit', 'En Ruta')} />;
      case 'ENTREGADO':
        return <VortexStatusBadge status="COMPLETED" labelOverride={t('assignmentOrders.status.delivered', 'Entregado')} />;
      case 'CANCELADO':
        return <VortexStatusBadge status="REJECTED" labelOverride={t('assignmentOrders.status.cancelled', 'Cancelado')} />;
      default:
        return <VortexStatusBadge status="DRAFT" labelOverride={status} />;
    }
  };

  const tabsList = [
    { id: 'ALL', label: t('assignmentOrders.tab.all', 'Todas las Órdenes') },
    { id: 'PROGRAMADO', label: t('assignmentOrders.tab.scheduled', 'Programadas') },
    { id: 'EN_RUTA', label: t('assignmentOrders.tab.inTransit', 'En Tránsito') },
    { id: 'ENTREGADO', label: t('assignmentOrders.tab.delivered', 'Entregados') },
    { id: 'CANCELADO', label: t('assignmentOrders.tab.cancelled', 'Cancelados') },
  ];

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-assignment-orders"
        code="FLT-01"
        title={t('assignmentOrders.title', 'Órdenes de Asignación y Despacho')}
        subtitle={t('assignmentOrders.subtitle', 'Gobernanza operativa de asignación de flota, rutas y despacho de viajes')}
        businessRulesKey="Fleet.AssignmentOrder"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3 flex-wrap">
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setIsCreateOpen(true)}
            >
              {t('assignmentOrders.btn.new', 'Nueva Asignación')}
            </VortexButton>

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={fetchOrders}
              loading={isLoading} disabled={isLoading}
            >
              {t('common.refresh', 'Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-5">
          <VortexTabs
            tabs={tabsList}
            activeTab={selectedStatus}
            onChangeTab={setSelectedStatus}
          />

          {error && (
            <VortexErrorState
              title={t('assignmentOrders.error.title', 'Error en Operación de Despacho')}
              message={error}
              onRetry={fetchOrders}
            />
          )}

          <VortexDataTable className="w-full text-left border-collapse text-xs">
            <thead>
              <tr
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                  color: tokens.textSecondary,
                }}
                className="border-b font-mono font-semibold"
              >
                <th className="px-4 py-3">{t('assignmentOrders.th.folio', 'Folio / Serie')}</th>
                <th className="px-4 py-3">{t('assignmentOrders.th.status', 'Estatus')}</th>
                <th className="px-4 py-3">{t('assignmentOrders.th.tripType', 'Tipo de Viaje')}</th>
                <th className="px-4 py-3">{t('assignmentOrders.th.route', 'Ruta (Origen → Destino)')}</th>
                <th className="px-4 py-3">{t('assignmentOrders.th.unitOperator', 'Unidad y Operador')}</th>
                <th className="px-4 py-3">{t('assignmentOrders.th.departure', 'Salida Programada')}</th>
                <th className="px-4 py-3 text-right">{t('common.actions', 'Acciones')}</th>
              </tr>
            </thead>
            <tbody style={{ color: tokens.textPrimary }}>
              {isLoading && orders.length === 0 ? (
                <tr>
                  <td colSpan={7} className="py-12 text-center">
                    <VortexSpinner label={t('assignmentOrders.loading', 'Cargando órdenes de asignación...')} size="md" />
                  </td>
                </tr>
              ) : orders.length === 0 ? (
                <tr>
                  <td colSpan={7} className="py-12">
                    <VortexEmptyState
                      title={t('assignmentOrders.emptyTitle', 'No se encontraron órdenes de asignación')}
                      description={t('assignmentOrders.emptyDesc', 'No existen órdenes de asignación registradas para el estatus seleccionado.')}
                    />
                  </td>
                </tr>
              ) : (
                orders.map((o) => (
                  <tr
                    key={o.id}
                    className="transition-colors hover:opacity-90"
                    style={{ borderBottom: `1px solid ${tokens.borderDefault}` }}
                  >
                    <td className="px-4 py-3 font-mono font-bold">
                      <div>{o.folio}</div>
                      <span className="text-[10px] font-normal" style={{ color: tokens.textMuted }}>
                        {t('assignmentOrders.series', 'Serie')} {o.serie}
                      </span>
                    </td>
                    <td className="px-4 py-3">{getStatusBadge(o.status)}</td>
                    <td className="px-4 py-3 font-mono">
                      <span
                        className="px-2 py-0.5 rounded text-[10px] font-bold"
                        style={{
                          backgroundColor: tokens.bgElevated,
                          border: `1px solid ${tokens.borderDefault}`,
                          color: tokens.textSecondary,
                        }}
                      >
                        {o.tripType}
                      </span>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex items-center gap-1 font-medium">
                        <MapPin className="w-3.5 h-3.5 shrink-0" style={{ color: tokens.accentPrimary }} />
                        <span>{o.origin || t('common.notSpecified', 'No especificado')}</span>
                        <span style={{ color: tokens.textMuted }}>&rarr;</span>
                        <span>{o.destination || t('common.notSpecified', 'No especificado')}</span>
                      </div>
                    </td>
                    <td className="px-4 py-3">
                      <div className="font-semibold flex items-center gap-1">
                        <Truck className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
                        <span>{o.unitEconomicNumber || t('common.unassigned', 'Sin asignar')}</span>
                      </div>
                      <div
                        className="text-[11px] flex items-center gap-1 mt-0.5"
                        style={{ color: tokens.textMuted }}
                      >
                        <User className="w-3 h-3" />
                        <span>{o.driverFullName || t('assignmentOrders.noOperatorAssigned', 'Sin operador asignado')}</span>
                      </div>
                    </td>
                    <td className="px-4 py-3 font-mono" style={{ color: tokens.textSecondary }}>
                      {o.scheduledDepartureUtc ? (
                        <div className="flex items-center gap-1">
                          <Calendar className="w-3.5 h-3.5" style={{ color: tokens.textMuted }} />
                          <span>{new Date(o.scheduledDepartureUtc).toLocaleString()}</span>
                        </div>
                      ) : (
                        '-'
                      )}
                    </td>
                    <td className="px-4 py-3 text-right">
                      <VortexButton
                        variant="secondary"
                        size="sm"
                        icon={Eye}
                        onClick={() => handleOpenDetail(o.id)}
                      >
                        {t('common.details', 'Detalles')}
                      </VortexButton>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </VortexDataTable>
        </div>
      </VortexBlockShell>

      {/* Modal: New Assignment Order */}
      <AssignmentOrderCreateModal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        companyId={companyId}
        onCreated={fetchOrders}
      />

      {/* Modal: Order Details */}
      <AssignmentOrderDetailModal
        order={selectedOrder}
        onClose={() => setSelectedOrder(null)}
        onUpdated={fetchOrders}
        getStatusBadge={getStatusBadge}
      />
    </div>
  );
};
