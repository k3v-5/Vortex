import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { TemplateFormState } from './equipmentChecklistTypes';

interface EquipmentChecklistTemplateModalsProps {
  showNewTemplateModal: boolean;
  onCloseNewTemplateModal: () => void;
  handleCreateTemplate: (e: React.FormEvent) => void;
  templateForm: TemplateFormState;
  setTemplateForm: React.Dispatch<React.SetStateAction<TemplateFormState>>;
}

export const EquipmentChecklistTemplateModals: React.FC<EquipmentChecklistTemplateModalsProps> = ({
  showNewTemplateModal,
  onCloseNewTemplateModal,
  handleCreateTemplate,
  templateForm,
  setTemplateForm
}) => {
  const { t } = useVortexI18n();
  if (!showNewTemplateModal) return null;

  return (
    <VortexModal
      title={t('Diseñar Nueva Plantilla de Inspección')}
      isOpen={showNewTemplateModal}
      onClose={onCloseNewTemplateModal}
    >
      <form onSubmit={handleCreateTemplate} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código de Plantilla"
            type="text"
            required
            placeholder="CHK-TRACTO-STD"
            className="uppercase"
            value={templateForm.code}
            onChange={(val) => setTemplateForm({ ...templateForm, code: val.toUpperCase() })}
          />
          <VortexSelect
            label={t('Tipo de Equipo')}
            value={templateForm.equipmentType}
            onChange={(val) => setTemplateForm({ ...templateForm, equipmentType: val })}
          >
            <option value="TRACTOCAMION">{t('Tractocamión')}</option>
            <option value="REMOLQUE">Remolque / Caja Seca</option>
            <option value="MAQUINARIA">Maquinaria Pesada</option>
            <option value="MONTACARGAS">Montacargas</option>
          </VortexSelect>
        </div>

        <VortexInput
          label="Título Descriptivo"
          type="text"
          required
          placeholder={t('Inspección Preoperacional de Tractocamión Diésel')}
          value={templateForm.title}
          onChange={(val) => setTemplateForm({ ...templateForm, title: val })}
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label={t('Categoría')}
            value={templateForm.category}
            onChange={(val) => setTemplateForm({ ...templateForm, category: val })}
          >
            <option value="PREOPERACIONAL">Preoperacional</option>
            <option value="MECANICO">Mecánico Preventivo</option>
            <option value="PATIO">Condición de Patio</option>
            <option value="SEGURIDAD">Seguridad y Normativa</option>
          </VortexSelect>
          <VortexInput
            label="Duración Estimada (min)"
            type="number"
            min="5"
            required
            value={templateForm.estimatedDurationMinutes}
            onChange={(val) => setTemplateForm({ ...templateForm, estimatedDurationMinutes: parseInt(val) || 0 })}
          />
        </div>

        <VortexTextarea
          label={t('Descripción')}
          rows={2}
          value={templateForm.description}
          onChange={(val) => setTemplateForm({ ...templateForm, description: val })}
        />

        <VortexCheckbox
          label="Requiere firma de supervisor obligatoria para despacho"
          checked={templateForm.requiresSupervisorSign}
          onChange={(checked) => setTemplateForm({ ...templateForm, requiresSupervisorSign: checked })}
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onCloseNewTemplateModal}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Plantilla
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
