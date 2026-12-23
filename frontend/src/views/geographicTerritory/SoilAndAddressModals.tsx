import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateSoilTerrainTypeRequest,
  CreateGeographicAddressRequest,
} from './types';

interface SoilModalProps {
  isOpen: boolean;
  onClose: () => void;
  soilForm: CreateSoilTerrainTypeRequest;
  setSoilForm: React.Dispatch<React.SetStateAction<CreateSoilTerrainTypeRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const SoilModal: React.FC<SoilModalProps> = ({
  isOpen,
  onClose,
  soilForm,
  setSoilForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Tipo de Suelo y Terreno"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código de Suelo
            </label>
            <VortexInput
              value={soilForm.code}
              onChange={(val) => setSoilForm({ ...soilForm, code: val.toUpperCase() })}
              placeholder="SUELO-TERR"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Categoría de Terreno
            </label>
            <VortexInput
              value={soilForm.terrainCategory}
              onChange={(val) => setSoilForm({ ...soilForm, terrainCategory: val })}
              placeholder="Terracería / Arcilla"
            />
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Descripción Operativa
          </label>
          <VortexInput
            value={soilForm.description}
            onChange={(val) => setSoilForm({ ...soilForm, description: val })}
            placeholder={t('Camino no pavimentado con grava suelta')}
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Factor Resistencia Rodamiento
            </label>
            <VortexInput
              type="number"
              step="0.05"
              value={String(soilForm.rollingResistanceFactor)}
              onChange={(val) => setSoilForm({ ...soilForm, rollingResistanceFactor: parseFloat(val) || 1 })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Impacto Desgaste Neumáticos
            </label>
            <VortexInput
              type="number"
              step="0.05"
              value={String(soilForm.tireWearImpactFactor)}
              onChange={(val) => setSoilForm({ ...soilForm, tireWearImpactFactor: parseFloat(val) || 1 })}
            />
          </div>
        </div>
        <div className="pt-2">
          <VortexCheckbox
            checked={soilForm.requiresAllTerrainTractor}
            onChange={(checked) => setSoilForm({ ...soilForm, requiresAllTerrainTractor: checked })}
            label="Requiere Tractocamión Todo Terreno (Tracción 6x4 reforzada)"
          />
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Tipo de Suelo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AddressModalProps {
  isOpen: boolean;
  onClose: () => void;
  addressForm: CreateGeographicAddressRequest;
  setAddressForm: React.Dispatch<React.SetStateAction<CreateGeographicAddressRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const AddressModal: React.FC<AddressModalProps> = ({
  isOpen,
  onClose,
  addressForm,
  setAddressForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Dirección Georreferenciada & Patio"
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-3 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Entidad Destino
            </label>
            <VortexSelect
              value={addressForm.targetEntity}
              onChange={(val) => setAddressForm({ ...addressForm, targetEntity: String(val) })}
              options={[
                { value: 'PATIO', label: 'Patio' },
                { value: 'CLIENTE', label: 'Cliente' },
                { value: 'TERMINAL', label: 'Terminal' },
                { value: 'DISTRIBUIDOR', label: 'Distribuidor' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              ID Entidad Destino
            </label>
            <VortexInput
              type="number"
              value={String(addressForm.targetEntityId)}
              onChange={(val) => setAddressForm({ ...addressForm, targetEntityId: parseInt(val) || 1 })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Tipo Dirección
            </label>
            <VortexInput
              value={addressForm.addressType}
              onChange={(val) => setAddressForm({ ...addressForm, addressType: val })}
              placeholder="Patio de Maniobras Principal"
            />
          </div>
        </div>
        <div className="grid grid-cols-3 gap-4">
          <div className="col-span-2">
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Calle
            </label>
            <VortexInput
              value={addressForm.street}
              onChange={(val) => setAddressForm({ ...addressForm, street: val })}
              placeholder="Av. Manuel L. Barragán"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              No. Exterior
            </label>
            <VortexInput
              value={addressForm.exteriorNumber}
              onChange={(val) => setAddressForm({ ...addressForm, exteriorNumber: val })}
              placeholder="4500"
            />
          </div>
        </div>
        <div className="grid grid-cols-3 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              
              {t('Código Postal')}
            </label>
            <VortexInput
              maxLength={5}
              value={addressForm.postalCode}
              onChange={(val) => setAddressForm({ ...addressForm, postalCode: val })}
              placeholder="64290"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Colonia / Asentamiento
            </label>
            <VortexInput
              value={addressForm.settlementName}
              onChange={(val) => setAddressForm({ ...addressForm, settlementName: val })}
              placeholder="Industrial"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Municipio
            </label>
            <VortexInput
              value={addressForm.municipalityName}
              onChange={(val) => setAddressForm({ ...addressForm, municipalityName: val })}
              placeholder="Monterrey"
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Latitud WGS84
            </label>
            <VortexInput
              type="number"
              step="any"
              value={String(addressForm.latitude)}
              onChange={(val) => setAddressForm({ ...addressForm, latitude: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Longitud WGS84
            </label>
            <VortexInput
              type="number"
              step="any"
              value={String(addressForm.longitude)}
              onChange={(val) => setAddressForm({ ...addressForm, longitude: parseFloat(val) || 0 })}
            />
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Instrucciones de Acceso Logístico
          </label>
          <VortexTextarea
            rows={2}
            value={addressForm.deliveryAccessNotes}
            onChange={(val) => setAddressForm({ ...addressForm, deliveryAccessNotes: val })}
            placeholder={t('Ingreso exclusivo por Portón 3. Requiere equipo de protección personal (EPP).')}
          />
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Dirección
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
