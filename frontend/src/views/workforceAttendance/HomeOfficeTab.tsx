import React from 'react';
import { Plus } from 'lucide-react';
import { TeleworkHomeOfficeDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface HomeOfficeTabProps {
  loading: boolean;
  homeOfficeList: TeleworkHomeOfficeDto[];
  columns: VortexDataTableColumn<TeleworkHomeOfficeDto>[];
  onOpenModal: () => void;
}

export const HomeOfficeTab: React.FC<HomeOfficeTabProps> = ({
  loading,
  homeOfficeList,
  columns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Programación de Teletrabajo y Home Office
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <Plus className="w-4 h-4 mr-2" /> Solicitar Home Office
      </VortexButton>
    </div>

    <VortexBlockShell title="Registros de Teletrabajo Solicitados">
      {loading ? (
        <div className="p-8 flex justify-center"><VortexSpinner size="lg" /></div>
      ) : homeOfficeList.length === 0 ? (
        <VortexEmptyState title="Sin registros" description="No hay jornadas de teletrabajo programadas." />
      ) : (
        <VortexDataTable columns={columns} data={homeOfficeList} rowKey="id" />
      )}
    </VortexBlockShell>

    <DynamicBrowserGrid browserKey="home-office-autoriza-grid" />
  </div>
);
