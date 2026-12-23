import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';
import type { useTireLifecycleAndRetreadOperations } from './useTireLifecycleAndRetreadOperations';

interface TireLifecycleRetreadModalsProps {
  state: ReturnType<typeof useTireLifecycleAndRetreadState>;
  operations: ReturnType<typeof useTireLifecycleAndRetreadOperations>;
}

export const TireLifecycleRetreadModals: React.FC<TireLifecycleRetreadModalsProps> = ({
  state,
  operations
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  const {
    showRetreadModal,
    setShowRetreadModal,
    retreadForm,
    setRetreadForm,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    receiveRetreadForm,
    setReceiveRetreadForm,
    savingAction
  } = state;

  const {
    handleCreateRetread,
    handleReceiveRetread
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={showRetreadModal}
        onClose={() => setShowRetreadModal(false)}
        title={t('Enviar Casco a Planta de Renovado')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleCreateRetread} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Neumático a Renovar</label>
            <LookupPicker
              lookupKey="pick-llantas-maestro"
              value={retreadForm.tireId ? String(retreadForm.tireId) : ''}
              onSelect={(item) => {
                if (item) setRetreadForm({ ...retreadForm, tireId: Number(item.id) });
              }}
              placeholder={t('Buscar llanta apta para renovado...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Calidad del Casco</label>
              <VortexSelect
                value={retreadForm.cascoQualityRating}
                onChange={(val) => setRetreadForm({ ...retreadForm, cascoQualityRating: val })}
              >
                <option value="EXCELENTE">EXCELENTE (Apto)</option>
                <option value="BUENO">BUENO (Apto)</option>
                <option value="REGULAR">REGULAR</option>
              </VortexSelect>
            </div>

            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Proveedor de Renovado</label>
              <LookupPicker
                lookupKey="pick-proveedor-llantas"
                value={retreadForm.retreadProviderId ? String(retreadForm.retreadProviderId) : ''}
                onSelect={(item) => {
                  if (item) setRetreadForm({ ...retreadForm, retreadProviderId: Number(item.id), retreadProviderName: item.description });
                }}
                placeholder="Seleccionar planta..."
              />
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Diseño de Banda a Aplicar"
              value={retreadForm.retreadTreadPattern}
              onChange={(val) => setRetreadForm({ ...retreadForm, retreadTreadPattern: val })}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Costo Estimado ($)')}
              value={String(retreadForm.estimatedCost)}
              onChange={(val) => setRetreadForm({ ...retreadForm, estimatedCost: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowRetreadModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Generando...' : 'Generar Orden de Renovado'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showReceiveRetreadModal}
        onClose={() => setShowReceiveRetreadModal(false)}
        title="Recibir Neumático Renovado"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleReceiveRetread} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>Orden de Renovado Enviada</label>
            <LookupPicker
              lookupKey="pick-renovado-llantas"
              value={receiveRetreadForm.orderId ? String(receiveRetreadForm.orderId) : ''}
              onSelect={(item) => {
                if (item) setReceiveRetreadForm({ ...receiveRetreadForm, orderId: Number(item.id) });
              }}
              placeholder={t('Buscar orden de renovado...')}
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Costo Real Facturado ($)"
              value={String(receiveRetreadForm.actualCost)}
              onChange={(val) => setReceiveRetreadForm({ ...receiveRetreadForm, actualCost: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Profundidad de Banda Aplicada (mm)"
              value={String(receiveRetreadForm.appliedDepthMm)}
              onChange={(val) => setReceiveRetreadForm({ ...receiveRetreadForm, appliedDepthMm: parseFloat(val) || 0 })}
              ruleType="DECIMAL"
            />
          </div>

          <VortexValidatedInput
            label="Notas de Recepción"
            value={receiveRetreadForm.notes || ''}
            onChange={(val) => setReceiveRetreadForm({ ...receiveRetreadForm, notes: val })}
            placeholder="Observaciones de calidad..."
          />

          <div className="flex justify-end gap-2 pt-4 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton variant="secondary" onClick={() => setShowReceiveRetreadModal(false)} type="button">
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" type="submit" loading={savingAction} disabled={savingAction}>
              {savingAction ? 'Recibiendo...' : 'Confirmar Recepción'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
