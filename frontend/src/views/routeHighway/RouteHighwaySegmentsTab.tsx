import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { HighwaySegmentDto } from '../../types/modular-engine';
import { getSegmentColumns } from './routeHighwayColumns';

export interface RouteHighwaySegmentsTabProps {
  segments: HighwaySegmentDto[];
  segmentSearch: string;
  setSegmentSearch: (val: string) => void;
  criticalFilter: 'ALL' | 'CRITICAL' | 'STANDARD';
  setCriticalFilter: (val: 'ALL' | 'CRITICAL' | 'STANDARD') => void;
  onNewSegment: () => void;
  onEditSegment: (seg: HighwaySegmentDto) => void;
}

export const RouteHighwaySegmentsTab: React.FC<RouteHighwaySegmentsTabProps> = ({
  segments,
  segmentSearch,
  setSegmentSearch,
  criticalFilter,
  setCriticalFilter,
  onNewSegment,
  onEditSegment,
}) => {
  const { t } = useVortexI18n();
  const filteredSegments = useMemo(() => {
    return segments.filter((seg) => {
      const matchesSearch =
        seg.segmentCode.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.segmentName.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.originLocalityName.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.destinationLocalityName.toLowerCase().includes(segmentSearch.toLowerCase());

      const matchesCritical =
        criticalFilter === 'ALL' ||
        (criticalFilter === 'CRITICAL' && seg.isCriticalRoute) ||
        (criticalFilter === 'STANDARD' && !seg.isCriticalRoute);

      return matchesSearch && matchesCritical;
    });
  }, [segments, segmentSearch, criticalFilter]);

  const columns = useMemo(() => getSegmentColumns(onEditSegment), [onEditSegment]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-4">
        <div className="flex items-center gap-3 flex-1">
          <div className="flex-1 max-w-md">
            <VortexInput
              type="text"
              placeholder={t('Buscar por código, nombre, origen o destino...')}
              value={segmentSearch}
              onChange={(val) => setSegmentSearch(val)}
            />
          </div>
          <div className="w-56">
            <VortexSelect
              value={criticalFilter}
              onChange={(val) => setCriticalFilter(val as 'ALL' | 'CRITICAL' | 'STANDARD')}
              options={[
                { value: 'ALL', label: 'Todas las rutas' },
                { value: 'CRITICAL', label: 'Solo Rutas Críticas' },
                { value: 'STANDARD', label: 'Rutas Estándar' },
              ]}
            />
          </div>
        </div>
        <VortexButton variant="primary" onClick={onNewSegment}>
          <Plus className="w-4 h-4 mr-2" />
          Nuevo Tramo Carretero
        </VortexButton>
      </div>

      {filteredSegments.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron tramos carreteros"
          description="No existen tramos que coincidan con los filtros aplicados o aún no se han registrado."
        />
      ) : (
        <VortexDataTable
          columns={columns}
          data={filteredSegments}
          emptyText="No se encontraron tramos carreteros"
          rowKey="id"
        />
      )}
    </div>
  );
};
