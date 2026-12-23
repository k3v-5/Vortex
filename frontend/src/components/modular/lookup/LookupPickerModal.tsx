import React, { useState, useEffect } from 'react';
import { Search, Check, ExternalLink } from 'lucide-react';
import { LookupItem, LookupMetadata } from '../../../types/modular-engine';
import { useVortexTheme, useVortexI18n } from '../../vortex';
import {
  VortexButton,
  VortexModal,
  VortexSpinner,
  VortexErrorState,
  VortexEmptyState,
} from '../../vortex/VortexCoreComponents';
import { VortexDataTable, VortexInput } from '../../vortex/VortexFormPrimitives';

export interface LookupPickerModalProps {
  isOpen: boolean;
  lookupKey: string;
  metadata: LookupMetadata | null;
  items: LookupItem[];
  selectedItem: LookupItem | null;
  value?: string;
  searchTerm: string;
  onSearchChange: (value: string) => void;
  isLoading: boolean;
  error: string | null;
  onSelect: (item: LookupItem) => void;
  onClose: () => void;
  isStandaloneModal?: boolean;
  canView: boolean;
}

export const LookupPickerModal: React.FC<LookupPickerModalProps> = ({
  isOpen,
  lookupKey,
  metadata,
  items,
  selectedItem,
  value,
  searchTerm,
  onSearchChange,
  isLoading,
  error,
  onSelect,
  onClose,
  isStandaloneModal = false,
  canView,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const [highlightedIndex, setHighlightedIndex] = useState(0);

  useEffect(() => {
    if (isOpen) {
      setHighlightedIndex(0);
    }
  }, [isOpen]);

  if (!isOpen) return null;

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'ArrowDown') {
      e.preventDefault();
      setHighlightedIndex((prev) => Math.min(prev + 1, items.length - 1));
    } else if (e.key === 'ArrowUp') {
      e.preventDefault();
      setHighlightedIndex((prev) => Math.max(prev - 1, 0));
    } else if (e.key === 'Enter' && items[highlightedIndex]) {
      e.preventDefault();
      onSelect(items[highlightedIndex]);
    } else if (e.key === 'Escape') {
      onClose();
    }
  };

  const modalTitle = metadata?.title || `${t('lookup.selectorPrefix', 'Selector')}: ${lookupKey}`;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={modalTitle}
      subtitle={t('lookup.navigationHint', 'Vortex Universal Selector · Navigate with ↑ ↓ and press Enter to select')}
      badgeCode={`PICK · ${lookupKey.toUpperCase()}`}
      maxWidthClass="max-w-3xl"
      hideCloseButton={isStandaloneModal}
      onKeyDown={handleKeyDown}
      tokens={tokens}
      footer={
        <div className="flex items-center justify-between w-full text-[11px] font-mono" style={{ color: tokens.textSecondary }}>
          <div>
            {t('common.showing', 'Showing')} <strong style={{ color: tokens.textPrimary }}>{items.length}</strong>{' '}
            {t('common.records', 'records')}
          </div>
          {!isStandaloneModal && (
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onClose}
              tokens={tokens}
            >
              {t('common.close', 'Close')} (ESC)
            </VortexButton>
          )}
        </div>
      }
    >
      {!canView ? (
        <VortexErrorState
          code="AUTH-403"
          title={t('auth.accessDenied', 'Acceso Denegado')}
          message={t(
            'auth.noScreenPermission',
            'No cuentas con permiso para acceder a esta pantalla. Contacta al administrador.'
          )}
          tokens={tokens}
        />
      ) : (
        <div className="space-y-3.5">
          <div className="relative">
            <VortexInput
              type="text"
              autoFocus
              value={searchTerm}
              onChange={onSearchChange}
              leadingIcon={Search}
              placeholder={t('lookup.searchPlaceholder', 'Buscar en {title} por código o descripción...', {
                title: metadata?.title || t('common.catalog', 'catálogo'),
              })}
              size="md"
              tokens={tokens}
            />
            {isLoading && (
              <div className="absolute right-3 top-1/2 -translate-y-1/2">
                <VortexSpinner variant="ring" size="sm" tokens={tokens} />
              </div>
            )}
          </div>

          {error && (
            <VortexErrorState
              code="PICK-ERR"
              title={t('lookup.errorTitle', 'Error querying catalog')}
              message={error}
              tokens={tokens}
            />
          )}

          {!isLoading && items.length === 0 && !error && (
            <VortexEmptyState
              title={t('lookup.noResults', 'No matching records found')}
              description={t('lookup.noResultsDesc', 'Try adjusting your search terms or verify active company.')}
              tokens={tokens}
            />
          )}

          {items.length > 0 && (
            <VortexDataTable tokens={tokens}>
              <thead
                className="uppercase text-[10px] font-bold tracking-wider border-b"
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                  color: tokens.textMuted,
                }}
              >
                <tr>
                  <th className="px-3.5 py-2.5 text-left">{t('lookup.codeOrId', 'Code / ID')}</th>
                  <th className="px-3.5 py-2.5 text-left">{t('lookup.description', 'Description')}</th>
                  {metadata?.columns
                    ?.filter(
                      (col) =>
                        col.field !== 'ID' &&
                        col.field !== 'Descripcion' &&
                        col.field !== 'Codigo'
                    )
                    .slice(0, 3)
                    .map((col) => (
                      <th key={col.field} className="px-3.5 py-2.5 text-left">
                        {col.header}
                      </th>
                    ))}
                  <th className="px-3.5 py-2.5 text-right">{t('common.actions', 'Action')}</th>
                </tr>
              </thead>
              <tbody className="divide-y" style={{ borderColor: tokens.borderDefault }}>
                {items.map((item, idx) => {
                  const isHighlighted = idx === highlightedIndex;
                  const isCurrentSelected =
                    selectedItem?.id === item.id || value === item.id;

                  return (
                    <tr
                      key={`${item.id}-${idx}`}
                      onClick={() => onSelect(item)}
                      onMouseEnter={() => setHighlightedIndex(idx)}
                      className="cursor-pointer transition-colors"
                      style={{
                        backgroundColor: isHighlighted
                          ? tokens.semanticCryoBg
                          : isCurrentSelected
                          ? tokens.bgElevated
                          : tokens.bgSurface,
                      }}
                    >
                      <td className="px-3.5 py-2.5 whitespace-nowrap">
                        <span
                          className="px-2 py-0.5 rounded text-[10px] font-bold border"
                          style={{
                            backgroundColor: tokens.bgElevated,
                            color: tokens.accentPrimary,
                            borderColor: tokens.borderDefault,
                          }}
                        >
                          {item.code || item.id}
                        </span>
                      </td>
                      <td
                        className="px-3.5 py-2.5 font-semibold"
                        style={{ color: tokens.textPrimary }}
                      >
                        {item.description}
                      </td>
                      {metadata?.columns
                        ?.filter(
                          (col) =>
                            col.field !== 'ID' &&
                            col.field !== 'Descripcion' &&
                            col.field !== 'Codigo'
                        )
                        .slice(0, 3)
                        .map((col) => (
                          <td
                            key={col.field}
                            className="px-3.5 py-2.5"
                            style={{ color: tokens.textSecondary }}
                          >
                            {String(item.additionalData?.[col.field] ?? '—')}
                          </td>
                        ))}
                      <td className="px-3.5 py-2.5 text-right">
                        <VortexButton
                          variant={isCurrentSelected ? 'cryo' : 'primary'}
                          size="sm"
                          icon={isCurrentSelected ? Check : ExternalLink}
                          onClick={(e) => {
                            e?.stopPropagation();
                            onSelect(item);
                          }}
                          tokens={tokens}
                        >
                          {isCurrentSelected ? t('common.active', 'Active') : t('common.select', 'Select')}
                        </VortexButton>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </VortexDataTable>
          )}
        </div>
      )}
    </VortexModal>
  );
};
