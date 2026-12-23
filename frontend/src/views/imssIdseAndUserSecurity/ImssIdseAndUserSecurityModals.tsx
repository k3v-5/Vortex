import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexCopyChip,
 useVortexI18n, } from '../../components/vortex';
import { Download } from 'lucide-react';
import type {
  RegisterAfiliatoryMovementPayload,
  ImssIdseBatchResultDto,
  CreateOrUpdateAppUserPayload,
  CreateReportSchedulePayload,
} from './imssIdseAndUserSecurityTypes';

interface ImssIdseAndUserSecurityModalsProps {
  showNewMovementModal: boolean;
  setShowNewMovementModal: (show: boolean) => void;
  movementForm: RegisterAfiliatoryMovementPayload;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterAfiliatoryMovementPayload>>;
  onRegisterMovement: (e: React.FormEvent) => Promise<void>;
  showBatchDetailModal: boolean;
  setShowBatchDetailModal: (show: boolean) => void;
  selectedBatch: ImssIdseBatchResultDto | null;
  onDownloadBatch: (batch: ImssIdseBatchResultDto) => void;
  showUserModal: boolean;
  setShowUserModal: (show: boolean) => void;
  userForm: CreateOrUpdateAppUserPayload;
  setUserForm: React.Dispatch<React.SetStateAction<CreateOrUpdateAppUserPayload>>;
  onSaveUser: (e: React.FormEvent) => Promise<void>;
  showScheduleModal: boolean;
  setShowScheduleModal: (show: boolean) => void;
  scheduleForm: CreateReportSchedulePayload;
  setScheduleForm: React.Dispatch<React.SetStateAction<CreateReportSchedulePayload>>;
  onCreateSchedule: (e: React.FormEvent) => Promise<void>;
}

export const ImssIdseAndUserSecurityModals: React.FC<ImssIdseAndUserSecurityModalsProps> = ({
  showNewMovementModal,
  setShowNewMovementModal,
  movementForm,
  setMovementForm,
  onRegisterMovement,
  showBatchDetailModal,
  setShowBatchDetailModal,
  selectedBatch,
  onDownloadBatch,
  showUserModal,
  setShowUserModal,
  userForm,
  setUserForm,
  onSaveUser,
  showScheduleModal,
  setShowScheduleModal,
  scheduleForm,
  setScheduleForm,
  onCreateSchedule,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showNewMovementModal && (
        <VortexModal
          isOpen={showNewMovementModal}
          onClose={() => setShowNewMovementModal(false)}
          title={`Registrar Movimiento Afiliatorio ante el IMSS (Tipo ${movementForm.movementType})`}
        >
          <form onSubmit={onRegisterMovement} className="space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Nombre Completo del Trabajador</label>
                <VortexInput
                  required
                  value={movementForm.workerFullName}
                  onChange={(val) => setMovementForm({ ...movementForm, workerFullName: val })}
                  placeholder={t('Apellido Paterno Materno Nombre(s)')}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">ID Trabajador (Interno)</label>
                <VortexInput
                  type="number"
                  required
                  value={movementForm.workerId}
                  onChange={(val) => setMovementForm({ ...movementForm, workerId: parseInt(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Número de Seguridad Social (NSS - 11 Dígitos)</label>
                <VortexInput
                  required
                  maxLength={11}
                  className="font-mono"
                  value={movementForm.socialSecurityNumber}
                  onChange={(val) => setMovementForm({ ...movementForm, socialSecurityNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Registro Patronal (RP - 11 Dígitos)</label>
                <VortexInput
                  required
                  maxLength={11}
                  className="font-mono"
                  value={movementForm.employerRegistrationNumber}
                  onChange={(val) => setMovementForm({ ...movementForm, employerRegistrationNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">CURP</label>
                <VortexInput
                  required
                  maxLength={18}
                  className="font-mono"
                  value={movementForm.curp}
                  onChange={(val) => setMovementForm({ ...movementForm, curp: val.toUpperCase() })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">{t('RFC')}</label>
                <VortexInput
                  required
                  maxLength={13}
                  className="font-mono"
                  value={movementForm.rfc}
                  onChange={(val) => setMovementForm({ ...movementForm, rfc: val.toUpperCase() })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Salario Diario Integrado (SDI $)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={movementForm.integratedDailySalary}
                  onChange={(val) => setMovementForm({ ...movementForm, integratedDailySalary: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Fecha del Movimiento</label>
                <VortexInput
                  type="date"
                  required
                  value={movementForm.movementDate}
                  onChange={(val) => setMovementForm({ ...movementForm, movementDate: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Clínica UMF (3 Dígitos)</label>
                <VortexInput
                  maxLength={3}
                  value={movementForm.medicalUnitClinic}
                  onChange={(val) => setMovementForm({ ...movementForm, medicalUnitClinic: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Guía Subdelegacional</label>
                <VortexInput
                  maxLength={5}
                  value={movementForm.subdelegationGuide}
                  onChange={(val) => setMovementForm({ ...movementForm, subdelegationGuide: val })}
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowNewMovementModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                
                {t('Guardar Movimiento')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBatchDetailModal && selectedBatch && (
        <VortexModal
          isOpen={showBatchDetailModal}
          onClose={() => setShowBatchDetailModal(false)}
          title={`Detalles de Lote DISPMAG: ${selectedBatch.batchFolio}`}
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4 text-xs bg-[var(--vtx-bgSubtle)] p-3 rounded-lg">
              <div>{t('Folio:')} <span className="font-semibold">{selectedBatch.batchFolio}</span></div>
              <div>Tipo Movimiento: <span className="font-semibold">{t('Tipo')} {selectedBatch.batchMovementType}</span></div>
              <div>Total Registros: <span className="font-semibold">{selectedBatch.totalRecords}</span></div>
              <div>Suma SDI: <span className="font-semibold">${selectedBatch.totalSdiSum.toFixed(2)}</span></div>
              <div>Archivo: <span className="font-mono">{selectedBatch.dispmagFileName}</span></div>
              <div>Huella Criptográfica Control: <VortexCopyChip value={selectedBatch.fileSha256Checksum} label={selectedBatch.fileSha256Checksum.substring(0, 10) + '...'} /></div>
            </div>
            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Contenido Layout DISPMAG (174 caracteres normativos IMSS):</label>
              <VortexTextarea
                readOnly
                rows={6}
                value={selectedBatch.rawFileContent}
                className="font-mono text-xs"
              />
            </div>
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowBatchDetailModal(false)}>
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton variant="primary" onClick={() => onDownloadBatch(selectedBatch)} icon={Download}>
                Descargar TXT
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showUserModal && (
        <VortexModal
          isOpen={showUserModal}
          onClose={() => setShowUserModal(false)}
          title={userForm.id ? `Editar Usuario: ${userForm.username}` : 'Registrar Nuevo Usuario del Sistema'}
        >
          <form onSubmit={onSaveUser} className="space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Nombre de Usuario (Login)</label>
                <VortexInput
                  required
                  disabled={!!userForm.id}
                  value={userForm.username}
                  onChange={(val) => setUserForm({ ...userForm, username: val.toLowerCase().trim() })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">{t('Correo Electrónico')}</label>
                <VortexInput
                  type="email"
                  required
                  value={userForm.email}
                  onChange={(val) => setUserForm({ ...userForm, email: val })}
                />
              </div>
              <div className="md:col-span-2">
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">{t('Nombre Completo')}</label>
                <VortexInput
                  required
                  value={userForm.fullName}
                  onChange={(val) => setUserForm({ ...userForm, fullName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Rol de Seguridad</label>
                <VortexSelect
                  value={userForm.profileRole}
                  onChange={(val) => setUserForm({ ...userForm, profileRole: val })}
                  options={[
                    { value: 'ADMIN', label: 'ADMIN (Administrador Global)' },
                    { value: 'EJECUTIVO', label: 'EJECUTIVO (Cuentas y Cobranza)' },
                    { value: 'ALMACEN', label: 'ALMACEN (Control de Inventarios)' },
                    { value: 'DISTRIBUIDOR', label: 'DISTRIBUIDOR (Portal Comercial)' },
                    { value: 'OPERADOR', label: 'OPERADOR (Transporte)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">{t('Departamento')}</label>
                <VortexInput
                  required
                  value={userForm.departmentName}
                  onChange={(val) => setUserForm({ ...userForm, departmentName: val })}
                />
              </div>
              <div className="md:col-span-2">
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">
                  {userForm.id ? 'Nueva Contraseña (dejar en blanco para conservar actual)' : 'Contraseña Inicial'}
                </label>
                <VortexInput
                  type="password"
                  value={userForm.password || ''}
                  onChange={(val) => setUserForm({ ...userForm, password: val })}
                  placeholder={userForm.id ? '••••••••' : 'Mínimo 8 caracteres'}
                />
              </div>
              <div className="md:col-span-2">
                <VortexCheckbox
                  id="chk2fa"
                  checked={userForm.requiresTwoFactor}
                  onChange={(checked) => setUserForm({ ...userForm, requiresTwoFactor: checked })}
                  label="Exigir autenticación de dos factores (2FA / MFA) al iniciar sesión"
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowUserModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                {userForm.id ? 'Guardar Cambios' : 'Crear Usuario'}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScheduleModal && (
        <VortexModal
          isOpen={showScheduleModal}
          onClose={() => setShowScheduleModal(false)}
          title="Programar Envío Automatizado de Reporte (Cron)"
        >
          <form onSubmit={onCreateSchedule} className="space-y-4">
            <div className="space-y-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Clave de Reporte</label>
                <VortexInput
                  required
                  className="font-mono"
                  value={scheduleForm.reportKey}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, reportKey: val.toUpperCase() })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Título del Reporte</label>
                <VortexInput
                  required
                  value={scheduleForm.reportTitle}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, reportTitle: val })}
                />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Expresión Cron</label>
                  <VortexInput
                    required
                    className="font-mono"
                    value={scheduleForm.cronExpression}
                    onChange={(val) => setScheduleForm({ ...scheduleForm, cronExpression: val })}
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Formato de Salida</label>
                  <VortexSelect
                    value={scheduleForm.outputFormat}
                    onChange={(val) => setScheduleForm({ ...scheduleForm, outputFormat: val })}
                    options={[
                      { value: 'PDF', label: 'PDF Seguro' },
                      { value: 'EXCEL', label: 'Excel (.xlsx)' },
                      { value: 'CSV', label: 'CSV Normalizado' },
                    ]}
                  />
                </div>
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Descripción de Frecuencia</label>
                <VortexInput
                  required
                  value={scheduleForm.cronDescription}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, cronDescription: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textPrimary)] mb-1">Correos Destinatarios (separados por coma)</label>
                <VortexTextarea
                  required
                  rows={2}
                  value={scheduleForm.recipientEmails}
                  onChange={(val) => setScheduleForm({ ...scheduleForm, recipientEmails: val })}
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setShowScheduleModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Crear Programación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
