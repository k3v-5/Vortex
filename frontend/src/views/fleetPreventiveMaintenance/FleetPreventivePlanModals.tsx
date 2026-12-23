import React from 'react';
import {
  PreventiveServiceForecastDto,
  CreatePreventivePlanDto,
  CreatePlanTaskDto,
  CreateVehicleAssignmentDto,
  CreateMechanicalSystemDto,
  CreatePreventiveClassificationDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface FleetPreventivePlanModalsProps {
  actionLoading: boolean;
  showOdometerModal: boolean;
  setShowOdometerModal: (show: boolean) => void;
  selectedForecastForOdo: PreventiveServiceForecastDto | null;
  newOdometerKms: string;
  setNewOdometerKms: (val: string) => void;
  handleUpdateOdometer: (e: React.FormEvent) => void;

  showPlanModal: boolean;
  setShowPlanModal: (show: boolean) => void;
  planForm: CreatePreventivePlanDto;
  setPlanForm: React.Dispatch<React.SetStateAction<CreatePreventivePlanDto>>;
  handleCreatePlan: (e: React.FormEvent) => void;

  showTaskModal: boolean;
  setShowTaskModal: (show: boolean) => void;
  taskForm: CreatePlanTaskDto;
  setTaskForm: React.Dispatch<React.SetStateAction<CreatePlanTaskDto>>;
  handleAddTask: (e: React.FormEvent) => void;

  showAssignModal: boolean;
  setShowAssignModal: (show: boolean) => void;
  assignForm: CreateVehicleAssignmentDto;
  setAssignForm: React.Dispatch<React.SetStateAction<CreateVehicleAssignmentDto>>;
  handleAssignVehicle: (e: React.FormEvent) => void;

  showSystemModal: boolean;
  setShowSystemModal: (show: boolean) => void;
  systemForm: CreateMechanicalSystemDto;
  setSystemForm: React.Dispatch<React.SetStateAction<CreateMechanicalSystemDto>>;
  handleCreateSystem: (e: React.FormEvent) => void;

  showClassificationModal: boolean;
  setShowClassificationModal: (show: boolean) => void;
  classificationForm: CreatePreventiveClassificationDto;
  setClassificationForm: React.Dispatch<React.SetStateAction<CreatePreventiveClassificationDto>>;
  handleCreateClassification: (e: React.FormEvent) => void;
}

export const FleetPreventivePlanModals: React.FC<FleetPreventivePlanModalsProps> = ({
  actionLoading,
  showOdometerModal,
  setShowOdometerModal,
  selectedForecastForOdo,
  newOdometerKms,
  setNewOdometerKms,
  handleUpdateOdometer,
  showPlanModal,
  setShowPlanModal,
  planForm,
  setPlanForm,
  handleCreatePlan,
  showTaskModal,
  setShowTaskModal,
  taskForm,
  setTaskForm,
  handleAddTask,
  showAssignModal,
  setShowAssignModal,
  assignForm,
  setAssignForm,
  handleAssignVehicle,
  showSystemModal,
  setShowSystemModal,
  systemForm,
  setSystemForm,
  handleCreateSystem,
  showClassificationModal,
  setShowClassificationModal,
  classificationForm,
  setClassificationForm,
  handleCreateClassification,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showOdometerModal}
        onClose={() => setShowOdometerModal(false)}
        title={`Actualizar Odómetro: ${selectedForecastForOdo?.economicNumber}`}
      >
        <form onSubmit={handleUpdateOdometer} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Plan actual: <strong>{selectedForecastForOdo?.planTitle}</strong>.
            Último servicio: {selectedForecastForOdo?.lastServiceOdometerKms.toLocaleString()} km.
          </p>
          <VortexValidatedInput
            label="Nuevo Kilometraje de Odómetro"
            value={newOdometerKms}
            onChange={(val) => setNewOdometerKms(val)}
            placeholder={t('Ej. 145000')}
            ruleType="DECIMAL"
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowOdometerModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Actualizando...' : 'Recalcular Pronóstico'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showPlanModal}
        onClose={() => setShowPlanModal(false)}
        title="Nuevo Plan de Mantenimiento Preventivo"
      >
        <form onSubmit={handleCreatePlan} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código del Plan"
              value={planForm.planCode}
              onChange={(val) => setPlanForm(prev => ({ ...prev, planCode: val }))}
              placeholder="PM-TR-01"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Tipo de Unidad"
              value={planForm.targetVehicleType}
              onChange={(val) => setPlanForm(prev => ({ ...prev, targetVehicleType: val }))}
              placeholder={t('Tractocamión')}
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Título / Nombre del Plan"
            value={planForm.planTitle}
            onChange={(val) => setPlanForm(prev => ({ ...prev, planTitle: val }))}
            placeholder="Preventivo Mayor 50,000 km"
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Intervalo Kilómetros"
              value={planForm.intervalKilometers.toString()}
              onChange={(val) => setPlanForm(prev => ({ ...prev, intervalKilometers: parseInt(val, 10) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Intervalo Días"
              value={planForm.intervalDays.toString()}
              onChange={(val) => setPlanForm(prev => ({ ...prev, intervalDays: parseInt(val, 10) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Tolerancia Kilómetros"
              value={planForm.toleranceKilometers.toString()}
              onChange={(val) => setPlanForm(prev => ({ ...prev, toleranceKilometers: parseInt(val, 10) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label={t('Costo Estimado ($)')}
              value={planForm.estimatedTotalCost.toString()}
              onChange={(val) => setPlanForm(prev => ({ ...prev, estimatedTotalCost: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowPlanModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Guardando...' : 'Crear Plan'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showTaskModal}
        onClose={() => setShowTaskModal(false)}
        title={t('Agregar Tarea a la Matriz de Mantenimiento')}
      >
        <form onSubmit={handleAddTask} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código de Tarea"
              value={taskForm.taskCode}
              onChange={(val) => setTaskForm(prev => ({ ...prev, taskCode: val }))}
              placeholder="TSK-MOT-01"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Tipo de Acción"
              value={taskForm.actionType}
              onChange={(val) => setTaskForm(prev => ({ ...prev, actionType: val }))}
              placeholder={t('Cambio, Inspección, Calibración')}
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Descripción de la Tarea"
            value={taskForm.taskName}
            onChange={(val) => setTaskForm(prev => ({ ...prev, taskName: val }))}
            placeholder={t('Cambio de aceite sintético y filtros de combustible')}
            ruleType="REQUIRED"
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Horas Estándar"
              value={taskForm.standardHours.toString()}
              onChange={(val) => setTaskForm(prev => ({ ...prev, standardHours: parseFloat(val) || 1 }))}
              ruleType="DECIMAL"
            />
            <div className="flex items-center gap-2 pt-6">
              <VortexCheckbox
                id="isCriticalSafety"
                checked={taskForm.isCriticalSafetyItem}
                onChange={(chk) => setTaskForm(prev => ({ ...prev, isCriticalSafetyItem: chk }))}
                label="Ítem Crítico de Seguridad (Bloqueante)"
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowTaskModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Guardando...' : 'Agregar Tarea'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAssignModal}
        onClose={() => setShowAssignModal(false)}
        title="Vincular Unidad a Plan Preventivo"
      >
        <form onSubmit={handleAssignVehicle} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Económico de Unidad')}
              value={assignForm.economicNumber}
              onChange={(val) => setAssignForm(prev => ({ ...prev, economicNumber: val }))}
              placeholder="ECO-205"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Modelo / Versión"
              value={assignForm.vehicleModel}
              onChange={(val) => setAssignForm(prev => ({ ...prev, vehicleModel: val }))}
              placeholder="Kenworth T680 2024"
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Kilometraje Inicial / Base"
            value={assignForm.startingOdometerKms.toString()}
            onChange={(val) => setAssignForm(prev => ({ ...prev, startingOdometerKms: parseInt(val, 10) || 0 }))}
            ruleType="DECIMAL"
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowAssignModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Asignando...' : 'Confirmar Asignación'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showSystemModal}
        onClose={() => setShowSystemModal(false)}
        title="Registrar Sistema Mecánico"
      >
        <form onSubmit={handleCreateSystem} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código del Sistema"
              value={systemForm.systemCode}
              onChange={(val) => setSystemForm(prev => ({ ...prev, systemCode: val }))}
              placeholder="SYS-FRENOS"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Categoría de Subsistema"
              value={systemForm.subsystemCategory}
              onChange={(val) => setSystemForm(prev => ({ ...prev, subsystemCategory: val }))}
              placeholder={t('Neumático, Eléctrico, Motor')}
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Nombre del Sistema"
            value={systemForm.name}
            onChange={(val) => setSystemForm(prev => ({ ...prev, name: val }))}
            placeholder="Sistema de Frenos Neumáticos y ABS"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Descripción Funcional"
            value={systemForm.description}
            onChange={(val) => setSystemForm(prev => ({ ...prev, description: val }))}
            placeholder={t('Componentes de frenado por aire, válvulas y sensores de rueda...')}
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowSystemModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Registrando...' : 'Guardar Sistema'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showClassificationModal}
        onClose={() => setShowClassificationModal(false)}
        title="Registrar Clasificación Preventiva"
      >
        <form onSubmit={handleCreateClassification} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Código de Clasificación"
              value={classificationForm.classificationCode}
              onChange={(val) => setClassificationForm(prev => ({ ...prev, classificationCode: val }))}
              placeholder="PM-TIPO-C"
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Nombre de Clasificación"
              value={classificationForm.name}
              onChange={(val) => setClassificationForm(prev => ({ ...prev, name: val }))}
              placeholder={t('Mantenimiento Mayor')}
              ruleType="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Descripción del Alcance"
            value={classificationForm.description}
            onChange={(val) => setClassificationForm(prev => ({ ...prev, description: val }))}
            placeholder="Revisión profunda de tren motriz, inyección y calibración..."
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Horas Estándar"
              value={classificationForm.estimatedDurationHours.toString()}
              onChange={(val) => setClassificationForm(prev => ({ ...prev, estimatedDurationHours: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Costo Estándar Mano de Obra ($)"
              value={classificationForm.standardLaborCost.toString()}
              onChange={(val) => setClassificationForm(prev => ({ ...prev, standardLaborCost: parseFloat(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex items-center gap-2 pt-2">
            <VortexCheckbox
              id="requiresDockPit"
              checked={classificationForm.requiresDockPit}
              onChange={(chk) => setClassificationForm(prev => ({ ...prev, requiresDockPit: chk }))}
              label="Requiere Fosa o Rampa de Elevación en Taller"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" onClick={() => setShowClassificationModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Registrando...' : 'Guardar Clasificación'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
