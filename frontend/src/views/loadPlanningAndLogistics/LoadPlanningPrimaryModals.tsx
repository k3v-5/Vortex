import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  LogisticsLoadPlanDto,
  CreateLogisticsLoadPlanRequest,
  ValidateAndDispatchLoadPlanRequest,
  TransportOrderRequestDto,
  CreateTransportOrderRequest,
} from '../../types/modular-engine';

interface LoadPlanningPrimaryModalsProps {
  showPlanModal: boolean;
  setShowPlanModal: (show: boolean) => void;
  planForm: CreateLogisticsLoadPlanRequest;
  setPlanForm: (form: CreateLogisticsLoadPlanRequest) => void;
  handleCreatePlan: (e: React.FormEvent) => Promise<void>;

  showDispatchModal: boolean;
  setShowDispatchModal: (show: boolean) => void;
  selectedPlanForDispatch: LogisticsLoadPlanDto | null;
  dispatchForm: ValidateAndDispatchLoadPlanRequest;
  setDispatchForm: (form: ValidateAndDispatchLoadPlanRequest) => void;
  handleDispatchPlan: (e: React.FormEvent) => Promise<void>;

  showOrderModal: boolean;
  setShowOrderModal: (show: boolean) => void;
  orderForm: CreateTransportOrderRequest;
  setOrderForm: (form: CreateTransportOrderRequest) => void;
  handleCreateOrder: (e: React.FormEvent) => Promise<void>;

  showAssignModal: boolean;
  setShowAssignModal: (show: boolean) => void;
  selectedOrderForAssign: TransportOrderRequestDto | null;
  targetPlanId: number;
  setTargetPlanId: (id: number) => void;
  loadPlans: LogisticsLoadPlanDto[];
  handleAssignOrder: (e: React.FormEvent) => Promise<void>;
}

export const LoadPlanningPrimaryModals: React.FC<LoadPlanningPrimaryModalsProps> = ({
  showPlanModal,
  setShowPlanModal,
  planForm,
  setPlanForm,
  handleCreatePlan,
  showDispatchModal,
  setShowDispatchModal,
  selectedPlanForDispatch,
  dispatchForm,
  setDispatchForm,
  handleDispatchPlan,
  showOrderModal,
  setShowOrderModal,
  orderForm,
  setOrderForm,
  handleCreateOrder,
  showAssignModal,
  setShowAssignModal,
  selectedOrderForAssign,
  targetPlanId,
  setTargetPlanId,
  loadPlans,
  handleAssignOrder,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showPlanModal}
        onClose={() => setShowPlanModal(false)}
        title={t('Crear Plan de Carga Logística')}
      >
        <form onSubmit={handleCreatePlan} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Folio del Plan"
              required
              value={planForm.planFolio}
              onChange={(val) => setPlanForm({ ...planForm, planFolio: val })}
              placeholder="PLAN-MTY-001"
            />
            <VortexInput
              label="Capacidad Máxima (Autos)"
              type="number"
              min={1}
              max={15}
              required
              value={planForm.maxVehicleCapacity}
              onChange={(val) => setPlanForm({ ...planForm, maxVehicleCapacity: parseInt(val) || 10 })}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Terminal Origen"
              required
              value={planForm.originTerminal}
              onChange={(val) => setPlanForm({ ...planForm, originTerminal: val })}
              placeholder="Patio Monterrey"
            />
            <VortexInput
              label="Terminal Destino"
              required
              value={planForm.destinationTerminal}
              onChange={(val) => setPlanForm({ ...planForm, destinationTerminal: val })}
              placeholder="Patio Laredo"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <VortexInput
              label={t('Tractocamión')}
              value={planForm.assignedTractorNumber}
              onChange={(val) => setPlanForm({ ...planForm, assignedTractorNumber: val })}
              placeholder="T-204"
            />
            <VortexInput
              label="Madrina Asignada"
              value={planForm.assignedCarHaulerMadrinaNumber}
              onChange={(val) => setPlanForm({ ...planForm, assignedCarHaulerMadrinaNumber: val })}
              placeholder="MAD-88"
            />
            <VortexInput
              label={t('Operador')}
              value={planForm.assignedOperatorName}
              onChange={(val) => setPlanForm({ ...planForm, assignedOperatorName: val })}
              placeholder="Juan Pérez"
            />
          </div>

          <VortexTextarea
            label="Descripción / Observaciones"
            rows={2}
            value={planForm.description}
            onChange={(val) => setPlanForm({ ...planForm, description: val })}
            placeholder="Ruta prioritaria exportación"
          />

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowPlanModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Plan
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDispatchModal}
        onClose={() => setShowDispatchModal(false)}
        title={t('Autorización y Despacho de Plan de Carga')}
      >
        <form onSubmit={handleDispatchPlan} className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded border border-[var(--vtx-borderDefault)]">
            <div className="text-xs text-[var(--vtx-textSecondary)]">Plan de Carga Seleccionado:</div>
            <div className="font-bold text-sm text-[var(--vtx-textPrimary)]">
              {selectedPlanForDispatch?.planFolio} ({selectedPlanForDispatch?.originTerminal} → {selectedPlanForDispatch?.destinationTerminal})
            </div>
            <div className="text-xs text-[var(--vtx-textSecondary)] mt-1">
              Madrina: <span className="font-medium text-[var(--vtx-textPrimary)]">{selectedPlanForDispatch?.assignedCarHaulerMadrinaNumber}</span> •
              Autos: <span className="font-medium text-[var(--vtx-textPrimary)]">{selectedPlanForDispatch?.loadedVehicleCount}</span>
            </div>
          </div>

          <VortexInput
            label="Supervisor que Autoriza"
            required
            value={dispatchForm.supervisorName}
            onChange={(val) => setDispatchForm({ ...dispatchForm, supervisorName: val })}
          />

          <VortexTextarea
            label="Notas de Despacho e Inspección de Estiba"
            rows={3}
            required
            value={dispatchForm.dispatchNotes}
            onChange={(val) => setDispatchForm({ ...dispatchForm, dispatchNotes: val })}
          />

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowDispatchModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Generar Firma y Despachar
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showOrderModal}
        onClose={() => setShowOrderModal(false)}
        title="Registrar Orden de Pedido de Transporte"
      >
        <form onSubmit={handleCreateOrder} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Folio Pedido"
              required
              value={orderForm.orderFolio}
              onChange={(val) => setOrderForm({ ...orderForm, orderFolio: val })}
              placeholder="PED-2026-001"
            />
            <VortexInput
              label={t('Razón Social Cliente')}
              required
              value={orderForm.clientName}
              onChange={(val) => setOrderForm({ ...orderForm, clientName: val })}
              placeholder="General Motors de México"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <VortexInput
              label="Dirección de Recolección"
              required
              value={orderForm.pickupAddress}
              onChange={(val) => setOrderForm({ ...orderForm, pickupAddress: val })}
              placeholder="Planta Ramos Arizpe"
            />
            <VortexInput
              label="Dirección de Entrega"
              required
              value={orderForm.deliveryAddress}
              onChange={(val) => setOrderForm({ ...orderForm, deliveryAddress: val })}
              placeholder="Distribuidor Toluca"
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <VortexInput
              label="Cantidad Vehículos"
              type="number"
              min={1}
              required
              value={orderForm.requestedVehicleCount}
              onChange={(val) => setOrderForm({ ...orderForm, requestedVehicleCount: parseInt(val) || 1 })}
            />
            <VortexInput
              label="Tarifa Flete ($)"
              type="number"
              step="0.01"
              required
              value={orderForm.agreedFreightRate}
              onChange={(val) => setOrderForm({ ...orderForm, agreedFreightRate: parseFloat(val) || 0 })}
            />
            <VortexSelect
              label={t('Moneda')}
              value={orderForm.currencyCode}
              onChange={(val) => setOrderForm({ ...orderForm, currencyCode: val })}
              options={[
                { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                { value: 'USD', label: 'USD - Dólares Americanos' },
              ]}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowOrderModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Pedido
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAssignModal}
        onClose={() => setShowAssignModal(false)}
        title={t('Asignar Pedido a Plan de Carga')}
      >
        <form onSubmit={handleAssignOrder} className="space-y-4">
          <div className="bg-[var(--vtx-bgElevated)] p-3 rounded border border-[var(--vtx-borderDefault)]">
            <div className="text-xs text-[var(--vtx-textSecondary)]">Pedido Seleccionado:</div>
            <div className="font-bold text-sm text-[var(--vtx-textPrimary)]">
              {selectedOrderForAssign?.orderFolio} • {selectedOrderForAssign?.clientName}
            </div>
            <div className="text-xs text-[var(--vtx-textSecondary)] mt-1">
              Vehículos requeridos: <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedOrderForAssign?.requestedVehicleCount}</span>
            </div>
          </div>

          <VortexSelect
            label="Seleccionar Plan de Carga"
            value={targetPlanId}
            onChange={(val) => setTargetPlanId(parseInt(val) || 0)}
            options={loadPlans.filter(p => p.status !== 'Despachado' && p.status !== 'Completado').map((p) => ({
              value: p.id,
              label: `${p.planFolio} (${p.originTerminal} → ${p.destinationTerminal}) - Capacidad: ${p.loadedVehicleCount}/${p.maxVehicleCapacity}`,
            }))}
          />

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="ghost" size="sm" onClick={(e) => { e?.stopPropagation(); setShowAssignModal(false); }}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Confirmar Asignación')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
