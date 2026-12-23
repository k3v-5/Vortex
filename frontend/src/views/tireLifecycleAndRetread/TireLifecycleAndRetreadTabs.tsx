import React from 'react';
import {
  RotateCcw,
  CheckCircle2,
  Trash2,
  Truck,
  Wrench
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';

interface TireLifecycleAndRetreadTabsProps {
  state: ReturnType<typeof useTireLifecycleAndRetreadState>;
}

export const TireLifecycleAndRetreadTabs: React.FC<TireLifecycleAndRetreadTabsProps> = ({
  state
}) => {
  const { tokens } = useVortexTheme();

  const {
    selectedCompanyId,
    activeTab,
    setActiveTab,
    refreshKey,
    setShowMountModal,
    setShowUnmountModal,
    setShowRetreadModal,
    setShowReceiveRetreadModal,
    setShowScrapModal
  } = state;

  const tabOptions = [
    { id: 'almacen', label: 'Inventario y Almacén' },
    { id: 'montaje', label: 'Asignación y Montaje' },
    { id: 'semaforo', label: 'Semáforo y Profundidad' },
    { id: 'inspecciones', label: 'Historial de Inspecciones' },
    { id: 'renovado', label: 'Órdenes de Renovado' },
    { id: 'reportes', label: 'Reporte Ejecutivo y CPK' },
  ];

  return (
    <div className="flex flex-col space-y-4">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <VortexTabs
          tabs={tabOptions}
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab)}
        />

        <div className="flex items-center gap-2">
          {activeTab === 'montaje' && (
            <>
              <VortexButton variant="cryo" size="sm" onClick={() => setShowMountModal(true)}>
                <Truck className="w-4 h-4 mr-1.5" />
                Montar Llanta
              </VortexButton>
              <VortexButton variant="secondary" size="sm" onClick={() => setShowUnmountModal(true)}>
                <RotateCcw className="w-4 h-4 mr-1.5" />
                Desmontar Llanta
              </VortexButton>
            </>
          )}

          {activeTab === 'renovado' && (
            <>
              <VortexButton variant="primary" size="sm" onClick={() => setShowRetreadModal(true)}>
                <Wrench className="w-4 h-4 mr-1.5" />
                Enviar Casco a Renovado
              </VortexButton>
              <VortexButton variant="secondary" size="sm" onClick={() => setShowReceiveRetreadModal(true)}>
                <CheckCircle2 className="w-4 h-4 mr-1.5" />
                Recibir Renovado
              </VortexButton>
            </>
          )}

          {activeTab === 'reportes' && (
            <VortexButton variant="danger" size="sm" onClick={() => setShowScrapModal(true)}>
              <Trash2 className="w-4 h-4 mr-1.5" />
              Dar de Baja a Desecho
            </VortexButton>
          )}
        </div>
      </div>

      <VortexBlockShell title={tabOptions.find(t => t.id === activeTab)?.label || 'Datos'}>
        {activeTab === 'almacen' && (
          <div className="space-y-4">
            <DynamicBrowserGrid
              key={`almacen-${refreshKey}`}
              browserKey="almacen-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Inventario de Neumáticos en Almacén y Flota"
            />
          </div>
        )}

        {activeTab === 'montaje' && (
          <div className="space-y-4">
            <DynamicBrowserGrid
              key={`montaje-${refreshKey}`}
              browserKey="asignaciones-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Historial de Asignaciones y Posición de Montaje en Unidades"
            />
          </div>
        )}

        {activeTab === 'semaforo' && (
          <div className="space-y-4">
            <div
              className="p-3.5 rounded-lg border flex items-center justify-between text-xs"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault
              }}
            >
              <span className="font-semibold uppercase tracking-wider">Criterios de Semaforización NOM-012/SCT:</span>
              <div className="flex items-center gap-4">
                <span className="inline-flex items-center gap-1.5 text-[var(--vtx-semanticOkText)] font-medium">
                  <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticOkText)]"></span>
                  Verde Óptimo (&gt; 5.0 mm)
                </span>
                <span className="inline-flex items-center gap-1.5 text-[var(--vtx-semanticWarnText)] font-medium">
                  <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticWarnText)]"></span>
                  Amarillo Precaución (3.1 - 5.0 mm)
                </span>
                <span className="inline-flex items-center gap-1.5 text-[var(--vtx-semanticCritText)] font-medium">
                  <span className="w-2.5 h-2.5 rounded-full bg-[var(--vtx-semanticCritText)]"></span>
                  Rojo Retiro Inmediato (≤ 3.0 mm)
                </span>
              </div>
            </div>
            <DynamicBrowserGrid
              key={`semaforo-${refreshKey}`}
              browserKey="semaforo-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Semáforo de Desgaste y Medición Milimétrica"
            />
          </div>
        )}

        {activeTab === 'inspecciones' && (
          <div className="space-y-4">
            <DynamicBrowserGrid
              key={`inspecciones-${refreshKey}`}
              browserKey="inspecciones-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Registro Histórico de Inspecciones Técnicas y Presión"
            />
          </div>
        )}

        {activeTab === 'renovado' && (
          <div className="space-y-4">
            <DynamicBrowserGrid
              key={`renovado-${refreshKey}`}
              browserKey="renovado-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Control de Procesos de Renovado / Recauchutado de Cascos"
            />
          </div>
        )}

        {activeTab === 'reportes' && (
          <div className="space-y-4">
            <DynamicBrowserGrid
              key={`reportes-${refreshKey}`}
              browserKey="reporte-llantas-grid"
              companyId={selectedCompanyId}
              customTitle="Reporte Ejecutivo, Rendimiento Kilométrico y Costo por Kilómetro (CPK)"
            />
          </div>
        )}
      </VortexBlockShell>
    </div>
  );
};
