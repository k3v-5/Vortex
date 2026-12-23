import React from 'react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
} from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import type {
  EvidenceFormState,
  SavingsFormState,
  AdvanceFormState,
  SupplementFormState,
  HelpFormState,
} from './types';
import { OperationsExcellenceSupplementAndHelpModals } from './OperationsExcellenceSupplementAndHelpModals';

interface OperationsExcellenceVaultFinanceAndHelpModalsProps {
  companyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
  isNewEvidenceModalOpen: boolean;
  setIsNewEvidenceModalOpen: (open: boolean) => void;
  evidenceForm: EvidenceFormState;
  setEvidenceForm: React.Dispatch<React.SetStateAction<EvidenceFormState>>;
  handleUploadEvidence: () => void;
  isNewSavingsModalOpen: boolean;
  setIsNewSavingsModalOpen: (open: boolean) => void;
  savingsForm: SavingsFormState;
  setSavingsForm: React.Dispatch<React.SetStateAction<SavingsFormState>>;
  handleEnrollSavings: () => void;
  isNewAdvanceModalOpen: boolean;
  setIsNewAdvanceModalOpen: (open: boolean) => void;
  advanceForm: AdvanceFormState;
  setAdvanceForm: React.Dispatch<React.SetStateAction<AdvanceFormState>>;
  handleConsolidateAdvances: () => void;
  isNewSupplementModalOpen: boolean;
  setIsNewSupplementModalOpen: (open: boolean) => void;
  supplementForm: SupplementFormState;
  setSupplementForm: React.Dispatch<React.SetStateAction<SupplementFormState>>;
  handleCreateSupplement: () => void;
  isNewHelpArticleModalOpen: boolean;
  setIsNewHelpArticleModalOpen: (open: boolean) => void;
  helpForm: HelpFormState;
  setHelpForm: React.Dispatch<React.SetStateAction<HelpFormState>>;
  handleCreateHelpArticle: () => void;
}

export const OperationsExcellenceVaultFinanceAndHelpModals: React.FC<
  OperationsExcellenceVaultFinanceAndHelpModalsProps
> = ({
  companyId,
  isSubmitting,
  modalError,
  onClearError,
  isNewEvidenceModalOpen,
  setIsNewEvidenceModalOpen,
  evidenceForm,
  setEvidenceForm,
  handleUploadEvidence,
  isNewSavingsModalOpen,
  setIsNewSavingsModalOpen,
  savingsForm,
  setSavingsForm,
  handleEnrollSavings,
  isNewAdvanceModalOpen,
  setIsNewAdvanceModalOpen,
  advanceForm,
  setAdvanceForm,
  handleConsolidateAdvances,
  isNewSupplementModalOpen,
  setIsNewSupplementModalOpen,
  supplementForm,
  setSupplementForm,
  handleCreateSupplement,
  isNewHelpArticleModalOpen,
  setIsNewHelpArticleModalOpen,
  helpForm,
  setHelpForm,
  handleCreateHelpArticle,
}) => (
  <>
    <VortexModal
      isOpen={isNewEvidenceModalOpen}
      onClose={() => setIsNewEvidenceModalOpen(false)}
      title="Adjuntar Evidencia Digital a Bóveda Custodiada"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">Módulo Asociado</label>
            <VortexSelect value={evidenceForm.moduleName} onChange={(val) => setEvidenceForm({ ...evidenceForm, moduleName: val })}>
              <option value="CARTA_PORTE">Carta Porte / Viajes</option>
              <option value="MANTENIMIENTO">Mantenimiento de Flota</option>
              <option value="SINIESTROS">Siniestros e Incidencias</option>
              <option value="CONVENIOS">Convenios Comerciales</option>
              <option value="PERSONAL">Recursos Humanos</option>
            </VortexSelect>
          </div>
          <VortexValidatedInput
            label="Folio Registro Asociado"
            value={evidenceForm.associatedRecordFolio}
            onChange={(val) => setEvidenceForm({ ...evidenceForm, associatedRecordFolio: val })}
            ruleType="REQUIRED"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Nombre del Archivo"
            value={evidenceForm.fileName}
            onChange={(val) => setEvidenceForm({ ...evidenceForm, fileName: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Categoría Documental"
            value={evidenceForm.documentCategory}
            onChange={(val) => setEvidenceForm({ ...evidenceForm, documentCategory: val })}
            ruleType="REQUIRED"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Tamaño (Bytes)"
            value={evidenceForm.fileSizeBytes}
            onChange={(val) => setEvidenceForm({ ...evidenceForm, fileSizeBytes: val })}
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="Tipo MIME"
            value={evidenceForm.mimeType}
            onChange={(val) => setEvidenceForm({ ...evidenceForm, mimeType: val })}
            ruleType="REQUIRED"
          />
        </div>
        <div className="flex justify-end gap-3 pt-3">
          <VortexButton variant="ghost" onClick={() => setIsNewEvidenceModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" onClick={handleUploadEvidence} loading={isSubmitting} disabled={isSubmitting}>
            Guardar en Bóveda
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isNewSavingsModalOpen}
      onClose={() => setIsNewSavingsModalOpen(false)}
      title="Inscripción de Trabajador en Caja y Fondo de Ahorro"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Año del Ejercicio"
            value={savingsForm.savingsPeriodYear}
            onChange={(val) => setSavingsForm({ ...savingsForm, savingsPeriodYear: val })}
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="ID de Trabajador"
            value={savingsForm.employeeId}
            onChange={(val) => setSavingsForm({ ...savingsForm, employeeId: val })}
            ruleType="DECIMAL"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Nombre Completo"
            value={savingsForm.employeeFullName}
            onChange={(val) => setSavingsForm({ ...savingsForm, employeeFullName: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="RFC del Trabajador"
            value={savingsForm.employeeTaxIdRfc}
            onChange={(val) => setSavingsForm({ ...savingsForm, employeeTaxIdRfc: val })}
            ruleType="RFC"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Aportación Quincenal (MXN)"
            value={savingsForm.biweeklyContributionAmountMxn}
            onChange={(val) => setSavingsForm({ ...savingsForm, biweeklyContributionAmountMxn: val })}
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="% Aportación Patronal"
            value={savingsForm.companyMatchingPercentage}
            onChange={(val) => setSavingsForm({ ...savingsForm, companyMatchingPercentage: val })}
            ruleType="DECIMAL"
          />
        </div>
        <div className="flex justify-end gap-3 pt-3">
          <VortexButton variant="ghost" onClick={() => setIsNewSavingsModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" onClick={handleEnrollSavings} loading={isSubmitting} disabled={isSubmitting}>
            Inscribir Trabajador
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isNewAdvanceModalOpen}
      onClose={() => setIsNewAdvanceModalOpen(false)}
      title="Consolidación de Solicitudes de Viáticos"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Folio Consolidación"
            value={advanceForm.consolidationFolio}
            onChange={(val) => setAdvanceForm({ ...advanceForm, consolidationFolio: val })}
            placeholder="ADV-2026-XXXX (Automático)"
            ruleType="REQUIRED"
          />
          <LookupPicker
            lookupKey="operadores"
            label="Operador (ID y Nombre)"
            companyId={companyId}
            value={advanceForm.operatorFullName || advanceForm.operatorId}
            placeholder="Seleccionar operador..."
            onSelect={(item: LookupItem | null) =>
              setAdvanceForm({
                ...advanceForm,
                operatorId: item ? String(item.id) : '',
                operatorFullName: item ? (item.description || item.code || item.id) : '',
              })
            }
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Nombre del Operador"
            value={advanceForm.operatorFullName}
            onChange={(val) => setAdvanceForm({ ...advanceForm, operatorFullName: val })}
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Solicitudes a Unificar"
            value={advanceForm.unifiedRequestsCount}
            onChange={(val) => setAdvanceForm({ ...advanceForm, unifiedRequestsCount: val })}
            ruleType="DECIMAL"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Monto Total Consolidado (MXN)"
            value={advanceForm.totalUnifiedAmountMxn}
            onChange={(val) => setAdvanceForm({ ...advanceForm, totalUnifiedAmountMxn: val })}
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="Cuenta CLABE Interbancaria (18 dígitos)"
            value={advanceForm.disbursementBankClabe}
            onChange={(val) => setAdvanceForm({ ...advanceForm, disbursementBankClabe: val })}
            ruleType="REQUIRED"
          />
        </div>
        <div className="flex justify-end gap-3 pt-3">
          <VortexButton variant="ghost" onClick={() => setIsNewAdvanceModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" onClick={handleConsolidateAdvances} loading={isSubmitting} disabled={isSubmitting}>
            Dispersar Viáticos Consolidados
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <OperationsExcellenceSupplementAndHelpModals
      isSubmitting={isSubmitting}
      modalError={modalError}
      onClearError={onClearError}
      isNewSupplementModalOpen={isNewSupplementModalOpen}
      setIsNewSupplementModalOpen={setIsNewSupplementModalOpen}
      supplementForm={supplementForm}
      setSupplementForm={setSupplementForm}
      handleCreateSupplement={handleCreateSupplement}
      isNewHelpArticleModalOpen={isNewHelpArticleModalOpen}
      setIsNewHelpArticleModalOpen={setIsNewHelpArticleModalOpen}
      helpForm={helpForm}
      setHelpForm={setHelpForm}
      handleCreateHelpArticle={handleCreateHelpArticle}
    />
  </>
);
