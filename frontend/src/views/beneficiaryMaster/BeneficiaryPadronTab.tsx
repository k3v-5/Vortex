import React from 'react';
import { Search } from 'lucide-react';
import {
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexSpinner,
  VortexEnterpriseDataGrid,
 useVortexI18n, } from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import type { BeneficiaryMasterDto } from '../../types/modular-engine';

interface BeneficiaryPadronTabProps {
  tokens: any;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  loading: boolean;
  beneficiaries: BeneficiaryMasterDto[];
  columns: VortexGridColumnConfig<BeneficiaryMasterDto>[];
}

export const BeneficiaryPadronTab: React.FC<BeneficiaryPadronTabProps> = ({
  tokens,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  loading,
  beneficiaries,
  columns,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      blockId="blk-padron-list"
      code="MST-BEN-02"
      title={t('Directorio Corporativo de Beneficiarios')}
      subtitle={t('Directorio corporativo y clasificación operativa de proveedores, fleteros y acreedores.')}
      businessRulesKey="Master.Beneficiaries"
      tokens={tokens}
    >
      <div className="flex flex-col sm:flex-row gap-3 mb-4">
        <div className="flex-1">
          <VortexInput
            value={searchTerm}
            onChange={setSearchTerm}
            placeholder={t('Buscar por RFC, Razón Social o Nombre Comercial...')}
            leadingIcon={Search}
          />
        </div>
        <div className="w-full sm:w-56">
          <VortexSelect
            value={statusFilter}
            onChange={setStatusFilter}
            options={[
              { value: '', label: 'Todos los Estatus' },
              { value: 'ACTIVO', label: 'Activos' },
              { value: 'INACTIVO', label: 'Inactivos' },
              { value: 'SUSPENDIDO', label: 'Suspendidos' },
            ]}
          />
        </div>
      </div>

      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner />
        </div>
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          columns={columns}
          data={beneficiaries}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
