import React from 'react';
import {
  ClipboardCheck,
  ShieldCheck,
  CheckCircle2,
  FileText,
  Lock,
  Plus,
} from 'lucide-react';
import {
  VortexTabs,
  VortexButton,
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { usePreTripInspectionState } from './usePreTripInspectionState';
import {
  createInspectionColumns,
  securityInspectionColumns,
} from './preTripInspectionColumns';
import {
  checklistColumns,
  templateColumns,
  equipmentColumns,
} from './preTripInspectionSecondaryColumns';

interface PreTripInspectionTabsProps {
  state: ReturnType<typeof usePreTripInspectionState>;
}

export const PreTripInspectionTabs: React.FC<PreTripInspectionTabsProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    inspections,
    securityInspections,
    checklists,
    templates,
    equipmentList,
    setShowInspectionModal,
    setShowCtpatModal,
    setShowChecklistModal,
    setShowTemplateModal,
    setShowEquipmentModal,
    setSelectedInspectionDetail,
  } = state;

  const inspectionColumns = createInspectionColumns({
    setSelectedInspectionDetail,
  });

  const filteredInspections = searchTerm.trim()
    ? inspections.filter(
        i =>
          i.unitEconomicNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
          (i.trailer1EconomicNumber && i.trailer1EconomicNumber.toLowerCase().includes(searchTerm.toLowerCase())) ||
          i.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
          i.inspectorFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
          i.inspectionFolio.toLowerCase().includes(searchTerm.toLowerCase())
      )
    : inspections;

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={tab => setActiveTab(tab as any)}
        tabs={[
          { id: 'inspections', label: `Inspecciones Pre-Viaje 360° (${inspections.length})`, icon: ClipboardCheck },
          { id: 'ctpat', label: `Seguridad Seguridad / 17 Puntos (${securityInspections.length})`, icon: ShieldCheck },
          { id: 'checklists', label: `Checklists en Patio & App Móvil (${checklists.length})`, icon: CheckCircle2 },
          { id: 'templates', label: `Plantillas de Checklist (${templates.length})`, icon: FileText },
          { id: 'equipment', label: `Accesorios & Equipo de Seguridad (${equipmentList.length})`, icon: Lock },
        ]}
      />

      {activeTab === 'inspections' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 mb-4">
            <div className="w-full sm:w-72">
              <VortexInput
                placeholder={t('Buscar por unidad, operador...')}
                value={searchTerm}
                onChange={val => setSearchTerm(val)}
              />
            </div>

            <div className="flex items-center gap-3 w-full sm:w-auto justify-end">
              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => setShowInspectionModal(true)}
              >
                Nueva Inspección Pre-Viaje
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={inspectionColumns}
            data={filteredInspections}
            emptyText="No hay inspecciones pre-viaje registradas para esta empresa."
            rowKey="id"
          />
        </div>
      )}

      {activeTab === 'ctpat' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 mb-4">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Protocolo Internacional de Seguridad Física 17 Puntos (Seguridad / BASC / FAST)
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Inspección obligatoria de sellos de alta seguridad ISO 17712 y detección de compartimentos ocultos.
              </p>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCtpatModal(true)}
            >
              Nueva Inspección Seguridad 17 Puntos
            </VortexButton>
          </div>

          <VortexDataTable
            columns={securityInspectionColumns}
            data={securityInspections}
            emptyText="No hay inspecciones Seguridad registradas para esta empresa."
            rowKey="id"
          />
        </div>
      )}

      {activeTab === 'checklists' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 mb-4">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Historial de Checklists Operativos Ejecutados
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Auditorías móviles y de patio con calificación de cumplimiento y firmas electrónicas.
              </p>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowChecklistModal(true)}
            >
              Ejecutar Checklist Móvil
            </VortexButton>
          </div>

          <VortexDataTable
            columns={checklistColumns}
            data={checklists}
            emptyText="No hay checklists ejecutados registrados."
            rowKey="id"
          />
        </div>
      )}

      {activeTab === 'templates' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 mb-4">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Plantillas Configurables de Checklist Operativo
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Diseño y versionado de guías de revisión por tipo de vehículo (Tracto, Caja Seca, Pipa, Refrigerado).
              </p>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowTemplateModal(true)}
            >
              Nueva Plantilla
            </VortexButton>
          </div>

          <VortexDataTable
            columns={templateColumns}
            data={templates}
            emptyText="No hay plantillas registradas."
            rowKey="id"
          />
        </div>
      )}

      {activeTab === 'equipment' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-4">
          <div className="flex flex-col sm:flex-row justify-between items-center gap-4 mb-4">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Catálogo e Inventario de Accesorios Obligatorios a Bordo
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Extintores, triángulos de emergencia, calzas metálicas, botiquín y kits HazMat (Físico-Mecánica-SCT).
              </p>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowEquipmentModal(true)}
            >
              Registrar Accesorio
            </VortexButton>
          </div>

          <VortexDataTable
            columns={equipmentColumns}
            data={equipmentList}
            emptyText="No hay accesorios registrados."
            rowKey="id"
          />
        </div>
      )}
    </div>
  );
};
