import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CreateTollRouteConfigDto,
  CreateTollCrossRecordDto,
} from '../../types/modular-engine';

interface TollBoothsAndTagsRouteAndCrossModalsProps {
  showCreateRouteModal: boolean;
  setShowCreateRouteModal: (val: boolean) => void;
  handleCreateRoute: (e: React.FormEvent) => void;
  newRoute: CreateTollRouteConfigDto;
  setNewRoute: React.Dispatch<React.SetStateAction<CreateTollRouteConfigDto>>;
  modalRouteCodeId: string;
  modalRouteNameId: string;
  modalRouteOriginId: string;
  modalRouteDestId: string;
  modalRouteDistId: string;
  modalRouteCostC5Id: string;
  modalRouteCostC9Id: string;

  showCreateCrossModal: boolean;
  setShowCreateCrossModal: (val: boolean) => void;
  handleCreateCross: (e: React.FormEvent) => void;
  newCross: CreateTollCrossRecordDto;
  setNewCross: React.Dispatch<React.SetStateAction<CreateTollCrossRecordDto>>;
  modalCrossTagId: string;
  modalCrossBoothNameId: string;
  modalCrossHighwayId: string;
  modalCrossVehicleId: string;
  modalCrossAxleId: string;
  modalCrossAmountId: string;
}

export const TollBoothsAndTagsRouteAndCrossModals: React.FC<TollBoothsAndTagsRouteAndCrossModalsProps> = ({
  showCreateRouteModal,
  setShowCreateRouteModal,
  handleCreateRoute,
  newRoute,
  setNewRoute,
  modalRouteCodeId,
  modalRouteNameId,
  modalRouteOriginId,
  modalRouteDestId,
  modalRouteDistId,
  modalRouteCostC5Id,
  modalRouteCostC9Id,
  showCreateCrossModal,
  setShowCreateCrossModal,
  handleCreateCross,
  newCross,
  setNewCross,
  modalCrossTagId,
  modalCrossBoothNameId,
  modalCrossHighwayId,
  modalCrossVehicleId,
  modalCrossAxleId,
  modalCrossAmountId,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCreateRouteModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateRouteModal(false)}
          title="Registrar Ruta y Costos de Peaje"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateRoute} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalRouteCodeId}
                label="Código Ruta *"
                required
                value={newRoute.routeCode}
                onChange={(val) => setNewRoute({ ...newRoute, routeCode: val })}
                placeholder="RUT-CDMX-MTY"
              />
              <VortexInput
                id={modalRouteNameId}
                label="Nombre Ruta *"
                required
                value={newRoute.routeName}
                onChange={(val) => setNewRoute({ ...newRoute, routeName: val })}
                placeholder="Troncal México - Monterrey"
              />
            </div>

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                id={modalRouteOriginId}
                label="Origen *"
                required
                value={newRoute.originCity}
                onChange={(val) => setNewRoute({ ...newRoute, originCity: val })}
              />
              <VortexInput
                id={modalRouteDestId}
                label="Destino *"
                required
                value={newRoute.destinationCity}
                onChange={(val) => setNewRoute({ ...newRoute, destinationCity: val })}
              />
              <VortexInput
                id={modalRouteDistId}
                label={t('Distancia (km)')}
                type="number"
                value={newRoute.totalDistanceKm.toString()}
                onChange={(val) => setNewRoute({ ...newRoute, totalDistanceKm: parseInt(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3 pt-2">
              <VortexInput
                id={modalRouteCostC5Id}
                label="Costo Esperado C5 ($)"
                type="number"
                step="0.01"
                value={newRoute.expectedTollCostC5.toString()}
                onChange={(val) => setNewRoute({ ...newRoute, expectedTollCostC5: parseFloat(val) || 0 })}
              />
              <VortexInput
                id={modalRouteCostC9Id}
                label="Costo Esperado C9 ($)"
                type="number"
                step="0.01"
                value={newRoute.expectedTollCostC9.toString()}
                onChange={(val) => setNewRoute({ ...newRoute, expectedTollCostC9: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateRouteModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Ruta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateCrossModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateCrossModal(false)}
          title="Registrar Cruce Manual de Telepeaje"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateCross} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalCrossTagId}
                label="Número de Tag (RFID) *"
                required
                value={newCross.tagNumber}
                onChange={(val) => setNewCross({ ...newCross, tagNumber: val })}
                placeholder="IAVE-9988112233"
              />
              <VortexInput
                id={modalCrossBoothNameId}
                label="Nombre de Caseta *"
                required
                value={newCross.tollBoothName}
                onChange={(val) => setNewCross({ ...newCross, tollBoothName: val })}
                placeholder="Plaza Palmillas"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                id={modalCrossHighwayId}
                label="Autopista / Tramo *"
                required
                value={newCross.highwayName}
                onChange={(val) => setNewCross({ ...newCross, highwayName: val })}
              />
              <VortexInput
                id={modalCrossVehicleId}
                label="Económico Tractor *"
                required
                value={newCross.vehicleEconomicNumber}
                onChange={(val) => setNewCross({ ...newCross, vehicleEconomicNumber: val })}
                placeholder="T-101"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                id={modalCrossAxleId}
                label="Eje Vehicular"
                value={newCross.axleConfigurationKey}
                onChange={(val) => setNewCross({ ...newCross, axleConfigurationKey: val })}
                options={[
                  { value: 'C2', label: 'C2 (Automóvil / Camioneta)' },
                  { value: 'C5', label: 'C5 (Tractocamión Sencillo T3-S2)' },
                  { value: 'C6', label: 'C6 (Tractocamión T3-S3)' },
                  { value: 'C9', label: 'C9 (Full Doblemente Articulado T3-S2-R4)' },
                ]}
              />
              <VortexInput
                id={modalCrossAmountId}
                label="Importe Debitado ($) *"
                type="number"
                step="0.01"
                required
                value={newCross.debitedAmount.toString()}
                onChange={(val) => setNewCross({ ...newCross, debitedAmount: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateCrossModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Cruce
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
