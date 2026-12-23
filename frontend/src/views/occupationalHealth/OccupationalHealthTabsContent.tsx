import React from 'react';
import {
  VortexDataTable,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  DriverMedicalExamDto,
  DrugAlcoholTestRecordDto,
  OccupationalDisabilityRecordDto,
  DriverFatigueAssessmentNOM087Dto,
  OccupationalConsultationPrescriptionDto,
} from '../../types/modular-engine';
import type { OccupationalHealthTab } from './types';
import {
  drugColumns,
  fatigueColumns,
  prescriptionColumns,
} from './occupationalHealthColumns';

interface OccupationalHealthTabsContentProps {
  activeTab: OccupationalHealthTab;
  exams: DriverMedicalExamDto[];
  examFilter: string;
  setExamFilter: (val: string) => void;
  examStatusFilter: string;
  setExamStatusFilter: (val: string) => void;
  examColumns: VortexDataTableColumn<DriverMedicalExamDto>[];
  drugTests: DrugAlcoholTestRecordDto[];
  drugFilter: string;
  setDrugFilter: (val: string) => void;
  drugStatusFilter: string;
  setDrugStatusFilter: (val: string) => void;
  disabilities: OccupationalDisabilityRecordDto[];
  disabilityFilter: string;
  setDisabilityFilter: (val: string) => void;
  disabilityStatusFilter: string;
  setDisabilityStatusFilter: (val: string) => void;
  disabilityColumns: VortexDataTableColumn<OccupationalDisabilityRecordDto>[];
  fatigueList: DriverFatigueAssessmentNOM087Dto[];
  fatigueFilter: string;
  setFatigueFilter: (val: string) => void;
  fatigueStatusFilter: string;
  setFatigueStatusFilter: (val: string) => void;
  prescriptions: OccupationalConsultationPrescriptionDto[];
  prescriptionFilter: string;
  setPrescriptionFilter: (val: string) => void;
}

export const OccupationalHealthTabsContent: React.FC<OccupationalHealthTabsContentProps> = ({
  activeTab,
  exams,
  examFilter,
  setExamFilter,
  examStatusFilter,
  setExamStatusFilter,
  examColumns,
  drugTests,
  drugFilter,
  setDrugFilter,
  drugStatusFilter,
  setDrugStatusFilter,
  disabilities,
  disabilityFilter,
  setDisabilityFilter,
  disabilityStatusFilter,
  setDisabilityStatusFilter,
  disabilityColumns,
  fatigueList,
  fatigueFilter,
  setFatigueFilter,
  fatigueStatusFilter,
  setFatigueStatusFilter,
  prescriptions,
  prescriptionFilter,
  setPrescriptionFilter,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'exams' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por Folio, Operador, RFC o Médico...')}
                value={examFilter}
                onChange={(val) => setExamFilter(val)}
              />
            </div>
            <div className="w-64">
              <VortexSelect
                value={examStatusFilter}
                onChange={(val) => setExamStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los dictámenes' },
                  { value: 'FitForDuty', label: 'Apto para el servicio' },
                  { value: 'ConditionallyFitWithGlasses', label: 'Apto condicionado a lentes' },
                  { value: 'TemporarilySuspended', label: 'Suspendido preventivo' },
                  { value: 'UnfitForDuty', label: 'No apto definitivo' },
                ]}
              />
            </div>
          </div>

          <VortexDataTable
            data={exams}
            columns={examColumns}
            emptyMessage="No se encontraron expedientes médicos con los filtros aplicados."
          />
        </div>
      )}

      {activeTab === 'drugs' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por Folio, Operador, Laboratorio o Cadena de Custodia...')}
                value={drugFilter}
                onChange={(val) => setDrugFilter(val)}
              />
            </div>
            <div className="w-64">
              <VortexSelect
                value={drugStatusFilter}
                onChange={(val) => setDrugStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los resultados' },
                  { value: 'NegativeClean', label: 'Negativo / Limpio' },
                  { value: 'PositiveConfirmed', label: 'Positivo Confirmado' },
                  { value: 'DilutedAdulterated', label: 'Muestra Adulterada' },
                  { value: 'RefusalToTest', label: 'Negativa a Prueba' },
                ]}
              />
            </div>
          </div>

          <VortexDataTable
            data={drugTests}
            columns={drugColumns}
            emptyMessage="No se encontraron registros toxicológicos con los filtros aplicados."
          />
        </div>
      )}

      {activeTab === 'disabilities' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por Folio IMSS, Empleado, Diagnóstico o Clínica...')}
                value={disabilityFilter}
                onChange={(val) => setDisabilityFilter(val)}
              />
            </div>
            <div className="w-64">
              <VortexSelect
                value={disabilityStatusFilter}
                onChange={(val) => setDisabilityStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los estatus' },
                  { value: 'PendingApproval', label: 'Pendiente de Autorización' },
                  { value: 'AuthorizedByHR', label: 'Autorizada por RRHH' },
                  { value: 'Rejected', label: 'Rechazada' },
                  { value: 'ClosedReturnToWork', label: 'Cerrada / Alta Médica' },
                ]}
              />
            </div>
          </div>

          <VortexDataTable
            data={disabilities}
            columns={disabilityColumns}
            emptyMessage="No se encontraron incapacidades IMSS con los filtros aplicados."
          />
        </div>
      )}

      {activeTab === 'fatigue' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por Folio, Operador o Unidad...')}
                value={fatigueFilter}
                onChange={(val) => setFatigueFilter(val)}
              />
            </div>
            <div className="w-64">
              <VortexSelect
                value={fatigueStatusFilter}
                onChange={(val) => setFatigueStatusFilter(val)}
                options={[
                  { value: 'TODOS', label: 'Todos los dictámenes' },
                  { value: 'FitToDriveClear', label: 'Apto para conducir (Limpio)' },
                  { value: 'CautionRestRecommended', label: 'Precaución / Pausa requerida' },
                  { value: 'UnfitFatigueViolation', label: 'Infracción Fatiga / No Apto' },
                ]}
              />
            </div>
          </div>

          <VortexDataTable
            data={fatigueList}
            columns={fatigueColumns}
            emptyMessage="No se encontraron filtros de fatiga registrados con los filtros aplicados."
          />
        </div>
      )}

      {activeTab === 'prescriptions' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por Folio, Empleado, Diagnóstico o Médico...')}
                value={prescriptionFilter}
                onChange={(val) => setPrescriptionFilter(val)}
              />
            </div>
          </div>

          <VortexDataTable
            data={prescriptions}
            columns={prescriptionColumns}
            emptyMessage="No se encontraron consultas registradas."
          />
        </div>
      )}
    </>
  );
};
