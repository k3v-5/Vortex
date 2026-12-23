import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import {
  VortexInput,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { TollBoothDto } from '../../types/modular-engine';
import { getBoothColumns } from './tollAndManeuverColumns';

interface TollAndManeuverBoothsTabProps {
  booths: TollBoothDto[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  selectedAxleConfig: number;
  setSelectedAxleConfig: (axles: number) => void;
  onOpenNewBoothModal: () => void;
}

export const TollAndManeuverBoothsTab: React.FC<TollAndManeuverBoothsTabProps> = ({
  booths,
  searchTerm,
  setSearchTerm,
  selectedAxleConfig,
  setSelectedAxleConfig,
  onOpenNewBoothModal,
}) => {
  const { t } = useVortexI18n();
  const filteredBooths = useMemo(() => {
    if (!searchTerm.trim()) return booths;
    const term = searchTerm.toLowerCase();
    return booths.filter(
      (b) =>
        b.boothName.toLowerCase().includes(term) ||
        b.boothCode.toLowerCase().includes(term) ||
        b.highwayRoute.toLowerCase().includes(term) ||
        b.concessionaireName.toLowerCase().includes(term)
    );
  }, [booths, searchTerm]);

  const columns = useMemo(() => getBoothColumns(selectedAxleConfig), [selectedAxleConfig]);

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row justify-between gap-4">
        <div className="relative flex-1 max-w-md">
          <VortexInput
            placeholder={t('Buscar por caseta, autopista o concesionaria...')}
            value={searchTerm}
            onChange={(val) => setSearchTerm(val)}
          />
        </div>
        <div className="flex items-center gap-3">
          <div className="flex items-center gap-2 bg-[var(--vtx-bgElevated)] p-1.5 rounded-lg border border-[var(--vtx-borderDefault)]">
            <span className="text-xs font-medium text-[var(--vtx-textSecondary)] pl-2">Config Ejes:</span>
            {[2, 3, 5, 6, 8, 9].map((axle) => (
              <VortexButton
                key={axle}
                size="sm"
                variant={selectedAxleConfig === axle ? 'primary' : 'ghost'}
                onClick={() => setSelectedAxleConfig(axle)}
              >
                {axle}E
              </VortexButton>
            ))}
          </div>
          <VortexButton
            onClick={onOpenNewBoothModal}
            variant="primary"
            icon={Plus}
          >
            Nueva Caseta
          </VortexButton>
        </div>
      </div>

      <VortexDataTable<TollBoothDto>
        columns={columns}
        data={filteredBooths}
        emptyText="No se encontraron casetas registradas con los filtros aplicados."
      />
    </div>
  );
};
