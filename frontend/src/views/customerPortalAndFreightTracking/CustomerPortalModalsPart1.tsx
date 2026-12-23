import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import { CustomerPortalOperations } from './customerPortalTypes';

interface CustomerPortalModalsPart1Props {
  operations: CustomerPortalOperations;
}

export const CustomerPortalModalsPart1: React.FC<CustomerPortalModalsPart1Props> = ({ operations }) => {
  const { t } = useVortexI18n();
  const {
    selectedCompanyId,
    isSubmitting,
    modalError,
    clearModalError,
    isShipmentModalOpen,
    setIsShipmentModalOpen,
    isGpsModalOpen,
    setIsGpsModalOpen,
    isCheckpointModalOpen,
    setIsCheckpointModalOpen,
    shipmentForm,
    setShipmentForm,
    gpsForm,
    setGpsForm,
    checkpointForm,
    setCheckpointForm,
    handleCreateShipment,
    handleRecordGps,
    handleRecordCheckpoint,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={isShipmentModalOpen}
        onClose={() => setIsShipmentModalOpen(false)}
        title="Registrar Nuevo Embarque para Seguimiento"
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <form onSubmit={handleCreateShipment} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Folio del Embarque"
              value={shipmentForm.shipmentFolio}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, shipmentFolio: val })}
              placeholder="FTE-2026-XXXX"
            />
            <VortexValidatedInput
              label={t('Razón Social Cliente')}
              value={shipmentForm.customerName}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, customerName: val })}
              placeholder="Nombre del cliente"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="ID Pedido"
              type="number"
              value={shipmentForm.orderId ? String(shipmentForm.orderId) : ''}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, orderId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
            <VortexValidatedInput
              label={t('ID Cliente')}
              type="number"
              value={shipmentForm.customerId ? String(shipmentForm.customerId) : ''}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, customerId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Ciudad Origen')}
              value={shipmentForm.originCity}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, originCity: val })}
              placeholder={t('Origen')}
            />
            <VortexValidatedInput
              label={t('Ciudad Destino')}
              value={shipmentForm.destinationCity}
              onChange={(val: string) => setShipmentForm({ ...shipmentForm, destinationCity: val })}
              placeholder={t('Destino')}
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <LookupPicker
              lookupKey="unidades-tracto"
              label={t('Tractocamión')}
              companyId={selectedCompanyId}
              value={shipmentForm.vehicleUnitEconomic}
              placeholder={t('Seleccionar unidad...')}
              onSelect={(item: LookupItem | null) =>
                setShipmentForm({ ...shipmentForm, vehicleUnitEconomic: item ? (item.code || item.description || item.id) : '' })
              }
            />
            <LookupPicker
              lookupKey="remolques"
              label={t('Remolque')}
              companyId={selectedCompanyId}
              value={shipmentForm.trailerEconomic}
              placeholder="Seleccionar remolque..."
              onSelect={(item: LookupItem | null) =>
                setShipmentForm({ ...shipmentForm, trailerEconomic: item ? (item.code || item.description || item.id) : '' })
              }
            />
            <LookupPicker
              lookupKey="operadores"
              label={t('Operador')}
              companyId={selectedCompanyId}
              value={shipmentForm.operatorName}
              placeholder={t('Seleccionar operador...')}
              onSelect={(item: LookupItem | null) =>
                setShipmentForm({ ...shipmentForm, operatorName: item ? (item.description || item.code || item.id) : '' })
              }
            />
          </div>
          <VortexValidatedInput
            label="Dirección de Destino"
            value={shipmentForm.destinationAddress}
            onChange={(val: string) => setShipmentForm({ ...shipmentForm, destinationAddress: val })}
            placeholder={t('Calle, número, colonia, código postal')}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" type="button" onClick={() => setIsShipmentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Guardar Embarque
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isGpsModalOpen}
        onClose={() => setIsGpsModalOpen(false)}
        title="Reporte Manual de Telemetría GPS Satelital"
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <form onSubmit={handleRecordGps} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <LookupPicker
              lookupKey="unidades-tracto"
              label={t('Unidad Económica')}
              companyId={selectedCompanyId}
              value={gpsForm.vehicleUnitEconomic}
              placeholder={t('Seleccionar unidad...')}
              onSelect={(item: LookupItem | null) =>
                setGpsForm({ ...gpsForm, vehicleUnitEconomic: item ? (item.code || item.description || item.id) : '' })
              }
            />
            <LookupPicker
              lookupKey="remolques"
              label={t('Remolque')}
              companyId={selectedCompanyId}
              value={gpsForm.trailerEconomic}
              placeholder="Seleccionar remolque..."
              onSelect={(item: LookupItem | null) =>
                setGpsForm({ ...gpsForm, trailerEconomic: item ? (item.code || item.description || item.id) : '' })
              }
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Latitud"
              value={gpsForm.latitude.toString()}
              onChange={(val: string) => setGpsForm({ ...gpsForm, latitude: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Longitud"
              value={gpsForm.longitude.toString()}
              onChange={(val: string) => setGpsForm({ ...gpsForm, longitude: parseFloat(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Velocidad (km/h)"
              value={gpsForm.speedKmh.toString()}
              onChange={(val: string) => setGpsForm({ ...gpsForm, speedKmh: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Proveedor Telemático"
              value={gpsForm.telematicsProvider}
              onChange={(val: string) => setGpsForm({ ...gpsForm, telematicsProvider: val })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Batería (%)"
              value={gpsForm.batteryPercent.toString()}
              onChange={(val: string) => setGpsForm({ ...gpsForm, batteryPercent: parseFloat(val) || 0 })}
            />
            <VortexCheckbox
              checked={gpsForm.ignitionOn}
              onChange={(checked) => setGpsForm({ ...gpsForm, ignitionOn: checked })}
              label="Ignición encendida"
            />
          </div>
          <VortexValidatedInput
            label="Dirección / Referencia"
            value={gpsForm.geocodedAddress}
            onChange={(val: string) => setGpsForm({ ...gpsForm, geocodedAddress: val })}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" type="button" onClick={() => setIsGpsModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Transmitir Posición
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isCheckpointModalOpen}
        onClose={() => setIsCheckpointModalOpen(false)}
        title="Registrar Hito de Bitácora Logística"
        errorMessage={modalError}
        onClearError={clearModalError}
      >
        <form onSubmit={handleRecordCheckpoint} className="space-y-4 text-xs">
          <VortexValidatedInput
            label="ID Embarque"
            type="number"
            value={checkpointForm.shipmentId ? String(checkpointForm.shipmentId) : ''}
            onChange={(val: string) => setCheckpointForm({ ...checkpointForm, shipmentId: Number(val) || 0 })}
            validationRule="REQUIRED"
          />
          <VortexValidatedInput
            label="Código de Checkpoint"
            value={checkpointForm.eventCode}
            onChange={(val: string) => setCheckpointForm({ ...checkpointForm, eventCode: val })}
            placeholder="CHECKPOINT_RUTA, INICIO_CARGA, POD_FIRMADO"
          />
          <VortexValidatedInput
            label="Descripción del Evento"
            value={checkpointForm.eventDescription}
            onChange={(val: string) => setCheckpointForm({ ...checkpointForm, eventDescription: val })}
            placeholder={t('Descripción detallada')}
          />
          <VortexValidatedInput
            label="Lugar o Caseta"
            value={checkpointForm.locationName}
            onChange={(val: string) => setCheckpointForm({ ...checkpointForm, locationName: val })}
            placeholder="Nombre de la caseta o población"
          />
          <VortexValidatedInput
            label={t('Observaciones')}
            value={checkpointForm.comments}
            onChange={(val: string) => setCheckpointForm({ ...checkpointForm, comments: val })}
            placeholder="Notas adicionales"
          />
          <VortexCheckbox
            checked={checkpointForm.isDeviation}
            onChange={(checked) => setCheckpointForm({ ...checkpointForm, isDeviation: checked })}
            label="Marcar como desviación de ruta"
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" type="button" onClick={() => setIsCheckpointModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting} disabled={isSubmitting}>
              Registrar Hito
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
