import React from 'react';
import { ArrowRightLeft } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import { AccountingAuxiliaryLedgerResultDto } from './types';
import { getAuxiliaryColumns } from './financialStatementsColumns';

interface AuxiliaryLedgerTabProps {
  auxiliaryLedger: AccountingAuxiliaryLedgerResultDto | null;
  onOpenTransferModal: () => void;
  onTransferItem: (item: any) => void;
}

export const AuxiliaryLedgerTab: React.FC<AuxiliaryLedgerTabProps> = ({
  auxiliaryLedger,
  onOpenTransferModal,
  onTransferItem,
}) => {
  const { t } = useVortexI18n();
  const columns = getAuxiliaryColumns(onTransferItem);

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Auxiliar Contable Analítico y Fiscal')}
        subtitle={t('Drill-down a pólizas y partidas contables con herramienta de reclasificación y traspaso auditado.')}
        headerExtra={
          <VortexButton
            variant="secondary"
            size="sm"
            icon={ArrowRightLeft}
            onClick={onOpenTransferModal}
          >
            Traspaso de Póliza
          </VortexButton>
        }
      >
        <VortexEnterpriseDataGrid
          columns={columns}
          data={auxiliaryLedger?.entries || []}
          title={t('Movimientos Auxiliares')}
        />
      </VortexBlockShell>
    </div>
  );
};
