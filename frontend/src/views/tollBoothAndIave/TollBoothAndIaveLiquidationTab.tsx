import React from 'react';
import { ShieldCheck } from 'lucide-react';
import {
  TollTripLiquidationAssignmentDto,
  TollBoothAuditLogDto
} from '../../types/modular-engine';
import {
  VortexInput,
  VortexDataTable,
  VortexDataTableColumn,
} from '../../components/vortex';

interface TollBoothAndIaveLiquidationTabProps {
  tripAssignments: TollTripLiquidationAssignmentDto[];
  columns: VortexDataTableColumn<TollTripLiquidationAssignmentDto>[];
  selectedTripFilter: number;
  setSelectedTripFilter: (val: number) => void;
  auditLogs: TollBoothAuditLogDto[];
}

export const TollBoothAndIaveLiquidationTab: React.FC<TollBoothAndIaveLiquidationTabProps> = ({
  tripAssignments,
  columns,
  selectedTripFilter,
  setSelectedTripFilter,
  auditLogs,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <span className="text-sm font-semibold text-[var(--vtx-textSecondary)]">Filtrar Bitácora de Viaje:</span>
        <div className="w-36">
          <VortexInput
            type="number"
            value={selectedTripFilter.toString()}
            onChange={(val) => setSelectedTripFilter(Number(val) || 0)}
          />
        </div>
      </div>

      <VortexDataTable<TollTripLiquidationAssignmentDto>
        columns={columns}
        data={tripAssignments}
        emptyText={`No hay cruces de caseta asignados a la bitácora #${selectedTripFilter}.`}
      />

      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
        <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <ShieldCheck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
          Bitácora de Auditoría de Casetas
        </h3>
        <div className="divide-y divide-[var(--vtx-borderDefault)] max-h-64 overflow-y-auto font-mono text-xs">
          {auditLogs.map((log) => (
            <div key={log.id} className="py-2 flex flex-col sm:flex-row justify-between gap-1 text-[var(--vtx-textSecondary)]">
              <div className="flex items-center gap-2">
                <span className="px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] font-bold text-[var(--vtx-textPrimary)]">{log.action}</span>
                <span className="text-[var(--vtx-textPrimary)] font-semibold">{log.entityType}</span>
                <span className="text-[var(--vtx-textMuted)]">{log.details}</span>
              </div>
              <div className="flex items-center gap-3 text-[var(--vtx-textMuted)]">
                <span>{log.performedBy}</span>
                <span className="text-[var(--vtx-semanticCryoText)] truncate max-w-xs" title={log.securityHash}>
                  hash:{log.securityHash}
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
