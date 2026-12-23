import React from 'react';
import { CreateTollBoothMasterRequest } from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexFileInput,
 useVortexI18n, } from '../../components/vortex';

interface TollBoothAndIaveBoothAndBatchModalsProps {
  showCreateBoothModal: boolean;
  setShowCreateBoothModal: (show: boolean) => void;
  newBooth: CreateTollBoothMasterRequest;
  setNewBooth: React.Dispatch<React.SetStateAction<CreateTollBoothMasterRequest>>;
  handleCreateBooth: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
  showImportBatchModal: boolean;
  setShowImportBatchModal: (show: boolean) => void;
  batchImportFile: File | null;
  setBatchImportFile: (file: File | null) => void;
  batchImportError: string;
  setBatchImportError: (err: string) => void;
  handleBatchImport: (e: React.FormEvent) => Promise<void>;
}

export const TollBoothAndIaveBoothAndBatchModals: React.FC<TollBoothAndIaveBoothAndBatchModalsProps> = ({
  showCreateBoothModal,
  setShowCreateBoothModal,
  newBooth,
  setNewBooth,
  handleCreateBooth,
  loading,
  showImportBatchModal,
  setShowImportBatchModal,
  batchImportFile,
  setBatchImportFile,
  batchImportError,
  setBatchImportError,
  handleBatchImport,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateBoothModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateBoothModal(false)}
          title="Registrar Caseta de Peaje Carretera"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateBooth} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código Caseta *"
                required
                placeholder="CAS-MEX-01"
                value={newBooth.boothCode}
                onChange={(val) => setNewBooth({ ...newBooth, boothCode: val })}
              />
              <VortexInput
                label="Nombre Caseta *"
                required
                placeholder="Tepotzotlán Principal"
                value={newBooth.name}
                onChange={(val) => setNewBooth({ ...newBooth, name: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Concesionaria *"
                value={newBooth.concessionaire}
                onChange={(val) => setNewBooth({ ...newBooth, concessionaire: val })}
                options={[
                  { value: 'CAPUFE', label: 'CAPUFE' },
                  { value: 'PINFRA', label: 'PINFRA' },
                  { value: 'RCO', label: 'RCO' },
                  { value: 'IDEAL', label: 'IDEAL' },
                  { value: 'AUTOVIA', label: 'AUTOVIA' },
                ]}
              />
              <VortexInput
                label="Tramo Carretero *"
                required
                placeholder="México - Querétaro"
                value={newBooth.highwaySection}
                onChange={(val) => setNewBooth({ ...newBooth, highwaySection: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Tarifa 2 Ejes (Auto)"
                type="number"
                step="0.01"
                value={newBooth.rate2Axles.toString()}
                onChange={(val) => setNewBooth({ ...newBooth, rate2Axles: Number(val) || 0 })}
              />
              <VortexInput
                label="Tarifa 5 Ejes (T3-S2) *"
                type="number"
                step="0.01"
                required
                value={newBooth.rate5Axles.toString()}
                onChange={(val) => setNewBooth({ ...newBooth, rate5Axles: Number(val) || 0 })}
              />
              <VortexInput
                label="Tarifa Full (9 Ejes) *"
                type="number"
                step="0.01"
                required
                value={newBooth.rate9Axles.toString()}
                onChange={(val) => setNewBooth({ ...newBooth, rate9Axles: Number(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateBoothModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                Guardar Caseta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showImportBatchModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowImportBatchModal(false)}
          title={t('Importación Masiva EDI / CSV de Telepeaje')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleBatchImport} className="space-y-4">
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Procesa archivos layouts oficiales de IAVE, Pase, Viapass o TeleVía. Ejecuta validaciones telemáticas y conciliación automática contra catálogo de rutas.
            </p>
            <VortexFileInput
              label="Archivo EDI/CSV"
              accept=".csv,.txt,text/csv,text/plain"
              file={batchImportFile}
              onFileChange={(file) => {
                setBatchImportFile(file);
                setBatchImportError('');
              }}
              required
              hint="Columnas: tagNumber, vehicleUnitNumber, tripAssignmentId, tollBoothMasterId, tollBoothName, laneNumber, crossingDateTimeUtc, debitedAmount, axlesDetected, tagProvider, operatorName."
            />
            {batchImportError && (
              <p className="text-xs text-[var(--vtx-semanticCritText)]">{batchImportError}</p>
            )}
            <div className="flex justify-end gap-3">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowImportBatchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading || !batchImportFile}
                variant="success"
              >
                Ejecutar Importación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
