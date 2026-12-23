import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CreateHighwayTollBoothDto,
  CreateElectronicTollTagDto,
} from '../../types/modular-engine';

interface TollBoothsAndTagsBoothAndTagModalsProps {
  showCreateBoothModal: boolean;
  setShowCreateBoothModal: (val: boolean) => void;
  handleCreateBooth: (e: React.FormEvent) => void;
  newBooth: CreateHighwayTollBoothDto;
  setNewBooth: React.Dispatch<React.SetStateAction<CreateHighwayTollBoothDto>>;
  modalBoothCodeId: string;
  modalBoothNameId: string;
  modalHighwaySectionId: string;
  modalConcessionaireNameId: string;
  modalBoothStateId: string;
  modalBoothMunicipalityId: string;
  modalRateC5Id: string;
  modalRateC9Id: string;

  showCreateTagModal: boolean;
  setShowCreateTagModal: (val: boolean) => void;
  handleCreateTag: (e: React.FormEvent) => void;
  newTag: CreateElectronicTollTagDto;
  setNewTag: React.Dispatch<React.SetStateAction<CreateElectronicTollTagDto>>;
  modalTagNumberId: string;
  modalTagProviderId: string;
  modalTagVehicleId: string;
  modalTagDriverId: string;
  modalTagBalanceId: string;
}

export const TollBoothsAndTagsBoothAndTagModals: React.FC<TollBoothsAndTagsBoothAndTagModalsProps> = ({
  showCreateBoothModal,
  setShowCreateBoothModal,
  handleCreateBooth,
  newBooth,
  setNewBooth,
  modalBoothCodeId,
  modalBoothNameId,
  modalHighwaySectionId,
  modalConcessionaireNameId,
  modalBoothStateId,
  modalBoothMunicipalityId,
  modalRateC5Id,
  modalRateC9Id,
  showCreateTagModal,
  setShowCreateTagModal,
  handleCreateTag,
  newTag,
  setNewTag,
  modalTagNumberId,
  modalTagProviderId,
  modalTagVehicleId,
  modalTagDriverId,
  modalTagBalanceId,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateBoothModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateBoothModal(false)}
          title="Registrar Plaza de Cobro / Caseta"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateBooth} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalBoothCodeId}
                label="Código Caseta *"
                required
                value={newBooth.boothCode}
                onChange={(val) => setNewBooth({ ...newBooth, boothCode: val })}
                placeholder="CAS-57D-01"
              />
              <VortexInput
                id={modalBoothNameId}
                label="Nombre de Plaza *"
                required
                value={newBooth.boothName}
                onChange={(val) => setNewBooth({ ...newBooth, boothName: val })}
                placeholder="Plaza Palmillas"
              />
            </div>

            <VortexInput
              id={modalHighwaySectionId}
              label="Tramo Carretero *"
              required
              value={newBooth.highwaySection}
              onChange={(val) => setNewBooth({ ...newBooth, highwaySection: val })}
              placeholder="Autopista México - Querétaro Km 148"
            />

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                id={modalConcessionaireNameId}
                label="Concesionaria *"
                required
                value={newBooth.concessionaireName}
                onChange={(val) => setNewBooth({ ...newBooth, concessionaireName: val })}
              />
              <VortexInput
                id={modalBoothStateId}
                label={t('Estado')}
                value={newBooth.state}
                onChange={(val) => setNewBooth({ ...newBooth, state: val })}
              />
              <VortexInput
                id={modalBoothMunicipalityId}
                label="Municipio"
                value={newBooth.municipality}
                onChange={(val) => setNewBooth({ ...newBooth, municipality: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3 pt-2">
              <VortexInput
                id={modalRateC5Id}
                label="Tarifa C5 (Tracto Sencillo) *"
                type="number"
                step="0.01"
                required
                value={newBooth.rateC5.toString()}
                onChange={(val) => setNewBooth({ ...newBooth, rateC5: parseFloat(val) || 0 })}
              />
              <VortexInput
                id={modalRateC9Id}
                label="Tarifa C9 (Full Doble) *"
                type="number"
                step="0.01"
                required
                value={newBooth.rateC9.toString()}
                onChange={(val) => setNewBooth({ ...newBooth, rateC9: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateBoothModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Caseta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateTagModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTagModal(false)}
          title="Registrar Tag de Telepeaje"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateTag} className="space-y-3">
            <VortexInput
              id={modalTagNumberId}
              label="Número de Tag (RFID) *"
              required
              value={newTag.tagNumber}
              onChange={(val) => setNewTag({ ...newTag, tagNumber: val })}
              placeholder="IAVE-0099881122"
            />

            <VortexSelect
              id={modalTagProviderId}
              label="Proveedor *"
              value={newTag.tagProvider}
              onChange={(val) => setNewTag({ ...newTag, tagProvider: val })}
              options={[
                { value: 'IAVE', label: 'IAVE (CAPUFE / Telepeaje Nacional)' },
                { value: 'TELEVIA', label: 'TeleVía' },
                { value: 'PASE_URBANO', label: 'PASE Urbano' },
                { value: 'VIAPASS', label: 'Viapass' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalTagVehicleId}
                label={t('Económico Unidad')}
                value={newTag.assignedVehicleEconomicNumber}
                onChange={(val) => setNewTag({ ...newTag, assignedVehicleEconomicNumber: val })}
                placeholder="T-101"
              />
              <VortexInput
                id={modalTagDriverId}
                label={t('Operador')}
                value={newTag.assignedDriverFullName}
                onChange={(val) => setNewTag({ ...newTag, assignedDriverFullName: val })}
                placeholder="Juan Pérez"
              />
            </div>

            <VortexInput
              id={modalTagBalanceId}
              label="Saldo Inicial ($ MXN)"
              type="number"
              step="0.01"
              value={newTag.initialBalanceAmount.toString()}
              onChange={(val) => setNewTag({ ...newTag, initialBalanceAmount: parseFloat(val) || 0 })}
            />

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateTagModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Tag
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
