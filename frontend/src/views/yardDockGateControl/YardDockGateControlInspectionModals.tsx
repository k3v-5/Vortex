import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n } from '../../components/vortex';
import { YardDockGateControlState } from './useYardDockGateControlState';

interface Props {
  state: YardDockGateControlState;
  operations: {
    handleRegisterSeal: (e: React.FormEvent) => Promise<void>;
    handleAuditSeal: (e: React.FormEvent) => Promise<void>;
    handleRecordDemurrage: (e: React.FormEvent) => Promise<void>;
    handleRegisterTool: (e: React.FormEvent) => Promise<void>;
  };
}

export const YardDockGateControlInspectionModals: React.FC<Props> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showSealModal,
    setShowSealModal,
    sealForm,
    setSealForm,
    showAuditSealModal,
    setShowAuditSealModal,
    selectedSealForAudit,
    auditorName,
    setAuditorName,
    auditNotes,
    setAuditNotes,
    showDemurrageModal,
    setShowDemurrageModal,
    demurrageForm,
    setDemurrageForm,
    showToolModal,
    setShowToolModal,
    toolForm,
    setToolForm
  } = state;

  return (
    <>
      <VortexModal
        isOpen={showSealModal}
        onClose={() => setShowSealModal(false)}
        title={t('Inspección y Registro de Sello Fiscal SAT / CBP')}
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={operations.handleRegisterSeal} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Remolque / Caja')}
              required
              value={sealForm.trailerNumber}
              onChange={(val) => setSealForm({ ...sealForm, trailerNumber: val })}
              className="font-bold"
            />
            <VortexSelect
              label="Autoridad Fiscal"
              value={sealForm.fiscalAuthorityOrigin}
              onChange={(val) => setSealForm({ ...sealForm, fiscalAuthorityOrigin: val })}
              options={[
                { value: 'SAT_ADUANA', label: 'SAT / Aduana México' },
                { value: 'CBP_USA', label: 'CBP / Aduana EE.UU.' },
                { value: 'EMBOTELLADOR_CLIENTE', label: 'Sello de Cliente / Embarcador' },
                { value: 'INTERNO_VORTEX', label: 'Sello Interno Vortex' },
              ]}
            />
          </div>

          <VortexInput
            label="Folio Sello Principal 1"
            required
            placeholder="ej. SAT-778899 o CBP-123456"
            value={sealForm.sealNumber1}
            onChange={(val) => setSealForm({ ...sealForm, sealNumber1: val })}
            className="font-bold"
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Sello Adicional 2"
              value={sealForm.sealNumber2 || ''}
              onChange={(val) => setSealForm({ ...sealForm, sealNumber2: val })}
            />
            <VortexSelect
              label="Estado Físico del Sello"
              value={sealForm.sealStatus}
              onChange={(val) => setSealForm({ ...sealForm, sealStatus: Number(val) })}
              options={[
                { value: 0, label: 'INTACTO (Conforme)' },
                { value: 1, label: 'VIOLADO (Alterado)' },
                { value: 2, label: 'REEMPLAZADO (Sustituido)' },
                { value: 3, label: 'FALTANTE (Sin Sello)' },
              ]}
            />
          </div>

          <VortexInput
            label="URL Evidencia Fotográfica"
            type="url"
            placeholder="https://..."
            value={sealForm.photoEvidenceUrl || ''}
            onChange={(val) => setSealForm({ ...sealForm, photoEvidenceUrl: val })}
          />

          {sealForm.sealStatus !== 0 && (
            <VortexTextarea
              label="Justificación de Discrepancia / Reporte de Incidente (Mandatorio)"
              rows={2}
              required
              placeholder={t('Detalle el motivo de la alteración o sustitución del sello...')}
              value={sealForm.discrepancyNotes || ''}
              onChange={(val) => setSealForm({ ...sealForm, discrepancyNotes: val })}
            />
          )}

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowSealModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Guardar Inspección</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAuditSealModal}
        onClose={() => setShowAuditSealModal(false)}
        title={t('Auditoría de Sello Fiscal en Mesa de Control')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={operations.handleAuditSeal} className="space-y-4">
          <div className="p-3 rounded-lg bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] text-xs space-y-1">
            <div>Sello: <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{selectedSealForAudit?.sealNumber1}</span></div>
            <div>{t('Remolque:')} <span className="font-mono">{selectedSealForAudit?.trailerNumber}</span></div>
            <div>Autoridad: <span className="font-semibold">{selectedSealForAudit?.fiscalAuthorityOrigin}</span></div>
          </div>

          <VortexInput
            label="Nombre Auditor"
            required
            value={auditorName}
            onChange={(val) => setAuditorName(val)}
          />

          <VortexTextarea
            label="Dictamen y Observaciones"
            rows={3}
            required
            placeholder="Sello validado contra pedimento aduanal / carta porte..."
            value={auditNotes}
            onChange={(val) => setAuditNotes(val)}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowAuditSealModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Aprobar Auditoría</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDemurrageModal}
        onClose={() => setShowDemurrageModal(false)}
        title="Registro y Semáforo de Demora en Andén"
        maxWidthClass="max-w-lg"
      >
        <form onSubmit={operations.handleRecordDemurrage} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Unidad')}
              required
              value={demurrageForm.unitEconomicNumber}
              onChange={(val) => setDemurrageForm({ ...demurrageForm, unitEconomicNumber: val })}
              className="font-bold"
            />
            <VortexInput
              label={t('Remolque')}
              required
              value={demurrageForm.trailerNumber}
              onChange={(val) => setDemurrageForm({ ...demurrageForm, trailerNumber: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Minutos Libres Tabulados"
              type="number"
              min={0}
              required
              value={demurrageForm.allowedFreeMinutes}
              onChange={(val) => setDemurrageForm({ ...demurrageForm, allowedFreeMinutes: Number(val) })}
            />
            <VortexInput
              label="Cargo Estimado por Demora ($)"
              type="number"
              min={0}
              value={demurrageForm.customerChargeAmount}
              onChange={(val) => setDemurrageForm({ ...demurrageForm, customerChargeAmount: Number(val) })}
            />
          </div>

          <VortexTextarea
            label="Justificación e Incidencias en Andén"
            rows={3}
            required
            value={demurrageForm.justification || ''}
            onChange={(val) => setDemurrageForm({ ...demurrageForm, justification: val })}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowDemurrageModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Guardar Demora</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showToolModal}
        onClose={() => setShowToolModal(false)}
        title={t('Checklist Físico de Herramientas y Seguridad en Caseta')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={operations.handleRegisterTool} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('No. Económico')}
              required
              value={toolForm.unitEconomicNumber}
              onChange={(val) => setToolForm({ ...toolForm, unitEconomicNumber: val })}
              className="font-bold"
            />
            <VortexInput
              label={t('Nombre Operador')}
              required
              value={toolForm.operatorName}
              onChange={(val) => setToolForm({ ...toolForm, operatorName: val })}
            />
          </div>

          <div className="grid grid-cols-3 gap-3 p-3 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
            <VortexCheckbox
              label="Extintor Vigente"
              checked={toolForm.hasExtinguisher}
              onChange={(checked) => setToolForm({ ...toolForm, hasExtinguisher: checked })}
            />

            <VortexCheckbox
              label="Triángulos Seg."
              checked={toolForm.hasReflectiveTriangles}
              onChange={(checked) => setToolForm({ ...toolForm, hasReflectiveTriangles: checked })}
            />

            <VortexCheckbox
              label="Caja Herramientas"
              checked={toolForm.hasToolkit}
              onChange={(checked) => setToolForm({ ...toolForm, hasToolkit: checked })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Cantidad Lonas"
              type="number"
              min={0}
              value={toolForm.tarpaulinsCount}
              onChange={(val) => setToolForm({ ...toolForm, tarpaulinsCount: Number(val) })}
            />
            <VortexInput
              label="Cantidad Cadenas"
              type="number"
              min={0}
              value={toolForm.chainsCount}
              onChange={(val) => setToolForm({ ...toolForm, chainsCount: Number(val) })}
            />
          </div>

          <VortexSelect
            label="Dictamen del Vigilante"
            value={toolForm.inspectionResult}
            onChange={(val) => setToolForm({ ...toolForm, inspectionResult: Number(val) })}
            options={[
              { value: 0, label: 'APROBADO (Cumple 100%)' },
              { value: 1, label: 'APROBADO CON OBSERVACIONES' },
              { value: 2, label: 'RECHAZADO (Salida Restringida)' },
            ]}
          />

          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setShowToolModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" type="submit" loading={loading} disabled={loading}>Autorizar Checklist</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
