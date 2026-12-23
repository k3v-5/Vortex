import React from 'react';
import { Radio, Trash2, Activity, Disc, Layers, Search, Plus } from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import type {
  TireRfidPairingDto,
  TireDismountRecordDto,
  TireAxleWearAnalysisDto,
  TireCasingRetreadEvaluationDto,
  TireConditionCatalogDto,
  TireSizeSpecificationCatalogDto,
  TireDamageTypeCatalogDto,
  TireBrandModelCatalogDto,
} from '../../types/modular-engine';
import {
  getRfidColumns,
  dismountColumns,
} from './advancedTireRfidColumns';
import {
  axleWearColumns,
  casingEvalColumns,
} from './advancedTireRfidWearAndCasingColumns';
import {
  conditionColumns,
  sizeColumns,
  damageColumns,
  brandColumns,
} from './advancedTireRfidCatalogColumns';

interface AdvancedTireRfidTabsProps {
  activeTab: 'rfid' | 'dismounts' | 'axle_wear' | 'casing_eval' | 'catalogs';
  setActiveTab: (tab: 'rfid' | 'dismounts' | 'axle_wear' | 'casing_eval' | 'catalogs') => void;

  rfidFilter: string;
  setRfidFilter: (val: string) => void;
  filteredRfid: TireRfidPairingDto[];
  onOpenPairingModal: () => void;
  onSimulateScan: (rfid: TireRfidPairingDto) => void;

  dismountFilter: string;
  setDismountFilter: (val: string) => void;
  filteredDismounts: TireDismountRecordDto[];
  onOpenDismountModal: () => void;

  axleFilter: string;
  setAxleFilter: (val: string) => void;
  filteredAxleWear: TireAxleWearAnalysisDto[];
  onOpenAxleWearModal: () => void;

  casingFilter: string;
  setCasingFilter: (val: string) => void;
  filteredCasings: TireCasingRetreadEvaluationDto[];
  onOpenCasingModal: () => void;

  catalogSubTab: 'conditions' | 'sizes' | 'damages' | 'brands';
  setCatalogSubTab: (tab: 'conditions' | 'sizes' | 'damages' | 'brands') => void;
  conditions: TireConditionCatalogDto[];
  sizes: TireSizeSpecificationCatalogDto[];
  damageTypes: TireDamageTypeCatalogDto[];
  brands: TireBrandModelCatalogDto[];
}

export const AdvancedTireRfidTabs: React.FC<AdvancedTireRfidTabsProps> = ({
  activeTab,
  setActiveTab,
  rfidFilter,
  setRfidFilter,
  filteredRfid,
  onOpenPairingModal,
  onSimulateScan,
  dismountFilter,
  setDismountFilter,
  filteredDismounts,
  onOpenDismountModal,
  axleFilter,
  setAxleFilter,
  filteredAxleWear,
  onOpenAxleWearModal,
  casingFilter,
  setCasingFilter,
  filteredCasings,
  onOpenCasingModal,
  catalogSubTab,
  setCatalogSubTab,
  conditions,
  sizes,
  damageTypes,
  brands,
}) => {
  const { t: vt } = useVortexI18n();
  const rfidCols = getRfidColumns({ onSimulateScan });

  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[color:var(--vtx-borderDefault)] shadow-sm overflow-hidden">
      <VortexTabs
        tabs={[
          { id: 'rfid', label: 'Padrón RFID & Llantas', icon: Radio },
          { id: 'dismounts', label: 'Desmontajes & Disposición', icon: Trash2 },
          { id: 'axle_wear', label: 'Desgaste por Eje & Alineación', icon: Activity },
          { id: 'casing_eval', label: 'Evaluación de Cascos (Bandag/MRT)', icon: Disc },
          { id: 'catalogs', label: 'Catálogos Técnicos', icon: Layers },
        ]}
        activeTab={activeTab}
        onChange={(t) => setActiveTab(t as any)}
      />

      <div className="p-6">
        {activeTab === 'rfid' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-stretch sm:items-center gap-3">
              <div className="flex-1">
                <VortexInput
                  value={rfidFilter}
                  onChange={setRfidFilter}
                  placeholder={vt('Filtrar por código de llanta, EPC Hex o ubicación de arco...')}
                  leadingIcon={Search}
                  size="sm"
                />
              </div>
              <VortexButton
                variant="primary"
                onClick={onOpenPairingModal}
                icon={Plus}
              >
                Emparejar Chip RFID
              </VortexButton>
            </div>

            <VortexDataTable
              columns={rfidCols}
              data={filteredRfid}
              rowKey="id"
              emptyMessage="No se encontraron microchips RFID emparejados."
            />
          </div>
        )}

        {activeTab === 'dismounts' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-stretch sm:items-center gap-3">
              <div className="flex-1">
                <VortexInput
                  value={dismountFilter}
                  onChange={setDismountFilter}
                  placeholder={vt('Buscar por folio, llanta o número económico...')}
                  leadingIcon={Search}
                  size="sm"
                />
              </div>
              <VortexButton
                variant="primary"
                onClick={onOpenDismountModal}
                icon={Plus}
              >
                Registrar Desmontaje
              </VortexButton>
            </div>

            <VortexDataTable
              columns={dismountColumns}
              data={filteredDismounts}
              rowKey="id"
              emptyMessage="No se encontraron registros de desmontaje."
            />
          </div>
        )}

        {activeTab === 'axle_wear' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-stretch sm:items-center gap-3">
              <div className="flex-1">
                <VortexInput
                  value={axleFilter}
                  onChange={setAxleFilter}
                  placeholder={vt('Filtrar por folio, unidad o diagnóstico mecánico...')}
                  leadingIcon={Search}
                  size="sm"
                />
              </div>
              <VortexButton
                variant="primary"
                onClick={onOpenAxleWearModal}
                icon={Plus}
              >
                Nueva Inspección de Eje
              </VortexButton>
            </div>

            <VortexDataTable
              columns={axleWearColumns}
              data={filteredAxleWear}
              rowKey="id"
              emptyMessage="No se encontraron análisis de desgaste por eje."
            />
          </div>
        )}

        {activeTab === 'casing_eval' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-stretch sm:items-center gap-3">
              <div className="flex-1">
                <VortexInput
                  value={casingFilter}
                  onChange={setCasingFilter}
                  placeholder={vt('Buscar por folio, serial DOT, llanta o veredicto...')}
                  leadingIcon={Search}
                  size="sm"
                />
              </div>
              <VortexButton
                variant="primary"
                onClick={onOpenCasingModal}
                icon={Plus}
              >
                Evaluar Casco en Planta
              </VortexButton>
            </div>

            <VortexDataTable
              columns={casingEvalColumns}
              data={filteredCasings}
              rowKey="id"
              emptyMessage="No se encontraron evaluaciones de cascos."
            />
          </div>
        )}

        {activeTab === 'catalogs' && (
          <div className="space-y-4">
            <VortexTabs
              tabs={[
                { id: 'conditions', label: `Condiciones Operativas (${conditions.length})` },
                { id: 'sizes', label: `Medidas & Capacidad (${sizes.length})` },
                { id: 'damages', label: `Averías TMC RP 216 (${damageTypes.length})` },
                { id: 'brands', label: `Marcas & Modelos (${brands.length})` },
              ]}
              activeTab={catalogSubTab}
              onChange={(t) => setCatalogSubTab(t as any)}
            />

            {catalogSubTab === 'conditions' && (
              <VortexDataTable
                columns={conditionColumns}
                data={conditions}
                rowKey="id"
                emptyMessage="No se encontraron condiciones operativas."
              />
            )}

            {catalogSubTab === 'sizes' && (
              <VortexDataTable
                columns={sizeColumns}
                data={sizes}
                rowKey="id"
                emptyMessage="No se encontraron especificaciones de medidas."
              />
            )}

            {catalogSubTab === 'damages' && (
              <VortexDataTable
                columns={damageColumns}
                data={damageTypes}
                rowKey="id"
                emptyMessage="No se encontraron tipos de avería."
              />
            )}

            {catalogSubTab === 'brands' && (
              <VortexDataTable
                columns={brandColumns}
                data={brands}
                rowKey="id"
                emptyMessage="No se encontraron marcas de llantas."
              />
            )}
          </div>
        )}
      </div>
    </div>
  );
};
