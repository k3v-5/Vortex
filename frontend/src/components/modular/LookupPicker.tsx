import React, { useState, useEffect } from 'react';
import { Search, X, Lock } from 'lucide-react';
import { api } from '../../api/client';
import { LookupItem, LookupMetadata } from '../../types/modular-engine';
import { useVortexTheme, useVortexI18n } from '../vortex';
import { VortexIconButton } from '../vortex/VortexFormPrimitives';
import { useScopedPermissions } from '../../hooks/usePermissions';
import { useAuth } from '../../contexts/AuthContext';
import { LookupPickerModal } from './lookup/LookupPickerModal';

export interface LookupPickerProps {
  lookupKey: string;
  value?: string;
  label?: string;
  companyId?: number;
  placeholder?: string;
  disabled?: boolean;
  onSelect: (selected: LookupItem | null) => void;
  isStandaloneModal?: boolean;
  isPopupBridge?: boolean;
  permissionScreenKey?: string;
}

export const LookupPicker: React.FC<LookupPickerProps> = ({
  lookupKey,
  value,
  label,
  companyId: propCompanyId,
  placeholder,
  disabled = false,
  onSelect,
  isStandaloneModal = false,
  isPopupBridge = false,
  permissionScreenKey,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const resolvedPlaceholder = placeholder || t('lookup.placeholder', 'Buscar o seleccionar registro...');
  const { user } = useAuth();
  const permissions = useScopedPermissions(lookupKey, permissionScreenKey);
  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;
  const isEffectivelyDisabled = disabled || !permissions.canView;

  const [isOpen, setIsOpen] = useState(isStandaloneModal && permissions.canView);
  const [searchTerm, setSearchTerm] = useState('');
  const [metadata, setMetadata] = useState<LookupMetadata | null>(null);
  const [items, setItems] = useState<LookupItem[]>([]);
  const [selectedItem, setSelectedItem] = useState<LookupItem | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let isMounted = true;
    api
      .getLookupMetadata(lookupKey)
      .then((meta) => {
        if (isMounted) setMetadata(meta);
      })
      .catch((err) => {
        if (isMounted)
          setError(
            t('lookup.metadataError', 'Error al cargar metadatos de {key}: {message}', {
              key: lookupKey,
              message: err.message,
            })
          );
      });

    return () => {
      isMounted = false;
    };
  }, [lookupKey]);

  useEffect(() => {
    if (!isOpen) return;

    setIsLoading(true);
    setError(null);

    const debounceTimer = setTimeout(() => {
      api
        .searchLookup(lookupKey, searchTerm, companyId)
        .then((results) => {
          setItems(results);
          setIsLoading(false);
        })
        .catch((err) => {
          setError(err.message || t('lookup.searchError', 'Error al buscar registros del catálogo'));
          setIsLoading(false);
        });
    }, 250);

    return () => clearTimeout(debounceTimer);
  }, [isOpen, searchTerm, lookupKey, companyId]);

  const handleSelect = (item: LookupItem) => {
    setSelectedItem(item);
    onSelect(item);
    setIsOpen(false);

    if (isPopupBridge && typeof window !== 'undefined' && window.opener) {
      try {
        const opener = window.opener as unknown as { selectId?: (id: string) => void };
        if (opener.selectId) {
          opener.selectId(item.id);
        }
        window.close();
      } catch {
        // Window opener inaccessible (cross-origin or closed)
      }
    }
  };

  const handleClear = (e: React.MouseEvent) => {
    e.stopPropagation();
    setSelectedItem(null);
    onSelect(null);
  };

  return (
    <div className="w-full">
      {label && (
        <label
          className="block text-[11px] font-mono font-bold uppercase tracking-wider mb-1.5"
          style={{ color: tokens.textSecondary }}
        >
          {label}
        </label>
      )}

      {/* Trigger input box */}
      {!isStandaloneModal && (
        <div
          onClick={() => !isEffectivelyDisabled && setIsOpen(true)}
          className={`vortex-interactive flex items-center justify-between px-3 py-2 border rounded-[6px] transition-all ${
            isEffectivelyDisabled ? 'cursor-not-allowed opacity-55' : 'cursor-pointer'
          }`}
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
            color: tokens.textPrimary,
          }}
        >
          <div className="flex items-center gap-2 overflow-hidden">
            {!permissions.canView ? (
              <Lock className="w-4 h-4 shrink-0" style={{ color: tokens.textMuted }} />
            ) : (
              <Search className="w-4 h-4 shrink-0" style={{ color: tokens.accentPrimary }} />
            )}
            <span
              className="truncate text-xs font-mono"
              style={{
                color: !permissions.canView ? tokens.textMuted : (!selectedItem && !value ? tokens.textMuted : tokens.textPrimary),
                fontWeight: selectedItem || value ? 600 : 400,
              }}
            >
              {!permissions.canView
                ? t('auth.accessDenied', 'Acceso Denegado')
                : (selectedItem?.description || value || resolvedPlaceholder)}
            </span>
          </div>

          <div className="flex items-center gap-1.5 shrink-0">
            {(selectedItem || value) && !isEffectivelyDisabled && (
              <VortexIconButton
                icon={X}
                variant="ghost"
                size="xs"
                ariaLabel={t('common.clearFilters', 'Limpiar')}
                onClick={handleClear}
                tokens={tokens}
              />
            )}
            <span
              className="text-[10px] px-1.5 py-0.5 rounded font-mono font-bold border"
              style={{
                backgroundColor: tokens.bgSurface,
                color: tokens.accentPrimary,
                borderColor: tokens.borderDefault,
              }}
            >
              F2
            </span>
          </div>
        </div>
      )}

      {/* Modal Selection Dialog */}
      <LookupPickerModal
        isOpen={isOpen}
        lookupKey={lookupKey}
        metadata={metadata}
        items={items}
        selectedItem={selectedItem}
        value={value}
        searchTerm={searchTerm}
        onSearchChange={setSearchTerm}
        isLoading={isLoading}
        error={error}
        onSelect={handleSelect}
        onClose={() => setIsOpen(false)}
        isStandaloneModal={isStandaloneModal}
        canView={permissions.canView}
      />
    </div>
  );
};
