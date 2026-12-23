import React from 'react';
import { Copy } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { InvoiceDetails } from '../../types/modular-engine';
import type { BillingCancelForm } from './types';

interface BillingSecondaryModalsProps {
  showXmlModal: boolean;
  setShowXmlModal: (val: boolean) => void;
  xmlTitle: string;
  xmlContent: string;
  showCancelModal: boolean;
  setShowCancelModal: (val: boolean) => void;
  selectedInvoice: InvoiceDetails | null;
  cancelMotive: BillingCancelForm['motive'];
  setCancelMotive: (val: BillingCancelForm['motive']) => void;
  cancelFolioSustitucion: string;
  setCancelFolioSustitucion: (val: string) => void;
  handleCancelInvoice: () => Promise<void>;
  showPacConsole: boolean;
  setShowPacConsole: (val: boolean) => void;
  pacStatusUuid: string;
  setPacStatusUuid: (val: string) => void;
  pacStatusResult: any;
  handleCheckPacStatus: () => Promise<void>;
}

export const BillingSecondaryModals: React.FC<BillingSecondaryModalsProps> = ({
  showXmlModal,
  setShowXmlModal,
  xmlTitle,
  xmlContent,
  showCancelModal,
  setShowCancelModal,
  selectedInvoice,
  cancelMotive,
  setCancelMotive,
  cancelFolioSustitucion,
  setCancelFolioSustitucion,
  handleCancelInvoice,
  showPacConsole,
  setShowPacConsole,
  pacStatusUuid,
  setPacStatusUuid,
  pacStatusResult,
  handleCheckPacStatus,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal: View XML */}
      {showXmlModal && (
        <VortexModal
          isOpen={showXmlModal}
          onClose={() => setShowXmlModal(false)}
          title={xmlTitle || 'Documento XML Fiscal CFDI 4.0'}
          maxWidthClass="max-w-3xl"
          footer={
            <div className="flex gap-2 justify-end">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => {
                  navigator.clipboard.writeText(xmlContent);
                }}
                icon={Copy}
              >
                Copiar XML
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowXmlModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          }
        >
          <div className="p-4 rounded-xl font-mono text-xs whitespace-pre-wrap max-h-[60vh] overflow-y-auto bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] text-[var(--vtx-textPrimary)]">
            {xmlContent}
          </div>
        </VortexModal>
      )}

      {/* Modal: Cancel Invoice */}
      {showCancelModal && selectedInvoice && (
        <VortexModal
          isOpen={showCancelModal}
          onClose={() => setShowCancelModal(false)}
          title="Solicitud de Cancelación Fiscal SAT"
          subtitle={`Factura ${selectedInvoice.serie}-${selectedInvoice.folio}`}
          maxWidthClass="max-w-md"
        >
          <div className="p-5 space-y-4 text-xs">
            <p className="text-[var(--vtx-textSecondary)]">
              ¿Está seguro de que desea cancelar la factura{' '}
              <strong className="text-[var(--vtx-textPrimary)]">
                {selectedInvoice.serie}-{selectedInvoice.folio}
              </strong>{' '}
              (UUID: {selectedInvoice.timbre?.uuid || 'Borrador'})?
            </p>

            <div className="space-y-3">
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">
                  Motivo de Cancelación SAT:
                </label>
                <VortexSelect
                  value={cancelMotive}
                  onChange={(val) => setCancelMotive(val as any)}
                  options={[
                    { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
                    { value: '01', label: '01 - Comprobante emitido con errores con relación' },
                    { value: '03', label: '03 - No se llevó a cabo la operación' },
                    { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
                  ]}
                />
              </div>

              {cancelMotive === '01' && (
                <div>
                  <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">
                    UUID Sustituto (36 caracteres):
                  </label>
                  <VortexInput
                    value={cancelFolioSustitucion}
                    onChange={(val) => setCancelFolioSustitucion(val)}
                    placeholder={t('Ingrese UUID sustituto...')}
                    className="font-mono"
                    required
                  />
                </div>
              )}
            </div>

            <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderDefault)] pt-4">
              <VortexButton
                type="button"
                variant="secondary"
                size="sm"
                onClick={() => setShowCancelModal(false)}
              >
                Conservar Activa
              </VortexButton>
              <VortexButton
                type="button"
                variant="danger"
                size="sm"
                onClick={handleCancelInvoice}
              >
                
                {t('Confirmar Cancelación')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: PAC Console */}
      {showPacConsole && (
        <VortexModal
          isOpen={showPacConsole}
          onClose={() => setShowPacConsole(false)}
          title={t('Consola del Motor PAC Vortex')}
          subtitle="Simulador de timbrado fiscal y telemetría de conectividad SAT"
          maxWidthClass="max-w-xl"
          footer={
            <div className="flex justify-end">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowPacConsole(false)}
              >
                Cerrar Consola
              </VortexButton>
            </div>
          }
        >
          <div className="p-5 space-y-4 text-xs">
            <div className="p-3.5 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] space-y-1.5 text-[var(--vtx-textSecondary)]">
              <p>
                <strong className="text-[var(--vtx-textPrimary)]">Servicio PAC:</strong>{' '}
                <span className="text-[var(--vtx-semanticOkText)] font-bold">ACTIVO (Motor Fiscal Integrado)</span>
              </p>
              <p>
                <strong className="text-[var(--vtx-textPrimary)]">Estándar CFDI:</strong> Versión 4.0 / Anexo 20 SAT
              </p>
              <p>
                <strong className="text-[var(--vtx-textPrimary)]">Estándar Carta Porte:</strong> Versión 3.1
              </p>
              <p>
                <strong className="text-[var(--vtx-textPrimary)]">Latencia de Procesamiento:</strong> &lt; 5 ms (Certificación Local)
              </p>
            </div>

            <div>
              <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">
                Consultar Estado de Timbrado SAT por UUID:
              </label>
              <div className="flex gap-2">
                <VortexInput
                  value={pacStatusUuid}
                  onChange={(val) => setPacStatusUuid(val)}
                  placeholder={t('Ingrese UUID fiscal...')}
                  className="flex-1 font-mono"
                />
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={handleCheckPacStatus}
                >
                  Consultar Estado
                </VortexButton>
              </div>
            </div>

            {pacStatusResult && (
              <div className="p-3.5 rounded-xl border border-[var(--vtx-semanticOkBorder)] bg-[var(--vtx-semanticOkBg)] space-y-1 font-mono text-[11px] text-[var(--vtx-semanticOkText)]">
                <p><strong>Estado SAT:</strong> {pacStatusResult.estadoSat}</p>
                <p><strong>Es Cancelable:</strong> {pacStatusResult.esCancelable}</p>
                <p><strong>Estatus de Cancelación:</strong> {pacStatusResult.estatusCancelacion}</p>
                <p><strong>Fecha de Consulta:</strong> {pacStatusResult.fechaConsultaUtc}</p>
              </div>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
