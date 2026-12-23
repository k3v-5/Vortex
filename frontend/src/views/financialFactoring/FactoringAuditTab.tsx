import React from 'react';
import { ShieldCheck } from 'lucide-react';
import { FactoringAuditLogDto } from '../../types/modular-engine';
import { VortexDataTable } from '../../components/vortex';
import { auditLogsColumns } from './financialFactoringColumns';

interface FactoringAuditTabProps {
  auditLogs: FactoringAuditLogDto[];
}

export const FactoringAuditTab: React.FC<FactoringAuditTabProps> = ({ auditLogs }) => {
  return (
    <div className="mt-4 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4 space-y-4">
      <div className="flex items-center justify-between pb-4 border-b border-[var(--vtx-borderDefault)]">
        <div>
          <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
            <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
            Bitácora Inmutable de Auditoría Criptográfica
          </h3>
          <p className="text-xs text-[var(--vtx-textSecondary)] mt-0.5">
            Registro inviolable de cada cesión de derechos de crédito, dispersión bancaria y cálculo fiscal.
          </p>
        </div>
        <span className="text-xs text-[var(--vtx-textSecondary)]">Total eventos: {auditLogs.length}</span>
      </div>

      <VortexDataTable
        columns={auditLogsColumns}
        data={auditLogs}
        emptyMessage="No hay registros de auditoría en el período."
      />
    </div>
  );
};
