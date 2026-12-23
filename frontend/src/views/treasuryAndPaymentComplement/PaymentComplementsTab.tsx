import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexButton,
  VortexSelect,
  VortexDataTable,
} from '../../components/vortex';
import { PaymentComplementSummary } from './types';
import { getPaymentComplementColumns } from './treasuryColumns';

interface PaymentComplementsTabProps {
  tokens: any;
  complements: PaymentComplementSummary[];
  complementStatusFilter: string;
  setComplementStatusFilter: (val: string) => void;
  onOpenCreateComplementModal: () => void;
  onStampComplement: (id: number) => void;
  onCancelComplement: (id: number) => void;
  onOpenComplementDetails: (id: number) => void;
}

export const PaymentComplementsTab: React.FC<PaymentComplementsTabProps> = ({
  tokens,
  complements,
  complementStatusFilter,
  setComplementStatusFilter,
  onOpenCreateComplementModal,
  onStampComplement,
  onCancelComplement,
  onOpenComplementDetails,
}) => {
  const filteredComplements = complements.filter((c) => {
    if (complementStatusFilter !== 'TODOS' && c.status !== complementStatusFilter) return false;
    return true;
  });

  const columns = getPaymentComplementColumns({
    tokens,
    onStampComplement,
    onCancelComplement,
    onOpenComplementDetails,
  });

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex items-center gap-2">
          <VortexSelect
            value={complementStatusFilter}
            onChange={(val) => setComplementStatusFilter(val)}
            size="sm"
            options={[
              { label: 'Todos los Estatus', value: 'TODOS' },
              { label: 'Borrador', value: 'BORRADOR' },
              { label: 'Timbrado (CFDI 4.0)', value: 'TIMBRADO' },
              { label: 'Cancelado', value: 'CANCELADO' },
            ]}
          />
        </div>

        <VortexButton
          variant="primary"
          icon={PlusCircle}
          onClick={onOpenCreateComplementModal}
          size="sm"
        >
          Emitir Complemento REP 2.0
        </VortexButton>
      </div>

      <VortexDataTable<PaymentComplementSummary>
        data={filteredComplements}
        keyExtractor={(c) => c.id.toString()}
        emptyMessage="No hay complementos de pago registrados."
        columns={columns}
      />
    </div>
  );
};
