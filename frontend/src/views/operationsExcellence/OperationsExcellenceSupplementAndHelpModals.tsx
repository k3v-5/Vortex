import React from 'react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexSelect,
} from '../../components/vortex';
import type { SupplementFormState, HelpFormState } from './types';

interface OperationsExcellenceSupplementAndHelpModalsProps {
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;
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

export const OperationsExcellenceSupplementAndHelpModals: React.FC<
  OperationsExcellenceSupplementAndHelpModalsProps
> = ({
  isSubmitting,
  modalError,
  onClearError,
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
      isOpen={isNewSupplementModalOpen}
      onClose={() => setIsNewSupplementModalOpen(false)}
      title="Nueva Adenda o Suplemento de Convenio Comercial"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Folio Suplemento"
            value={supplementForm.supplementFolio}
            onChange={(val) => setSupplementForm({ ...supplementForm, supplementFolio: val })}
            placeholder="SUP-2026-XXXX (Automático)"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="ID Convenio Base"
            value={supplementForm.baseAgreementId}
            onChange={(val) => setSupplementForm({ ...supplementForm, baseAgreementId: val })}
            ruleType="DECIMAL"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Razón Social del Cliente"
            value={supplementForm.clientBusinessName}
            onChange={(val) => setSupplementForm({ ...supplementForm, clientBusinessName: val })}
            ruleType="REQUIRED"
          />
          <div>
            <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
              Tipo de Suplemento
            </label>
            <VortexSelect
              value={supplementForm.supplementType}
              onChange={(val) => setSupplementForm({ ...supplementForm, supplementType: val })}
            >
              <option value="ADENDA_TARIFA">Ajuste de Tarifas / Kilometraje</option>
              <option value="PRORROGA_VIGENCIA">Prórroga de Vigencia</option>
              <option value="INCLUSION_RUTAS">Inclusión de Nuevas Rutas</option>
              <option value="CONDICIONES_PAGO">Modificación Plazo de Crédito</option>
            </VortexSelect>
          </div>
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Tarifa Ajustada (MXN)"
            value={supplementForm.adjustedRateMxn}
            onChange={(val) => setSupplementForm({ ...supplementForm, adjustedRateMxn: val })}
            ruleType="DECIMAL"
          />
          <VortexValidatedInput
            label="Notas y Cláusulas Especiales"
            value={supplementForm.notes}
            onChange={(val) => setSupplementForm({ ...supplementForm, notes: val })}
            ruleType="REQUIRED"
          />
        </div>
        <div className="flex justify-end gap-3 pt-3">
          <VortexButton variant="ghost" onClick={() => setIsNewSupplementModalOpen(false)}>
            Cancelar
          </VortexButton>
          <VortexButton variant="primary" onClick={handleCreateSupplement} loading={isSubmitting} disabled={isSubmitting}>
            Firmar Adenda
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isNewHelpArticleModalOpen}
      onClose={() => setIsNewHelpArticleModalOpen(false)}
      title="Publicar Artículo en Mesa de Ayuda y Base de Conocimientos"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Código de Artículo"
            value={helpForm.articleCode}
            onChange={(val) => setHelpForm({ ...helpForm, articleCode: val })}
            placeholder="ART-2026-XXXX (Automático)"
            ruleType="REQUIRED"
          />
          <VortexValidatedInput
            label="Título del Artículo"
            value={helpForm.title}
            onChange={(val) => setHelpForm({ ...helpForm, title: val })}
            placeholder="Ej. Procedimiento de Inspección Pre-Viaje"
            ruleType="REQUIRED"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[color:var(--vtx-textSecondary)] mb-1">
              Sección del Módulo
            </label>
            <VortexSelect
              value={helpForm.moduleSection}
              onChange={(val) => setHelpForm({ ...helpForm, moduleSection: val })}
            >
              <option value="OPERACIONES">Operaciones y Despacho</option>
              <option value="MANTENIMIENTO">Mantenimiento de Flota</option>
              <option value="LOGISTICA">Logística y Rutas</option>
              <option value="SEGURIDAD">Seguridad Vial</option>
              <option value="FACTURACION">Facturación y Cobranza</option>
            </VortexSelect>
          </div>
          <VortexValidatedInput
            label="Versión del Sistema"
            value={helpForm.releaseVersion}
            onChange={(val) => setHelpForm({ ...helpForm, releaseVersion: val })}
            ruleType="REQUIRED"
          />
        </div>
        <VortexValidatedInput
          label="Contenido / Procedimiento Operativo"
          value={helpForm.contentHtml}
          onChange={(val) => setHelpForm({ ...helpForm, contentHtml: val })}
          ruleType="REQUIRED"
        />
        <div className="flex justify-end gap-3 pt-3">
          <VortexButton variant="ghost" onClick={() => setIsNewHelpArticleModalOpen(false)}>
            Cancelar
          </VortexButton>
          <VortexButton variant="primary" onClick={handleCreateHelpArticle} loading={isSubmitting} disabled={isSubmitting}>
            Publicar Artículo
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  </>
);
