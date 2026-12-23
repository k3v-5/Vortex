import React from 'react';
import { AlertTriangle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  GenerateSatElectronicXmlDto,
  ExecutePolicyRegenerationBatchDto,
  SatElectronicAccountingXmlSubmissionDto
} from '../../types/modular-engine';

interface AccountingBudgetSatAndBatchModalsProps {
  showXmlModal: boolean;
  setShowXmlModal: (show: boolean) => void;
  xmlForm: GenerateSatElectronicXmlDto;
  setXmlForm: React.Dispatch<React.SetStateAction<GenerateSatElectronicXmlDto>>;
  handleGenerateXml: (e: React.FormEvent) => Promise<void>;

  showBatchModal: boolean;
  setShowBatchModal: (show: boolean) => void;
  batchForm: ExecutePolicyRegenerationBatchDto;
  setBatchForm: React.Dispatch<React.SetStateAction<ExecutePolicyRegenerationBatchDto>>;
  handleExecuteBatch: (e: React.FormEvent) => Promise<void>;

  selectedXmlPreview: SatElectronicAccountingXmlSubmissionDto | null;
  setSelectedXmlPreview: (preview: SatElectronicAccountingXmlSubmissionDto | null) => void;
}

export const AccountingBudgetSatAndBatchModals: React.FC<AccountingBudgetSatAndBatchModalsProps> = ({
  showXmlModal,
  setShowXmlModal,
  xmlForm,
  setXmlForm,
  handleGenerateXml,
  showBatchModal,
  setShowBatchModal,
  batchForm,
  setBatchForm,
  handleExecuteBatch,
  selectedXmlPreview,
  setSelectedXmlPreview,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showXmlModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowXmlModal(false)}
          title={t('Generar XML 1.3 SAT Anexo 24')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Balanza de Comprobación, Catálogo de Cuentas o Pólizas</p>

          <form onSubmit={handleGenerateXml} className="space-y-3 text-xs">
            <VortexSelect
              label="Tipo de Documento*"
              value={xmlForm.documentType}
              onChange={(val) => setXmlForm({ ...xmlForm, documentType: val })}
              options={[
                { value: 'BALANZA_COMPROBACION', label: 'Balanza de Comprobación' },
                { value: 'CATALOGO_CUENTAS', label: 'Catálogo de Cuentas' },
                { value: 'POLIZAS_PERIODO', label: 'Pólizas del Periodo' },
              ]}
            />

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="RFC Emisor*"
                required
                value={xmlForm.rfc}
                onChange={(val) => setXmlForm({ ...xmlForm, rfc: val.toUpperCase() })}
              />
              <VortexSelect
                label="Tipo de Envío*"
                value={xmlForm.sendType}
                onChange={(val) => setXmlForm({ ...xmlForm, sendType: val })}
                options={[
                  { value: 'N', label: 'Normal' },
                  { value: 'C', label: 'Complementaria' },
                ]}
              />
            </div>

            {xmlForm.documentType === 'POLIZAS_PERIODO' && (
              <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-xl border border-[var(--vtx-semanticWarnBorder)] space-y-2">
                <div className="flex items-center gap-1.5 text-[var(--vtx-semanticWarnText)] font-bold">
                  <AlertTriangle className="w-4 h-4" />
                  Requerimiento Fiscal SAT Anexo 24
                </div>
                <VortexSelect
                  label="Tipo Solicitud*"
                  value={xmlForm.requestType}
                  onChange={(val) => setXmlForm({ ...xmlForm, requestType: val })}
                  options={[
                    { value: 'AF', label: 'AF - Acto de Fiscalización' },
                    { value: 'FC', label: 'FC - Fiscalización Compulsa' },
                    { value: 'DE', label: 'DE - Devolución de Impuestos' },
                    { value: 'CO', label: 'CO - Compensación' },
                  ]}
                />
                <VortexInput
                  label="No. Orden / Trámite*"
                  required
                  placeholder="BAM2800102/26"
                  value={xmlForm.orderNumber || ''}
                  onChange={(val) => setXmlForm({ ...xmlForm, orderNumber: val.toUpperCase() })}
                />
              </div>
            )}

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowXmlModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Generar y Timbrar XML
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBatchModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBatchModal(false)}
          title={t('Ejecutar Lote de Regeneración de Pólizas')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Reconstrucción masiva y cuadre obligatorio de partida doble</p>

          <form onSubmit={handleExecuteBatch} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-2">
              <VortexSelect
                label="Módulo Origen*"
                value={batchForm.sourceModule}
                onChange={(val) => setBatchForm({ ...batchForm, sourceModule: val })}
                options={[
                  { value: 'FACTURACION', label: 'Facturación Clientes' },
                  { value: 'CXP', label: 'Cuentas por Pagar (CxP)' },
                  { value: 'BANCOS', label: 'Bancos y Tesorería' },
                  { value: 'NOMINA', label: 'Nómina y Asimilados' },
                  { value: 'ALMACEN', label: 'Almacén y Salidas OT' },
                ]}
              />
              <VortexInput
                label="No. Pólizas*"
                type="number"
                required
                value={String(batchForm.totalPoliciesProcessed)}
                onChange={(val) => setBatchForm({ ...batchForm, totalPoliciesProcessed: Number(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Total Cargos ($)*"
                type="number"
                step="0.01"
                required
                value={String(batchForm.totalDebitsAmount)}
                onChange={(val) => setBatchForm({ ...batchForm, totalDebitsAmount: Number(val) || 0 })}
              />
              <VortexInput
                label="Total Abonos ($)*"
                type="number"
                step="0.01"
                required
                value={String(batchForm.totalCreditsAmount)}
                onChange={(val) => setBatchForm({ ...batchForm, totalCreditsAmount: Number(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowBatchModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Procesar Lote
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {selectedXmlPreview && (
        <VortexModal
          isOpen={true}
          onClose={() => setSelectedXmlPreview(null)}
          title={<>{selectedXmlPreview.documentType}</>}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-3 text-xs">
            <div className="p-3 bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] rounded-xl font-mono text-[11px] overflow-x-auto max-h-60">
              <code>{selectedXmlPreview.xmlContentPreview}</code>
            </div>

            <div>
              <span className="text-[10px] text-[var(--vtx-textMuted)] font-semibold block mb-0.5">Sello Digital Criptográfico Control SAT</span>
              <div className="p-2 bg-[var(--vtx-bgElevated)] rounded font-mono text-[10px] text-[var(--vtx-textSecondary)] break-all select-all">
                {selectedXmlPreview.satDigitalSeal}
              </div>
            </div>

            <div className="flex justify-end pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setSelectedXmlPreview(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
