import React from 'react';
import { ShieldCheck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { useYardBayState } from './useYardBayState';
import type { useYardBayOperations } from './useYardBayOperations';

interface YardBayGateConfigModalsProps {
  state: ReturnType<typeof useYardBayState>;
  operations: ReturnType<typeof useYardBayOperations>;
}

export const YardBayGateConfigModals: React.FC<YardBayGateConfigModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    showCreateGateModal, setShowCreateGateModal,
    gateForm, setGateForm, gateTypeOptions, visitReasonOptions,
    showCreateTerminalModal, setShowCreateTerminalModal,
    terminalForm, setTerminalForm, yardTypeOptions,
    showCreateRateModal, setShowCreateRateModal,
    rateForm, setRateForm,
  } = state;

  const {
    handleCreateGateAccess,
    handleCreateTerminal,
    handleCreateRate,
  } = operations;

  return (
    <>
      {showCreateGateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateGateModal(false)}
          title={t('Control de Caseta & Registro Físico')}
          subtitle={t('Inspección de entrada/salida y validación Seguridad 17 puntos.')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateGateAccess} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Tipo de Movimiento')}</label>
                <VortexSelect
                  value={gateForm.accessType}
                  onChange={(val) => setGateForm({ ...gateForm, accessType: val })}
                  options={gateTypeOptions.filter((o) => o.value !== '')}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Motivo de Visita</label>
                <VortexSelect
                  value={gateForm.visitReason}
                  onChange={(val) => setGateForm({ ...gateForm, visitReason: val })}
                  options={visitReasonOptions}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Económico Tracto</label>
                <VortexInput
                  required
                  placeholder="Ej. T-101"
                  value={gateForm.unitEconomicNumber}
                  onChange={(val) => setGateForm({ ...gateForm, unitEconomicNumber: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Remolque 1</label>
                <VortexInput
                  placeholder="Ej. R-201"
                  value={gateForm.trailer1EconomicNumber || ''}
                  onChange={(val) => setGateForm({ ...gateForm, trailer1EconomicNumber: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Remolque 2 / Dolly</label>
                <VortexInput
                  placeholder="Ej. R-202"
                  value={gateForm.trailer2EconomicNumber || ''}
                  onChange={(val) => setGateForm({ ...gateForm, trailer2EconomicNumber: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre Completo del Operador</label>
                <VortexInput
                  required
                  placeholder="Ej. Juan Pérez"
                  value={gateForm.driverFullName}
                  onChange={(val) => setGateForm({ ...gateForm, driverFullName: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Licencia Federal</label>
                <VortexInput
                  placeholder="Ej. FED-99881"
                  value={gateForm.driverLicenseNumber || ''}
                  onChange={(val) => setGateForm({ ...gateForm, driverLicenseNumber: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Odómetro (km)')}</label>
                <VortexInput
                  type="number"
                  value={String(gateForm.odometerKm)}
                  onChange={(val) => setGateForm({ ...gateForm, odometerKm: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nivel Combustible (%)</label>
                <VortexInput
                  type="number"
                  value={String(gateForm.fuelLevelPercentage)}
                  onChange={(val) => setGateForm({ ...gateForm, fuelLevelPercentage: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Sello de Seguridad</label>
                <VortexInput
                  placeholder="Ej. SEAL-MX-9988"
                  value={gateForm.securitySealNumber || ''}
                  onChange={(val) => setGateForm({ ...gateForm, securitySealNumber: val })}
                />
              </div>
            </div>

            <div className="p-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] space-y-2">
              <div className="flex items-center justify-between">
                <span className="text-xs font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider flex items-center gap-1.5">
                  <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  Inspección de Seguridad 17 Puntos Seguridad
                </span>
                <VortexCheckbox
                  checked={gateForm.inspection17PointsPassed}
                  onChange={(checked) => setGateForm({ ...gateForm, inspection17PointsPassed: checked })}
                />
              </div>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Verificación de parachoques, motor, llantas, piso, paredes, techo, puertas y mecanismos de cierre.
              </p>
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateGateModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Acceso
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateTerminalModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTerminalModal(false)}
          title="Registrar Patio Logístico"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateTerminal} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código de Patio</label>
                <VortexInput
                  required
                  placeholder="Ej. PAT-APO-01"
                  value={terminalForm.yardCode}
                  onChange={(val) => setTerminalForm({ ...terminalForm, yardCode: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tipo de Patio</label>
                <VortexSelect
                  value={terminalForm.yardType}
                  onChange={(val) => setTerminalForm({ ...terminalForm, yardType: val })}
                  options={yardTypeOptions}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre del Patio</label>
              <VortexInput
                required
                placeholder={t('Ej. Patio Apodaca Crossdock')}
                value={terminalForm.yardName}
                onChange={(val) => setTerminalForm({ ...terminalForm, yardName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Dirección</label>
                <VortexInput
                  required
                  placeholder={t('Carretera Miguel Alemán Km 14')}
                  value={terminalForm.address}
                  onChange={(val) => setTerminalForm({ ...terminalForm, address: val })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Ciudad')}</label>
                <VortexInput
                  required
                  placeholder="Apodaca"
                  value={terminalForm.city}
                  onChange={(val) => setTerminalForm({ ...terminalForm, city: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Capacidad Cajones')}</label>
                <VortexInput
                  type="number"
                  value={String(terminalForm.totalSlotsCapacity)}
                  onChange={(val) => setTerminalForm({ ...terminalForm, totalSlotsCapacity: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Capacidad Rampas Andén</label>
                <VortexInput
                  type="number"
                  value={String(terminalForm.totalRampBaysCapacity)}
                  onChange={(val) => setTerminalForm({ ...terminalForm, totalRampBaysCapacity: Number(val) })}
                />
              </div>
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateTerminalModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Patio
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateRateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateRateModal(false)}
          title="Nueva Tarifa de Maniobra"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateRate} className="space-y-3">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código de Tarifa</label>
              <VortexInput
                required
                placeholder="Ej. MAN-POS-RAMPA"
                value={rateForm.rateCode}
                onChange={(val) => setRateForm({ ...rateForm, rateCode: val })}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Descripción del Servicio</label>
              <VortexInput
                required
                placeholder="Posicionamiento en Rampa de Carga"
                value={rateForm.serviceDescription}
                onChange={(val) => setRateForm({ ...rateForm, serviceDescription: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Importe Base</label>
                <VortexInput
                  type="number"
                  value={String(rateForm.baseAmount)}
                  onChange={(val) => setRateForm({ ...rateForm, baseAmount: Number(val) })}
                />
              </div>

              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">IVA (%)</label>
                <VortexInput
                  type="number"
                  value={String(rateForm.taxVatPercentage)}
                  onChange={(val) => setRateForm({ ...rateForm, taxVatPercentage: Number(val) })}
                />
              </div>
            </div>

            <div className="pt-1">
              <VortexCheckbox
                label="Facturable al cliente (cobro por maniobra)"
                checked={rateForm.isCustomerBillable}
                onChange={(checked) => setRateForm({ ...rateForm, isCustomerBillable: checked })}
              />
            </div>

            <div className="pt-3 border-t flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateRateModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Tarifa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
