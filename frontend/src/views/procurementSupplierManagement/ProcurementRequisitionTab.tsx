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
  SupplyRequisitionDto,
  SupplyRequisitionItemDto,
} from '../../types/modular-engine';
import type { VortexDataTableColumn } from '../../components/vortex';

interface ProcurementRequisitionTabProps {
  filteredRequisitions: SupplyRequisitionDto[];
  requisitionSearch: string;
  setRequisitionSearch: (val: string) => void;
  requisitionColumns: VortexDataTableColumn<SupplyRequisitionDto>[];
  selectedRequisition: SupplyRequisitionDto | null;
  requisitionItems: SupplyRequisitionItemDto[];
  actionLoading: boolean;
  onOpenRequisitionItems: (req: SupplyRequisitionDto) => void;
  onNewRequisition: () => void;
  onDispenseItem: (item: SupplyRequisitionItemDto) => void;
}

export const ProcurementRequisitionTab: React.FC<ProcurementRequisitionTabProps> = ({
  filteredRequisitions,
  requisitionSearch,
  setRequisitionSearch,
  requisitionColumns,
  selectedRequisition,
  requisitionItems,
  actionLoading,
  onOpenRequisitionItems,
  onNewRequisition,
  onDispenseItem,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-3">
        <div className="w-full sm:w-80">
          <VortexInput
            type="text"
            placeholder={t('Buscar por folio, solicitante o departamento...')}
            value={requisitionSearch}
            onChange={(val) => setRequisitionSearch(val)}
          />
        </div>

        <VortexButton variant="primary" size="sm" onClick={onNewRequisition}>
          <Plus className="w-4 h-4 mr-2" />
          Nueva Requisición de Insumos
        </VortexButton>
      </div>

      {filteredRequisitions.length === 0 ? (
        <VortexEmptyState
          title="No hay requisiciones registradas"
          description="Crea una solicitud de materiales, refacciones o fluidos para unidades operativas o cuadrillas de taller."
        />
      ) : (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2">
            <VortexDataTable
              columns={requisitionColumns}
              data={filteredRequisitions}
              emptyText="No hay requisiciones registradas"
              rowKey="id"
              onRowClick={(req) => onOpenRequisitionItems(req)}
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
                    {selectedRequisition ? `Partidas de ${selectedRequisition.requisitionFolio}` : 'Partidas Solicitadas'}
                  </h3>
                  <p className="text-xs" style={{ color: tokens.textMuted }}>
                    {selectedRequisition
                      ? `${selectedRequisition.requestedByWorkerName} (${selectedRequisition.department})`
                      : 'Selecciona una requisición'}
                  </p>
                </div>
              </div>

              {actionLoading ? (
                <div className="flex justify-center items-center py-12">
                  <VortexSpinner size="sm" />
                </div>
              ) : !selectedRequisition ? (
                <div className="py-12 text-center text-sm" style={{ color: tokens.textMuted }}>
                  Selecciona una requisición para ver sus insumos y realizar el despacho de almacén.
                </div>
              ) : requisitionItems.length === 0 ? (
                <div className="py-12 text-center text-sm" style={{ color: tokens.textMuted }}>
                  No hay partidas asignadas a esta requisición.
                </div>
              ) : (
                <div className="space-y-3 mt-3 max-h-96 overflow-y-auto pr-1">
                  {requisitionItems.map((item) => (
                    <div
                      key={item.id}
                      className="p-3 rounded-lg border flex flex-col gap-1.5 text-xs"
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
                          Solicitado: {item.quantityRequested} | Despachado: {item.quantityDispensed}
                        </span>
                        {item.status !== 'SURTIDO_TOTAL' && (
                          <VortexButton
                            variant="ghost"
                            size="xs"
                            onClick={() => onDispenseItem(item)}
                          >
                            Surtir
                          </VortexButton>
                        )}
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
