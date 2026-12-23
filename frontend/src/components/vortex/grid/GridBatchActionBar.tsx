import React from 'react';
import { CheckSquare, Snowflake, Undo2, AlertOctagon } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { VortexButton } from '../core/VortexButton';

export interface GridBatchActionBarProps {
  selectedIds: any[];
  userPermissions?: string[] | null;
  onBulkUpdateSetpoint?: (ids: any[], newSetpoint: number) => void;
  onBulkArchiveReversible?: (ids: any[]) => void;
  onOpenIrreversiblePurge?: (ids: any[]) => void;
  onClearSelection: () => void;
  tokens: VortexThemeTokens;
}

export const GridBatchActionBar: React.FC<GridBatchActionBarProps> = ({
  selectedIds,
  userPermissions,
  onBulkUpdateSetpoint,
  onBulkArchiveReversible,
  onOpenIrreversiblePurge,
  onClearSelection,
  tokens,
}) => {
  return (
    <div
      className="p-2.5 rounded-[6px] border flex flex-wrap items-center justify-between gap-2 vortex-view-enter"
      style={{
        backgroundColor: tokens.semanticCryoBg,
        borderColor: tokens.semanticCryoBorder,
      }}
    >
      <div
        className="flex items-center gap-2 text-xs font-mono font-bold"
        style={{ color: tokens.semanticCryoText }}
      >
        <CheckSquare className="w-4 h-4" />
        <span>
          {selectedIds.length} registro(s) en lote: {selectedIds.slice(0, 6).join(', ')}
          {selectedIds.length > 6 ? '...' : ''}
        </span>
      </div>
      <div className="flex flex-wrap items-center gap-1.5">
        {onBulkUpdateSetpoint && (
          <VortexButton
            variant="cryo"
            size="sm"
            icon={Snowflake}
            requiredPermission="TELEMETRY_WRITE"
            userPermissions={userPermissions}
            permissionName="TELEMETRY_WRITE"
            tooltip="Aplicar setpoint de congelación profunda (-20°C) a todas las unidades seleccionadas"
            onClick={() => onBulkUpdateSetpoint(selectedIds, -20.0)}
            tokens={tokens}
          >
            Setpoint Masivo (-20°C)
          </VortexButton>
        )}
        {onBulkArchiveReversible && (
          <VortexButton
            variant="secondary"
            size="sm"
            icon={Undo2}
            requiredPermission="BULK_REVERSIBLE"
            userPermissions={userPermissions}
            permissionName="BULK_REVERSIBLE"
            tooltip="Suspende temporalmente el lote seleccionado ofreciendo botón Deshacer"
            onClick={() => {
              onBulkArchiveReversible(selectedIds);
              onClearSelection();
            }}
            tokens={tokens}
          >
            Suspender Lote (Con Deshacer)
          </VortexButton>
        )}
        {onOpenIrreversiblePurge && (
          <VortexButton
            variant="danger"
            size="sm"
            icon={AlertOctagon}
            requiredPermission="PURGE_CRYPTO"
            userPermissions={userPermissions}
            permissionName="PURGE_CRYPTO (Solo Director)"
            tooltip="Eliminación criptográfica irreversible con acta de auditoría"
            onClick={() => onOpenIrreversiblePurge(selectedIds)}
            tokens={tokens}
          >
            Purga Definitiva (Irreversible)
          </VortexButton>
        )}
      </div>
    </div>
  );
};
