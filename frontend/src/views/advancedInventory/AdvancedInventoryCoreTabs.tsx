import React from 'react';
import {
  ClipboardList,
  Plus,
  Truck,
  Droplets,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSpinner,
  VortexEnterpriseDataGrid,
  VortexDataTable,
  VortexDataGridColumn,
 useVortexI18n, } from '../../components/vortex';
import {
  AdvancedPhysicalInventoryAuditDto,
  WarehouseStockTransferDto,
  UreaTransferDispersionDto,
  PhysicalInventoryDetailDto,
} from '../../types/modular-engine';
import { AdvancedInventoryTabId } from './types';

interface AdvancedInventoryCoreTabsProps {
  activeTab: AdvancedInventoryTabId;
  isLoadingData: boolean;
  // Audits
  audits: AdvancedPhysicalInventoryAuditDto[];
  auditColumns: VortexDataGridColumn<AdvancedPhysicalInventoryAuditDto>[];
  selectedAuditForDetails: AdvancedPhysicalInventoryAuditDto | null;
  setSelectedAuditForDetails: (audit: AdvancedPhysicalInventoryAuditDto | null) => void;
  auditDetails: PhysicalInventoryDetailDto[];
  onOpenAuditModal: () => void;
  // Transfers
  transfers: WarehouseStockTransferDto[];
  transferColumns: VortexDataGridColumn<WarehouseStockTransferDto>[];
  onOpenTransferModal: () => void;
  // Urea
  ureaDispersions: UreaTransferDispersionDto[];
  ureaColumns: VortexDataGridColumn<UreaTransferDispersionDto>[];
  onOpenUreaModal: () => void;
}

export const AdvancedInventoryCoreTabs: React.FC<AdvancedInventoryCoreTabsProps> = ({
  activeTab,
  isLoadingData,
  audits,
  auditColumns,
  selectedAuditForDetails,
  setSelectedAuditForDetails,
  auditDetails,
  onOpenAuditModal,
  transfers,
  transferColumns,
  onOpenTransferModal,
  ureaDispersions,
  ureaColumns,
  onOpenUreaModal,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'audits') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <ClipboardList className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Auditorías de Inventario Físico y Cíclico
          </h2>
          <VortexButton variant="primary" size="sm" onClick={onOpenAuditModal}>
            <Plus className="w-4 h-4 mr-1.5" /> Nueva Sesión de Conteo
          </VortexButton>
        </div>

        <VortexBlockShell
          code="WMS-AUD-01"
          businessRulesKey="workshop"
          title={t('Catálogo de Auditorías de Almacén')}
          subtitle={t('Conteo físico cíclico y total, conciliación de diferencias y aplicación de ajustes')}
        >
          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={auditColumns}
              data={audits}
              title={t('Auditorías de Inventario Físico')}
              exportFileName="Auditorias_Inventario_Fisico"
            />
          )}
        </VortexBlockShell>

        {selectedAuditForDetails && (
          <VortexBlockShell
            code="WMS-AUD-02"
            title={`Partidas y Marbetes: ${selectedAuditForDetails.auditFolio} (${selectedAuditForDetails.warehouseName})`}
            subtitle={t('Desglose de existencias teóricas contra conteo físico capturado por marbete')}
          >
            <div className="mb-4 flex items-center justify-between">
              <div className="text-sm text-[var(--vtx-textMuted)]">
                Total Partidas: <strong className="text-[var(--vtx-textPrimary)]">{auditDetails.length}</strong> | 
                Varianza Acumulada: <strong className="text-[var(--vtx-semanticCritText)] font-mono">${selectedAuditForDetails.totalCostVariance.toFixed(2)} MXN</strong>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => setSelectedAuditForDetails(null)}
              >
                Ocultar Detalle
              </VortexButton>
            </div>

            <VortexDataTable>
              <thead className="bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border-b border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                <tr>
                  <th className="py-2 px-3">{t('Código')}</th>
                  <th className="py-2 px-3">{t('Descripción')}</th>
                  <th className="py-2 px-3">Ubicación</th>
                  <th className="py-2 px-3 text-right">Teórico</th>
                  <th className="py-2 px-3 text-right">Físico</th>
                  <th className="py-2 px-3 text-right">{t('Diferencia')}</th>
                  <th className="py-2 px-3 text-right">Varianza (MXN)</th>
                  <th className="py-2 px-3 text-center">{t('Estatus')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-[var(--vtx-borderDefault)] font-mono">
                {auditDetails.map((d) => (
                  <tr key={d.id} className="hover:bg-[var(--vtx-bgElevated)] hover:bg-[var(--vtx-bgSubtle)]">
                    <td className="py-2 px-3 font-bold text-[var(--vtx-textPrimary)]">{d.productCode}</td>
                    <td className="py-2 px-3 font-sans text-[var(--vtx-textSecondary)]">{d.productName}</td>
                    <td className="py-2 px-3 text-[var(--vtx-textMuted)] font-sans">{d.locationAisleShelf}</td>
                    <td className="py-2 px-3 text-right">{d.theoreticalQuantity} {d.unitOfMeasure}</td>
                    <td className="py-2 px-3 text-right font-bold">{d.physicalCountQuantity} {d.unitOfMeasure}</td>
                    <td className={`py-2 px-3 text-right font-bold ${d.varianceQuantity < 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                      {d.varianceQuantity}
                    </td>
                    <td className={`py-2 px-3 text-right font-bold ${d.varianceAmount < 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                      ${d.varianceAmount.toFixed(2)}
                    </td>
                    <td className="py-2 px-3 text-center font-sans">
                      <span className={`px-2 py-0.5 rounded text-[10px] font-bold ${d.itemStatus === 'MATCHED' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
                        {d.itemStatus}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </VortexDataTable>
          </VortexBlockShell>
        )}
      </div>
    );
  }

  if (activeTab === 'transfers') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <Truck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Mesa de Traspasos Inter-Almacén y Embarques
          </h2>
          <VortexButton variant="primary" size="sm" onClick={onOpenTransferModal}>
            <Plus className="w-4 h-4 mr-1.5" /> Registrar Traspaso
          </VortexButton>
        </div>

        <VortexBlockShell
          code="WMS-TRP-01"
          title="Traspasos de Refacciones en Tránsito y Concluidos"
          subtitle="Transferencias inter-almacén con número de guía, sello de seguridad y recepción"
        >
          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={transferColumns}
              data={transfers}
              title="Traspasos de Almacén"
              exportFileName="Traspasos_Inter_Almacen"
            />
          )}
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'urea') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <Droplets className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Dispensación y Traspaso de Urea Líquida (AdBlue - ISO 22241)
          </h2>
          <VortexButton variant="primary" size="sm" onClick={onOpenUreaModal}>
            <Plus className="w-4 h-4 mr-1.5" /> Nuevo Despacho Urea
          </VortexButton>
        </div>

        <div className="p-4 rounded-lg bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] flex flex-col md:flex-row items-start md:items-center justify-between gap-4">
          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-semanticCryoText)]">
              Parámetros de Calidad SCR Euro 5/6 (ISO 22241-1)
            </h3>
            <p className="text-xs text-[var(--vtx-semanticCryoText)] mt-0.5">
              La densidad estándar requerida a 20°C es de <strong>1.0870 a 1.0930 g/cm³</strong> (32.5% urea de alta pureza). Despachos fuera de rango son rechazados para evitar cristalización y daño al catalizador.
            </p>
          </div>
          <div className="px-3 py-1.5 bg-[var(--vtx-bgSurface)] rounded border border-[var(--vtx-semanticCryoBorder)] font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)] whitespace-nowrap">
            Rango Certificado: 1.0900 ± 0.003 g/cm³
          </div>
        </div>

        <VortexBlockShell
          code="WMS-UREA-01"
          title={t('Bitácora de Despachos de Urea y Carga a Cisternas')}
          subtitle={t('Dispensación y control de fluido de escape diésel (DEF/Urea) con trazabilidad de lote y odómetro')}
        >
          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={ureaColumns}
              data={ureaDispersions}
              title={t('Despachos de Urea Liquida')}
              exportFileName="Despachos_Urea_AdBlue"
            />
          )}
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
