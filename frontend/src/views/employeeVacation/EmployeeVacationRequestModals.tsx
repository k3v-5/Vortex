import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  VacationLeaveRequestDto,
  CreateVacationLeaveRequestDto,
} from './types';

interface EmployeeVacationRequestModalsProps {
  showRequestModal: boolean;
  setShowRequestModal: (show: boolean) => void;
  requestForm: CreateVacationLeaveRequestDto;
  setRequestForm: React.Dispatch<React.SetStateAction<CreateVacationLeaveRequestDto>>;
  handleCreateRequest: (e: React.FormEvent) => Promise<void>;
  showApproveModal: boolean;
  setShowApproveModal: (show: boolean) => void;
  selectedRequest: VacationLeaveRequestDto | null;
  approveRole: 'JEFE' | 'RH';
  setApproveRole: (role: 'JEFE' | 'RH') => void;
  handleApprove: () => Promise<void>;
  showRejectModal: boolean;
  setShowRejectModal: (show: boolean) => void;
  rejectReason: string;
  setRejectReason: (reason: string) => void;
  handleReject: () => Promise<void>;
  loading: boolean;
}

export const EmployeeVacationRequestModals: React.FC<EmployeeVacationRequestModalsProps> = ({
  showRequestModal,
  setShowRequestModal,
  requestForm,
  setRequestForm,
  handleCreateRequest,
  showApproveModal,
  setShowApproveModal,
  selectedRequest,
  approveRole,
  setApproveRole,
  handleApprove,
  showRejectModal,
  setShowRejectModal,
  rejectReason,
  setRejectReason,
  handleReject,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showRequestModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRequestModal(false)}
          title={<>Nueva Solicitud de Periodo Vacacional</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateRequest} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('ID Empleado')}
                type="number"
                value={requestForm.employeeId}
                onChange={(val) => setRequestForm({ ...requestForm, employeeId: Number(val) })}
                required
              />
              <VortexInput
                label={t('No. Empleado')}
                value={requestForm.employeeNumber}
                onChange={(val) => setRequestForm({ ...requestForm, employeeNumber: val })}
                required
              />
            </div>

            <VortexInput
              label="Nombre Completo del Colaborador"
              value={requestForm.employeeFullName}
              onChange={(val) => setRequestForm({ ...requestForm, employeeFullName: val })}
              required
            />

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Fecha Inicio')}
                type="date"
                value={requestForm.startDate}
                onChange={(val) => setRequestForm({ ...requestForm, startDate: val })}
                required
              />
              <VortexInput
                label={t('Fecha Fin')}
                type="date"
                value={requestForm.endDate}
                onChange={(val) => setRequestForm({ ...requestForm, endDate: val })}
                required
              />
              <VortexInput
                label="Reincorporación"
                type="date"
                value={requestForm.returnToWorkDate}
                onChange={(val) => setRequestForm({ ...requestForm, returnToWorkDate: val })}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3 items-end">
              <VortexInput
                label="Días Solicitados"
                type="number"
                value={requestForm.requestedDays}
                onChange={(val) => setRequestForm({ ...requestForm, requestedDays: Number(val) })}
                required
              />
              <div className="pb-2">
                <VortexCheckbox
                  label="Pagar Prima Vacacional"
                  checked={requestForm.includeVacationBonusPayment}
                  onChange={(checked) => setRequestForm({ ...requestForm, includeVacationBonusPayment: checked })}
                />
              </div>
            </div>

            <VortexTextarea
              label={t('Observaciones')}
              value={requestForm.notes || ''}
              onChange={(val) => setRequestForm({ ...requestForm, notes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowRequestModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading}
              >
                Confirmar Solicitud
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showApproveModal && selectedRequest && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowApproveModal(false)}
          title={<>Autorizar Solicitud {selectedRequest.folio}</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm text-[var(--vtx-textSecondary)]">
              
              {t('Colaborador:')} <strong>{selectedRequest.employeeFullName}</strong> por{' '}
              <strong>{selectedRequest.requestedDays} días</strong>.
            </p>

            <VortexSelect
              label="Rol Autorizador"
              value={approveRole}
              onChange={(val) => setApproveRole(val as 'JEFE' | 'RH')}
              options={[
                { value: 'JEFE', label: 'Jefe Inmediato (Visto Bueno de Operaciones)' },
                { value: 'RH', label: 'Recursos Humanos (Autorización Final de Nómina)' },
              ]}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowApproveModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="button"
                onClick={handleApprove}
                loading={loading}
              >
                
                {t('Confirmar Autorización')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showRejectModal && selectedRequest && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRejectModal(false)}
          title={<>Rechazar Solicitud {selectedRequest.folio}</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm text-[var(--vtx-textSecondary)]">
              Al rechazar, los <strong>{selectedRequest.requestedDays} días</strong> programados se restaurarán al saldo disponible.
            </p>

            <VortexTextarea
              label="Motivo de Rechazo"
              value={rejectReason}
              onChange={(val) => setRejectReason(val)}
              placeholder={t('Indique la justificación operativa o de cobertura...')}
              rows={3}
              required
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowRejectModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                type="button"
                onClick={handleReject}
                loading={loading}
              >
                Confirmar Rechazo
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
