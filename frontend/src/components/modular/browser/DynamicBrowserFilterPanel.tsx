import React from 'react';
import { Search } from 'lucide-react';
import { BrowserFilter } from '../../../types/modular-engine';
import { VortexThemeTokens } from '../../vortex/vortex-tokens';
import { useVortexI18n } from '../../vortex';
import { VortexButton } from '../../vortex/VortexCoreComponents';
import { VortexInput, VortexSelect } from '../../vortex/VortexFormPrimitives';

export interface DynamicBrowserFilterPanelProps {
  filters: BrowserFilter[];
  filterValues: Record<string, unknown>;
  isLoading?: boolean;
  onFilterChange: (field: string, value: unknown) => void;
  onClearFilters: () => void;
  onApplyFilters: () => void;
  tokens: VortexThemeTokens;
}

export const DynamicBrowserFilterPanel: React.FC<DynamicBrowserFilterPanelProps> = ({
  filters,
  filterValues,
  isLoading = false,
  onFilterChange,
  onClearFilters,
  onApplyFilters,
  tokens,
}) => {
  const { t } = useVortexI18n();

  return (
    <div
      className="p-3.5 border-b grid grid-cols-1 md:grid-cols-3 lg:grid-cols-4 gap-3 vortex-view-enter"
      style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
    >
      {filters.map((filter) => (
        <div key={filter.field} className="space-y-1">
          <label
            className="block text-[10px] font-mono font-bold uppercase tracking-wider"
            style={{ color: tokens.textSecondary }}
          >
            {filter.label}
          </label>

          {filter.type === 'select' ? (
            <VortexSelect
              value={String(filterValues[filter.field] || '')}
              onChange={(val) => onFilterChange(filter.field, val)}
              size="sm"
              tokens={tokens}
              options={[
                { value: '', label: t('common.all', '-- All --') },
                ...(filter.options?.map((opt) => ({
                  value: String(opt.value),
                  label: opt.label,
                })) || []),
              ]}
            />
          ) : filter.type === 'date' ? (
            <VortexInput
              type="date"
              value={String(filterValues[filter.field] || '')}
              onChange={(val) => onFilterChange(filter.field, val)}
              size="sm"
              tokens={tokens}
            />
          ) : (
            <VortexInput
              type="text"
              leadingIcon={Search}
              placeholder={t('grid.filterByField', 'Filtrar por {field}...', {
                field: filter.label.toLowerCase(),
              })}
              value={String(filterValues[filter.field] || '')}
              onChange={(val) => onFilterChange(filter.field, val)}
              size="sm"
              tokens={tokens}
            />
          )}
        </div>
      ))}

      <div className="md:col-span-3 lg:col-span-4 flex justify-end gap-2 pt-1">
        <VortexButton
          variant="ghost"
          size="sm"
          disabled={isLoading}
          onClick={onClearFilters}
          tokens={tokens}
        >
          {t('common.clearFilters', 'Clear Filters')}
        </VortexButton>
        <VortexButton
          variant="primary"
          size="sm"
          loading={isLoading}
          disabled={isLoading}
          onClick={onApplyFilters}
          tokens={tokens}
        >
          {t('common.applyFilters', 'Apply Filters')}
        </VortexButton>
      </div>
    </div>
  );
};
