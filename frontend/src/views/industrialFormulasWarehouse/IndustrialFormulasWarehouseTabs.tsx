import React from 'react';
import {
  FlaskConical,
  Boxes,
  PackagePlus,
  Barcode,
  Layers,
  FileText,
  Warehouse,
  Plus,
} from 'lucide-react';
import { VortexTabs, VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { IndustrialWarehouseTabId } from './types';

interface IndustrialFormulasWarehouseTabsProps {
  activeTab: IndustrialWarehouseTabId;
  setActiveTab: (tab: IndustrialWarehouseTabId) => void;
  selectedCompanyId: number;
  tokens: any;
  onNewFormula: () => void;
  onProgramMix: () => void;
  onConfirmMix: () => void;
  onGenerateAutoRequisition: () => void;
}

export const IndustrialFormulasWarehouseTabs: React.FC<IndustrialFormulasWarehouseTabsProps> = ({
  activeTab,
  setActiveTab,
  selectedCompanyId,
  tokens,
  onNewFormula,
  onProgramMix,
  onConfirmMix,
  onGenerateAutoRequisition,
}) => {
  const tabsConfig = [
    { id: 'formulas', label: 'Fórmulas de Transformación', icon: FlaskConical },
    { id: 'revolturas', label: 'Lotes de Revoltura', icon: Layers },
    { id: 'reorden', label: 'Puntos de Reorden', icon: PackagePlus },
    { id: 'codigos_barras', label: 'Códigos de Barras', icon: Barcode },
    { id: 'almacen_tanques', label: 'Almacenes y Tanques', icon: Warehouse },
    { id: 'empaque', label: 'Control de Empaque', icon: Boxes },
  ];

  return (
    <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)]">
        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as IndustrialWarehouseTabId)}
        />
      </div>

      <div className="p-4">
        {activeTab === 'formulas' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Navegador y Auditoría de Fórmulas Maestras de Producción y Transformación
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onNewFormula}
                icon={Plus}
              >
                Nueva Fórmula
              </VortexButton>
            </div>

            <DynamicBrowserGrid
              browserKey="confirmacion-revolturas-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}

        {activeTab === 'revolturas' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Trazabilidad Operativa y Consumo de Lotes de Revoltura y Mezclas
              </span>
              <div className="flex gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={onProgramMix}
                  icon={Plus}
                >
                  Programar Lote
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={onConfirmMix}
                  icon={FileText}
                >
                  Confirmar Preparación
                </VortexButton>
              </div>
            </div>

            <DynamicBrowserGrid
              browserKey="reporte-revolturas-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}

        {activeTab === 'reorden' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Monitor de Puntos de Reorden y Generador Automático de Requisiciones
              </span>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onGenerateAutoRequisition}
                icon={Layers}
              >
                Generar Requisición Automática
              </VortexButton>
            </div>

            <DynamicBrowserGrid
              browserKey="reporte-puntos-reorden-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}

        {activeTab === 'codigos_barras' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Navegador y Control de Códigos de Barras y Formatos de Etiqueta Térmica
              </span>
            </div>

            <DynamicBrowserGrid
              browserKey="productos-codigos-barras-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}

        {activeTab === 'almacen_tanques' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Monitor de Existencias en Almacén y Niveles de Tanques de Granel / Líquidos
              </span>
            </div>

            <DynamicBrowserGrid
              browserKey="reporte-almacen-tanques-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}

        {activeTab === 'empaque' && (
          <div className="space-y-4">
            <div className="flex justify-between items-center">
              <span className="text-xs font-semibold" style={{ color: tokens.textSecondary }}>
                Control y Reporte de Consumo de Materiales de Empaque y Embalaje
              </span>
            </div>

            <DynamicBrowserGrid
              browserKey="reporte-empaque-grid"
              companyId={selectedCompanyId}
            />
          </div>
        )}
      </div>
    </div>
  );
};
