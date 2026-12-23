import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateOrUpdateDistributionCenterPayload,
  ConfigureFacilityAddressPayload,
} from '../../types/modular-engine';

interface DistributionNetworkCenterAndAddressModalsProps {
  showCenterModal: boolean;
  onCloseCenterModal: () => void;
  selectedCenterId: number | null;
  centerForm: CreateOrUpdateDistributionCenterPayload;
  setCenterForm: React.Dispatch<React.SetStateAction<CreateOrUpdateDistributionCenterPayload>>;
  onSaveCenter: (e: React.FormEvent) => void;

  showAddressModal: boolean;
  onCloseAddressModal: () => void;
  addressForm: ConfigureFacilityAddressPayload;
  setAddressForm: React.Dispatch<React.SetStateAction<ConfigureFacilityAddressPayload>>;
  onSaveAddress: (e: React.FormEvent) => void;
}

export const DistributionNetworkCenterAndAddressModals: React.FC<
  DistributionNetworkCenterAndAddressModalsProps
> = ({
  showCenterModal,
  onCloseCenterModal,
  selectedCenterId,
  centerForm,
  setCenterForm,
  onSaveCenter,
  showAddressModal,
  onCloseAddressModal,
  addressForm,
  setAddressForm,
  onSaveAddress,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCenterModal}
        onClose={onCloseCenterModal}
        title={
          selectedCenterId
            ? 'Modificar Centro / Concesionario'
            : 'Registrar Nuevo Centro / Concesionario'
        }
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onSaveCenter} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Identificador"
              value={centerForm.code}
              onChange={(val) => setCenterForm({ ...centerForm, code: val })}
              required
            />
            <VortexSelect
              label="Tipo de Instalación"
              value={String(centerForm.facilityType)}
              onChange={(val) => setCenterForm({ ...centerForm, facilityType: Number(val) })}
              options={[
                { value: '0', label: 'Centro de Distribución (CEDIS)' },
                { value: '1', label: 'Distribuidor Autorizado' },
                { value: '2', label: 'Concesionario Automotriz' },
                { value: '3', label: 'Punto de Carga / Enlace' },
                { value: '4', label: 'Terminal Marítima / Aduana' },
                { value: '5', label: 'Cruce Fronterizo' },
              ]}
            />
          </div>

          <VortexInput
            label={t('Nombre Comercial')}
            value={centerForm.commercialName}
            onChange={(val) => setCenterForm({ ...centerForm, commercialName: val })}
            required
          />

          <VortexInput
            label={t('Razón Social')}
            value={centerForm.legalName}
            onChange={(val) => setCenterForm({ ...centerForm, legalName: val })}
            required
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="RFC / Tax ID"
              value={centerForm.taxId}
              onChange={(val) => setCenterForm({ ...centerForm, taxId: val.toUpperCase() })}
              required
            />
            <VortexInput
              label="Zona Operativa"
              value={centerForm.zone}
              onChange={(val) => setCenterForm({ ...centerForm, zone: val })}
            />
          </div>

          <div className="flex flex-wrap gap-4 pt-2">
            <VortexCheckbox
              label="Habilitado como Almacén"
              checked={centerForm.isWarehouse}
              onChange={(checked) => setCenterForm({ ...centerForm, isWarehouse: checked })}
            />
            <VortexCheckbox
              label={t('Cruce Fronterizo')}
              checked={centerForm.isBorderCrossing}
              onChange={(checked) => setCenterForm({ ...centerForm, isBorderCrossing: checked })}
            />
            <VortexCheckbox
              label="Puerto Marítimo"
              checked={centerForm.isSeaport}
              onChange={(checked) => setCenterForm({ ...centerForm, isSeaport: checked })}
            />
            <VortexCheckbox
              label="Validación SAT Carta Porte"
              checked={centerForm.requiresSatCartaPorteValidation}
              onChange={(checked) =>
                setCenterForm({ ...centerForm, requiresSatCartaPorteValidation: checked })
              }
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseCenterModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Guardar Instalación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAddressModal}
        onClose={onCloseAddressModal}
        title={t('Configuración de Ubicación & Geocerca de Arribo')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={onSaveAddress} className="space-y-4">
          <div className="grid grid-cols-3 gap-3">
            <div className="col-span-2">
              <VortexInput
                label="Calle & Vía"
                value={addressForm.streetAndNumber}
                onChange={(val) => setAddressForm({ ...addressForm, streetAndNumber: val })}
                required
              />
            </div>
            <div>
              <VortexInput
                label="No. Ext."
                value={addressForm.exteriorNumber}
                onChange={(val) => setAddressForm({ ...addressForm, exteriorNumber: val })}
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Colonia"
              value={addressForm.neighborhood}
              onChange={(val) => setAddressForm({ ...addressForm, neighborhood: val })}
            />
            <VortexInput
              label={t('Código Postal')}
              value={addressForm.zipCode}
              onChange={(val) => setAddressForm({ ...addressForm, zipCode: val })}
              required
            />
            <VortexInput
              label="Municipio"
              value={addressForm.municipality}
              onChange={(val) => setAddressForm({ ...addressForm, municipality: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Ciudad')}
              value={addressForm.city}
              onChange={(val) => setAddressForm({ ...addressForm, city: val })}
              required
            />
            <VortexInput
              label={t('Estado')}
              value={addressForm.state}
              onChange={(val) => setAddressForm({ ...addressForm, state: val })}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4 pt-2">
            <VortexInput
              label={t('Latitud GPS')}
              type="number"
              step="0.000001"
              value={addressForm.latitude}
              onChange={(val) => setAddressForm({ ...addressForm, latitude: Number(val) })}
              required
            />
            <VortexInput
              label={t('Longitud GPS')}
              type="number"
              step="0.000001"
              value={addressForm.longitude}
              onChange={(val) => setAddressForm({ ...addressForm, longitude: Number(val) })}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Radio Geocerca (Metros)"
              type="number"
              value={addressForm.geofenceRadiusMeters}
              onChange={(val) =>
                setAddressForm({ ...addressForm, geofenceRadiusMeters: Number(val) })
              }
              required
            />
            <VortexInput
              label="Tolerancia GPS (Metros)"
              type="number"
              value={addressForm.coordinateToleranceMeters}
              onChange={(val) =>
                setAddressForm({ ...addressForm, coordinateToleranceMeters: Number(val) })
              }
              required
            />
          </div>

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="secondary" onClick={onCloseAddressModal}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary">
              Guardar Coordenadas
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
