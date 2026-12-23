import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n } from '../../components/vortex';
import {
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto,
  CreateAdditionalChargeRequest,
  EvaluateAdditionalChargeDecisionRequest,
  RegisterDispatchAuditItemRequest,
  RegularizeDispatchAuditItemRequest
} from '../../types/modular-engine';

interface AdvancedFreightOrderChargeAndAuditModalsProps {
  showCreateChargeModal: boolean;
  setShowCreateChargeModal: (show: boolean) => void;
  createChargeForm: CreateAdditionalChargeRequest;
  setCreateChargeForm: React.Dispatch<React.SetStateAction<CreateAdditionalChargeRequest>>;
  handleCreateCharge: (e: React.FormEvent) => Promise<void>;
  showEvaluateChargeModal: boolean;
  setShowEvaluateChargeModal: (show: boolean) => void;
  selectedChargeToEvaluate: FreightOrderAdditionalChargeRequestDto | null;
  evaluateChargeForm: EvaluateAdditionalChargeDecisionRequest;
  setEvaluateChargeForm: React.Dispatch<React.SetStateAction<EvaluateAdditionalChargeDecisionRequest>>;
  handleEvaluateCharge: (e: React.FormEvent) => Promise<void>;
  showRegisterAuditModal: boolean;
  setShowRegisterAuditModal: (show: boolean) => void;
  registerAuditForm: RegisterDispatchAuditItemRequest;
  setRegisterAuditForm: React.Dispatch<React.SetStateAction<RegisterDispatchAuditItemRequest>>;
  handleRegisterAudit: (e: React.FormEvent) => Promise<void>;
  showRegularizeAuditModal: boolean;
  setShowRegularizeAuditModal: (show: boolean) => void;
  selectedAuditToRegularize: FreightOrderDispatchAuditItemDto | null;
  regularizeAuditForm: RegularizeDispatchAuditItemRequest;
  setRegularizeAuditForm: React.Dispatch<React.SetStateAction<RegularizeDispatchAuditItemRequest>>;
  handleRegularizeAudit: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedFreightOrderChargeAndAuditModals: React.FC<AdvancedFreightOrderChargeAndAuditModalsProps> = ({
  showCreateChargeModal,
  setShowCreateChargeModal,
  createChargeForm,
  setCreateChargeForm,
  handleCreateCharge,
  showEvaluateChargeModal,
  setShowEvaluateChargeModal,
  selectedChargeToEvaluate,
  evaluateChargeForm,
  setEvaluateChargeForm,
  handleEvaluateCharge,
  showRegisterAuditModal,
  setShowRegisterAuditModal,
  registerAuditForm,
  setRegisterAuditForm,
  handleRegisterAudit,
  showRegularizeAuditModal,
  setShowRegularizeAuditModal,
  selectedAuditToRegularize,
  regularizeAuditForm,
  setRegularizeAuditForm,
  handleRegularizeAudit
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCreateChargeModal}
        onClose={() => setShowCreateChargeModal(false)}
        title="Solicitar Nuevo Cargo Accesorio o Adicional a Pedido"
      >
        <form onSubmit={handleCreateCharge} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Pedido de Carga *"
              required
              placeholder="ej. PED-2026-08810"
              value={createChargeForm.freightOrderFolio}
              onChange={(val) => setCreateChargeForm({ ...createChargeForm, freightOrderFolio: val })}
            />
            <VortexInput
              type="number"
              min={1}
              step="0.01"
              label="Monto Solicitado ($) *"
              required
              value={createChargeForm.requestedAmount}
              onChange={(val) => setCreateChargeForm({ ...createChargeForm, requestedAmount: parseFloat(val) || 0 })}
            />
          </div>

          <VortexInput
            label="Cliente Comercial *"
            required
            placeholder="ej. GENERAL MOTORS DE MEXICO"
            value={createChargeForm.commercialAccountName}
            onChange={(val) => setCreateChargeForm({ ...createChargeForm, commercialAccountName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Código Concepto *"
              value={createChargeForm.chargeConceptCode}
              onChange={(val) => {
                let name = 'Demoras en planta';
                if (val === 'DESVIO_RUTA') name = 'Desvío de ruta no programado';
                if (val === 'CUSTODIA_ARMADA') name = 'Escolta armada extraordinaria';
                if (val === 'MANIOBRA_ESPECIAL') name = 'Maniobras y equipo especial de descarga';
                setCreateChargeForm({ ...createChargeForm, chargeConceptCode: val, chargeConceptName: name });
              }}
              options={[
                { value: 'DEMORAS_CARGA', label: 'DEMORAS_CARGA - Demoras en planta' },
                { value: 'DESVIO_RUTA', label: 'DESVIO_RUTA - Desvío de ruta' },
                { value: 'CUSTODIA_ARMADA', label: 'CUSTODIA_ARMADA - Escolta armada' },
                { value: 'MANIOBRA_ESPECIAL', label: 'MANIOBRA_ESPECIAL - Maniobra especial' },
              ]}
            />
            <VortexSelect
              label="Moneda *"
              value={createChargeForm.currency}
              onChange={(val) => setCreateChargeForm({ ...createChargeForm, currency: val })}
              options={[
                { value: 'MXN', label: 'MXN - Pesos Mexicanos' },
                { value: 'USD', label: 'USD - Dólares Americanos' },
              ]}
            />
          </div>

          <VortexTextarea
            label="Justificación Operativa *"
            required
            rows={2}
            placeholder={t('Explique el motivo del cargo y folios de soporte o bitácora...')}
            value={createChargeForm.justificationReason}
            onChange={(val) => setCreateChargeForm({ ...createChargeForm, justificationReason: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowCreateChargeModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Enviar Solicitud a Autorización
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showEvaluateChargeModal}
        onClose={() => setShowEvaluateChargeModal(false)}
        title={t('Evaluación y Autorización de Cargo Accesorio')}
      >
        <form onSubmit={handleEvaluateCharge} className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Folio:')}</span> <span className="font-mono text-[var(--vtx-semanticCryoText)]">{selectedChargeToEvaluate?.folio}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Pedido:</span> <span className="font-mono">{selectedChargeToEvaluate?.freightOrderFolio}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Cliente:')}</span> {selectedChargeToEvaluate?.commercialAccountName}</div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Concepto:')}</span> {selectedChargeToEvaluate?.chargeConceptName}</div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Monto:</span> <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">${selectedChargeToEvaluate?.requestedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {selectedChargeToEvaluate?.currency}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Justificación:</span> {selectedChargeToEvaluate?.justificationReason}</div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Decisión de Autorización *"
              value={evaluateChargeForm.approved ? 'true' : 'false'}
              onChange={(val) => setEvaluateChargeForm({ ...evaluateChargeForm, approved: val === 'true' })}
              options={[
                { value: 'true', label: 'Autorizar Cargo' },
                { value: 'false', label: 'Rechazar Cargo' },
              ]}
            />
            <VortexInput
              label="Folio Factura (Opcional si se factura de inmediato)"
              placeholder="ej. FAC-2026-9901"
              value={evaluateChargeForm.generatedInvoiceFolio ?? ''}
              onChange={(val) => setEvaluateChargeForm({ ...evaluateChargeForm, generatedInvoiceFolio: val })}
            />
          </div>

          <VortexTextarea
            label="Comentarios Gerenciales"
            rows={2}
            placeholder={t('Instrucciones de cobro o causa de rechazo...')}
            value={evaluateChargeForm.comments ?? ''}
            onChange={(val) => setEvaluateChargeForm({ ...evaluateChargeForm, comments: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowEvaluateChargeModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Decisión
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showRegisterAuditModal}
        onClose={() => setShowRegisterAuditModal(false)}
        title="Registrar Hallazgo Operativo de Despacho"
      >
        <form onSubmit={handleRegisterAudit} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Pedido *"
              required
              placeholder="ej. PED-2026-00990"
              value={registerAuditForm.freightOrderFolio}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, freightOrderFolio: val })}
            />
            <VortexSelect
              label="Categoría de Auditoría *"
              value={registerAuditForm.auditCategory}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, auditCategory: val })}
              options={[
                { value: 'SIN_ORDEN_COMPRA', label: 'SIN_ORDEN_COMPRA - Despachado sin PO' },
                { value: 'DESLIGADO_FACTURA', label: 'DESLIGADO_FACTURA - Desligado de Factura' },
                { value: 'SIN_IMPORTE_FACTURADO', label: 'SIN_IMPORTE_FACTURADO - Sin Importe Facturado' },
              ]}
            />
          </div>

          <VortexInput
            label="Cliente Comercial *"
            required
            placeholder="ej. CERVECERIA MODELO DE MEXICO"
            value={registerAuditForm.commercialAccountName}
            onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, commercialAccountName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Unidad Tracto *"
              required
              placeholder="ej. ECO-1050"
              value={registerAuditForm.dispatchTractorUnitNumber}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, dispatchTractorUnitNumber: val })}
            />
            <VortexInput
              label="Nombre Operador *"
              required
              placeholder="ej. CARLOS GOMEZ LARA"
              value={registerAuditForm.operatorFullName}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, operatorFullName: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              type="number"
              min={0}
              step="0.01"
              label="Monto del Flete ($) *"
              required
              value={registerAuditForm.freightTotalAmount}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, freightTotalAmount: parseFloat(val) || 0 })}
            />
            <VortexSelect
              label="Nivel de Riesgo *"
              value={registerAuditForm.riskLevel}
              onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, riskLevel: val })}
              options={[
                { value: 'ALTO', label: 'ALTO' },
                { value: 'MEDIO', label: 'MEDIO' },
                { value: 'BAJO', label: 'BAJO' },
              ]}
            />
          </div>

          <VortexTextarea
            label="Hallazgos de Auditoría *"
            required
            rows={2}
            placeholder={t('Describa la omisión detectada en caseta o despacho...')}
            value={registerAuditForm.detectionFindings}
            onChange={(val) => setRegisterAuditForm({ ...registerAuditForm, detectionFindings: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowRegisterAuditModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Registrar Hallazgo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showRegularizeAuditModal}
        onClose={() => setShowRegularizeAuditModal(false)}
        title="Regularización de Despacho sin Orden de Compra"
      >
        <form onSubmit={handleRegularizeAudit} className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Pedido:</span> <span className="font-mono text-[var(--vtx-semanticCryoText)]">{selectedAuditToRegularize?.freightOrderFolio}</span></div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">{t('Cliente:')}</span> {selectedAuditToRegularize?.commercialAccountName}</div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Monto Flete:</span> ${selectedAuditToRegularize?.freightTotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
            <div><span className="font-semibold text-[var(--vtx-textSecondary)]">Hallazgo:</span> {selectedAuditToRegularize?.detectionFindings}</div>
          </div>

          <VortexTextarea
            label="Notas de Regularización y Soporte Formal *"
            required
            rows={3}
            placeholder={t('Indique folio de PO recibida o convenio de pago autorizado...')}
            value={regularizeAuditForm.regularizationNotes}
            onChange={(val) => setRegularizeAuditForm({ ...regularizeAuditForm, regularizationNotes: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setShowRegularizeAuditModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Confirmar Regularización
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
