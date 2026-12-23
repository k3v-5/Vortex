import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type {
  TireRfidPairingDto,
  CreateTireRfidPairingDto,
  RecordRfidScanDto,
} from '../../types/modular-engine';

interface AdvancedTireRfidPairingAndScanModalsProps {
  showPairingModal: boolean;
  pairingForm: CreateTireRfidPairingDto;
  setPairingForm: React.Dispatch<React.SetStateAction<CreateTireRfidPairingDto>>;
  onPairRfid: (e: React.FormEvent) => void;
  onClosePairingModal: () => void;

  showScanModal: boolean;
  selectedPairingForScan: TireRfidPairingDto | null;
  scanForm: RecordRfidScanDto;
  setScanForm: React.Dispatch<React.SetStateAction<RecordRfidScanDto>>;
  onRecordScan: (e: React.FormEvent) => void;
  onCloseScanModal: () => void;
}

export const AdvancedTireRfidPairingAndScanModals: React.FC<AdvancedTireRfidPairingAndScanModalsProps> = ({
  showPairingModal,
  pairingForm,
  setPairingForm,
  onPairRfid,
  onClosePairingModal,
  showScanModal,
  selectedPairingForScan,
  scanForm,
  setScanForm,
  onRecordScan,
  onCloseScanModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showPairingModal && (
        <VortexModal
          isOpen={true}
          onClose={onClosePairingModal}
          title={t('Emparejamiento de Microchip RFID')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onPairRfid} className="space-y-4 text-sm">
            <VortexInput
              label="Código de Neumático"
              required
              value={pairingForm.tireCode}
              onChange={(val) => setPairingForm((prev) => ({ ...prev, tireCode: val }))}
              placeholder="ej. LL-10025"
            />

            <VortexInput
              label="EPC 96-Bit Hexadecimal (Tag RFID)"
              required
              value={pairingForm.rfidTagEpcHex}
              onChange={(val) => setPairingForm((prev) => ({ ...prev, rfidTagEpcHex: val }))}
              placeholder="ej. E28011700000020A1B2C3D4E"
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Banda de Frecuencia"
                value={pairingForm.rfidFrequencyBand}
                onChange={(val) => setPairingForm((prev) => ({ ...prev, rfidFrequencyBand: val }))}
                options={[
                  { value: 'UHF_915_MHZ', label: 'UHF 915 MHz (México / USA)' },
                  { value: 'UHF_868_MHZ', label: 'UHF 868 MHz (Europa)' },
                ]}
              />
              <VortexInput
                label="Protocolo Estándar"
                value={pairingForm.protocolStandard}
                onChange={(val) => setPairingForm((prev) => ({ ...prev, protocolStandard: val }))}
              />
            </div>

            <VortexInput
              label="Técnico Instalador"
              required
              value={pairingForm.pairedByTechnician}
              onChange={(val) => setPairingForm((prev) => ({ ...prev, pairedByTechnician: val }))}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onClosePairingModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Emparejamiento
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScanModal && selectedPairingForScan && (
        <VortexModal
          isOpen={true}
          onClose={onCloseScanModal}
          title={t('Lectura de Arco RFID en Patio')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onRecordScan} className="space-y-4 text-sm">
            <div className="p-3 bg-[color:var(--vtx-bgSubtle)] rounded-lg border border-[color:var(--vtx-borderDefault)] text-xs space-y-1">
              <div>
                <span className="text-[color:var(--vtx-textMuted)]">{t('Neumático:')}</span>{' '}
                <span className="font-bold text-[color:var(--vtx-textPrimary)]">{selectedPairingForScan.tireCode}</span>
              </div>
              <div>
                <span className="text-[color:var(--vtx-textMuted)]">Tag EPC:</span>{' '}
                <span className="font-mono text-[color:var(--vtx-semanticCryoText)]">{selectedPairingForScan.rfidTagEpcHex}</span>
              </div>
            </div>

            <VortexSelect
              label="Punto de Control / Arco"
              value={scanForm.scannedLocation}
              onChange={(val) => setScanForm((prev) => ({ ...prev, scannedLocation: val }))}
              options={[
                { value: 'ARCO_PATIO_MONTERREY_IN', label: 'Arco Patio Monterrey - Entrada (Gate In)' },
                { value: 'ARCO_PATIO_MONTERREY_OUT', label: 'Arco Patio Monterrey - Salida (Gate Out)' },
                { value: 'ARCO_NUEVO_LAREDO_IN', label: 'Arco Nuevo Laredo - Entrada Transfer' },
                { value: 'ARCO_NUEVO_LAREDO_OUT', label: 'Arco Nuevo Laredo - Salida a Puente III' },
                { value: 'PISTOLA_TALLER_SILAO', label: 'Lector Portátil Zebra Taller Silao' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Señal RSSI (dBm)"
                type="number"
                step="0.1"
                value={String(scanForm.rssiSignalDbm)}
                onChange={(val) => setScanForm((prev) => ({ ...prev, rssiSignalDbm: Number(val) || 0 }))}
              />
              <VortexInput
                label={t('No. Económico Unidad')}
                value={scanForm.vehicleEconomicNumber || ''}
                onChange={(val) => setScanForm((prev) => ({ ...prev, vehicleEconomicNumber: val }))}
                placeholder="ej. T-101"
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[color:var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseScanModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Emitir Lectura RFID
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
