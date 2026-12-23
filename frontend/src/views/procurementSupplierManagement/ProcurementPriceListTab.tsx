import React from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexStatusBadge,
  VortexSpinner,
  VortexEmptyState,
  VortexDataTable,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import { Plus } from 'lucide-react';
import type {
  ProcurementSupplierPriceListDto,
  ProcurementPriceListItemDto,
} from '../../types/modular-engine';
import type { VortexDataTableColumn } from '../../components/vortex';

interface ProcurementPriceListTabProps {
  filteredPriceLists: ProcurementSupplierPriceListDto[];
  priceListSearch: string;
  setPriceListSearch: (val: string) => void;
  priceListColumns: VortexDataTableColumn<ProcurementSupplierPriceListDto>[];
  selectedPriceList: ProcurementSupplierPriceListDto | null;
  priceListItems: ProcurementPriceListItemDto[];
  actionLoading: boolean;
  onOpenPriceListItems: (list: ProcurementSupplierPriceListDto) => void;
  onNewPriceList: () => void;
  onNewPriceListItem: () => void;
}

export const ProcurementPriceListTab: React.FC<ProcurementPriceListTabProps> = ({
  filteredPriceLists,
  priceListSearch,
  setPriceListSearch,
  priceListColumns,
  selectedPriceList,
  priceListItems,
  actionLoading,
  onOpenPriceListItems,
  onNewPriceList,
  onNewPriceListItem,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
        <div className="w-full sm:w-80">
          <VortexInput
            type="text"
            placeholder={t('Buscar por código, proveedor o RFC...')}
            value={priceListSearch}
            onChange={(val) => setPriceListSearch(val)}
          />
        </div>

        <VortexButton variant="primary" size="sm" onClick={onNewPriceList}>
          <Plus className="w-4 h-4 mr-2" />
          Nueva Lista de Precios
        </VortexButton>
      </div>

      {filteredPriceLists.length === 0 ? (
        <VortexEmptyState
          title={t('No hay listas de precios registradas')}
          description="Comienza registrando una lista de precios para definir descuentos y tarifas pactadas con proveedores."
        />
      ) : (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2">
            <VortexDataTable
              columns={priceListColumns}
              data={filteredPriceLists}
              emptyText="No hay listas de precios registradas"
              rowKey="id"
              onRowClick={(list) => onOpenPriceListItems(list)}
            />
          </div>

          <div
            className="rounded-xl border p-4 flex flex-col justify-between"
            style={{ background: tokens.bgSurface, borderColor: tokens.borderDefault }}
          >
            <div>
              <div
                className="flex items-center justify-between pb-3 border-b"
                style={{ borderColor: tokens.borderDefault }}
              >
                <div>
                  <h3 className="font-semibold text-sm" style={{ color: tokens.textPrimary }}>
                    {selectedPriceList ? `Artículos de ${selectedPriceList.listCode}` : 'Artículos de la Lista'}
                  </h3>
                  <p className="text-xs" style={{ color: tokens.textMuted }}>
                    {selectedPriceList ? selectedPriceList.supplierName : 'Selecciona una lista para ver sus insumos'}
                  </p>
                </div>
                {selectedPriceList && (
                  <VortexButton variant="secondary" size="sm" onClick={onNewPriceListItem}>
                    <Plus className="w-3.5 h-3.5 mr-1" />
                    Agregar
                  </VortexButton>
                )}
              </div>

              {actionLoading ? (
                <div className="flex justify-center items-center py-12">
                  <VortexSpinner size="sm" />
                </div>
              ) : !selectedPriceList ? (
                <div className="py-12 text-center text-sm" style={{ color: tokens.textMuted }}>
                  Haz clic en cualquier lista para consultar o agregar artículos y descuentos acordados.
                </div>
              ) : priceListItems.length === 0 ? (
                <div className="py-12 text-center text-sm" style={{ color: tokens.textMuted }}>
                  No hay artículos dados de alta en esta lista de precios.
                </div>
              ) : (
                <div className="space-y-3 mt-3 max-h-96 overflow-y-auto pr-1">
                  {priceListItems.map((item) => (
                    <div
                      key={item.id}
                      className="p-3 rounded-lg border flex flex-col gap-1 text-xs"
                      style={{ background: tokens.bgElevated, borderColor: tokens.borderDefault }}
                    >
                      <div className="flex items-center justify-between">
                        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
                          {item.supplyItemCode}
                        </span>
                        <VortexStatusBadge status={item.status} />
                      </div>
                      <div className="font-medium" style={{ color: tokens.textPrimary }}>
                        {item.supplyItemName}
                      </div>
                      <div
                        className="flex items-center justify-between pt-1 border-t mt-1"
                        style={{ borderColor: tokens.borderDefault }}
                      >
                        <span style={{ color: tokens.textMuted }}>
                          Base: ${item.baseListPrice.toFixed(2)} (-{item.discountPercent}%)
                        </span>
                        <span className="font-bold text-sm" style={{ color: tokens.semanticOkText }}>
                          Pactado: ${item.agreedNetPrice.toFixed(2)}
                        </span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
