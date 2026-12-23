import React from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexInput,
  VortexSelect,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { Plus } from 'lucide-react';
import {
  CompanyParameterSettingDto,
  OperatingBaseParameterDto,
  OperatingBaseDto,
  SaveOperatingBaseParameterRequest,
} from '../../types/modular-engine';

interface CorporateGovernanceParametersTabProps {
  companyParameters: CompanyParameterSettingDto[];
  baseParameters: OperatingBaseParameterDto[];
  operatingBases: OperatingBaseDto[];
  companyColumns: VortexDataTableColumn<CompanyParameterSettingDto>[];
  baseColumns: VortexDataTableColumn<OperatingBaseParameterDto>[];
  newBaseParam: SaveOperatingBaseParameterRequest;
  onBaseParamChange: (param: SaveOperatingBaseParameterRequest) => void;
  onSaveBaseParam: (e: React.FormEvent) => void;
  onOpenParamModal: () => void;
}

export const CorporateGovernanceParametersTab: React.FC<CorporateGovernanceParametersTabProps> = ({
  companyParameters,
  baseParameters,
  operatingBases,
  companyColumns,
  baseColumns,
  newBaseParam,
  onBaseParamChange,
  onSaveBaseParam,
  onOpenParamModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title="Parámetros Institucionales de Configuración"
        headerExtra={
          <VortexButton
            variant="primary"
            onClick={onOpenParamModal}
          >
            <Plus className="w-4 h-4 mr-1.5" />
            Nuevo Parámetro
          </VortexButton>
        }
      >
        <VortexDataTable
          columns={companyColumns}
          data={companyParameters}
          emptyMessage="No hay parámetros de empresa configurados."
        />
      </VortexBlockShell>

      <VortexBlockShell title="Parámetros Específicos por Base Operativa">
        <div className="space-y-4">
          <form
            onSubmit={onSaveBaseParam}
            className="grid grid-cols-1 md:grid-cols-5 gap-3 items-end p-4 border rounded-lg"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Terminal / Base
              </label>
              <VortexSelect
                size="sm"
                value={String(newBaseParam.baseId)}
                onChange={(val) => onBaseParamChange({ ...newBaseParam, baseId: parseInt(val) || 1 })}
                options={operatingBases.map((b) => ({ value: String(b.id), label: `${b.code} - ${b.name}` }))}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Clave')}
              </label>
              <VortexInput
                size="sm"
                value={newBaseParam.parameterKey}
                onChange={(val) => onBaseParamChange({ ...newBaseParam, parameterKey: val })}
                placeholder="PAR_BASE_01"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Nombre')}
              </label>
              <VortexInput
                size="sm"
                value={newBaseParam.parameterName}
                onChange={(val) => onBaseParamChange({ ...newBaseParam, parameterName: val })}
                placeholder={t('Descripción parámetro')}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Valor
              </label>
              <VortexInput
                size="sm"
                value={newBaseParam.parameterValue}
                onChange={(val) => onBaseParamChange({ ...newBaseParam, parameterValue: val })}
                placeholder="Valor"
                required
              />
            </div>
            <div>
              <VortexButton variant="primary" type="submit">
                <Plus className="w-3.5 h-3.5 mr-1" />
                
                {t('Guardar')}
              </VortexButton>
            </div>
          </form>

          <VortexDataTable
            columns={baseColumns}
            data={baseParameters}
            emptyMessage="No hay parámetros de base configurados."
          />
        </div>
      </VortexBlockShell>
    </div>
  );
};
