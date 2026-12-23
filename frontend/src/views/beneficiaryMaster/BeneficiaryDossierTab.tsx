import React from 'react';
import { VortexBlockShell, VortexSpinner, VortexEnterpriseDataGrid, useVortexI18n } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';

interface BeneficiaryDossierTabProps {
  tokens: any;
  loading: boolean;
  documents: any[];
  columns: VortexGridColumnConfig<any>[];
}

export const BeneficiaryDossierTab: React.FC<BeneficiaryDossierTabProps> = ({
  tokens,
  loading,
  documents,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      blockId="blk-digital-dossier"
      code="MST-BEN-04"
      title={t('Expediente Digital y Constancias Fiscales SAT')}
      subtitle="Repositorio de constancias de situación fiscal, actas constitutivas, opiniones 32-D y carátulas bancarias."
      tokens={tokens}
    >
      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner />
        </div>
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          columns={columns}
          data={documents}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
