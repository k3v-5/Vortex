import React from 'react';
import { QrCode } from 'lucide-react';
import type { VortexThemeTokens } from '../../components/vortex';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  CfdiCartaPorteDocumentDto,
  CartaPortePrintPayload,
  CreateCfdiCartaPorteRequest,
  CancelCartaPorteFiscalRequest,
} from '../../types/modular-engine';

interface DocModalsProps {
  tokens: VortexThemeTokens;
  isNewDocModalOpen: boolean;
  setIsNewDocModalOpen: (open: boolean) => void;
  newDocForm: CreateCfdiCartaPorteRequest;
  setNewDocForm: React.Dispatch<React.SetStateAction<CreateCfdiCartaPorteRequest>>;
  handleCreateDocument: () => Promise<void>;
  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelCartaPorteFiscalRequest;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelCartaPorteFiscalRequest>>;
  selectedDoc: CfdiCartaPorteDocumentDto | null;
  handleConfirmCancel: () => Promise<void>;
  isPrintModalOpen: boolean;
  setIsPrintModalOpen: (open: boolean) => void;
  printPayload: CartaPortePrintPayload | null;
  actionLoading: boolean;
}

export const CfdiCartaPorteDocModals: React.FC<DocModalsProps> = ({
  tokens,
  isNewDocModalOpen,
  setIsNewDocModalOpen,
  newDocForm,
  setNewDocForm,
  handleCreateDocument,
  isCancelModalOpen,
  setIsCancelModalOpen,
  cancelForm,
  setCancelForm,
  selectedDoc,
  handleConfirmCancel,
  isPrintModalOpen,
  setIsPrintModalOpen,
  printPayload,
  actionLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewDocModalOpen}
        onClose={() => setIsNewDocModalOpen(false)}
        title={t('Emisión de CFDI 4.0 con Complemento Carta Porte')}
        tokens={tokens}
      >
        <div className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">{t('Folio')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.folio}
                onChange={(val) => setNewDocForm({ ...newDocForm, folio: val })}
                placeholder="ej. CP-2026-0099"
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">Tipo Comprobante</label>
              <VortexSelect
                tokens={tokens}
                value={newDocForm.documentType}
                onChange={(val) => setNewDocForm({ ...newDocForm, documentType: val })}
              >
                <option value="Ingreso">Ingreso (Flete comercial)</option>
                <option value="Traslado">Traslado (Medios propios)</option>
              </VortexSelect>
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">{t('Cliente / Razón Social')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.clientName}
                onChange={(val) => setNewDocForm({ ...newDocForm, clientName: val })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">{t('RFC Cliente')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.clientTaxId}
                onChange={(val) => setNewDocForm({ ...newDocForm, clientTaxId: val.toUpperCase() })}
              />
            </div>
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="block mb-1 font-semibold">Unidad / Eco</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.economicNumber}
                onChange={(val) => setNewDocForm({ ...newDocForm, economicNumber: val })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">{t('Placas Tractor')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.vehiclePlates}
                onChange={(val) => setNewDocForm({ ...newDocForm, vehiclePlates: val })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">{t('Distancia (km)')}</label>
              <VortexInput
                tokens={tokens}
                type="number"
                value={newDocForm.totalDistanceKm}
                onChange={(val) => setNewDocForm({ ...newDocForm, totalDistanceKm: Number(val) || 0 })}
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block mb-1 font-semibold">{t('Operador')}</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={newDocForm.operatorName}
                onChange={(val) => setNewDocForm({ ...newDocForm, operatorName: val })}
              />
            </div>
            <div>
              <label className="block mb-1 font-semibold">Importe Total ($)</label>
              <VortexInput
                tokens={tokens}
                type="number"
                value={newDocForm.totalAmount}
                onChange={(val) => setNewDocForm({ ...newDocForm, totalAmount: Number(val) || 0 })}
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton tokens={tokens} variant="ghost" size="sm" onClick={() => setIsNewDocModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              onClick={handleCreateDocument}
              loading={actionLoading} disabled={actionLoading}
            >
              Guardar Carta Porte
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isCancelModalOpen}
        onClose={() => setIsCancelModalOpen(false)}
        title={`Cancelación Fiscal SAT — Folio: ${selectedDoc?.folio || ''}`}
        tokens={tokens}
      >
        <div className="space-y-4 text-xs">
          <div className="p-3 rounded border border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
            <strong>Advertencia Fiscal:</strong> La cancelación de este comprobante timbrado notificará al receptor ante el SAT. Asegúrese de contar con el motivo fiscal correspondiente.
          </div>

          <div>
            <label className="block mb-1 font-semibold">{t('Motivo de Cancelación SAT')}</label>
            <VortexSelect
              tokens={tokens}
              value={cancelForm.cancellationReasonCode}
              onChange={(val) => setCancelForm({ ...cancelForm, cancellationReasonCode: val })}
            >
              <option value="02">02 — Comprobante emitido con errores sin relación</option>
              <option value="01">01 — Comprobante emitido con errores con relación (Requiere sustitución)</option>
              <option value="03">03 — No se llevó a cabo la operación</option>
              <option value="04">04 — Operación nominativa relacionada en una factura global</option>
            </VortexSelect>
          </div>

          {cancelForm.cancellationReasonCode === '01' && (
            <div>
              <label className="block mb-1 font-semibold text-[var(--vtx-semanticCritText)]">UUID de Sustitución SAT (*)</label>
              <VortexInput
                tokens={tokens}
                type="text"
                value={cancelForm.substitutionSatUuid || ''}
                onChange={(val) => setCancelForm({ ...cancelForm, substitutionSatUuid: val })}
                placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              />
            </div>
          )}

          <div>
            <label className="block mb-1 font-semibold">Usuario Solicitante</label>
            <VortexInput
              tokens={tokens}
              type="text"
              value={cancelForm.requestedByUserName}
              onChange={(val) => setCancelForm({ ...cancelForm, requestedByUserName: val })}
            />
          </div>

          <div>
            <label className="block mb-1 font-semibold">Justificación del Motivo</label>
            <VortexTextarea
              tokens={tokens}
              rows={3}
              value={cancelForm.justificationComments}
              onChange={(val) => setCancelForm({ ...cancelForm, justificationComments: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton tokens={tokens} variant="ghost" size="sm" onClick={() => setIsCancelModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton
              tokens={tokens}
              variant="danger"
              size="sm"
              onClick={handleConfirmCancel}
              loading={actionLoading} disabled={actionLoading}
            >
              Confirmar Cancelación SAT
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isPrintModalOpen}
        onClose={() => setIsPrintModalOpen(false)}
        title={`Representación Digital CFDI 4.0 — Folio: ${selectedDoc?.folio || ''}`}
        tokens={tokens}
      >
        <div className="space-y-4 text-xs font-mono">
          {printPayload && (
            <>
              <div
                className="p-4 rounded border text-[var(--vtx-textPrimary)]"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
                dangerouslySetInnerHTML={{ __html: printPayload.printableHtml }}
              />

              <div className="flex items-center gap-4 p-3 rounded border" style={{ borderColor: tokens.borderDefault }}>
                <div className="w-20 h-20 bg-[var(--vtx-bgSurface)] p-1 rounded flex items-center justify-center shrink-0">
                  <QrCode className="w-16 h-16 text-[var(--vtx-textPrimary)]" />
                </div>
                <div className="space-y-1 text-[11px] overflow-hidden">
                  <div className="font-bold text-[var(--vtx-semanticOkText)]">Código Bidimensional QR SAT:</div>
                  <div className="truncate text-[var(--vtx-textMuted)]">UUID: {printPayload.satUuid}</div>
                  <div className="truncate text-[var(--vtx-textMuted)]">Sello SAT: {printPayload.sealSat.slice(0, 32)}...</div>
                  <div className="truncate text-[var(--vtx-textMuted)]">Cadena: {printPayload.originalString.slice(0, 40)}...</div>
                </div>
              </div>
            </>
          )}

          <div className="flex justify-end pt-3 border-t" style={{ borderColor: tokens.borderDefault }}>
            <VortexButton tokens={tokens} variant="ghost" size="sm" onClick={() => setIsPrintModalOpen(false)}>
              Cerrar Visor
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
