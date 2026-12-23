import React from 'react';
import { YardManagementState } from './useYardManagementState';
import { YardManagementOperations } from './useYardManagementOperations';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';

interface YardManagementTerminalSlotModalsProps {
  state: YardManagementState;
  operations: YardManagementOperations;
}

export const YardManagementTerminalSlotModals: React.FC<YardManagementTerminalSlotModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    activeCompanyId,
    modalError,
    clearModalError,
    isTerminalModalOpen,
    setIsTerminalModalOpen,
    terminalForm,
    setTerminalForm,
    isSubmitting,
    isAssignSlotModalOpen,
    setIsAssignSlotModalOpen,
    selectedSlotForAssign,
    assignForm,
    setAssignForm,
    isEntryModalOpen,
    setIsEntryModalOpen,
    entryForm,
    setEntryForm,
  } = state;

  const { handleCreateTerminal, handleAssignSlot, handleRegisterEntry } = operations;

  return (
    <>
      <VortexModal
        isOpen={isTerminalModalOpen}
        onClose={() => setIsTerminalModalOpen(false)}
        title={t('Crear Nueva Terminal de Patio')}
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Código Terminal"
              value={terminalForm.terminalCode}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, terminalCode: val }))}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre del Patio"
              value={terminalForm.name}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, name: val }))}
              ruleType="REQUIRED"
            />
          </div>

          <VortexValidatedInput
            label="Dirección"
            value={terminalForm.address}
            onChange={(val) => setTerminalForm((prev) => ({ ...prev, address: val }))}
            ruleType="REQUIRED"
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Ciudad')}
              value={terminalForm.city}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, city: val }))}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Estado')}
              value={terminalForm.state}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, state: val }))}
              ruleType="REQUIRED"
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Cap. Tractos"
              value={String(terminalForm.totalTractorCapacity)}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, totalTractorCapacity: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Cap. Cajas"
              value={String(terminalForm.totalTrailerCapacity)}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, totalTrailerCapacity: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Bahías Reefer"
              value={String(terminalForm.totalReeferSlots)}
              onChange={(val) => setTerminalForm((prev) => ({ ...prev, totalReeferSlots: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsTerminalModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleCreateTerminal} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Guardando...' : 'Crear Terminal'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isAssignSlotModalOpen}
        onClose={() => setIsAssignSlotModalOpen(false)}
        title={`Asignar Cajón ${selectedSlotForAssign?.slotNumber || ''}`}
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <div className="space-y-4">
          <LookupPicker
            lookupKey="unidades-tracto"
            label="Número Económico"
            companyId={activeCompanyId}
            value={assignForm.economicNumber}
            placeholder={t('Seleccionar unidad...')}
            onSelect={(item: LookupItem | null) =>
              setAssignForm((prev) => ({ ...prev, economicNumber: item ? (item.code || item.description || item.id) : '' }))
            }
          />

          <VortexValidatedInput
            label="VIN (Opcional)"
            value={assignForm.vin || ''}
            onChange={(val) => setAssignForm((prev) => ({ ...prev, vin: val }))}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsAssignSlotModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleAssignSlot} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Asignando...' : 'Confirmar Asignación'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isEntryModalOpen}
        onClose={() => setIsEntryModalOpen(false)}
        title="Registrar Ingreso de Unidad a Patio"
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <LookupPicker
              lookupKey="unidades-tracto"
              label={t('Económico')}
              companyId={activeCompanyId}
              value={entryForm.economicNumber}
              placeholder={t('Seleccionar unidad...')}
              onSelect={(item: LookupItem | null) =>
                setEntryForm((prev) => ({
                  ...prev,
                  economicNumber: item ? (item.code || item.description || item.id) : '',
                  licensePlates: item?.additionalData?.Placas ? String(item.additionalData.Placas) : prev.licensePlates,
                }))
              }
            />
            <VortexValidatedInput
              label={t('Placas')}
              value={entryForm.licensePlates}
              onChange={(val) => setEntryForm((prev) => ({ ...prev, licensePlates: val }))}
              ruleType="REQUIRED"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <LookupPicker
              lookupKey="operadores"
              label={t('Operador')}
              companyId={activeCompanyId}
              value={entryForm.operatorName}
              placeholder={t('Seleccionar operador...')}
              onSelect={(item: LookupItem | null) =>
                setEntryForm((prev) => ({ ...prev, operatorName: item ? (item.description || item.code || item.id) : '' }))
              }
            />
            <VortexValidatedInput
              label="Sello Entrada Seguridad"
              value={entryForm.securitySealNumberIn}
              onChange={(val) => setEntryForm((prev) => ({ ...prev, securitySealNumberIn: val }))}
              ruleType="REQUIRED"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Diesel Entrada %"
              value={String(entryForm.fuelLevelPercentageIn)}
              onChange={(val) => setEntryForm((prev) => ({ ...prev, fuelLevelPercentageIn: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Odómetro Entrada"
              value={String(entryForm.odometerReadingIn)}
              onChange={(val) => setEntryForm((prev) => ({ ...prev, odometerReadingIn: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsEntryModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleRegisterEntry} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Registrando...' : 'Registrar Ingreso'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
