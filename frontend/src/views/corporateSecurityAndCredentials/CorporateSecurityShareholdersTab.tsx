import React from 'react';
import {
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import { CompanyShareholderRecordDto } from '../../types/modular-engine';
import { PlusCircle } from 'lucide-react';

export interface CorporateSecurityShareholdersTabProps {
  shareholders: CompanyShareholderRecordDto[];
  shareholderColumns: any[];
  setShowShareholderModal: (show: boolean) => void;
}

export const CorporateSecurityShareholdersTab: React.FC<CorporateSecurityShareholdersTabProps> = ({
  shareholders,
  shareholderColumns,
  setShowShareholderModal,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
            Estructura de Gobierno Corporativo y Accionistas
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Distribución accionaria, representantes legales, RFCs y aportaciones de capital.
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={PlusCircle}
          onClick={() => setShowShareholderModal(true)}
        >
          Nuevo Accionista
        </VortexButton>
      </div>

      <VortexDataTable
        data={shareholders}
        columns={shareholderColumns}
        emptyMessage="No hay accionistas registrados"
      />
    </div>
  );
};
