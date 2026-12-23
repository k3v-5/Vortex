import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { CountryDto, StateProvinceDto } from './types';
import { PlusCircle } from 'lucide-react';

interface CountriesAndStatesTabProps {
  countries: CountryDto[];
  selectedCountryCode: string;
  onSelectCountryCode: (code: string) => void;
  filteredStates: StateProvinceDto[];
  stateColumns: VortexDataTableColumn<StateProvinceDto>[];
  onOpenCountryModal: () => void;
  onOpenStateModal: () => void;
}

export const CountriesAndStatesTab: React.FC<CountriesAndStatesTabProps> = ({
  countries,
  selectedCountryCode,
  onSelectCountryCode,
  filteredStates,
  stateColumns,
  onOpenCountryModal,
  onOpenStateModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <VortexBlockShell
        businessRulesKey="fleet"
        title={t('Catálogo de Países (ISO 3166-1)')}
        subtitle="Nomenclatura internacional y claves aduanales"
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenCountryModal}
          >
            Nuevo País
          </VortexButton>
        }
      >
        <div className="divide-y divide-[var(--vtx-borderDefault)] max-h-[600px] overflow-y-auto">
          {countries.map((c) => (
            <div
              key={c.id}
              onClick={() => onSelectCountryCode(c.code)}
              className={`p-3.5 flex items-center justify-between cursor-pointer transition-colors ${
                selectedCountryCode === c.code
                  ? 'bg-[var(--vtx-bgSubtle)] border-l-4 border-[var(--vtx-accentPrimary)]'
                  : 'hover:bg-[var(--vtx-bgElevated)]'
              }`}
            >
              <div className="space-y-1">
                <div className="flex items-center gap-2">
                  <span className="font-semibold text-sm text-[var(--vtx-textPrimary)]">{c.name}</span>
                  <VortexCopyChip value={c.code} />
                </div>
                <div className="text-xs text-[var(--vtx-textSecondary)]">
                  ISO-2: {c.iso2Code} | Prefijo: {c.phonePrefix} | Moneda: {c.currencyCode}
                </div>
              </div>
              <VortexStatusBadge
                status={c.isActive ? 'ACTIVO' : 'INACTIVO'}
                labelOverride={c.isActive ? 'Activo' : 'Inactivo'}
              />
            </div>
          ))}
        </div>
      </VortexBlockShell>

      <div className="lg:col-span-2">
        <VortexBlockShell
          title={`Entidades Federativas de ${selectedCountryCode}`}
          subtitle={t('Claves fiscales de Entidades Federativas y códigos de enlace de fabricante (Nissan)')}
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              icon={PlusCircle}
              onClick={onOpenStateModal}
            >
              Nuevo Estado
            </VortexButton>
          }
        >
          <VortexDataTable
            columns={stateColumns}
            data={filteredStates}
            emptyMessage={`No hay estados o provincias dados de alta para el país ${selectedCountryCode}.`}
          />
        </VortexBlockShell>
      </div>
    </div>
  );
};
