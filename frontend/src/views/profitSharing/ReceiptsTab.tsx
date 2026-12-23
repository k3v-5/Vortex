import React from 'react';
import { Search, Plus, Download } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexEnterpriseDataGrid,
  type VortexDataGridColumn,
 useVortexI18n, } from '../../components/vortex';
import type { ProfitSharingReceiptDto } from '../../types/modular-engine';

export interface ReceiptsTabProps {
  searchTerm: string;
  onSearchChange: (val: string) => void;
  filteredReceipts: ProfitSharingReceiptDto[];
  columns: VortexDataGridColumn<ProfitSharingReceiptDto>[];
  onOpenNewReceiptModal: () => void;
  onOpenDisperseModal: () => void;
}

export const ReceiptsTab: React.FC<ReceiptsTabProps> = ({
  searchTerm,
  onSearchChange,
  filteredReceipts,
  columns,
  onOpenNewReceiptModal,
  onOpenDisperseModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell code="PTU-GRID" title={t('Expediente Maestro de Recibos de PTU')}>
      <div className="p-4 space-y-4">
        <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
          <div className="w-full sm:w-72">
            <VortexInput
              type="search"
              leadingIcon={Search}
              placeholder={t('Buscar por nómina, nombre o folio...')}
              value={searchTerm}
              onChange={onSearchChange}
              size="sm"
            />
          </div>

          <div className="flex items-center gap-2 w-full sm:w-auto justify-end">
            <VortexButton
              variant="primary"
              size="sm"
              onClick={onOpenNewReceiptModal}
            >
              <Plus className="w-3.5 h-3.5 mr-1" /> Nuevo Recibo
            </VortexButton>
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={onOpenDisperseModal}
            >
              <Download className="w-3.5 h-3.5 mr-1" /> Dispersar Layout SPEI
            </VortexButton>
          </div>
        </div>

        <VortexEnterpriseDataGrid
          data={filteredReceipts}
          columns={columns}
        />
      </div>
    </VortexBlockShell>
  );
};
