import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { CheckCircle, AlertTriangle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import type {
  ToolEquipmentAssignmentDto,
  TransferCustodyRequest,
  CustodyTransferHistoryDto,
  ToolEquipmentAssignmentItemDto,
} from './employeeToolAssignmentTypes';

interface TransferModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  selectedAssignment: ToolEquipmentAssignmentDto | null;
  transferForm: TransferCustodyRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<TransferCustodyRequest>>;
}

export function TransferModal({
  isOpen,
  onClose,
  onSubmit,
  selectedAssignment,
  transferForm,
  setTransferForm,
}: TransferModalProps) {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && transferForm.authorizedBy !== sessionAuthorizer) {
      setTransferForm({ ...transferForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, transferForm.authorizedBy]);

  if (!isOpen || !selectedAssignment) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Traspaso de Custodia / Reasignación"
      maxWidthClass="max-w-md"
    >
      <div className="text-xs bg-[var(--vtx-semanticCritBg)] p-3 rounded-lg border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] space-y-1">
        <div><span className="font-bold">{t('Folio:')}</span> {selectedAssignment.folio}</div>
        <div>
          <span className="font-bold">Custodio Actual:</span>{' '}
          {selectedAssignment.responsibleSignerName || selectedAssignment.employeeFullName}
        </div>
      </div>

      <form onSubmit={onSubmit} className="space-y-4 mt-3">
        <VortexInput
          label="Nuevo Colaborador Custodio"
          value={transferForm.newEmployeeName || ''}
          onChange={(val) => setTransferForm({ ...transferForm, newEmployeeName: val })}
          required
          placeholder="Nombre del nuevo operador o mecánico"
        />

        <VortexInput
          label="Nueva Unidad (Opcional)"
          value={transferForm.newUnitEco || ''}
          onChange={(val) => setTransferForm({ ...transferForm, newUnitEco: val })}
          placeholder="Ej. T-105"
        />

        <VortexTextarea
          label="Motivo del Traspaso"
          value={transferForm.reason}
          onChange={(val) => setTransferForm({ ...transferForm, reason: val })}
          required
          rows={2}
        />

        <VortexInput
          label={t('Autorizado Por')}
          readOnly
          disabled
          value={sessionAuthorizer}
          required
        />

        <div className="flex justify-end gap-3 pt-4 border-t">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Confirmar Traspaso
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface ReturnModalProps {
  isOpen: boolean;
  onClose: () => void;
  onProcessReturn: (withMissing: boolean) => void;
  selectedAssignment: ToolEquipmentAssignmentDto | null;
}

export function ReturnModal({
  isOpen,
  onClose,
  onProcessReturn,
  selectedAssignment,
}: ReturnModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedAssignment) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title="Recepción y Devolución de Resguardo"
      maxWidthClass="max-w-md"
    >
      <div className="text-xs bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)] space-y-1">
        <div><span className="font-bold">{t('Folio:')}</span> {selectedAssignment.folio}</div>
        <div><span className="font-bold">{t('Custodio:')}</span> {selectedAssignment.responsibleSignerName}</div>
        <div><span className="font-bold">Artículos entregados:</span> {selectedAssignment.details.length}</div>
      </div>

      <p className="text-sm text-[var(--vtx-textSecondary)] my-3">
        Seleccione la condición física al recibir los artículos en almacén central:
      </p>

      <div className="space-y-3">
        <VortexButton
          variant="success"
          className="w-full !justify-between !p-4"
          onClick={() => onProcessReturn(false)}
        >
          <div className="text-left">
            <div className="font-bold text-sm">Devolución Completa y Conforme</div>
            <div className="text-xs opacity-90">Todos los artículos entregados en buen estado físico.</div>
          </div>
          <CheckCircle className="w-5 h-5 ml-2" />
        </VortexButton>

        <VortexButton
          variant="danger"
          className="w-full !justify-between !p-4"
          onClick={() => onProcessReturn(true)}
        >
          <div className="text-left">
            <div className="font-bold text-sm">Devolución con Faltantes o Daño Grave</div>
            <div className="text-xs opacity-90">
              Aplica deducción en nómina según la política de resguardo aplicable.
            </div>
          </div>
          <AlertTriangle className="w-5 h-5 ml-2" />
        </VortexButton>
      </div>

      <div className="flex justify-end pt-4 border-t mt-4">
        <VortexButton
          variant="secondary"
          onClick={onClose}
        >
          
          {t('Cerrar')}
        </VortexButton>
      </div>
    </VortexModal>
  );
}

interface ViewDetailsModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedAssignment: ToolEquipmentAssignmentDto | null;
  transferHistory: CustodyTransferHistoryDto[];
  modalDetailColumns: VortexDataTableColumn<ToolEquipmentAssignmentItemDto>[];
}

export function ViewDetailsModal({
  isOpen,
  onClose,
  selectedAssignment,
  transferHistory,
  modalDetailColumns,
}: ViewDetailsModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedAssignment) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Acta de Resguardo ${selectedAssignment.folio}`}
      subtitle={t('Comprobante de custodia y responsiva institucional')}
      maxWidthClass="max-w-2xl"
    >
      <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] space-y-2 text-xs">
        <div className="flex justify-between">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Custodio Responsable:</span>
          <span className="font-bold text-[var(--vtx-textPrimary)]">
            {selectedAssignment.responsibleSignerName || selectedAssignment.employeeFullName}
          </span>
        </div>
        <div className="flex justify-between">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Puesto Laboral:</span>
          <span className="text-[var(--vtx-textPrimary)]">{selectedAssignment.employeePosition || 'N/A'}</span>
        </div>
        <div className="flex justify-between">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Unidad de Transporte:</span>
          <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedAssignment.unitPlateOrEco || 'N/A'}</span>
        </div>
        <div className="flex justify-between">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Fecha de Emisión:</span>
          <span className="text-[var(--vtx-textPrimary)]">{new Date(selectedAssignment.assignmentDate).toLocaleDateString()}</span>
        </div>
        <div className="flex justify-between border-t pt-2">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Folio de Control de Firma Digital:</span>
          <span className="font-mono text-[var(--vtx-semanticOkText)]">{selectedAssignment.digitalSignatureHash}</span>
        </div>
      </div>

      <div className="mt-4">
        <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">
          Herramientas y Accesorios Asignados ({selectedAssignment.details.length})
        </h4>
        <VortexDataTable
          columns={modalDetailColumns}
          data={selectedAssignment.details}
          emptyText="Sin artículos asignados"
        />
      </div>

      {transferHistory.length > 0 && (
        <div className="mt-4">
          <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2">Historial de Traspasos y Reasignaciones</h4>
          <div className="space-y-2">
            {transferHistory.map((h) => (
              <div key={h.id} className="text-xs bg-[var(--vtx-semanticCritBg)] p-3 rounded-lg border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]">
                <div className="flex justify-between font-semibold">
                  <span>Traspaso: {h.previousEmployeeName} → {h.newEmployeeName}</span>
                  <span>{new Date(h.transferDate).toLocaleDateString()}</span>
                </div>
                <div className="mt-1 text-[var(--vtx-semanticCritText)]">Motivo: {h.reason} (Autorizó: {h.authorizedBy})</div>
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="flex justify-end pt-4 border-t mt-4">
        <VortexButton
          variant="secondary"
          onClick={onClose}
        >
          Cerrar Detalle
        </VortexButton>
      </div>
    </VortexModal>
  );
}
