import React from 'react';
import { Users, PlusCircle, UserCheck, FileCheck2 } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexDataTable,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';
import type {
  WorkerStaffingRequisitionDto,
  WorkerStaffingAssignmentDto,
  WorkerIncidentAgreementDto,
} from '../../types/modular-engine';
import type { OccupationalHealthTabId } from './types';
import {
  requisitionColumns,
  assignmentColumns,
  agreementColumns,
} from './occupationalHealthColumns';

interface OccupationalHealthStaffingAndAgreementsTabsProps {
  activeTab: OccupationalHealthTabId;
  requisitions: WorkerStaffingRequisitionDto[];
  assignments: WorkerStaffingAssignmentDto[];
  agreements: WorkerIncidentAgreementDto[];
  onOpenNewRequisitionModal: () => void;
  onOpenNewAssignmentModal: () => void;
  onOpenNewAgreementModal: () => void;
}

export const OccupationalHealthStaffingAndAgreementsTabs: React.FC<
  OccupationalHealthStaffingAndAgreementsTabsProps
> = ({
  activeTab,
  requisitions,
  assignments,
  agreements,
  onOpenNewRequisitionModal,
  onOpenNewAssignmentModal,
  onOpenNewAgreementModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'staffing' && (
        <div className="space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
            <div>
              <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Users className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                Requisiciones de Talento y Asignaciones Especializadas
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Control de plazas vacantes por departamento y asignación de colaboradores a almacén, taller o patio operativo.
              </p>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton variant="secondary" onClick={onOpenNewRequisitionModal}>
                <PlusCircle className="w-4 h-4 mr-2" />
                
                {t('Nueva Requisición')}
              </VortexButton>
              <VortexButton variant="primary" onClick={onOpenNewAssignmentModal}>
                <UserCheck className="w-4 h-4 mr-2" />
                Asignar Colaborador
              </VortexButton>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <VortexBlockShell title="Requisiciones de Vacantes Abiertas">
              {requisitions.length === 0 ? (
                <VortexEmptyState
                  title="No hay requisiciones activas"
                  description="Crea una solicitud de vacante para iniciar los procesos de atracción y selección de talento."
                />
              ) : (
                <VortexDataTable
                  data={requisitions}
                  columns={requisitionColumns}
                  emptyMessage="No hay requisiciones activas."
                />
              )}
            </VortexBlockShell>

            <VortexBlockShell title={t('Asignaciones de Colaboradores a Patios / Almacén / Taller')}>
              {assignments.length === 0 ? (
                <VortexEmptyState
                  title={t('No hay colaboradores asignados')}
                  description="Asigna colaboradores a áreas operativas específicas como almacén de refacciones o recibo amarradores."
                />
              ) : (
                <VortexDataTable
                  data={assignments}
                  columns={assignmentColumns}
                  emptyMessage="No hay colaboradores asignados."
                />
              )}
            </VortexBlockShell>
          </div>
        </div>
      )}

      {activeTab === 'agreements' && (
        <div className="space-y-6">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
            <div>
              <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <FileCheck2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                Acuerdos Conciliatorios de Incidencias Operativas
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Registro formal de actas administrativas, hechos, compromisos de capacitación correctiva y convenios bipartitas RH-Sindicato.
              </p>
            </div>
            <VortexButton variant="primary" onClick={onOpenNewAgreementModal}>
              <PlusCircle className="w-4 h-4 mr-2" />
              Nueva Acta de Acuerdo
            </VortexButton>
          </div>

          <VortexBlockShell title={t('Catálogo de Acuerdos y Actas Administrativas Formalizadas')}>
            {agreements.length === 0 ? (
              <VortexEmptyState
                title={t('No hay actas de acuerdo registradas')}
                description="Registra un acta administrativa cuando ocurra una incidencia operativa que requiera formalización o acuerdos."
                actionLabel="Registrar Acta"
                onAction={onOpenNewAgreementModal}
              />
            ) : (
              <VortexDataTable
                data={agreements}
                columns={agreementColumns}
                emptyMessage="No hay actas de acuerdo registradas."
              />
            )}
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
