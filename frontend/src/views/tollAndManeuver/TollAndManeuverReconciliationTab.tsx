import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import { TollInvoiceReconciliationDto } from '../../types/modular-engine';
import { getReconciliationColumns } from './tollAndManeuverColumns';

interface TollAndManeuverReconciliationTabProps {
  reconciliations: TollInvoiceReconciliationDto[];
  onOpenNewReconciliationModal: () => void;
}

export const TollAndManeuverReconciliationTab: React.FC<TollAndManeuverReconciliationTabProps> = ({
  reconciliations,
  onOpenNewReconciliationModal,
}) => {
  const columns = useMemo(() => getReconciliationColumns(), []);

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
            Conciliación Mensual de Peajes vs Facturación CFDI (CxP)
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Validación de cruces electrónicos contra comprobantes fiscales digitales de proveedores de telepeaje
          </p>
        </div>
        <VortexButton
          onClick={onOpenNewReconciliationModal}
          variant="primary"
          icon={Plus}
        >
          Ejecutar Conciliación Mensual
        </VortexButton>
      </div>

      <VortexDataTable<TollInvoiceReconciliationDto>
        columns={columns}
        data={reconciliations}
        emptyText="No hay conciliaciones registradas."
      />
    </div>
  );
};
