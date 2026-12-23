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
  CorporateShareholderDto,
  CorporateCompanyGroupDto,
} from '../../types/modular-engine';

interface CorporateGovernanceShareholdersTabProps {
  shareholders: CorporateShareholderDto[];
  companyGroups: CorporateCompanyGroupDto[];
  columns: VortexDataTableColumn<CorporateShareholderDto>[];
  onOpenShareholderModal: () => void;
  onOpenGroupModal: () => void;
}

export const CorporateGovernanceShareholdersTab: React.FC<CorporateGovernanceShareholdersTabProps> = ({
  shareholders,
  companyGroups,
  columns,
  onOpenShareholderModal,
  onOpenGroupModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-6">
      <VortexBlockShell
        businessRulesKey="master"
        title="Padrón Maestro de Accionistas"
        headerExtra={
          <VortexButton
            variant="primary"
            onClick={onOpenShareholderModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Accionista
          </VortexButton>
        }
      >
        <VortexDataTable
          columns={columns}
          data={shareholders}
          emptyMessage="No hay accionistas registrados."
        />
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Consorcios y Grupos Corporativos')}
        headerExtra={
          <VortexButton
            variant="secondary"
            onClick={onOpenGroupModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Grupo
          </VortexButton>
        }
      >
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {companyGroups.map((g) => (
            <div
              key={g.id}
              className="p-4 rounded-lg border space-y-2"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
            >
              <div className="flex items-center justify-between">
                <span className="font-mono text-xs font-bold" style={{ color: tokens.accentPrimary }}>
                  {g.groupCode}
                </span>
                <span
                  className="text-xs px-2 py-0.5 rounded font-semibold border"
                  style={{
                    backgroundColor: tokens.bgSurface,
                    borderColor: tokens.borderDefault,
                    color: tokens.textSecondary,
                  }}
                >
                  {g.groupType}
                </span>
              </div>
              <h3 className="font-semibold" style={{ color: tokens.textPrimary }}>
                {g.groupName}
              </h3>
              <p className="text-sm" style={{ color: tokens.textMuted }}>
                {g.description}
              </p>
              <div className="flex gap-4 pt-2 text-xs" style={{ color: tokens.textMuted }}>
                <span>Comparte Datos: <strong>{g.shareData ? 'Sí' : 'No'}</strong></span>
                <span>Comparte Empresas: <strong>{g.shareCompanies ? 'Sí' : 'No'}</strong></span>
              </div>
            </div>
          ))}
        </div>
      </VortexBlockShell>
    </div>
  );
};
