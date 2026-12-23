import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  DrayageTransferTripDto,
  CreateDrayageTransferTripDto,
  UpdateDrayageTransferTripStatusDto,
  CreateInterchangeContractTirDto,
} from '../../types/modular-engine';

interface PrimaryModalsProps {
  isTripModalOpen: boolean;
  setIsTripModalOpen: (open: boolean) => void;
  newTrip: CreateDrayageTransferTripDto;
  setNewTrip: React.Dispatch<React.SetStateAction<CreateDrayageTransferTripDto>>;
  handleCreateTrip: (e: React.FormEvent) => void;

  isStatusModalOpen: boolean;
  setIsStatusModalOpen: (open: boolean) => void;
  selectedTrip: DrayageTransferTripDto | null;
  statusUpdate: UpdateDrayageTransferTripStatusDto;
  setStatusUpdate: React.Dispatch<React.SetStateAction<UpdateDrayageTransferTripStatusDto>>;
  handleUpdateStatus: (e: React.FormEvent) => void;

  isTirModalOpen: boolean;
  setIsTirModalOpen: (open: boolean) => void;
  newTir: CreateInterchangeContractTirDto;
  setNewTir: React.Dispatch<React.SetStateAction<CreateInterchangeContractTirDto>>;
  handleCreateTir: (e: React.FormEvent) => void;
}

export const InternationalDrayagePrimaryModals: React.FC<PrimaryModalsProps> = ({
  isTripModalOpen,
  setIsTripModalOpen,
  newTrip,
  setNewTrip,
  handleCreateTrip,
  isStatusModalOpen,
  setIsStatusModalOpen,
  selectedTrip,
  statusUpdate,
  setStatusUpdate,
  handleUpdateStatus,
  isTirModalOpen,
  setIsTirModalOpen,
  newTir,
  setNewTir,
  handleCreateTir,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isTripModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsTripModalOpen(false)}
          title={<>Registrar Movimiento Transfer / Cruce Drayage</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateTrip} className="p-6 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label={t('Tipo de Movimiento')}
                value={newTrip.transferType}
                onChange={val => setNewTrip(prev => ({ ...prev, transferType: val }))}
                options={[
                  { value: 'EXPORTACION', label: 'Exportación (Mex → USA)' },
                  { value: 'IMPORTACION', label: 'Importación (USA → Mex)' },
                  { value: 'CRUCE_LOCAL', label: 'Cruce Local' },
                  { value: 'REEMBARQUE', label: 'Reembarque' },
                  { value: 'RETORNO_VACIO', label: 'Retorno Vacío' },
                ]}
              />
              <VortexSelect
                label="Tipo de Carga"
                value={newTrip.cargoType}
                onChange={val => setNewTrip(prev => ({ ...prev, cargoType: val }))}
                options={[
                  { value: 'CARGADA', label: 'Cargada' },
                  { value: 'VACIA', label: 'Vacía (Descuento Aplica)' },
                  { value: 'HAZMAT', label: 'Material Peligroso (HAZMAT)' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Remolque / Caja')}
                value={newTrip.trailerEconomicNumber}
                onChange={val => setNewTrip(prev => ({ ...prev, trailerEconomicNumber: val }))}
                required
              />
              <VortexInput
                label="Línea de la Caja"
                value={newTrip.trailerLine}
                onChange={val => setNewTrip(prev => ({ ...prev, trailerLine: val }))}
                placeholder="Swift, Schneider, JB Hunt..."
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tractor Económico"
                value={newTrip.tractorEconomicNumber}
                onChange={val => setNewTrip(prev => ({ ...prev, tractorEconomicNumber: val }))}
              />
              <VortexInput
                label="Operador Transfer"
                value={newTrip.driverFullName}
                onChange={val => setNewTrip(prev => ({ ...prev, driverFullName: val }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Cliente')}
                value={newTrip.customerName}
                onChange={val => setNewTrip(prev => ({ ...prev, customerName: val }))}
                required
              />
              <VortexInput
                label={t('Solicitante')}
                value={newTrip.requestor}
                onChange={val => setNewTrip(prev => ({ ...prev, requestor: val }))}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Aduana Fronteriza"
                value={newTrip.customsPort}
                onChange={val => setNewTrip(prev => ({ ...prev, customsPort: val }))}
                options={[
                  { value: '240 - NUEVO LAREDO', label: '240 - Nuevo Laredo, Tamps.' },
                  { value: '800 - COLOMBIA NL', label: '800 - Puente Colombia, N.L.' },
                  { value: '430 - CD JUAREZ', label: '430 - Cd. Juárez, Chih.' },
                  { value: '260 - REYNOSA', label: '260 - Reynosa / Pharr' },
                ]}
              />
              <VortexSelect
                label={t('Puente Internacional')}
                value={newTrip.internationalBridgeName}
                onChange={val => setNewTrip(prev => ({ ...prev, internationalBridgeName: val }))}
                options={[
                  { value: 'WORLD_TRADE_BRIDGE', label: 'World Trade Bridge' },
                  { value: 'COLOMBIA_SOLIDARIDAD', label: 'Puente Solidaridad Colombia' },
                  { value: 'PHARR_INTL', label: 'Pharr International Bridge' },
                  { value: 'ZARAGOZA', label: 'Puente Zaragoza' },
                ]}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Tarifa Cruce USD"
                type="number"
                step="0.01"
                value={newTrip.rateAmount}
                onChange={val => setNewTrip(prev => ({ ...prev, rateAmount: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label="Peaje Puente USD"
                type="number"
                step="0.01"
                value={newTrip.crossBorderBridgeTollAmountUsd}
                onChange={val => setNewTrip(prev => ({ ...prev, crossBorderBridgeTollAmountUsd: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label={t('Tipo de Cambio')}
                type="number"
                step="0.01"
                value={newTrip.exchangeRate}
                onChange={val => setNewTrip(prev => ({ ...prev, exchangeRate: parseFloat(val) || 18.5 }))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsTripModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Transfer
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isStatusModalOpen && selectedTrip && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsStatusModalOpen(false)}
          title={<>Actualizar Estatus: {selectedTrip.folio}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleUpdateStatus} className="p-6 space-y-4">
            <VortexSelect
              label="Nuevo Estatus Operativo"
              value={statusUpdate.newStatus}
              onChange={val => setStatusUpdate(prev => ({ ...prev, newStatus: val }))}
              options={[
                { value: 'PENDIENTE', label: 'Pendiente' },
                { value: 'EN_TRANSITO', label: 'En Tránsito hacia Puente' },
                { value: 'EN_MODULO_ADUANAL', label: 'En Módulo Aduanal' },
                { value: 'DESADUANADO_VERDE', label: 'Desaduanado Verde (Liberado)' },
                { value: 'RECONOCIMIENTO_ROJO', label: 'Reconocimiento Aduanero (Rojo)' },
                { value: 'CRUCE_EXITOSO', label: 'Cruce Exitoso (Entregado)' },
                { value: 'FALSO_FLETE', label: 'Falso Flete (Rechazo / Retorno)' },
                { value: 'CANCELADO', label: 'Cancelado' },
              ]}
            />

            {statusUpdate.newStatus === 'FALSO_FLETE' && (
              <VortexTextarea
                label="Motivo de Falso Flete"
                value={statusUpdate.reason}
                onChange={val => setStatusUpdate(prev => ({ ...prev, reason: val }))}
                rows={3}
                placeholder={t('Explique el motivo del falso flete o rechazo aduanal...')}
                required
              />
            )}

            <VortexInput
              label="Código DODA / PITA SAT"
              value={statusUpdate.dodaBarcodeSat}
              onChange={val => setStatusUpdate(prev => ({ ...prev, dodaBarcodeSat: val }))}
              className="font-mono"
              placeholder="DODA-SAT-240-..."
            />

            <VortexInput
              label="ACE e-Manifest CBP (USA)"
              value={statusUpdate.cbpAceManifestNumber}
              onChange={val => setStatusUpdate(prev => ({ ...prev, cbpAceManifestNumber: val }))}
              className="font-mono"
              placeholder="ACE-TRF-..."
            />

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsStatusModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isTirModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsTirModalOpen(false)}
          title={<>Registrar Convenio de Intercambio TIR</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateTir} className="p-6 space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Tipo de Intercambio"
                value={newTir.interchangeType}
                onChange={val => setNewTir(prev => ({ ...prev, interchangeType: val }))}
                options={[
                  { value: 'RECEPCION', label: 'Recepción de Equipo' },
                  { value: 'ENTREGA', label: 'Entrega de Equipo' },
                ]}
              />
              <VortexInput
                label="Línea Propietaria / Carrier US"
                value={newTir.boxOwnerName}
                onChange={val => setNewTir(prev => ({ ...prev, boxOwnerName: val }))}
                placeholder="Swift, JB Hunt, Schneider..."
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Remolque / Caja Económico"
                value={newTir.trailerEconomicNumber}
                onChange={val => setNewTir(prev => ({ ...prev, trailerEconomicNumber: val }))}
                required
              />
              <VortexInput
                label="Sello de Seguridad / ISO 17712"
                value={newTir.ctpatSecuritySealNumber1}
                onChange={val => setNewTir(prev => ({ ...prev, ctpatSecuritySealNumber1: val }))}
                className="font-mono"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Condición Física"
                value={newTir.physicalConditionAssessment}
                onChange={val => setNewTir(prev => ({ ...prev, physicalConditionAssessment: val }))}
                options={[
                  { value: 'EXCELENTE', label: 'Excelente' },
                  { value: 'BUENO', label: 'Bueno' },
                  { value: 'REGULAR', label: 'Regular' },
                  { value: 'CON_DANOS', label: 'Con Daños' },
                ]}
              />
              <VortexInput
                label="Patio de Intercambio"
                value={newTir.interchangeYardLocation}
                onChange={val => setNewTir(prev => ({ ...prev, interchangeYardLocation: val }))}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Días Libres de Demora"
                type="number"
                value={newTir.freeDaysAllowed}
                onChange={val => setNewTir(prev => ({ ...prev, freeDaysAllowed: parseInt(val) || 0 }))}
              />
              <VortexInput
                label="Cuota Diaria USD"
                type="number"
                step="0.01"
                value={newTir.dailyDemurrageChargeUsd}
                onChange={val => setNewTir(prev => ({ ...prev, dailyDemurrageChargeUsd: parseFloat(val) || 0 }))}
              />
              <VortexInput
                label="Días Incurridos"
                type="number"
                value={newTir.demurrageDaysIncurred}
                onChange={val => setNewTir(prev => ({ ...prev, demurrageDaysIncurred: parseInt(val) || 0 }))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsTirModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar TIR
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
