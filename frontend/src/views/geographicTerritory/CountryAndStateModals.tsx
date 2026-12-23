import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  CountryDto,
  CreateCountryRequest,
  CreateStateProvinceRequest,
  CreatePostalCodeSettlementRequest,
} from './types';

interface CountryModalProps {
  isOpen: boolean;
  onClose: () => void;
  countryForm: CreateCountryRequest;
  setCountryForm: React.Dispatch<React.SetStateAction<CreateCountryRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const CountryModal: React.FC<CountryModalProps> = ({
  isOpen,
  onClose,
  countryForm,
  setCountryForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Nuevo País (ISO 3166-1)"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código ISO 3 (SAT)
            </label>
            <VortexInput
              maxLength={3}
              value={countryForm.code}
              onChange={(val) => setCountryForm({ ...countryForm, code: val.toUpperCase() })}
              placeholder="MEX"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código ISO 2
            </label>
            <VortexInput
              maxLength={2}
              value={countryForm.iso2Code}
              onChange={(val) => setCountryForm({ ...countryForm, iso2Code: val.toUpperCase() })}
              placeholder="MX"
            />
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Nombre Oficial
          </label>
          <VortexInput
            value={countryForm.name}
            onChange={(val) => setCountryForm({ ...countryForm, name: val })}
            placeholder={t('México')}
          />
        </div>
        <div className="grid grid-cols-3 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Continente
            </label>
            <VortexInput
              value={countryForm.continent}
              onChange={(val) => setCountryForm({ ...countryForm, continent: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Prefijo Telefónico
            </label>
            <VortexInput
              value={countryForm.phonePrefix}
              onChange={(val) => setCountryForm({ ...countryForm, phonePrefix: val })}
              placeholder="+52"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Moneda Oficial
            </label>
            <VortexInput
              value={countryForm.currencyCode}
              onChange={(val) => setCountryForm({ ...countryForm, currencyCode: val.toUpperCase() })}
              placeholder="MXN"
            />
          </div>
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar País
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface StateModalProps {
  isOpen: boolean;
  onClose: () => void;
  stateForm: CreateStateProvinceRequest;
  setStateForm: React.Dispatch<React.SetStateAction<CreateStateProvinceRequest>>;
  countries: CountryDto[];
  onSubmit: (e: React.FormEvent) => void;
}

export const StateModal: React.FC<StateModalProps> = ({
  isOpen,
  onClose,
  stateForm,
  setStateForm,
  countries,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Entidad Federativa"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              País Perteneciente
            </label>
            <VortexSelect
              value={stateForm.countryCode}
              onChange={(val) => {
                const sel = countries.find((c) => c.code === val);
                setStateForm({
                  ...stateForm,
                  countryCode: String(val),
                  countryId: sel ? sel.id : 1,
                });
              }}
              options={countries.map((c) => ({
                value: c.code,
                label: `${c.name} (${c.code})`,
              }))}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Clave SAT Estado
            </label>
            <VortexInput
              maxLength={3}
              value={stateForm.satStateCode}
              onChange={(val) => setStateForm({ ...stateForm, satStateCode: val.toUpperCase() })}
              placeholder="NLE"
            />
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Nombre de la Entidad
          </label>
          <VortexInput
            value={stateForm.name}
            onChange={(val) => setStateForm({ ...stateForm, name: val })}
            placeholder="Nuevo León"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Ciudad Capital
            </label>
            <VortexInput
              value={stateForm.capitalCity}
              onChange={(val) => setStateForm({ ...stateForm, capitalCity: val })}
              placeholder="Monterrey"
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código Nissan (Opcional)
            </label>
            <VortexInput
              value={stateForm.nissanCode}
              onChange={(val) => setStateForm({ ...stateForm, nissanCode: val.toUpperCase() })}
              placeholder="NL"
            />
          </div>
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Entidad
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface SettlementModalProps {
  isOpen: boolean;
  onClose: () => void;
  settlementForm: CreatePostalCodeSettlementRequest;
  setSettlementForm: React.Dispatch<React.SetStateAction<CreatePostalCodeSettlementRequest>>;
  onSubmit: (e: React.FormEvent) => void;
}

export const SettlementModal: React.FC<SettlementModalProps> = ({
  isOpen,
  onClose,
  settlementForm,
  setSettlementForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Registrar Asentamiento / Colonia SEPOMEX"
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Código Postal (5 dígitos)
            </label>
            <VortexInput
              maxLength={5}
              value={settlementForm.postalCode}
              onChange={(val) => setSettlementForm({ ...settlementForm, postalCode: val })}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Clave Colonia SAT
            </label>
            <VortexInput
              value={settlementForm.satColoniaCode}
              onChange={(val) => setSettlementForm({ ...settlementForm, satColoniaCode: val })}
              placeholder="0001"
            />
          </div>
        </div>
        <div>
          <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
            Nombre del Asentamiento / Colonia
          </label>
          <VortexInput
            value={settlementForm.settlementName}
            onChange={(val) => setSettlementForm({ ...settlementForm, settlementName: val })}
            placeholder="Centro"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Tipo Asentamiento
            </label>
            <VortexSelect
              value={settlementForm.settlementType}
              onChange={(val) => setSettlementForm({ ...settlementForm, settlementType: String(val) })}
              options={[
                { value: 'Colonia', label: 'Colonia' },
                { value: 'Fraccionamiento', label: 'Fraccionamiento' },
                { value: 'Parque Industrial', label: 'Parque Industrial' },
                { value: 'Barrio', label: 'Barrio' },
                { value: 'Ejido', label: 'Ejido' },
              ]}
            />
          </div>
          <div>
            <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
              Zona
            </label>
            <VortexSelect
              value={settlementForm.zoneType}
              onChange={(val) => setSettlementForm({ ...settlementForm, zoneType: String(val) })}
              options={[
                { value: 'Urbana', label: 'Urbana' },
                { value: 'Semiurbana', label: 'Semiurbana' },
                { value: 'Rural', label: 'Rural' },
              ]}
            />
          </div>
        </div>
        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="ghost" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Asentamiento
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
