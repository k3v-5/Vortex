import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { CreateCashFlowForecastItemPayload } from '../../types/modular-engine';

interface BankReconciliationForecastModalProps {
  tokens: any;
  loading: boolean;
  showCreateForecastModal: boolean;
  setShowCreateForecastModal: (s: boolean) => void;
  newForecast: CreateCashFlowForecastItemPayload;
  setNewForecast: React.Dispatch<React.SetStateAction<CreateCashFlowForecastItemPayload>>;
  handleCreateForecast: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
}

export const BankReconciliationForecastModal: React.FC<BankReconciliationForecastModalProps> = ({
  tokens,
  loading,
  showCreateForecastModal,
  setShowCreateForecastModal,
  newForecast,
  setNewForecast,
  handleCreateForecast,
}) => {
  const { t } = useVortexI18n();
  if (!showCreateForecastModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowCreateForecastModal(false)}
      title={t('Agregar Partida Proyectada al Flujo de Caja Continuo')}
      subtitle={t('Modelo de liquidez de tesorería continua a 30 días')}
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowCreateForecastModal(false)}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={handleCreateForecast}
            loading={loading} disabled={loading}
          >
            
            {t('Guardar Partida')}
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={handleCreateForecast} className="space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              Tipo de Flujo
            </label>
            <VortexSelect
              tokens={tokens}
              value={newForecast.flowType}
              onChange={(val) => setNewForecast({ ...newForecast, flowType: val })}
            >
              <option value="INGRESO">INGRESO (Cobranza / Depósito)</option>
              <option value="EGRESO">EGRESO (Pago / Dispersión)</option>
            </VortexSelect>
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              Monto Proyectado (MXN)
            </label>
            <VortexInput
              tokens={tokens}
              type="number"
              step="0.01"
              value={newForecast.projectedAmountMxn}
              onChange={(val) => setNewForecast({ ...newForecast, projectedAmountMxn: parseFloat(val) || 0 })}
              required
              className="font-mono font-bold"
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              Categoría de Tesorería
            </label>
            <VortexSelect
              tokens={tokens}
              value={newForecast.category}
              onChange={(val) => setNewForecast({ ...newForecast, category: val })}
            >
              <option value="COBRANZA_CLIENTES_FLETES">Cobranza de Fletes Clientes</option>
              <option value="PAGO_COMBUSTIBLE_DIESEL">Suministro de Combustible Diesel</option>
              <option value="PAGO_PROVEEDORES_REFACCIONES">Pago a Proveedores de Refacciones</option>
              <option value="PAGO_NOMINA_OPERADORES">Nómina de Operadores y Personal</option>
              <option value="PAGO_PEAJES_CASETAS">Peajes y Casetas IAVE</option>
              <option value="IMPUESTOS_SAT">Liquidación de Impuestos SAT</option>
              <option value="OTROS_INGRESOS">Otros Ingresos Operativos</option>
            </VortexSelect>
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              Nivel de Certeza
            </label>
            <VortexSelect
              tokens={tokens}
              value={newForecast.certaintyLevel}
              onChange={(val) => setNewForecast({ ...newForecast, certaintyLevel: val })}
            >
              <option value="ALTO">ALTO (Factura Certificada / Contrato)</option>
              <option value="MEDIO">MEDIO (Tendencia Histórica Recurrente)</option>
              <option value="ESTIMADO">ESTIMADO (Modelo Presupuestal)</option>
            </VortexSelect>
          </div>
        </div>

        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            Fecha Proyectada
          </label>
          <VortexInput
            tokens={tokens}
            type="date"
            value={newForecast.forecastDateUtc}
            onChange={(val) => setNewForecast({ ...newForecast, forecastDateUtc: val })}
            required
          />
        </div>

        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            Descripción del Concepto
          </label>
          <VortexInput
            tokens={tokens}
            type="text"
            value={newForecast.concept}
            onChange={(val) => setNewForecast({ ...newForecast, concept: val })}
            placeholder="ej. Cobranza programada de factura de flete corporativo"
            required
          />
        </div>
      </form>
    </VortexModal>
  );
};
