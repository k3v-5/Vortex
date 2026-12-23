import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface OperationsExcellenceTabsContentProps {
  activeTab: string;
  companyId: number;
  setIsNewIncidentModalOpen: (open: boolean) => void;
  setIsNewChecklistModalOpen: (open: boolean) => void;
  setIsNewEvidenceModalOpen: (open: boolean) => void;
  setIsNewAdvanceModalOpen: (open: boolean) => void;
  setIsNewSupplementModalOpen: (open: boolean) => void;
  setIsNewSavingsModalOpen: (open: boolean) => void;
  setIsNewHelpArticleModalOpen: (open: boolean) => void;
}

export const OperationsExcellenceTabsContent: React.FC<OperationsExcellenceTabsContentProps> = ({
  activeTab,
  companyId,
  setIsNewIncidentModalOpen,
  setIsNewChecklistModalOpen,
  setIsNewEvidenceModalOpen,
  setIsNewAdvanceModalOpen,
  setIsNewSupplementModalOpen,
  setIsNewSavingsModalOpen,
  setIsNewHelpArticleModalOpen,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'incidencias_operativas' && (
        <VortexBlockShell
          title={t('Auditoría de Incidencias Operativas y Siniestros en Ruta')}
          subtitle={t('Monitoreo y resolución de fallas mecánicas, accidentes viales, demoras logísticas y reporte de costos estimados de remediación')}
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setIsNewIncidentModalOpen(true)}
              className="flex items-center gap-2"
            >
              <Plus className="w-4 h-4" />
              
              {t('Reportar Incidencia')}
            </VortexButton>
          }
        >
          <DynamicBrowserGrid
            browserKey="incidencias-operativas-grid"
            companyId={companyId}
            onRowClick={() => {}}
          />
        </VortexBlockShell>
      )}

      {activeTab === 'checklists_inspeccion' && (
        <VortexBlockShell
          title={t('Checklists de Inspección Físico-Mecánica y Seguridad Operativa')}
          subtitle="Protocolo pre-viaje de puntos críticos: estado de frenos, iluminación, neumáticos, compartimientos estancos y documentación"
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setIsNewChecklistModalOpen(true)}
              className="flex items-center gap-2"
            >
              <Plus className="w-4 h-4" />
              Nuevo Checklist
            </VortexButton>
          }
        >
          <DynamicBrowserGrid
            browserKey="checklists-inspeccion-grid"
            companyId={companyId}
            onRowClick={() => {}}
          />
        </VortexBlockShell>
      )}

      {activeTab === 'evidencias_digitales' && (
        <VortexBlockShell
          title={t('Bóveda Digital de Evidencias y Soporte Documental')}
          subtitle={t('Almacenamiento seguro e indexación de comprobantes, fotografías de carga y acuses de recibo')}
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setIsNewEvidenceModalOpen(true)}
              className="flex items-center gap-2"
            >
              <Plus className="w-4 h-4" />
              Adjuntar Evidencia
            </VortexButton>
          }
        >
          <DynamicBrowserGrid
            browserKey="evidencias-digitales-grid"
            companyId={companyId}
            onRowClick={() => {}}
          />
        </VortexBlockShell>
      )}

      {activeTab === 'catalogos_sat' && (
        <VortexBlockShell
          title={t('Catálogos Normativos SAT Carta Porte y Claves de Unidades Master')}
          subtitle={t('Claves fiscales de embalajes, materiales peligrosos SCT/SEMARNAT y unidades de medida estandarizadas para timbrado de complementos')}
        >
          <DynamicBrowserGrid
            browserKey="reporte-unidades-master-grid"
            companyId={companyId}
            onRowClick={() => {}}
          />
        </VortexBlockShell>
      )}

      {activeTab === 'caja_ahorro_viaticos' && (
        <div className="space-y-6">
          <VortexBlockShell
            title={t('Consolidación de Solicitudes de Viáticos Operativos')}
            subtitle="Unificación de anticipos de viaje en una sola dispersión bancaria CLABE para optimización de comisiones de tesorería"
            headerExtra={
              <div className="flex gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => setIsNewAdvanceModalOpen(true)}
                  className="flex items-center gap-2"
                >
                  <Plus className="w-4 h-4" />
                  Consolidar Viáticos
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={() => setIsNewSupplementModalOpen(true)}
                  className="flex items-center gap-2"
                >
                  <Plus className="w-4 h-4" />
                  Nueva Adenda de Convenio
                </VortexButton>
              </div>
            }
          >
            <DynamicBrowserGrid
              browserKey="viaticos-unir-solicitudes-grid"
              companyId={companyId}
              onRowClick={() => {}}
            />
          </VortexBlockShell>

          <VortexBlockShell
            title="Padrón de Empleados en Caja y Fondo de Ahorro"
            subtitle={t('Control de aportaciones quincenales, match patronal corporativo y cálculo acumulado de rendimientos')}
            headerExtra={
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setIsNewSavingsModalOpen(true)}
                className="flex items-center gap-2"
              >
                <Plus className="w-4 h-4" />
                Inscribir Empleado
              </VortexButton>
            }
          >
            <DynamicBrowserGrid
              browserKey="caja-ahorro-trabajadores-grid"
              companyId={companyId}
              onRowClick={() => {}}
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'ayuda_changelog' && (
        <VortexBlockShell
          title={t('Mesa de Ayuda, Base de Conocimiento y Bitácora de Versiones')}
          subtitle="Repositorio de manuales de usuario, catálogos de diagnóstico técnico y notas de lanzamiento de la plataforma Vortex"
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setIsNewHelpArticleModalOpen(true)}
              className="flex items-center gap-2"
            >
              <Plus className="w-4 h-4" />
              Publicar Artículo
            </VortexButton>
          }
        >
          <DynamicBrowserGrid
            browserKey="catalogo-danos-grid"
            companyId={companyId}
            onRowClick={() => {}}
          />
        </VortexBlockShell>
      )}
    </>
  );
};
