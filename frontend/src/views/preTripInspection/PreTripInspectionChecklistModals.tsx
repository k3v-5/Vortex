import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  ExecuteOperationalSafetyChecklistDto,
  CreateSafetyChecklistTemplateDto,
  SafetyChecklistTemplateResponseDto,
} from '../../types/modular-engine';

interface PreTripInspectionChecklistModalsProps {
  showChecklistModal: boolean;
  onCloseChecklist: () => void;
  onSubmitChecklist: (e: React.FormEvent) => void;
  chkForm: ExecuteOperationalSafetyChecklistDto;
  setChkForm: React.Dispatch<React.SetStateAction<ExecuteOperationalSafetyChecklistDto>>;
  templates: SafetyChecklistTemplateResponseDto[];

  showTemplateModal: boolean;
  onCloseTemplate: () => void;
  onSubmitTemplate: (e: React.FormEvent) => void;
  tmplForm: CreateSafetyChecklistTemplateDto;
  setTmplForm: React.Dispatch<React.SetStateAction<CreateSafetyChecklistTemplateDto>>;
}

export const PreTripInspectionChecklistModals: React.FC<PreTripInspectionChecklistModalsProps> = ({
  showChecklistModal,
  onCloseChecklist,
  onSubmitChecklist,
  chkForm,
  setChkForm,
  templates,
  showTemplateModal,
  onCloseTemplate,
  onSubmitTemplate,
  tmplForm,
  setTmplForm,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showChecklistModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseChecklist}
          title={t('Ejecutar Checklist Operativo de Patio')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitChecklist} className="space-y-4">
            <VortexSelect
              label="Plantilla de Checklist *"
              value={chkForm.templateId.toString()}
              onChange={val => setChkForm({ ...chkForm, templateId: parseInt(val) || 1 })}
              options={templates.map(t => ({ value: t.id.toString(), label: `${t.templateName} (${t.vehicleType})` }))}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad *"
                required
                value={chkForm.unitEconomicNumber}
                onChange={val => setChkForm({ ...chkForm, unitEconomicNumber: val })}
              />
              <VortexInput
                label="Calificación Cumplimiento (%) *"
                type="number"
                min="0"
                max="100"
                required
                value={chkForm.complianceScore}
                onChange={val => setChkForm({ ...chkForm, complianceScore: parseFloat(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Operador *"
                required
                value={chkForm.driverName}
                onChange={val => setChkForm({ ...chkForm, driverName: val })}
              />
              <VortexInput
                label="Inspector *"
                required
                value={chkForm.inspectorName}
                onChange={val => setChkForm({ ...chkForm, inspectorName: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseChecklist}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Ejecución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTemplateModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTemplate}
          title={t('Crear Plantilla Dinámica de Checklist')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onSubmitTemplate} className="space-y-4">
            <VortexInput
              label="Código de Plantilla *"
              required
              placeholder={t('Ej. CHK-TMPL-PIPA')}
              value={tmplForm.templateCode}
              onChange={val => setTmplForm({ ...tmplForm, templateCode: val })}
            />

            <VortexInput
              label="Nombre Descriptivo *"
              required
              placeholder={t('Ej. Checklist Tanque / Pipa de Combustible')}
              value={tmplForm.templateName}
              onChange={val => setTmplForm({ ...tmplForm, templateName: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Tipo de Vehículo *"
                value={tmplForm.vehicleType}
                onChange={val => setTmplForm({ ...tmplForm, vehicleType: val })}
                options={[
                  { value: 'TRACTOCAMION', label: 'Tractocamión' },
                  { value: 'REMOLQUE_CAJA_SECA', label: 'Remolque Caja Seca' },
                  { value: 'REMOLQUE_REFRIGERADO', label: 'Remolque Refrigerado' },
                  { value: 'PIPA_HAZMAT', label: 'Pipa HazMat' },
                  { value: 'DOLLY', label: 'Dolly de Enlace' },
                ]}
              />
              <VortexInput
                label="Versión *"
                required
                value={tmplForm.version}
                onChange={val => setTmplForm({ ...tmplForm, version: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={onCloseTemplate}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Crear Plantilla
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
