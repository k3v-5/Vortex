import React from 'react';
import { Search, PlusCircle } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { BankMovementSummary } from './types';
import { getBankMovementColumns } from './treasuryColumns';

interface BankMovementsTabProps {
  tokens: any;
  movements: BankMovementSummary[];
  searchMovement: string;
  setSearchMovement: (val: string) => void;
  movementTypeFilter: string;
  setMovementTypeFilter: (val: string) => void;
  reconciledFilter: string;
  setReconciledFilter: (val: string) => void;
  onOpenCreateMovementModal: () => void;
  onReconcileMovement: (movement: BankMovementSummary) => void;
  onOpenMovementDetails: (id: number) => void;
}

export const BankMovementsTab: React.FC<BankMovementsTabProps> = ({
  tokens,
  movements,
  searchMovement,
  setSearchMovement,
  movementTypeFilter,
  setMovementTypeFilter,
  reconciledFilter,
  setReconciledFilter,
  onOpenCreateMovementModal,
  onReconcileMovement,
  onOpenMovementDetails,
}) => {
  const { t } = useVortexI18n();
  const filteredMovements = movements.filter((m) => {
    if (movementTypeFilter !== 'TODOS' && m.movementType !== movementTypeFilter) return false;
    if (reconciledFilter === 'CONCILIADO' && !m.isReconciled) return false;
    if (reconciledFilter === 'PENDIENTE' && m.isReconciled) return false;
    if (searchMovement.trim()) {
      const s = searchMovement.toLowerCase();
      return (
        m.movementFolio.toLowerCase().includes(s) ||
        m.concept.toLowerCase().includes(s) ||
        m.referenceNumber.toLowerCase().includes(s) ||
        (m.beneficiaryOrClientName && m.beneficiaryOrClientName.toLowerCase().includes(s))
      );
    }
    return true;
  });

  const columns = getBankMovementColumns({
    tokens,
    onReconcileMovement,
    onOpenMovementDetails,
  });

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-stretch sm:items-center justify-between gap-3">
        <div className="flex flex-wrap items-center gap-2">
          <VortexInput
            leadingIcon={Search}
            placeholder={t('Buscar por folio, concepto o referencia...')}
            value={searchMovement}
            onChange={(val) => setSearchMovement(val)}
            className="w-64"
          />

          <VortexSelect
            value={movementTypeFilter}
            onChange={(val) => setMovementTypeFilter(val)}
            options={[
              { value: 'TODOS', label: 'Todos los Tipos' },
              { value: 'INGRESO', label: 'Ingresos (Cobranza)' },
              { value: 'EGRESO', label: 'Egresos (Pagos)' },
            ]}
          />

          <VortexSelect
            value={reconciledFilter}
            onChange={(val) => setReconciledFilter(val)}
            options={[
              { value: 'TODOS', label: 'Todos los Estatus' },
              { value: 'CONCILIADO', label: 'Conciliado' },
              { value: 'PENDIENTE', label: 'Pendiente de Conciliación' },
            ]}
          />
        </div>

        <VortexButton
          variant="primary"
          icon={PlusCircle}
          onClick={onOpenCreateMovementModal}
          size="sm"
        >
          Nuevo Movimiento Bancario
        </VortexButton>
      </div>

      <VortexDataTable<BankMovementSummary>
        data={filteredMovements}
        rowKey="id"
        emptyText="No hay movimientos bancarios con los filtros seleccionados."
        columns={columns}
      />
    </div>
  );
};
