import React from 'react';
import { IaveTagTransactionDto } from '../../types/modular-engine';
import {
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';

interface TollBoothAndIaveTransactionsTabProps {
  transactions: IaveTagTransactionDto[];
  columns: VortexDataTableColumn<IaveTagTransactionDto>[];
  transactionStatusFilter: string;
  setTransactionStatusFilter: (val: string) => void;
}

export const TollBoothAndIaveTransactionsTab: React.FC<TollBoothAndIaveTransactionsTabProps> = ({
  transactions,
  columns,
  transactionStatusFilter,
  setTransactionStatusFilter,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row gap-4 justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <VortexSelect
          value={transactionStatusFilter}
          onChange={(val) => setTransactionStatusFilter(val)}
          options={[
            { value: '', label: 'Todos los Estatus' },
            { value: 'Pending', label: 'Pendiente de Autorización' },
            { value: 'AutoReconciled', label: 'Auto-Conciliado' },
            { value: 'ManuallyReconciled', label: 'Autorizado Manual' },
            { value: 'InDispute', label: 'En Disputa / Aclaración' },
            { value: 'Rejected', label: 'Rechazado' },
          ]}
        />
      </div>

      <VortexDataTable<IaveTagTransactionDto>
        columns={columns}
        data={transactions}
        emptyText="No hay transacciones registradas. Utilice el botón 'Importar EDI/CSV' para cargar cruces."
      />
    </div>
  );
};
