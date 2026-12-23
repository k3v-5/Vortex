import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { useVortexTheme } from '../../components/vortex';
import {
  CorporateDepartmentDto,
  CorporateJobPositionDto,
  OperatingBaseDto,
  CreateCorporateDepartmentRequest,
  CreateCorporateJobPositionRequest,
  CreatePersonnelRequisitionRequest,
} from '../../types/modular-engine';

export interface CorporateGovernanceModalsPart2Props {
  isDeptModalOpen: boolean;
  setIsDeptModalOpen: (v: boolean) => void;
  newDept: CreateCorporateDepartmentRequest;
  setNewDept: React.Dispatch<React.SetStateAction<CreateCorporateDepartmentRequest>>;
  handleCreateDept: (e: React.FormEvent) => Promise<void>;

  isPositionModalOpen: boolean;
  setIsPositionModalOpen: (v: boolean) => void;
  newPosition: CreateCorporateJobPositionRequest;
  setNewPosition: React.Dispatch<React.SetStateAction<CreateCorporateJobPositionRequest>>;
  handleCreatePosition: (e: React.FormEvent) => Promise<void>;
  departments: CorporateDepartmentDto[];

  isRequisitionModalOpen: boolean;
  setIsRequisitionModalOpen: (v: boolean) => void;
  newRequisition: CreatePersonnelRequisitionRequest;
  setNewRequisition: React.Dispatch<React.SetStateAction<CreatePersonnelRequisitionRequest>>;
  handleCreateRequisition: (e: React.FormEvent) => Promise<void>;
  jobPositions: CorporateJobPositionDto[];
  operatingBases: OperatingBaseDto[];
}

export const CorporateGovernanceModalsPart2: React.FC<CorporateGovernanceModalsPart2Props> = ({
  isDeptModalOpen,
  setIsDeptModalOpen,
  newDept,
  setNewDept,
  handleCreateDept,
  isPositionModalOpen,
  setIsPositionModalOpen,
  newPosition,
  setNewPosition,
  handleCreatePosition,
  departments,
  isRequisitionModalOpen,
  setIsRequisitionModalOpen,
  newRequisition,
  setNewRequisition,
  handleCreateRequisition,
  jobPositions,
  operatingBases,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal: Departamento */}
      <VortexModal
        isOpen={isDeptModalOpen}
        onClose={() => setIsDeptModalOpen(false)}
        title={t('Crear Departamento Organizacional')}
      >
        <form onSubmit={handleCreateDept} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Código')}
              </label>
              <VortexInput
                value={newDept.code}
                onChange={(val) => setNewDept({ ...newDept, code: val })}
                placeholder="DEP-LOG"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Centro de Costos
              </label>
              <VortexInput
                value={newDept.costCenterCode}
                onChange={(val) => setNewDept({ ...newDept, costCenterCode: val })}
                placeholder="CC-LOG-500"
                required
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Nombre')}
            </label>
            <VortexInput
              value={newDept.name}
              onChange={(val) => setNewDept({ ...newDept, name: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Responsable / Titular
            </label>
            <VortexInput
              value={newDept.managerName}
              onChange={(val) => setNewDept({ ...newDept, managerName: val })}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsDeptModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Departamento
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Puesto */}
      <VortexModal
        isOpen={isPositionModalOpen}
        onClose={() => setIsPositionModalOpen(false)}
        title={t('Crear Puesto de Trabajo')}
      >
        <form onSubmit={handleCreatePosition} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Departamento')}
              </label>
              <VortexSelect
                value={String(newPosition.departmentId)}
                onChange={(val) => setNewPosition({ ...newPosition, departmentId: parseInt(val) || 1 })}
                options={departments.map((d) => ({ value: String(d.id), label: d.name }))}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Código Puesto
              </label>
              <VortexInput
                value={newPosition.code}
                onChange={(val) => setNewPosition({ ...newPosition, code: val })}
                placeholder="POS-MON-GPS"
                required
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Título del Puesto
            </label>
            <VortexInput
              value={newPosition.title}
              onChange={(val) => setNewPosition({ ...newPosition, title: val })}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Categoría')}
              </label>
              <VortexSelect
                value={newPosition.workerCategory}
                onChange={(val) => setNewPosition({ ...newPosition, workerCategory: val })}
                options={[
                  { value: 'OPERATIVO', label: 'Operativo' },
                  { value: 'ADMINISTRATIVO', label: 'Administrativo' },
                  { value: 'DIRECTIVO', label: 'Directivo' },
                  { value: 'MANTENIMIENTO', label: 'Mantenimiento' },
                ]}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Riesgo IMSS
              </label>
              <VortexSelect
                value={newPosition.riskLevel}
                onChange={(val) => setNewPosition({ ...newPosition, riskLevel: val })}
                options={[
                  { value: 'CLASE_I', label: 'Clase I (Oficina)' },
                  { value: 'CLASE_II', label: 'Clase II' },
                  { value: 'CLASE_III', label: 'Clase III (Taller)' },
                  { value: 'CLASE_IV', label: 'Clase IV' },
                  { value: 'CLASE_V', label: 'Clase V (Transporte)' },
                ]}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Salario Mínimo (MXN)
              </label>
              <VortexInput
                type="number"
                value={newPosition.minSalaryMxn}
                onChange={(val) => setNewPosition({ ...newPosition, minSalaryMxn: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Salario Máximo (MXN)
              </label>
              <VortexInput
                type="number"
                value={newPosition.maxSalaryMxn}
                onChange={(val) => setNewPosition({ ...newPosition, maxSalaryMxn: parseFloat(val) || 0 })}
                required
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsPositionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Puesto
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Requisición */}
      <VortexModal
        isOpen={isRequisitionModalOpen}
        onClose={() => setIsRequisitionModalOpen(false)}
        title={t('Crear Requisición de Personal')}
      >
        <form onSubmit={handleCreateRequisition} className="space-y-4">
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Departamento')}
              </label>
              <VortexSelect
                value={String(newRequisition.departmentId)}
                onChange={(val) => setNewRequisition({ ...newRequisition, departmentId: parseInt(val) || 1 })}
                options={departments.map((d) => ({ value: String(d.id), label: d.name }))}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Puesto Vacante
              </label>
              <VortexSelect
                value={String(newRequisition.jobPositionId)}
                onChange={(val) => setNewRequisition({ ...newRequisition, jobPositionId: parseInt(val) || 1 })}
                options={jobPositions.map((pos) => ({ value: String(pos.id), label: pos.title }))}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Terminal / Base
              </label>
              <VortexSelect
                value={String(newRequisition.baseId)}
                onChange={(val) => setNewRequisition({ ...newRequisition, baseId: parseInt(val) || 1 })}
                options={operatingBases.map((b) => ({ value: String(b.id), label: `${b.code} - ${b.name}` }))}
              />
            </div>
          </div>
          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Vacantes Solicitadas
              </label>
              <VortexInput
                type="number"
                min="1"
                max="10"
                value={newRequisition.positionsRequestedCount}
                onChange={(val) => setNewRequisition({ ...newRequisition, positionsRequestedCount: parseInt(val) || 1 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Tipo de Contrato
              </label>
              <VortexSelect
                value={newRequisition.contractType}
                onChange={(val) => setNewRequisition({ ...newRequisition, contractType: val })}
                options={[
                  { value: 'PERMANENTE', label: 'Permanente' },
                  { value: 'TEMPORAL', label: 'Temporal' },
                  { value: 'HONORARIOS', label: 'Honorarios' },
                  { value: 'POR_OBRA', label: 'Por Obra Determinada' },
                ]}
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Motivo Requisición
              </label>
              <VortexSelect
                value={newRequisition.requisitionReason}
                onChange={(val) => setNewRequisition({ ...newRequisition, requisitionReason: val })}
                options={[
                  { value: 'NUEVA_CREACION', label: 'Nueva Creación' },
                  { value: 'REPOSICION', label: 'Reposición' },
                  { value: 'INCREMENTO_TEMPORAL', label: 'Incremento Temporal' },
                  { value: 'INCAPACIDAD', label: 'Incapacidad' },
                ]}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Salario Mínimo Ofertado
              </label>
              <VortexInput
                type="number"
                value={newRequisition.minOfferedSalaryMxn}
                onChange={(val) => setNewRequisition({ ...newRequisition, minOfferedSalaryMxn: parseFloat(val) || 0 })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Salario Máximo Ofertado
              </label>
              <VortexInput
                type="number"
                value={newRequisition.maxOfferedSalaryMxn}
                onChange={(val) => setNewRequisition({ ...newRequisition, maxOfferedSalaryMxn: parseFloat(val) || 0 })}
                required
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Jefe Directo
              </label>
              <VortexInput
                value={newRequisition.directBossName}
                onChange={(val) => setNewRequisition({ ...newRequisition, directBossName: val })}
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Nombre Solicitante
              </label>
              <VortexInput
                value={newRequisition.requestedByName}
                onChange={(val) => setNewRequisition({ ...newRequisition, requestedByName: val })}
                required
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsRequisitionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Emitir Requisición
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
