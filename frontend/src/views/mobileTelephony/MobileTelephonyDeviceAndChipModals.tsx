import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateMobileTelephonyDeviceDto,
  CreateMobileTelephonySimChipDto,
} from '../../types/modular-engine';

interface MobileTelephonyDeviceAndChipModalsProps {
  showCreateDeviceModal: boolean;
  setShowCreateDeviceModal: (show: boolean) => void;
  deviceForm: CreateMobileTelephonyDeviceDto;
  setDeviceForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonyDeviceDto>>;
  handleCreateDevice: (e: React.FormEvent) => Promise<void>;

  showCreateChipModal: boolean;
  setShowCreateChipModal: (show: boolean) => void;
  chipForm: CreateMobileTelephonySimChipDto;
  setChipForm: React.Dispatch<React.SetStateAction<CreateMobileTelephonySimChipDto>>;
  handleCreateChip: (e: React.FormEvent) => Promise<void>;
}

export const MobileTelephonyDeviceAndChipModals: React.FC<MobileTelephonyDeviceAndChipModalsProps> = ({
  showCreateDeviceModal,
  setShowCreateDeviceModal,
  deviceForm,
  setDeviceForm,
  handleCreateDevice,
  showCreateChipModal,
  setShowCreateChipModal,
  chipForm,
  setChipForm,
  handleCreateChip,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateDeviceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateDeviceModal(false)}
          title={<>Registrar Dispositivo Móvil</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateDevice} className="p-6 space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <VortexInput
                label="IMEI (15 dígitos)"
                required
                maxLength={15}
                value={deviceForm.imei}
                onChange={(val) => setDeviceForm({ ...deviceForm, imei: val.replace(/\D/g, '') })}
                placeholder={t('Ej. 864501051234567')}
              />
              <VortexInput
                label={t('Número de Serie')}
                required
                value={deviceForm.serialNumber}
                onChange={(val) => setDeviceForm({ ...deviceForm, serialNumber: val })}
                placeholder="Ej. R58M1234567"
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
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
              <VortexSelect
                label="Tipo de Dispositivo"
                value={deviceForm.deviceType}
                onChange={(val) => setDeviceForm({ ...deviceForm, deviceType: val })}
                options={[
                  { value: 'SMARTPHONE', label: 'Smartphone' },
                  { value: 'TABLET', label: 'Tablet' },
                  { value: 'RUGGED_TERMINAL', label: 'Terminal Rugerizada / Handheld' },
                  { value: 'GPS_DONGLE', label: 'Dongle GPS' },
                ]}
              />
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <VortexInput
                label="Almacenamiento Interno"
                value={deviceForm.internalStorage}
                onChange={(val) => setDeviceForm({ ...deviceForm, internalStorage: val })}
                placeholder={t('Ej. 128GB')}
              />
              <VortexInput
                label="Salud Batería (%)"
                type="number"
                min={1}
                max={100}
                required
                value={deviceForm.batteryHealthPercentage}
                onChange={(val) => setDeviceForm({ ...deviceForm, batteryHealthPercentage: Number(val) })}
              />
              <VortexInput
                label="Valor Comercial (MXN)"
                type="number"
                step="0.01"
                min={0}
                required
                value={deviceForm.commercialValue}
                onChange={(val) => setDeviceForm({ ...deviceForm, commercialValue: Number(val) })}
              />
            </div>

            <div className="p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-lg space-y-3">
              <div className="flex items-center gap-4">
                <VortexCheckbox
                  label="Enrolado en MDM (Control Corporativo)"
                  checked={deviceForm.mdmEnrolled}
                  onChange={(checked) => setDeviceForm({ ...deviceForm, mdmEnrolled: checked })}
                />
                <VortexCheckbox
                  label="Cuenta con Ranura MicroSD"
                  checked={deviceForm.hasSdSlot}
                  onChange={(checked) => setDeviceForm({ ...deviceForm, hasSdSlot: checked })}
                />
              </div>
              <VortexInput
                label="Sistema Operativo"
                value={deviceForm.operatingSystem || ''}
                onChange={(val) => setDeviceForm({ ...deviceForm, operatingSystem: val })}
                placeholder={t('Ej. Android 14 Rugged Enterprise')}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreateDeviceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Dispositivo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateChipModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateChipModal(false)}
          title={<>Registrar Tarjeta SIM / Chip</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateChip} className="p-6 space-y-4">
            <VortexInput
              label="Número Celular (10 dígitos)"
              required
              maxLength={10}
              value={chipForm.phoneNumber}
              onChange={(val) => setChipForm({ ...chipForm, phoneNumber: val.replace(/\D/g, '') })}
              placeholder={t('Ej. 8180001122')}
            />

            <VortexInput
              label="ICCID (18-22 dígitos)"
              required
              maxLength={22}
              value={chipForm.simCardIccid}
              onChange={(val) => setChipForm({ ...chipForm, simCardIccid: val.replace(/\D/g, '') })}
              placeholder={t('Ej. 8952020101234567890')}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Carrier"
                value={chipForm.carrierCompany}
                onChange={(val) => setChipForm({ ...chipForm, carrierCompany: val })}
                options={[
                  { value: 'TELCEL', label: 'TELCEL' },
                  { value: 'ATT', label: 'AT&T' },
                  { value: 'MOVISTAR', label: 'MOVISTAR' },
                  { value: 'VERIZON', label: 'VERIZON' },
                ]}
              />
              <VortexInput
                label="Día de Corte (1-31)"
                type="number"
                min={1}
                max={31}
                required
                value={chipForm.billingCutoffDay}
                onChange={(val) => setChipForm({ ...chipForm, billingCutoffDay: Number(val) })}
              />
            </div>

            <VortexInput
              label="Cuenta Corporativa Asociada"
              value={chipForm.corporateAccountNumber || ''}
              onChange={(val) => setChipForm({ ...chipForm, corporateAccountNumber: val })}
              placeholder={t('Ej. CTA-TEL-998811')}
            />

            <div className="pt-2">
              <VortexCheckbox
                label="Habilitar Roaming Internacional (Cruces Binacionales)"
                checked={chipForm.roamingEnabled}
                onChange={(checked) => setChipForm({ ...chipForm, roamingEnabled: checked })}
              />
            </div>

            <div className="flex items-center justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowCreateChipModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar SIM
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
