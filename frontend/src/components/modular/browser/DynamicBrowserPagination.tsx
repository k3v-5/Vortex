import React from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { VortexThemeTokens } from '../../vortex/vortex-tokens';
import { useVortexI18n } from '../../vortex';
import { VortexIconButton, VortexSelect } from '../../vortex/VortexFormPrimitives';

export interface DynamicBrowserPaginationProps {
  pageSize: number;
  pageIndex: number;
  totalPages: number;
  isLoading: boolean;
  onPageSizeChange: (size: number) => void;
  onPageIndexChange: (index: number) => void;
  tokens: VortexThemeTokens;
}

export const DynamicBrowserPagination: React.FC<DynamicBrowserPaginationProps> = ({
  pageSize,
  pageIndex,
  totalPages,
  isLoading,
  onPageSizeChange,
  onPageIndexChange,
  tokens,
}) => {
  const { t } = useVortexI18n();

  return (
    <div
      className="px-4 py-2.5 border-t flex flex-wrap items-center justify-between gap-4 text-xs font-mono"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
        color: tokens.textSecondary,
      }}
    >
      <div className="flex items-center gap-2">
        <span>{t('common.show', 'Show')}:</span>
        <div className="w-20">
          <VortexSelect
            value={pageSize}
            onChange={(val) => onPageSizeChange(Number(val))}
            size="xs"
            tokens={tokens}
            options={[
              { value: 10, label: '10' },
              { value: 15, label: '15' },
              { value: 25, label: '25' },
              { value: 50, label: '50' },
            ]}
          />
        </div>
        <span>{t('common.perPage', 'per page')}</span>
      </div>

      <div className="flex items-center gap-3">
        <span className="tabular-nums">
          {t('common.page', 'Page')} <strong style={{ color: tokens.textPrimary }}>{pageIndex}</strong> {t('common.of', 'of')}{' '}
          <strong style={{ color: tokens.textPrimary }}>{totalPages}</strong>
        </span>

        <div className="flex items-center gap-1">
          <VortexIconButton
            icon={ChevronLeft}
            variant="secondary"
            size="xs"
            disabled={pageIndex <= 1 || isLoading}
            ariaLabel={t('grid.previous', 'Anterior')}
            onClick={() => onPageIndexChange(Math.max(1, pageIndex - 1))}
            tokens={tokens}
          />
          <VortexIconButton
            icon={ChevronRight}
            variant="secondary"
            size="xs"
            disabled={pageIndex >= totalPages || isLoading}
            ariaLabel={t('grid.next', 'Siguiente')}
            onClick={() => onPageIndexChange(Math.min(totalPages, pageIndex + 1))}
            tokens={tokens}
          />
        </div>
      </div>
    </div>
  );
};
