import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateOperationCancellationReasonRequest,
  CreateAutomaticReplenishmentMovementRequest,
  DisapproveReplenishmentRequest,
  CreateTripSettlementCommentRequest,
} from './types';

interface AuditActionModalsProps {
  tokens: {
    textSecondary: string;
  };
  actionLoading: boolean;
  showCancellationReasonModal: boolean;
  setShowCancellationReasonModal: (show: boolean) => void;
  cancellationReasonForm: CreateOperationCancellationReasonRequest;
  setCancellationReasonForm: React.Dispatch<React.SetStateAction<CreateOperationCancellationReasonRequest>>;
  onSaveCancellationReason: (e: React.FormEvent) => Promise<void>;
  showReplenishmentModal: boolean;
  setShowReplenishmentModal: (show: boolean) => void;
  replenishmentForm: CreateAutomaticReplenishmentMovementRequest;
  setReplenishmentForm: React.Dispatch<React.SetStateAction<CreateAutomaticReplenishmentMovementRequest>>;
  onSaveReplenishment: (e: React.FormEvent) => Promise<void>;
  showDisapproveModal: boolean;
  setShowDisapproveModal: (show: boolean) => void;
  selectedReplenishmentId: number;
  setSelectedReplenishmentId: (id: number) => void;
  disapproveForm: DisapproveReplenishmentRequest;
  setDisapproveForm: React.Dispatch<React.SetStateAction<DisapproveReplenishmentRequest>>;
  onDisapproveReplenishment: (e: React.FormEvent) => Promise<void>;
  showCommentModal: boolean;
  setShowCommentModal: (show: boolean) => void;
  selectedTripFolio: string;
  setSelectedTripFolio: (folio: string) => void;
  commentForm: CreateTripSettlementCommentRequest;
  setCommentForm: React.Dispatch<React.SetStateAction<CreateTripSettlementCommentRequest>>;
  onSaveComment: (e: React.FormEvent) => Promise<void>;
}

export const AuditActionModals: React.FC<AuditActionModalsProps> = ({
  tokens,
  actionLoading,
  showCancellationReasonModal,
  setShowCancellationReasonModal,
  cancellationReasonForm,
  setCancellationReasonForm,
  onSaveCancellationReason,
  showReplenishmentModal,
  setShowReplenishmentModal,
  replenishmentForm,
  setReplenishmentForm,
  onSaveReplenishment,
  showDisapproveModal,
  setShowDisapproveModal,
  selectedReplenishmentId,
  setSelectedReplenishmentId,
  disapproveForm,
  setDisapproveForm,
  onDisapproveReplenishment,
  showCommentModal,
  setShowCommentModal,
  selectedTripFolio,
  setSelectedTripFolio,
  commentForm,
  setCommentForm,
  onSaveComment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showCancellationReasonModal}
        onClose={() => setShowCancellationReasonModal(false)}
        title={t('Alta de Motivo de Cancelación / Desautorización')}
      >
        <form onSubmit={onSaveCancellationReason} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Código Único *
            </label>
            <VortexInput
              value={cancellationReasonForm.code}
              onChange={val => setCancellationReasonForm(prev => ({ ...prev, code: val }))}
              placeholder={t('EJ: CANC_CLIENTE')}
              required
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Nombre de la Causal *
            </label>
            <VortexInput
              value={cancellationReasonForm.name}
              onChange={val => setCancellationReasonForm(prev => ({ ...prev, name: val }))}
              placeholder={t('Cancelación por reprogramación de cliente...')}
              required
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Módulo Aplicable *
              </label>
              <VortexSelect
                value={cancellationReasonForm.moduleCategory}
                onChange={val => setCancellationReasonForm(prev => ({ ...prev, moduleCategory: val }))}
                options={[
                  { value: 'VIAJE', label: 'Viaje / Asignación' },
                  { value: 'FACTURA', label: 'Facturación / CFDI' },
                  { value: 'ORDEN_SERVICIO', label: 'Orden de Servicio' },
                  { value: 'PRODUCTO', label: 'Partida de Producto' },
                  { value: 'LIQUIDACION', label: 'Liquidación de Operador' },
                  { value: 'CAJA_CHICA', label: 'Caja Chica / Reposición' },
                ]}
              />
            </div>

            <div className="flex items-center pt-5">
              <VortexCheckbox
                label="Requiere Autorización de Supervisor"
                checked={cancellationReasonForm.requiresSupervisorAuthorization}
                onChange={checked => setCancellationReasonForm(prev => ({ ...prev, requiresSupervisorAuthorization: checked }))}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Descripción / Fundamento Operativo
            </label>
            <VortexTextarea
              rows={2}
              value={cancellationReasonForm.description || ''}
              onChange={val => setCancellationReasonForm(prev => ({ ...prev, description: val }))}
              placeholder={t('Instrucciones para auditoría de esta causal...')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              size="sm"
              onClick={() => setShowCancellationReasonModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              size="sm"
              disabled={actionLoading}
            >
              {actionLoading ? <VortexSpinner size="sm" /> : 'Guardar Motivo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showReplenishmentModal}
        onClose={() => setShowReplenishmentModal(false)}
        title="Solicitud de Reposición Automática de Fondos"
      >
        <form onSubmit={onSaveReplenishment} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Fondo de Caja Chica *
            </label>
            <VortexInput
              value={replenishmentForm.cashFundName}
              onChange={val => setReplenishmentForm(prev => ({ ...prev, cashFundName: val }))}
              placeholder="Nombre del fondo de caja..."
              required
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Custodio Responsable *
              </label>
              <VortexInput
                value={replenishmentForm.custodianFullName}
                onChange={val => setReplenishmentForm(prev => ({ ...prev, custodianFullName: val }))}
                placeholder="Nombre del custodio..."
                required
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Importe Solicitado ($ MXN) *
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={replenishmentForm.requestedAmountMxn ? replenishmentForm.requestedAmountMxn.toString() : ''}
                onChange={val => setReplenishmentForm(prev => ({ ...prev, requestedAmountMxn: parseFloat(val) || 0 }))}
                placeholder="5000.00"
                required
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Notas / Justificación')}
            </label>
            <VortexTextarea
              rows={2}
              value={replenishmentForm.notes || ''}
              onChange={val => setReplenishmentForm(prev => ({ ...prev, notes: val }))}
              placeholder={t('Justificación del reembolso de gastos menores...')}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              size="sm"
              onClick={() => setShowReplenishmentModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              size="sm"
              disabled={actionLoading}
            >
              {actionLoading ? <VortexSpinner size="sm" /> : 'Solicitar Reposición'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDisapproveModal}
        onClose={() => setShowDisapproveModal(false)}
        title={t('Desautorizar Reposición de Fondos')}
      >
        <form onSubmit={onDisapproveReplenishment} className="space-y-4">
          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              ID de Reposición *
            </label>
            <VortexInput
              type="number"
              value={selectedReplenishmentId ? selectedReplenishmentId.toString() : ''}
              onChange={val => setSelectedReplenishmentId(parseInt(val) || 0)}
              placeholder={t('ID de reposición a revertir...')}
              required
            />
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Motivo Formal de Desautorización *
            </label>
            <VortexTextarea
              rows={3}
              value={disapproveForm.disapprovalReason}
              onChange={val => setDisapproveForm(prev => ({ ...prev, disapprovalReason: val }))}
              placeholder={t('Especifique las anomalías o inconsistencias detectadas en la comprobación...')}
              required
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              size="sm"
              onClick={() => setShowDisapproveModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              size="sm"
              disabled={actionLoading}
            >
              {actionLoading ? <VortexSpinner size="sm" /> : 'Confirmar Desautorización'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCommentModal}
        onClose={() => setShowCommentModal(false)}
        title="Registrar Aclaración / Comentario de Liquidación"
      >
        <form onSubmit={onSaveComment} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Folio de Viaje *
              </label>
              <VortexInput
                value={selectedTripFolio}
                onChange={val => setSelectedTripFolio(val)}
                placeholder="VIA-YYYY-NNNN"
                required
              />
            </div>

            <div>
              <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
                Categoría de Aclaración *
              </label>
              <VortexSelect
                value={commentForm.category}
                onChange={val => setCommentForm(prev => ({ ...prev, category: val }))}
                options={[
                  { value: 'OPERATIVA', label: 'Operativa / Ruta' },
                  { value: 'FISCAL', label: 'Comprobante Fiscal' },
                  { value: 'COMBUSTIBLE', label: 'Discrepancia Combustible' },
                  { value: 'ACLARACION_GASTO', label: 'Aclaración de Gasto' },
                  { value: 'CONTABILIDAD', label: 'Contabilidad General' },
                ]}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-medium mb-1" style={{ color: tokens.textSecondary }}>
              Detalle de la Aclaración *
            </label>
            <VortexTextarea
              rows={3}
              value={commentForm.commentText}
              onChange={val => setCommentForm(prev => ({ ...prev, commentText: val }))}
              placeholder={t('Describa la observación o aclaración a solventar...')}
              required
            />
          </div>

          <div className="flex items-center">
            <VortexCheckbox
              label="Requiere Resolución Formal de Supervisor"
              checked={commentForm.requiresSupervisorResolution}
              onChange={checked => setCommentForm(prev => ({ ...prev, requiresSupervisorResolution: checked }))}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton
              type="button"
              variant="secondary"
              size="sm"
              onClick={() => setShowCommentModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              type="submit"
              variant="primary"
              size="sm"
              disabled={actionLoading}
            >
              {actionLoading ? <VortexSpinner size="sm" /> : 'Registrar Comentario'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
