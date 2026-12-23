import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  AddCartaPorteLocationDto,
  AddCartaPorteStretchDto,
  AddCartaPorteGoodItemDto,
  CartaPorteLocationType,
} from './cartaPorte31Types';

interface CartaPorte31DetailModalsProps {
  showAddLocationModal: boolean;
  setShowAddLocationModal: (open: boolean) => void;
  locationForm: AddCartaPorteLocationDto;
  setLocationForm: React.Dispatch<React.SetStateAction<AddCartaPorteLocationDto>>;
  handleAddLocation: (e?: React.FormEvent) => Promise<void>;

  showAddStretchModal: boolean;
  setShowAddStretchModal: (open: boolean) => void;
  stretchForm: AddCartaPorteStretchDto;
  setStretchForm: React.Dispatch<React.SetStateAction<AddCartaPorteStretchDto>>;
  handleAddStretch: (e?: React.FormEvent) => Promise<void>;

  showAddGoodModal: boolean;
  setShowAddGoodModal: (open: boolean) => void;
  goodForm: AddCartaPorteGoodItemDto;
  setGoodForm: React.Dispatch<React.SetStateAction<AddCartaPorteGoodItemDto>>;
  handleAddGood: (e?: React.FormEvent) => Promise<void>;

  loading: boolean;
}

export const CartaPorte31DetailModals: React.FC<CartaPorte31DetailModalsProps> = ({
  showAddLocationModal,
  setShowAddLocationModal,
  locationForm,
  setLocationForm,
  handleAddLocation,
  showAddStretchModal,
  setShowAddStretchModal,
  stretchForm,
  setStretchForm,
  handleAddStretch,
  showAddGoodModal,
  setShowAddGoodModal,
  goodForm,
  setGoodForm,
  handleAddGood,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showAddLocationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddLocationModal(false)}
          title={t('Agregar Parada / Ubicación a la Ruta')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddLocationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={() => handleAddLocation()}
              >
                Agregar Parada
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tipo de Parada"
                value={locationForm.locationType}
                onChange={(val) => setLocationForm({ ...locationForm, locationType: val as CartaPorteLocationType })}
                options={[
                  { value: 'Origen', label: 'Origen' },
                  { value: 'DestinoIntermedio', label: 'Destino Intermedio (Escala)' },
                  { value: 'DestinoFinal', label: 'Destino Final' },
                ]}
              />

              <VortexInput
                label="ID Ubicación SAT"
                value={locationForm.locationIdSat}
                onChange={(val) => setLocationForm({ ...locationForm, locationIdSat: val.toUpperCase() })}
                placeholder="OR000001 / DE000001"
                required
              />
            </div>

            <VortexInput
              label="Nombre Ubicación"
              value={locationForm.locationName}
              onChange={(val) => setLocationForm({ ...locationForm, locationName: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="RFC Receptor / Destinatario"
                value={locationForm.rfcRemitenteDestinatario}
                onChange={(val) => setLocationForm({ ...locationForm, rfcRemitenteDestinatario: val.toUpperCase() })}
                required
              />

              <VortexInput
                label={t('Razón Social')}
                value={locationForm.nombreRemitenteDestinatario}
                onChange={(val) => setLocationForm({ ...locationForm, nombreRemitenteDestinatario: val })}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Código Postal')}
                value={locationForm.postalCode}
                onChange={(val) => setLocationForm({ ...locationForm, postalCode: val })}
                required
              />

              <VortexInput
                label="Estado SAT"
                value={locationForm.state}
                onChange={(val) => setLocationForm({ ...locationForm, state: val.toUpperCase() })}
                required
              />

              <VortexInput
                label="Ciudad / Municipio"
                value={locationForm.city}
                onChange={(val) => setLocationForm({ ...locationForm, city: val })}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Distancia Anterior (km)"
                type="number"
                value={String(locationForm.distanceKmFromPrevious)}
                onChange={(val) => setLocationForm({ ...locationForm, distanceKmFromPrevious: Number(val) })}
              />

              <VortexInput
                label={t('Latitud GPS')}
                type="number"
                value={locationForm.latitude !== undefined ? String(locationForm.latitude) : ''}
                onChange={(val) => setLocationForm({ ...locationForm, latitude: Number(val) })}
              />

              <VortexInput
                label={t('Longitud GPS')}
                type="number"
                value={locationForm.longitude !== undefined ? String(locationForm.longitude) : ''}
                onChange={(val) => setLocationForm({ ...locationForm, longitude: Number(val) })}
              />
            </div>
          </div>
        </VortexModal>
      )}

      {showAddStretchModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddStretchModal(false)}
          title={t('Agregar Tramo de Jurisdicción Federal')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddStretchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={() => handleAddStretch()}
              >
                Guardar Tramo
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Origen Tramo"
                value={stretchForm.originLocationName}
                onChange={(val) => setStretchForm({ ...stretchForm, originLocationName: val })}
                required
              />

              <VortexInput
                label="Destino Tramo"
                value={stretchForm.destinationLocationName}
                onChange={(val) => setStretchForm({ ...stretchForm, destinationLocationName: val })}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Distancia (km)')}
                type="number"
                value={String(stretchForm.distanceKm)}
                onChange={(val) => setStretchForm({ ...stretchForm, distanceKm: Number(val) })}
                required
              />

              <VortexInput
                label="Carretera SCT"
                value={stretchForm.highwayCode || ''}
                onChange={(val) => setStretchForm({ ...stretchForm, highwayCode: val.toUpperCase() })}
                placeholder="MEX-057D"
              />

              <VortexInput
                label="Tiempo (min)"
                type="number"
                value={String(stretchForm.estimatedTravelTimeMinutes)}
                onChange={(val) => setStretchForm({ ...stretchForm, estimatedTravelTimeMinutes: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Costo Estimado Peaje (MXN)"
                type="number"
                value={String(stretchForm.expectedTollCostMxn)}
                onChange={(val) => setStretchForm({ ...stretchForm, expectedTollCostMxn: Number(val) })}
              />

              <VortexInput
                label="Número de Casetas"
                type="number"
                value={String(stretchForm.tollsCount)}
                onChange={(val) => setStretchForm({ ...stretchForm, tollsCount: Number(val) })}
              />
            </div>
          </div>
        </VortexModal>
      )}

      {showAddGoodModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAddGoodModal(false)}
          title={t('Agregar Mercancía SAT / HazMat')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAddGoodModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={() => handleAddGood()}
              >
                Guardar Mercancía
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Clave Producto/Servicio SAT"
                value={goodForm.satProductServiceCode}
                onChange={(val) => setGoodForm({ ...goodForm, satProductServiceCode: val })}
                placeholder="50202200 / 15101506"
                required
              />

              <VortexInput
                label="Clave Unidad SAT"
                value={goodForm.satUnitCode}
                onChange={(val) => setGoodForm({ ...goodForm, satUnitCode: val.toUpperCase() })}
                placeholder={t('H87 / KGM / LTR')}
                required
              />
            </div>

            <VortexInput
              label="Descripción de la Mercancía"
              value={goodForm.description}
              onChange={(val) => setGoodForm({ ...goodForm, description: val })}
              required
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Cantidad')}
                type="number"
                value={String(goodForm.quantity)}
                onChange={(val) => setGoodForm({ ...goodForm, quantity: Number(val) })}
                required
              />

              <VortexInput
                label="Peso (kg)"
                type="number"
                value={String(goodForm.weightKg)}
                onChange={(val) => setGoodForm({ ...goodForm, weightKg: Number(val) })}
                required
              />

              <VortexInput
                label="Valor Estimado (MXN)"
                type="number"
                value={String(goodForm.estimatedValueMxn)}
                onChange={(val) => setGoodForm({ ...goodForm, estimatedValueMxn: Number(val) })}
                required
              />
            </div>

            <div className="pt-1">
              <VortexCheckbox
                checked={goodForm.isHazardousMaterial}
                onChange={(checked) => setGoodForm({ ...goodForm, isHazardousMaterial: checked })}
                label="¿Es Material Peligroso (HazMat SCT/NOM-002)?"
              />
            </div>

            {goodForm.isHazardousMaterial && (
              <div className="grid grid-cols-2 gap-3 p-3 bg-[color:var(--vtx-semanticWarnBg)] border border-[color:var(--vtx-semanticWarnBorder)] rounded-lg">
                <VortexInput
                  label="Clave HazMat (ej. UN1203)"
                  value={goodForm.hazMatCode || ''}
                  onChange={(val) => setGoodForm({ ...goodForm, hazMatCode: val.toUpperCase() })}
                  placeholder="UN1203"
                  required
                />

                <VortexSelect
                  label="Grupo Embalaje SAT"
                  value={goodForm.hazMatPackagingGroup || 'I'}
                  onChange={(val) => setGoodForm({ ...goodForm, hazMatPackagingGroup: val })}
                  options={[
                    { value: 'I', label: 'I - Gran Peligro' },
                    { value: 'II', label: 'II - Mediano Peligro' },
                    { value: 'III', label: 'III - Menor Peligro' },
                  ]}
                />
              </div>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
