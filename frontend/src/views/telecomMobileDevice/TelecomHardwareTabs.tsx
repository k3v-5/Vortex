import React from 'react';
import {
  VortexInput,
  VortexSelect,
  VortexStatusBadge,
  VortexEmptyState,
  VortexDataTable,
  type VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type {
  TelecomTabKey,
  TelecomAssignmentDto,
  TelecomMobileDeviceDto,
  TelecomSimCardDto,
  TelecomAccessoryDto,
} from './types';

interface TelecomHardwareTabsProps {
  activeTab: TelecomTabKey;
  filteredAssignments: TelecomAssignmentDto[];
  assignmentColumns: VortexDataTableColumn<TelecomAssignmentDto>[];
  assignmentSearch: string;
  setAssignmentSearch: (val: string) => void;
  assignmentStatusFilter: string;
  setAssignmentStatusFilter: (val: string) => void;

  filteredDevices: TelecomMobileDeviceDto[];
  deviceSearch: string;
  setDeviceSearch: (val: string) => void;
  deviceStatusFilter: string;
  setDeviceStatusFilter: (val: string) => void;

  filteredSims: TelecomSimCardDto[];
  simColumns: VortexDataTableColumn<TelecomSimCardDto>[];
  simSearch: string;
  setSimSearch: (val: string) => void;

  accessories: TelecomAccessoryDto[];
  accessoryColumns: VortexDataTableColumn<TelecomAccessoryDto>[];
}

export const TelecomHardwareTabs: React.FC<TelecomHardwareTabsProps> = ({
  activeTab,
  filteredAssignments,
  assignmentColumns,
  assignmentSearch,
  setAssignmentSearch,
  assignmentStatusFilter,
  setAssignmentStatusFilter,
  filteredDevices,
  deviceSearch,
  setDeviceSearch,
  deviceStatusFilter,
  setDeviceStatusFilter,
  filteredSims,
  simColumns,
  simSearch,
  setSimSearch,
  accessories,
  accessoryColumns,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'assignments' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-4 items-center justify-between">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por folio, operador, IMEI o teléfono...')}
                value={assignmentSearch}
                onChange={(val) => setAssignmentSearch(val)}
              />
            </div>
            <div className="w-full sm:w-48">
              <VortexSelect
                value={assignmentStatusFilter}
                onChange={(val) => setAssignmentStatusFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos los estatus' },
                  { value: 'ACTIVA', label: 'ACTIVA' },
                  { value: 'DEVUELTO', label: 'DEVUELTO' },
                ]}
              />
            </div>
          </div>

          {filteredAssignments.length === 0 ? (
            <VortexEmptyState
              title="Sin asignaciones registradas"
              description="No se encontraron asignaciones que coincidan con los filtros seleccionados."
            />
          ) : (
            <VortexDataTable<TelecomAssignmentDto>
              data={filteredAssignments}
              columns={assignmentColumns}
              emptyMessage="No se encontraron asignaciones."
            />
          )}
        </div>
      )}

      {activeTab === 'devices' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-4 items-center justify-between">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por IMEI, serie, marca o modelo...')}
                value={deviceSearch}
                onChange={(val) => setDeviceSearch(val)}
              />
            </div>
            <div className="w-full sm:w-56">
              <VortexSelect
                value={deviceStatusFilter}
                onChange={(val) => setDeviceStatusFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos' },
                  { value: 'InStock', label: 'En Stock / Disponible' },
                  { value: 'Assigned', label: 'Asignado' },
                  { value: 'InRepair', label: 'En Mantenimiento' },
                ]}
              />
            </div>
          </div>

          {filteredDevices.length === 0 ? (
            <VortexEmptyState
              title="Sin terminales registradas"
              description="No hay terminales móviles que coincidan con la búsqueda."
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {filteredDevices.map((dev) => (
                <div
                  key={dev.id}
                  className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-3 relative overflow-hidden"
                >
                  <div className="flex items-start justify-between">
                    <div>
                      <div className="font-semibold text-[var(--vtx-textPrimary)] text-base">
                        {dev.brand} {dev.model}
                      </div>
                      <div className="text-xs font-mono text-[var(--vtx-accentPrimary)] mt-0.5">
                        IMEI: {dev.imei}
                      </div>
                    </div>
                    <VortexStatusBadge
                      status={dev.status === 'InStock' ? 'ACTIVE' : dev.status === 'Assigned' ? 'WARNING' : 'ERROR'}
                      labelOverride={dev.status === 'InStock' ? 'DISPONIBLE' : dev.status === 'Assigned' ? 'ASIGNADO' : dev.status}
                    />
                  </div>

                  <div className="grid grid-cols-2 gap-2 text-xs pt-2 border-t border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]">
                    <div>
                      <span className="block font-medium text-[var(--vtx-textPrimary)]">{t('Serie:')}</span>
                      <span className="font-mono">{dev.serialNumber || 'N/A'}</span>
                    </div>
                    <div>
                      <span className="block font-medium text-[var(--vtx-textPrimary)]">Memoria:</span>
                      <span>{dev.ramMemory} / {dev.storageCapacity}</span>
                    </div>
                    <div>
                      <span className="block font-medium text-[var(--vtx-textPrimary)]">Costo:</span>
                      <span>${dev.purchaseCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</span>
                    </div>
                    <div>
                      <span className="block font-medium text-[var(--vtx-textPrimary)]">Protección:</span>
                      <span>{dev.hasRuggedCase ? 'Uso Rudo' : 'Estándar'}</span>
                    </div>
                  </div>

                  {dev.notes && (
                    <div className="text-xs text-[var(--vtx-textSecondary)] italic border-t border-[var(--vtx-borderDefault)] pt-2">
                      "{dev.notes}"
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      )}

      {activeTab === 'sims' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-4 items-center justify-between">
            <div className="w-full sm:w-80">
              <VortexInput
                placeholder={t('Buscar por teléfono, ICCID SIM u operador...')}
                value={simSearch}
                onChange={(val) => setSimSearch(val)}
              />
            </div>
          </div>

          {filteredSims.length === 0 ? (
            <VortexEmptyState
              title="Sin tarjetas SIM registradas"
              description="No hay chips SIM registrados en el catálogo."
            />
          ) : (
            <VortexDataTable<TelecomSimCardDto>
              data={filteredSims}
              columns={simColumns}
              emptyMessage="No hay chips SIM registrados en el catálogo."
            />
          )}
        </div>
      )}

      {activeTab === 'accessories' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
              Accesorios y Periféricos Institucionales
            </h3>
          </div>

          {accessories.length === 0 ? (
            <VortexEmptyState
              title="Sin accesorios registrados"
              description="No se encuentran accesorios en el inventario actual."
            />
          ) : (
            <VortexDataTable<TelecomAccessoryDto>
              data={accessories}
              columns={accessoryColumns}
              emptyMessage="No se encuentran accesorios en el inventario actual."
            />
          )}
        </div>
      )}
    </>
  );
};
