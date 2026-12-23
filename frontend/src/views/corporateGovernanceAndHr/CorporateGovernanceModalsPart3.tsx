import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { useVortexTheme } from '../../components/vortex';
import {
  PersonnelChecklistSectionDto,
  AttachRequisitionEvidenceRequest,
  CreatePersonnelChecklistSectionRequest,
  CreatePersonnelChecklistItemRequest,
} from '../../types/modular-engine';

export interface CorporateGovernanceModalsPart3Props {
  isEvidenceModalOpen: boolean;
  setIsEvidenceModalOpen: (v: boolean) => void;
  newEvidence: AttachRequisitionEvidenceRequest;
  setNewEvidence: React.Dispatch<React.SetStateAction<AttachRequisitionEvidenceRequest>>;
  handleAttachEvidence: (e: React.FormEvent) => Promise<void>;
  checklists: PersonnelChecklistSectionDto[];

  isSectionModalOpen: boolean;
  setIsSectionModalOpen: (v: boolean) => void;
  newSection: CreatePersonnelChecklistSectionRequest;
  setNewSection: React.Dispatch<React.SetStateAction<CreatePersonnelChecklistSectionRequest>>;
  handleCreateSection: (e: React.FormEvent) => Promise<void>;

  isItemModalOpen: boolean;
  setIsItemModalOpen: (v: boolean) => void;
  newItem: CreatePersonnelChecklistItemRequest;
  setNewItem: React.Dispatch<React.SetStateAction<CreatePersonnelChecklistItemRequest>>;
  handleCreateItem: (e: React.FormEvent) => Promise<void>;
}

export const CorporateGovernanceModalsPart3: React.FC<CorporateGovernanceModalsPart3Props> = ({
  isEvidenceModalOpen,
  setIsEvidenceModalOpen,
  newEvidence,
  setNewEvidence,
  handleAttachEvidence,
  checklists,
  isSectionModalOpen,
  setIsSectionModalOpen,
  newSection,
  setNewSection,
  handleCreateSection,
  isItemModalOpen,
  setIsItemModalOpen,
  newItem,
  setNewItem,
  handleCreateItem,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {/* Modal: Evidencia */}
      <VortexModal
        isOpen={isEvidenceModalOpen}
        onClose={() => setIsEvidenceModalOpen(false)}
        title={t('Adjuntar Evidencia Documental de Candidato')}
      >
        <form onSubmit={handleAttachEvidence} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Requisito Documental
            </label>
            <VortexSelect
              value={String(newEvidence.checklistItemId)}
              onChange={(val) => setNewEvidence({ ...newEvidence, checklistItemId: parseInt(val) || 1 })}
              options={checklists.flatMap((c) => c.items).map((it) => ({
                value: String(it.id),
                label: `${it.itemCode} - ${it.itemDescription}`,
              }))}
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre del Candidato
            </label>
            <VortexInput
              value={newEvidence.candidateName}
              onChange={(val) => setNewEvidence({ ...newEvidence, candidateName: val })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre de Archivo
            </label>
            <VortexInput
              value={newEvidence.fileName}
              onChange={(val) => setNewEvidence({ ...newEvidence, fileName: val })}
              placeholder="licencia_conductor.pdf"
              required
            />
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              URL / Ubicación de Archivo
            </label>
            <VortexInput
              value={newEvidence.fileUrl}
              onChange={(val) => setNewEvidence({ ...newEvidence, fileUrl: val })}
              placeholder="https://cdn.vortexerp.com/docs/..."
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsEvidenceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Adjuntar Evidencia
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Sección Checklist */}
      <VortexModal
        isOpen={isSectionModalOpen}
        onClose={() => setIsSectionModalOpen(false)}
        title={t('Crear Sección de Checklist Documental')}
      >
        <form onSubmit={handleCreateSection} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Código Sección
              </label>
              <VortexInput
                value={newSection.sectionCode}
                onChange={(val) => setNewSection({ ...newSection, sectionCode: val })}
                placeholder="SEC-MEDICO"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Categoría Objetivo
              </label>
              <VortexSelect
                value={newSection.targetWorkerCategory}
                onChange={(val) => setNewSection({ ...newSection, targetWorkerCategory: val })}
                options={[
                  { value: 'TODOS', label: 'Todos' },
                  { value: 'OPERADOR', label: 'Operadores' },
                  { value: 'ADMINISTRATIVO', label: 'Administrativo' },
                  { value: 'TECNICO', label: 'Técnico / Taller' },
                ]}
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre Sección
            </label>
            <VortexInput
              value={newSection.sectionName}
              onChange={(val) => setNewSection({ ...newSection, sectionName: val })}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsSectionModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Sección
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Item Checklist */}
      <VortexModal
        isOpen={isItemModalOpen}
        onClose={() => setIsItemModalOpen(false)}
        title={t('Crear Requisito de Checklist Documental')}
      >
        <form onSubmit={handleCreateItem} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Sección Agrupadora
            </label>
            <VortexSelect
              value={String(newItem.sectionId)}
              onChange={(val) => setNewItem({ ...newItem, sectionId: parseInt(val) || 1 })}
              options={checklists.map((c) => ({ value: String(c.id), label: c.sectionName }))}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Código Requisito
              </label>
              <VortexInput
                value={newItem.itemCode}
                onChange={(val) => setNewItem({ ...newItem, itemCode: val })}
                placeholder="DOC-ANTECEDENTES"
                required
              />
            </div>
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                
                {t('Tipo de Documento')}
              </label>
              <VortexSelect
                value={newItem.documentType}
                onChange={(val) => setNewItem({ ...newItem, documentType: val })}
                options={[
                  { value: 'IDENTIFICACION_OFICIAL', label: 'Identificación Oficial' },
                  { value: 'LICENCIA_FEDERAL', label: 'Licencia Federal SCT' },
                  { value: 'APTO_MEDICO', label: 'Apto Médico SCT' },
                  { value: 'COMPROBANTE_DOMICILIO', label: 'Comprobante de Domicilio' },
                  { value: 'ANTECEDENTES_NO_PENALES', label: 'Antecedentes No Penales' },
                  { value: 'CURP_RFC', label: 'CURP / RFC' },
                  { value: 'EVIDENCIA_TECNICA', label: 'Evidencia Técnica' },
                ]}
              />
            </div>
          </div>
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Descripción del Documento
            </label>
            <VortexInput
              value={newItem.itemDescription}
              onChange={(val) => setNewItem({ ...newItem, itemDescription: val })}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsItemModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Requisito
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
