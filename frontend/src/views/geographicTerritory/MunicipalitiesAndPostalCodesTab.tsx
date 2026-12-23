import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { MunicipalityDto, PostalCodeLookupResultDto } from './types';
import { Search, PlusCircle, CheckCircle2 } from 'lucide-react';

interface MunicipalitiesAndPostalCodesTabProps {
  postalSearch: string;
  setPostalSearch: (val: string) => void;
  onLookupPostal: () => void;
  lookupLoading: boolean;
  lookupResult: PostalCodeLookupResultDto | null;
  municipalities: MunicipalityDto[];
  municipalityColumns: VortexDataTableColumn<MunicipalityDto>[];
  onOpenSettlementModal: () => void;
}

export const MunicipalitiesAndPostalCodesTab: React.FC<MunicipalitiesAndPostalCodesTabProps> = ({
  postalSearch,
  setPostalSearch,
  onLookupPostal,
  lookupLoading,
  lookupResult,
  municipalities,
  municipalityColumns,
  onOpenSettlementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Buscador Directo SEPOMEX / Catálogo SAT Códigos Postales')}
        subtitle={t('Consulta en línea de asignación de Entidad, Municipio y Colonias oficiales')}
      >
        <div className="flex flex-col md:flex-row gap-3 items-end p-4 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
          <div className="flex-1 space-y-1">
            <label className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)]">
              Código Postal (5 dígitos)
            </label>
            <VortexInput
              maxLength={5}
              value={postalSearch}
              onChange={(val) => setPostalSearch(val)}
              placeholder={t('Ej. 64000, 88280, 01000')}
            />
          </div>
          <VortexButton
            variant="primary"
            onClick={onLookupPostal}
            loading={lookupLoading} disabled={lookupLoading}
            icon={Search}
          >
            Consultar SEPOMEX
          </VortexButton>
        </div>

        {lookupResult && (
          <div className="mt-4 p-4 rounded-lg bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] space-y-3">
            <div className="flex items-center gap-2 text-[var(--vtx-semanticOkText)] font-semibold text-sm">
              <CheckCircle2 className="w-4 h-4" />
              Resultado Homologado de Código Postal
            </div>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-sm">
              <div>
                <span className="text-xs text-[var(--vtx-textSecondary)] block">Estado:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {lookupResult.stateProvinceName} ({lookupResult.stateProvinceCode})
                </span>
              </div>
              <div>
                <span className="text-xs text-[var(--vtx-textSecondary)] block">Municipio:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {lookupResult.municipalityName}
                </span>
              </div>
              <div>
                <span className="text-xs text-[var(--vtx-textSecondary)] block">Colonias Registradas:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {lookupResult.settlements.length} asentamientos
                </span>
              </div>
            </div>
            <div>
              <span className="text-xs text-[var(--vtx-textSecondary)] block mb-2">
                Asentamientos / Colonias Disponibles:
              </span>
              <div className="flex flex-wrap gap-2">
                {lookupResult.settlements.map((col, idx) => (
                  <span
                    key={idx}
                    className="px-2.5 py-1 text-xs rounded-full bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)]"
                  >
                    {col}
                  </span>
                ))}
              </div>
            </div>
          </div>
        )}
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Municipios y Demarcaciones Territoriales Homologadas')}
        subtitle={t('Clasificación oficial INEGI y demarcaciones SAT')}
        headerExtra={
          <VortexButton
            variant="primary"
            size="sm"
            icon={PlusCircle}
            onClick={onOpenSettlementModal}
          >
            Nuevo Asentamiento
          </VortexButton>
        }
      >
        <VortexDataTable
          columns={municipalityColumns}
          data={municipalities}
          emptyMessage="No hay municipios registrados."
        />
      </VortexBlockShell>
    </div>
  );
};
