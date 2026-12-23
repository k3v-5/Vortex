import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n
} from '../../components/vortex';
import {
  WorkshopToolItemDto,
  ToolFormState,
  AssignToolFormState,
  ReturnToolFormState
} from './equipmentChecklistTypes';

interface EquipmentChecklistToolModalsProps {
  showNewToolModal: boolean;
  onCloseNewToolModal: () => void;
  handleCreateTool: (e: React.FormEvent) => void;
  toolForm: ToolFormState;
  setToolForm: React.Dispatch<React.SetStateAction<ToolFormState>>;

  showAssignToolModal: boolean;
  onCloseAssignToolModal: () => void;
  handleAssignTool: (e: React.FormEvent) => void;
  assignToolForm: AssignToolFormState;
  setAssignToolForm: React.Dispatch<React.SetStateAction<AssignToolFormState>>;
  selectedTool: WorkshopToolItemDto | null;

  showReturnToolModal: boolean;
  onCloseReturnToolModal: () => void;
  handleReturnTool: (e: React.FormEvent) => void;
  returnToolForm: ReturnToolFormState;
  setReturnToolForm: React.Dispatch<React.SetStateAction<ReturnToolFormState>>;
}

export const EquipmentChecklistToolModals: React.FC<EquipmentChecklistToolModalsProps> = ({
  showNewToolModal,
  onCloseNewToolModal,
  handleCreateTool,
  toolForm,
  setToolForm,
  showAssignToolModal,
  onCloseAssignToolModal,
  handleAssignTool,
  assignToolForm,
  setAssignToolForm,
  selectedTool,
  showReturnToolModal,
  onCloseReturnToolModal,
  handleReturnTool,
  returnToolForm,
  setReturnToolForm
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewToolModal && (
        <VortexModal
          title="Registrar Herramienta en Pañol de Taller"
          isOpen={showNewToolModal}
          onClose={onCloseNewToolModal}
        >
          <form onSubmit={handleCreateTool} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código de Herramienta"
                type="text"
                required
                placeholder="TOOL-TORQ-01"
                className="uppercase"
                value={toolForm.toolCode}
                onChange={(val) => setToolForm({ ...toolForm, toolCode: val.toUpperCase() })}
              />
              <VortexSelect
                label="Tipo de Herramienta"
                value={toolForm.toolType}
                onChange={(val) => setToolForm({ ...toolForm, toolType: val })}
              >
                <option value="ESPECIALIZADA">Especializada / Precisión</option>
                <option value="NEUMATICA">Neumática</option>
                <option value="ELECTRICA">Eléctrica</option>
                <option value="MANUAL">Manual</option>
              </VortexSelect>
            </div>

            <VortexInput
              label="Nombre de la Herramienta"
              type="text"
              required
              placeholder="Torquímetro Digital 3/4 pulg"
              value={toolForm.name}
              onChange={(val) => setToolForm({ ...toolForm, name: val })}
            />

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label={t('Marca')}
                type="text"
                required
                placeholder="Snap-on"
                value={toolForm.brand}
                onChange={(val) => setToolForm({ ...toolForm, brand: val })}
              />
              <VortexInput
                label={t('Modelo')}
                type="text"
                required
                placeholder="TECH3FR250"
                value={toolForm.model}
                onChange={(val) => setToolForm({ ...toolForm, model: val })}
              />
              <VortexInput
                label="No. Serie"
                type="text"
                required
                placeholder="SN-98234-A"
                value={toolForm.serialNumber}
                onChange={(val) => setToolForm({ ...toolForm, serialNumber: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Costo de Adquisición (MXN)"
                type="number"
                step="100"
                min="0"
                required
                value={toolForm.acquisitionCostMxn}
                onChange={(val) => setToolForm({ ...toolForm, acquisitionCostMxn: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Ubicación en Taller"
                type="text"
                required
                placeholder="Pañol General Estante C"
                value={toolForm.currentLocationOrBay}
                onChange={(val) => setToolForm({ ...toolForm, currentLocationOrBay: val })}
              />
            </div>

            <VortexCheckbox
              label="Requiere calibración periódica certificada"
              checked={toolForm.requiresCalibration}
              onChange={(checked) => setToolForm({ ...toolForm, requiresCalibration: checked })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewToolModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Herramienta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAssignToolModal && selectedTool && (
        <VortexModal
          title={`Asignar Herramienta: ${selectedTool.name}`}
          isOpen={showAssignToolModal}
          onClose={onCloseAssignToolModal}
        >
          <form onSubmit={handleAssignTool} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgSubtle)] text-xs space-y-1">
              <div><span className="font-semibold">{t('Código:')}</span> {selectedTool.toolCode}</div>
              <div><span className="font-semibold">Marca / Serie:</span> {selectedTool.brand} ({selectedTool.serialNumber})</div>
            </div>

            <VortexInput
              label="Técnico que Recibe en Resguardo"
              type="text"
              required
              value={assignToolForm.assignedToTechnician}
              onChange={(val) => setAssignToolForm({ ...assignToolForm, assignedToTechnician: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Fecha Estimada de Devolución"
                type="date"
                required
                value={assignToolForm.expectedReturnDateUtc}
                onChange={(val) => setAssignToolForm({ ...assignToolForm, expectedReturnDateUtc: val })}
              />
              <VortexInput
                label="Supervisado Por"
                type="text"
                required
                value={assignToolForm.supervisedBy}
                onChange={(val) => setAssignToolForm({ ...assignToolForm, supervisedBy: val })}
              />
            </div>

            <VortexInput
              label="Condición de Entrega"
              type="text"
              required
              value={assignToolForm.handoverCondition}
              onChange={(val) => setAssignToolForm({ ...assignToolForm, handoverCondition: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseAssignToolModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Entregar Herramienta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReturnToolModal && selectedTool && (
        <VortexModal
          title={`Devolución de Herramienta: ${selectedTool.name}`}
          isOpen={showReturnToolModal}
          onClose={onCloseReturnToolModal}
        >
          <form onSubmit={handleReturnTool} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgSubtle)] text-xs space-y-1">
              <div><span className="font-semibold">{t('Código:')}</span> {selectedTool.toolCode}</div>
              <div><span className="font-semibold">Marca / Serie:</span> {selectedTool.brand} ({selectedTool.serialNumber})</div>
            </div>

            <VortexInput
              label="Condición de Devolución"
              type="text"
              required
              value={returnToolForm.returnCondition}
              onChange={(val) => setReturnToolForm({ ...returnToolForm, returnCondition: val })}
            />

            <VortexInput
              label="Supervisado / Recibido Por"
              type="text"
              required
              value={returnToolForm.supervisedBy}
              onChange={(val) => setReturnToolForm({ ...returnToolForm, supervisedBy: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseReturnToolModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Confirmar Devolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
