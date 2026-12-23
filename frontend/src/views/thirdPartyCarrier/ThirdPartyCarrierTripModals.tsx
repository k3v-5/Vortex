import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';
import { ThirdPartyCarrierOperations } from './useThirdPartyCarrierOperations';

export interface TripModalsProps {
  state: ThirdPartyCarrierState;
  operations: ThirdPartyCarrierOperations;
}

export const ThirdPartyCarrierTripModals: React.FC<TripModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    loading,
    carriers,
    equipmentList,
    showEquipModal,
    setShowEquipModal,
    selectedCarrierForEquip,
    newEquip,
    setNewEquip,
    showTripModal,
    setShowTripModal,
    newTrip,
    setNewTrip,
  } = state;

  const {
    handleAddEquipment,
    handleAssignTrip,
  } = operations;

  return (
    <>
      {showEquipModal && selectedCarrierForEquip && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowEquipModal(false)}
          title={t('Alta de Tractor, Remolque y Operador')}
          subtitle={selectedCarrierForEquip.businessName}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleAddEquipment} className="space-y-4">
            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  No. Económico Tractor *
                </label>
                <VortexInput
                  value={newEquip.economicNumber}
                  onChange={(val) => setNewEquip({ ...newEquip, economicNumber: val })}
                  placeholder="PERM-T03"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Placas Tractor *
                </label>
                <VortexInput
                  value={newEquip.licensePlate}
                  onChange={(val) => setNewEquip({ ...newEquip, licensePlate: val.toUpperCase() })}
                  placeholder="99AA1B"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  
                  {t('Configuración')}
                </label>
                <VortexSelect
                  value={newEquip.vehicleConfiguration}
                  onChange={(val) => setNewEquip({ ...newEquip, vehicleConfiguration: String(val) })}
                  options={[
                    { value: 'T3S2', label: 'T3S2 (Tractor 3 ejes + Semirremolque 2 ejes)' },
                    { value: 'T3S3', label: 'T3S3 (Tractor 3 ejes + Semirremolque 3 ejes)' },
                    { value: 'C2', label: 'C2 (Camión 2 ejes)' },
                    { value: 'C3', label: 'C3 (Camión 3 ejes)' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Nombre Completo Operador *
                </label>
                <VortexInput
                  value={newEquip.driverFullName}
                  onChange={(val) => setNewEquip({ ...newEquip, driverFullName: val })}
                  placeholder="Juan Carlos Pérez"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Licencia Federal Operador *
                </label>
                <VortexInput
                  value={newEquip.driverLicenseNumber}
                  onChange={(val) => setNewEquip({ ...newEquip, driverLicenseNumber: val.toUpperCase() })}
                  placeholder="FED-NL-99212"
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Placas Semirremolque 1 *
                </label>
                <VortexInput
                  value={newEquip.trailer1Plate}
                  onChange={(val) => setNewEquip({ ...newEquip, trailer1Plate: val.toUpperCase() })}
                  placeholder="44TY8B"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Tipo Remolque
                </label>
                <VortexSelect
                  value={newEquip.trailer1Type}
                  onChange={(val) => setNewEquip({ ...newEquip, trailer1Type: String(val) })}
                  options={[
                    { value: 'CTR001', label: 'Caja Seca (CTR001)' },
                    { value: 'CTR002', label: 'Caja Refrigerada (CTR002)' },
                    { value: 'CTR004', label: 'Plataforma (CTR004)' },
                    { value: 'CTR006', label: 'Tanque (CTR006)' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Aseguradora *
                </label>
                <VortexInput
                  value={newEquip.insuranceCarrier}
                  onChange={(val) => setNewEquip({ ...newEquip, insuranceCarrier: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Póliza Seguro *
                </label>
                <VortexInput
                  value={newEquip.insurancePolicyNumber}
                  onChange={(val) => setNewEquip({ ...newEquip, insurancePolicyNumber: val })}
                  placeholder="POL-88219"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Vencimiento Póliza *
                </label>
                <VortexInput
                  type="date"
                  value={newEquip.insuranceExpirationDate}
                  onChange={(val) => setNewEquip({ ...newEquip, insuranceExpirationDate: val })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => setShowEquipModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
                loading={loading}
              >
                Registrar Equipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTripModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTripModal(false)}
          title={t('Despacho y Asignación de Viaje Subcontratado')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleAssignTrip} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Permisionario *
                </label>
                <VortexSelect
                  value={newTrip.thirdPartyCarrierId}
                  onChange={(val) => setNewTrip({ ...newTrip, thirdPartyCarrierId: Number(val) })}
                  options={carriers.map((c) => ({
                    value: c.id,
                    label: `${c.code} - ${c.businessName}`
                  }))}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Equipo Asignado *
                </label>
                <VortexSelect
                  value={newTrip.carrierAssignedEquipmentId}
                  onChange={(val) => setNewTrip({ ...newTrip, carrierAssignedEquipmentId: Number(val) })}
                  options={equipmentList.map((eq) => ({
                    value: eq.id,
                    label: `${eq.economicNumber} - ${eq.driverFullName} (${eq.licensePlate})`
                  }))}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Cliente Remitente *
              </label>
              <VortexInput
                value={newTrip.clientName}
                onChange={(val) => setNewTrip({ ...newTrip, clientName: val })}
                placeholder="TERNIUM MEXICO SA DE CV"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Ciudad Origen *
                </label>
                <VortexInput
                  value={newTrip.originCity}
                  onChange={(val) => setNewTrip({ ...newTrip, originCity: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Ciudad Destino *
                </label>
                <VortexInput
                  value={newTrip.destinationCity}
                  onChange={(val) => setNewTrip({ ...newTrip, destinationCity: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-4 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Flete Pactado *
                </label>
                <VortexInput
                  type="number"
                  value={newTrip.agreedFreightRate.toString()}
                  onChange={(val) => setNewTrip({ ...newTrip, agreedFreightRate: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Anticipo Diésel
                </label>
                <VortexInput
                  type="number"
                  value={newTrip.advanceFuelAmount.toString()}
                  onChange={(val) => setNewTrip({ ...newTrip, advanceFuelAmount: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Anticipo Casetas
                </label>
                <VortexInput
                  type="number"
                  value={newTrip.advanceTollAmount.toString()}
                  onChange={(val) => setNewTrip({ ...newTrip, advanceTollAmount: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Anticipo Efectivo
                </label>
                <VortexInput
                  type="number"
                  value={newTrip.advanceCashAmount.toString()}
                  onChange={(val) => setNewTrip({ ...newTrip, advanceCashAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => setShowTripModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
                loading={loading}
              >
                Despachar Viaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
