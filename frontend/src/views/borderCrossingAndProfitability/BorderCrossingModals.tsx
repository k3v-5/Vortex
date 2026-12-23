import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import {
  BorderCrossingTransferItem,
  CreateBorderCrossingPayload,
  CalculateTripProfitabilityPayload,
} from './types';

interface BorderCrossingModalsProps {
  showTransferModal: boolean;
  setShowTransferModal: (show: boolean) => void;
  showDryRunModal: boolean;
  setShowDryRunModal: (show: boolean) => void;
  selectedTransferForDryRun: BorderCrossingTransferItem | null;
  setSelectedTransferForDryRun: (tr: BorderCrossingTransferItem | null) => void;
  dryRunReason: string;
  setDryRunReason: (reason: string) => void;
  showProfitabilityModal: boolean;
  setShowProfitabilityModal: (show: boolean) => void;
  newTransfer: CreateBorderCrossingPayload;
  setNewTransfer: React.Dispatch<React.SetStateAction<CreateBorderCrossingPayload>>;
  newProfitability: CalculateTripProfitabilityPayload;
  setNewProfitability: React.Dispatch<React.SetStateAction<CalculateTripProfitabilityPayload>>;
  handleCreateTransfer: (e: React.FormEvent) => Promise<void>;
  handleConfirmDryRun: () => Promise<void>;
  handleRecordProfitability: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const BorderCrossingModals: React.FC<BorderCrossingModalsProps> = ({
  showTransferModal,
  setShowTransferModal,
  showDryRunModal,
  setShowDryRunModal,
  selectedTransferForDryRun,
  setSelectedTransferForDryRun,
  dryRunReason,
  setDryRunReason,
  showProfitabilityModal,
  setShowProfitabilityModal,
  newTransfer,
  setNewTransfer,
  newProfitability,
  setNewProfitability,
  handleCreateTransfer,
  handleConfirmDryRun,
  handleRecordProfitability,
  loading,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {showTransferModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTransferModal(false)}
          title="Programar Cruce Fronterizo (Transfer / Drayage)"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateTransfer} className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexInput
                label="Folio Orden / Pedido"
                required
                value={newTransfer.orderFolio}
                onChange={val => setNewTransfer(prev => ({ ...prev, orderFolio: val }))}
              />
              <VortexSelect
                label={t('Tipo de Movimiento')}
                value={newTransfer.movementType}
                onChange={val => setNewTransfer(prev => ({ ...prev, movementType: val }))}
                options={[
                  { value: 'EXPORTACION', label: 'Exportación (MX → USA)' },
                  { value: 'IMPORTACION', label: 'Importación (USA → MX)' },
                  { value: 'MOVIMIENTO_PATIO', label: 'Movimiento Patio Binacional' },
                  { value: 'RETORNO_VACIO', label: 'Retorno de Contenedor Vacío' },
                ]}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexInput
                label="Origen (Patio / Terminal)"
                required
                value={newTransfer.originLocation}
                onChange={val => setNewTransfer(prev => ({ ...prev, originLocation: val }))}
              />
              <VortexInput
                label="Destino (Bodega / Forwarder)"
                required
                value={newTransfer.destinationLocation}
                onChange={val => setNewTransfer(prev => ({ ...prev, destinationLocation: val }))}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexSelect
                label={t('Puente Internacional')}
                value={newTransfer.borderPortName}
                onChange={val => setNewTransfer(prev => ({ ...prev, borderPortName: val }))}
                options={[
                  { value: 'Puente del Comercio Mundial (World Trade Bridge)', label: 'Puente del Comercio Mundial (World Trade Bridge Laredo)' },
                  { value: 'Puente Internacional Colombia - Solidaridad', label: 'Puente Internacional Colombia - Solidaridad NL' },
                  { value: 'Puente Zaragoza - Ysleta (Cd. Juárez / El Paso)', label: 'Puente Zaragoza - Ysleta (Cd. Juárez / El Paso)' },
                  { value: 'Puente Internacional Otay (Tijuana / San Diego)', label: 'Puente Internacional Otay (Tijuana / San Diego)' },
                  { value: 'Puente Internacional Pharr - Reynosa', label: 'Puente Internacional Pharr - Reynosa' },
                ]}
              />
              <VortexInput
                label="Pedimento / CBP Entry #"
                required
                value={newTransfer.entryNumberOrPedimento}
                onChange={val => setNewTransfer(prev => ({ ...prev, entryNumberOrPedimento: val }))}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexInput
                label="Tracto Económico"
                required
                value={newTransfer.tractorEconomicNumber}
                onChange={val => setNewTransfer(prev => ({ ...prev, tractorEconomicNumber: val }))}
              />
              <VortexInput
                label="Remolque Económico"
                required
                value={newTransfer.trailerEconomicNumber}
                onChange={val => setNewTransfer(prev => ({ ...prev, trailerEconomicNumber: val }))}
              />
              <VortexInput
                label="Operador Transfer"
                required
                value={newTransfer.operatorName}
                onChange={val => setNewTransfer(prev => ({ ...prev, operatorName: val }))}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              <VortexInput
                type="number"
                step="0.01"
                label="Costo Cruce"
                required
                value={newTransfer.crossingCost}
                onChange={val => setNewTransfer(prev => ({ ...prev, crossingCost: Number(val) }))}
              />
              <VortexSelect
                label={t('Moneda')}
                value={newTransfer.currency}
                onChange={val => setNewTransfer(prev => ({ ...prev, currency: val }))}
                options={[
                  { value: 'USD', label: 'USD - Dólares Americanos' },
                  { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                ]}
              />
              <VortexInput
                type="number"
                step="0.01"
                label={t('Tipo de Cambio')}
                value={newTransfer.exchangeRate ?? 0}
                onChange={val => setNewTransfer(prev => ({ ...prev, exchangeRate: Number(val) }))}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton
                variant="secondary"
                onClick={() => setShowTransferModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Programar Despacho
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDryRunModal && selectedTransferForDryRun && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDryRunModal(false)}
          title={t('Declarar Movimiento en Falso (Dry Run)')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4 text-xs">
            <p className="leading-relaxed" style={{ color: tokens.textSecondary }}>
              Está a punto de cancelar el cruce transfer para el folio <strong>{selectedTransferForDryRun.folio}</strong>. Conforme al convenio comercial y términos de transporte internacional, se registrará el cargo compensatorio correspondiente.
            </p>

            <VortexTextarea
              label="Motivo del Falso Flete:"
              required
              rows={3}
              value={dryRunReason}
              onChange={val => setDryRunReason(val)}
              placeholder={t('Ej. Mercancía rechazada por agente aduanal por discrepancia de pedimento...')}
            />

            <div className="flex justify-end gap-2 pt-2 border-t" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton
                variant="secondary"
                size="xs"
                onClick={() => {
                  setShowDryRunModal(false);
                  setSelectedTransferForDryRun(null);
                  setDryRunReason('');
                }}
              >
                
                {t('Volver')}
              </VortexButton>
              <VortexButton
                variant="danger"
                size="xs"
                onClick={handleConfirmDryRun}
                loading={loading} disabled={loading || !dryRunReason.trim()}
              >
                Confirmar Dry Run y Aplicar Cargo
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showProfitabilityModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowProfitabilityModal(false)}
          title={t('Auditoría y Registro de Rentabilidad BI')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleRecordProfitability} className="space-y-4 text-xs">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexInput
                label="Folio de Orden"
                required
                value={newProfitability.orderFolio}
                onChange={val => setNewProfitability(prev => ({ ...prev, orderFolio: val }))}
              />
              <VortexInput
                label="Cliente Corporativo"
                required
                value={newProfitability.customerName}
                onChange={val => setNewProfitability(prev => ({ ...prev, customerName: val }))}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              <VortexInput
                label="Ruta del Viaje"
                required
                value={newProfitability.routeName}
                onChange={val => setNewProfitability(prev => ({ ...prev, routeName: val }))}
              />
              <VortexInput
                type="number"
                label="Distancia Total (Km)"
                required
                value={newProfitability.totalDistanceKm}
                onChange={val => setNewProfitability(prev => ({ ...prev, totalDistanceKm: Number(val) }))}
              />
            </div>

            <div className="border-t pt-2" style={{ borderColor: tokens.borderDefault }}>
              <span className="font-bold block mb-2" style={{ color: tokens.textPrimary }}>
                Ingresos Facturados (MXN):
              </span>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                <VortexInput
                  type="number"
                  label="Ingreso Flete"
                  required
                  value={newProfitability.freightRevenueMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, freightRevenueMxn: Number(val) }))}
                />
                <VortexInput
                  type="number"
                  label="Accesorios / Maniobras"
                  required
                  value={newProfitability.accessorialRevenueMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, accessorialRevenueMxn: Number(val) }))}
                />
              </div>
            </div>

            <div className="border-t pt-2" style={{ borderColor: tokens.borderDefault }}>
              <span className="font-bold block mb-2" style={{ color: tokens.textPrimary }}>
                Costos Directos Incurridos (MXN):
              </span>
              <div className="grid grid-cols-2 md:grid-cols-3 gap-2">
                <VortexInput
                  type="number"
                  label="Combustible (Diesel)"
                  value={newProfitability.fuelCostMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, fuelCostMxn: Number(val) }))}
                />
                <VortexInput
                  type="number"
                  label="Casetas de Peaje"
                  value={newProfitability.tollsCostMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, tollsCostMxn: Number(val) }))}
                />
                <VortexInput
                  type="number"
                  label="Sueldos Operador"
                  value={newProfitability.operatorWagesMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, operatorWagesMxn: Number(val) }))}
                />
                <VortexInput
                  type="number"
                  label="Cruce Transfer"
                  value={newProfitability.borderTransferCostMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, borderTransferCostMxn: Number(val) }))}
                />
                <VortexInput
                  type="number"
                  label="Otros Directos"
                  value={newProfitability.otherDirectCostsMxn}
                  onChange={val => setNewProfitability(prev => ({ ...prev, otherDirectCostsMxn: Number(val) }))}
                />
              </div>
            </div>

            <div className="pt-3 border-t flex justify-end gap-2" style={{ borderColor: tokens.borderDefault }}>
              <VortexButton
                variant="secondary"
                onClick={() => setShowProfitabilityModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                loading={loading} disabled={loading}
              >
                Guardar y Auditar Rentabilidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
