import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateOrUpdateTelecomMobileDevicePayload,
  CreateOrUpdateTelecomSimCardPayload,
  CreateOrUpdateTelecomDataPlanPayload,
  CreateOrUpdateTelecomAccountPayload,
} from './types';

interface TelecomDeviceAndSimModalsProps {
  showDeviceModal: boolean;
  setShowDeviceModal: (show: boolean) => void;
  deviceForm: CreateOrUpdateTelecomMobileDevicePayload;
  setDeviceForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomMobileDevicePayload>>;
  handleSaveDevice: (e: React.FormEvent) => Promise<void>;

  showSimModal: boolean;
  setShowSimModal: (show: boolean) => void;
  simForm: CreateOrUpdateTelecomSimCardPayload;
  setSimForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomSimCardPayload>>;
  handleSaveSim: (e: React.FormEvent) => Promise<void>;

  showPlanModal: boolean;
  setShowPlanModal: (show: boolean) => void;
  planForm: CreateOrUpdateTelecomDataPlanPayload;
  setPlanForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomDataPlanPayload>>;
  handleSavePlan: (e: React.FormEvent) => Promise<void>;

  showAccountModal: boolean;
  setShowAccountModal: (show: boolean) => void;
  accountForm: CreateOrUpdateTelecomAccountPayload;
  setAccountForm: React.Dispatch<React.SetStateAction<CreateOrUpdateTelecomAccountPayload>>;
  handleSaveAccount: (e: React.FormEvent) => Promise<void>;
}

export const TelecomDeviceAndSimModals: React.FC<TelecomDeviceAndSimModalsProps> = ({
  showDeviceModal,
  setShowDeviceModal,
  deviceForm,
  setDeviceForm,
  handleSaveDevice,
  showSimModal,
  setShowSimModal,
  simForm,
  setSimForm,
  handleSaveSim,
  showPlanModal,
  setShowPlanModal,
  planForm,
  setPlanForm,
  handleSavePlan,
  showAccountModal,
  setShowAccountModal,
  accountForm,
  setAccountForm,
  handleSaveAccount,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showDeviceModal}
        onClose={() => setShowDeviceModal(false)}
        title="Registro de Equipo Celular / Terminal Móvil"
      >
        <form onSubmit={handleSaveDevice} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="IMEI"
              required
              maxLength={18}
              value={deviceForm.imei}
              onChange={(val) => setDeviceForm({ ...deviceForm, imei: val })}
              placeholder={t('15 dígitos numéricos')}
            />
            <VortexInput
              label={t('Número de Serie')}
              value={deviceForm.serialNumber}
              onChange={(val) => setDeviceForm({ ...deviceForm, serialNumber: val })}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label={t('Marca')}
              required
              value={deviceForm.brand}
              onChange={(val) => setDeviceForm({ ...deviceForm, brand: val })}
            />
            <VortexInput
              label={t('Modelo')}
              required
              value={deviceForm.model}
              onChange={(val) => setDeviceForm({ ...deviceForm, model: val })}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="Costo de Compra (MXN)"
              type="number"
              step="0.01"
              value={String(deviceForm.purchaseCost)}
              onChange={(val) => setDeviceForm({ ...deviceForm, purchaseCost: parseFloat(val) || 0 })}
            />
            <VortexInput
              label={t('Proveedor')}
              value={deviceForm.vendorName}
              onChange={(val) => setDeviceForm({ ...deviceForm, vendorName: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowDeviceModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Equipo</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showSimModal}
        onClose={() => setShowSimModal(false)}
        title="Registro de Tarjeta SIM / Línea Móvil"
      >
        <form onSubmit={handleSaveSim} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="Número Telefónico (10 dígitos)"
              required
              maxLength={15}
              value={simForm.phoneNumber}
              onChange={(val) => setSimForm({ ...simForm, phoneNumber: val })}
              placeholder="55XXXXXXXX"
            />
            <VortexInput
              label="ICCID Número de Serie SIM"
              required
              value={simForm.iccidSimNumber}
              onChange={(val) => setSimForm({ ...simForm, iccidSimNumber: val })}
              placeholder="8952..."
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
            <VortexInput
              label={t('Operador')}
              value={simForm.carrierProvider}
              onChange={(val) => setSimForm({ ...simForm, carrierProvider: val })}
            />
            <VortexInput
              label="Extensión VPN"
              value={simForm.shortVpnExtension}
              onChange={(val) => setSimForm({ ...simForm, shortVpnExtension: val })}
            />
            <VortexInput
              label="Día de Corte (1-31)"
              type="number"
              value={String(simForm.billingCutDay)}
              onChange={(val) => setSimForm({ ...simForm, billingCutDay: parseInt(val) || 0 })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowSimModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Tarjeta SIM</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showPlanModal}
        onClose={() => setShowPlanModal(false)}
        title="Registro de Plan Tarifario de Datos"
      >
        <form onSubmit={handleSavePlan} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label="Nombre del Plan"
              required
              value={planForm.planName}
              onChange={(val) => setPlanForm({ ...planForm, planName: val })}
            />
            <VortexInput
              label="Renta Mensual (MXN)"
              type="number"
              step="0.01"
              required
              value={String(planForm.monthlyRentPrice)}
              onChange={(val) => setPlanForm({ ...planForm, monthlyRentPrice: parseFloat(val) || 0 })}
            />
          </div>
          <VortexInput
            label="Datos Incluidos (GB)"
            type="number"
            step="0.1"
            required
            value={String(planForm.includedDataGigabytes)}
            onChange={(val) => setPlanForm({ ...planForm, includedDataGigabytes: parseFloat(val) || 0 })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowPlanModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">Guardar Plan</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAccountModal}
        onClose={() => setShowAccountModal(false)}
        title="Registro de Cuenta Telefónica Corporativa"
      >
        <form onSubmit={handleSaveAccount} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <VortexInput
              label={t('Número de Cuenta')}
              required
              value={accountForm.accountNumber}
              onChange={(val) => setAccountForm({ ...accountForm, accountNumber: val })}
            />
            <VortexInput
              label="Proveedor / Carrier"
              required
              value={accountForm.carrierName}
              onChange={(val) => setAccountForm({ ...accountForm, carrierName: val })}
            />
          </div>
          <VortexInput
            label="Descripción / Centro Operativo"
            value={accountForm.description}
            onChange={(val) => setAccountForm({ ...accountForm, description: val })}
          />
          <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setShowAccountModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit">{t('Guardar Cuenta')}</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
