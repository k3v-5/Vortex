import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { Plus } from 'lucide-react';
import {
  CorporateDepartmentDto,
  CorporateJobPositionDto,
} from '../../types/modular-engine';

interface CorporateGovernanceStructureTabProps {
  departments: CorporateDepartmentDto[];
  jobPositions: CorporateJobPositionDto[];
  positionColumns: VortexDataTableColumn<CorporateJobPositionDto>[];
  onOpenDeptModal: () => void;
  onOpenPositionModal: () => void;
}

export const CorporateGovernanceStructureTab: React.FC<CorporateGovernanceStructureTabProps> = ({
  departments,
  jobPositions,
  positionColumns,
  onOpenDeptModal,
  onOpenPositionModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Estructura Funcional de Departamentos')}
        headerExtra={
          <VortexButton
            variant="primary"
            onClick={onOpenDeptModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Departamento
          </VortexButton>
        }
      >
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          {departments.map((d) => (
            <div
              key={d.id}
              className="p-4 rounded-lg border space-y-2"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div className="flex items-center justify-between">
                <span className="font-mono text-xs font-bold" style={{ color: tokens.accentPrimary }}>{d.code}</span>
                <span
                  className="text-xs px-2 py-0.5 rounded font-mono border"
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                    color: tokens.textSecondary,
                  }}
                >
                  {d.costCenterCode}
                </span>
              </div>
              <h3 className="font-semibold" style={{ color: tokens.textPrimary }}>{d.name}</h3>
              <p className="text-xs" style={{ color: tokens.textMuted }}>{d.description}</p>
              <div className="pt-2 text-xs border-t" style={{ borderColor: tokens.borderDefault, color: tokens.textSecondary }}>
                Titular: <strong>{d.managerName}</strong> (Orden: {d.order})
              </div>
            </div>
          ))}
        </div>
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Catálogo Maestro de Puestos y Competencias')}
        headerExtra={
          <VortexButton
            variant="secondary"
            onClick={onOpenPositionModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Puesto
          </VortexButton>
        }
      >
        <VortexDataTable
          columns={positionColumns}
          data={jobPositions}
          emptyMessage="No hay puestos configurados."
        />
      </VortexBlockShell>
    </div>
  );
};
