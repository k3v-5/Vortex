import React from 'react';
import { RefreshCw, Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { AccountsReceivableInvoiceDto } from '../../types/modular-engine';
import { getInvoicesColumns } from './collectionsAndAgingColumns';

interface CollectionsAndAgingInvoicesTabProps {
  tokens: any;
  searchTerm: string;
  setSearchTerm: (s: string) => void;
  bucketFilter: string;
  setBucketFilter: (b: string) => void;
  onlyOutstanding: boolean;
  setOnlyOutstanding: (o: boolean) => void;
  invoices: AccountsReceivableInvoiceDto[];
  onRecalculateAging: () => void;
  onOpenNewInvoiceModal: () => void;
  onReconcile: (inv: AccountsReceivableInvoiceDto) => void;
  onAddenda: (inv: AccountsReceivableInvoiceDto) => void;
}

export const CollectionsAndAgingInvoicesTab: React.FC<CollectionsAndAgingInvoicesTabProps> = ({
  tokens,
  searchTerm,
  setSearchTerm,
  bucketFilter,
  setBucketFilter,
  onlyOutstanding,
  setOnlyOutstanding,
  invoices,
  onRecalculateAging,
  onOpenNewInvoiceModal,
  onReconcile,
  onAddenda,
}) => {
  const { t } = useVortexI18n();
  const filteredInvoices = invoices.filter((inv) => {
    const matchesSearch =
      inv.invoiceFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
      inv.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      (inv.podFolio && inv.podFolio.toLowerCase().includes(searchTerm.toLowerCase()));
    return matchesSearch;
  });

  const columns = getInvoicesColumns(tokens, onReconcile, onAddenda);

  return (
    <div
      className="rounded-2xl p-4 space-y-4"
      style={{
        background: tokens.bgElevated,
        border: `1px solid ${tokens.borderDefault}`,
      }}
    >
      <div className="flex flex-col md:flex-row justify-between items-center gap-3">
        <div className="flex flex-wrap items-center gap-3 w-full md:w-auto">
          <div className="w-64">
            <VortexInput
              size="sm"
              placeholder={t('Buscar por folio, cliente, POD...')}
              value={searchTerm}
              onChange={setSearchTerm}
            />
          </div>
          <div className="w-48">
            <VortexSelect
              size="sm"
              value={bucketFilter}
              onChange={setBucketFilter}
              options={[
                { value: '', label: 'Todas las cubetas' },
                { value: 'Corriente0a15', label: 'Corriente 0-15d' },
                { value: 'Corriente16a30', label: 'Corriente 16-30d' },
                { value: 'Vencido1a30', label: 'Vencido 1-30d' },
                { value: 'Vencido31a60', label: 'Vencido 31-60d' },
                { value: 'Vencido61a90', label: 'Vencido 61-90d' },
                { value: 'VencidoMasDe90', label: 'Vencido >90d' },
              ]}
            />
          </div>
          <VortexCheckbox
            label="Solo con saldo insoluto"
            checked={onlyOutstanding}
            onChange={setOnlyOutstanding}
          />
        </div>

        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onRecalculateAging}
          >
            <RefreshCw className="w-3.5 h-3.5 mr-1" />
            Recalcular Aging
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onOpenNewInvoiceModal}
          >
            <Plus className="w-3.5 h-3.5 mr-1" />
            Nueva Factura
          </VortexButton>
        </div>
      </div>

      <VortexDataTable
        columns={columns}
        data={filteredInvoices}
        emptyMessage="No se encontraron facturas registradas en la cartera con los filtros actuales."
      />
    </div>
  );
};
