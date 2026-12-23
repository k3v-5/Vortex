import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n
} from '../../components/vortex';
import {
  EquipmentChecklistTemplateDto,
  EquipmentChecklistExecutionDto,
  ExecutionFormState,
  ApproveFormState
} from './equipmentChecklistTypes';

interface EquipmentChecklistExecutionModalsProps {
  showNewExecutionModal: boolean;
  onCloseNewExecutionModal: () => void;
  handleCreateExecution: (e: React.FormEvent) => void;
  executionForm: ExecutionFormState;
  setExecutionForm: React.Dispatch<React.SetStateAction<ExecutionFormState>>;
  templates: EquipmentChecklistTemplateDto[];

  showApproveModal: boolean;
  onCloseApproveModal: () => void;
  handleApproveExecution: (e: React.FormEvent) => void;
  approveForm: ApproveFormState;
  setApproveForm: React.Dispatch<React.SetStateAction<ApproveFormState>>;
  selectedExecution: EquipmentChecklistExecutionDto | null;
}

export const EquipmentChecklistExecutionModals: React.FC<EquipmentChecklistExecutionModalsProps> = ({
  showNewExecutionModal,
  onCloseNewExecutionModal,
  handleCreateExecution,
  executionForm,
  setExecutionForm,
  templates,
  showApproveModal,
  onCloseApproveModal,
  handleApproveExecution,
  approveForm,
  setApproveForm,
  selectedExecution
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <>
      {showNewExecutionModal && (
        <VortexModal
          title={vt('Ejecutar Nuevo Checklist Técnico')}
          isOpen={showNewExecutionModal}
          onClose={onCloseNewExecutionModal}
        >
          <form onSubmit={handleCreateExecution} className="space-y-4">
            <VortexSelect
              label="Plantilla de Checklist"
              value={executionForm.templateId}
              onChange={(val) => setExecutionForm({ ...executionForm, templateId: parseInt(val) || 0 })}
            >
              {templates.map((t) => (
                <option key={t.id} value={t.id}>
                  {t.code} - {t.title} ({t.equipmentType})
                </option>
              ))}
            </VortexSelect>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="No. Económico de Unidad"
                type="text"
                required
                value={executionForm.equipmentEconomicNumber}
                onChange={(val) => setExecutionForm({ ...executionForm, equipmentEconomicNumber: val })}
              />
              <VortexSelect
                label={vt('Tipo de Equipo')}
                value={executionForm.equipmentType}
                onChange={(val) => setExecutionForm({ ...executionForm, equipmentType: val })}
              >
                <option value="TRACTOCAMION">{vt('Tractocamión')}</option>
                <option value="REMOLQUE">Remolque / Caja Seca</option>
                <option value="MAQUINARIA">Maquinaria Pesada</option>
                <option value="MONTACARGAS">Montacargas</option>
              </VortexSelect>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre del Inspector"
                type="text"
                required
                value={executionForm.inspectorName}
                onChange={(val) => setExecutionForm({ ...executionForm, inspectorName: val })}
              />
              <VortexInput
                label="Ubicación (Patio / Base)"
                type="text"
                required
                value={executionForm.locationYardOrBase}
                onChange={(val) => setExecutionForm({ ...executionForm, locationYardOrBase: val })}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Puntuación (%)"
                type="number"
                min="0"
                max="100"
                required
                value={executionForm.scorePercentage}
                onChange={(val) => setExecutionForm({ ...executionForm, scorePercentage: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Ítems Revisados"
                type="number"
                min="1"
                required
                value={executionForm.totalItemsChecked}
                onChange={(val) => setExecutionForm({ ...executionForm, totalItemsChecked: parseInt(val) || 0 })}
              />
              <VortexInput
                label="Defectos Encontrados"
                type="number"
                min="0"
                required
                value={executionForm.totalDefectsFound}
                onChange={(val) => setExecutionForm({ ...executionForm, totalDefectsFound: parseInt(val) || 0 })}
              />
            </div>

            <VortexInput
              label="Firma Digital del Inspector"
              type="text"
              required
              className="font-mono text-xs"
              value={executionForm.inspectorDigitalSignature}
              onChange={(val) => setExecutionForm({ ...executionForm, inspectorDigitalSignature: val })}
            />

            <VortexTextarea
              label="Observaciones Generales"
              rows={2}
              value={executionForm.generalNotes}
              onChange={(val) => setExecutionForm({ ...executionForm, generalNotes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseNewExecutionModal}>
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Guardar Checklist
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApproveModal && selectedExecution && (
        <VortexModal
          title={`Aprobar Checklist: ${selectedExecution.folio}`}
          isOpen={showApproveModal}
          onClose={onCloseApproveModal}
        >
          <form onSubmit={handleApproveExecution} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgSubtle)] text-xs space-y-1">
              <div><span className="font-semibold">{vt('Unidad:')}</span> {selectedExecution.equipmentEconomicNumber}</div>
              <div><span className="font-semibold">Inspector:</span> {selectedExecution.inspectorName}</div>
              <div><span className="font-semibold">Calificación:</span> {selectedExecution.scorePercentage}%</div>
              <div><span className="font-semibold">Defectos:</span> {selectedExecution.totalDefectsFound}</div>
            </div>

            <VortexInput
              label="Supervisor que Aprueba"
              type="text"
              required
              value={approveForm.approvedBy}
              onChange={(val) => setApproveForm({ ...approveForm, approvedBy: val })}
            />

            <VortexInput
              label="Firma Digital de Supervisor"
              type="text"
              required
              className="font-mono text-xs"
              value={approveForm.supervisorDigitalSignature}
              onChange={(val) => setApproveForm({ ...approveForm, supervisorDigitalSignature: val })}
            />

            <VortexTextarea
              label="Notas de Supervisión"
              rows={2}
              value={approveForm.notes}
              onChange={(val) => setApproveForm({ ...approveForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton type="button" variant="secondary" onClick={onCloseApproveModal}>
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton type="submit" variant="primary">
                Aprobar y Certificar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
