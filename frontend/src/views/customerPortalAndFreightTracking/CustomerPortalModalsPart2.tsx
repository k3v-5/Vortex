import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexFileInput,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CustomerPortalOperations } from './customerPortalTypes';

interface CustomerPortalModalsPart2Props {
  operations: CustomerPortalOperations;
}

export const CustomerPortalModalsPart2: React.FC<CustomerPortalModalsPart2Props> = ({ operations }) => {
  const { t } = useVortexI18n();
  const {
    isEvidenceModalOpen,
    setIsEvidenceModalOpen,
    isAccountModalOpen,
    setIsAccountModalOpen,
    isResolveAlertModalOpen,
    setIsResolveAlertModalOpen,
    selectedAlert,
    setSelectedAlert,
    evidenceForm,
    setEvidenceForm,
    evidenceFile,
    handleEvidenceFileChange,
    accountForm,
    setAccountForm,
    resolveForm,
    setResolveForm,
    handleRegisterEvidence,
    handleCreateAccount,
    handleResolveAlert,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={isEvidenceModalOpen}
        onClose={() => setIsEvidenceModalOpen(false)}
        title={t('Cargar Evidencia Digital de Entrega (POD)')}
      >
        <form onSubmit={handleRegisterEvidence} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="ID Embarque"
              type="number"
              value={evidenceForm.shipmentId ? String(evidenceForm.shipmentId) : ''}
              onChange={(val: string) => setEvidenceForm({ ...evidenceForm, shipmentId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
            <VortexValidatedInput
              label={t('ID Cliente')}
              type="number"
              value={evidenceForm.customerId ? String(evidenceForm.customerId) : ''}
              onChange={(val: string) => setEvidenceForm({ ...evidenceForm, customerId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
          </div>
          <VortexValidatedInput
            label="Tipo de Evidencia"
            value={evidenceForm.documentType}
            onChange={(val: string) => setEvidenceForm({ ...evidenceForm, documentType: val })}
            placeholder="POD_FIRMADO, SELLO_VIGILANCIA, FOTO_DESCARGA"
          />
          <VortexFileInput
            label="Archivo de Evidencia"
            file={evidenceFile}
            onFileChange={handleEvidenceFileChange}
            accept=".pdf,.jpg,.jpeg,.png"
            required
          />
          <VortexValidatedInput
            label="Nombre de Quien Recibió"
            value={evidenceForm.receivedByPersonName}
            onChange={(val: string) => setEvidenceForm({ ...evidenceForm, receivedByPersonName: val })}
            placeholder="Nombre del almacenista o guardia"
          />
          <VortexValidatedInput
            label="Comentarios del Receptor"
            value={evidenceForm.receiverComments}
            onChange={(val: string) => setEvidenceForm({ ...evidenceForm, receiverComments: val })}
            placeholder={t('Condiciones de la carga recibida')}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsEvidenceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Evidencia
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isAccountModalOpen}
        onClose={() => setIsAccountModalOpen(false)}
        title={t('Crear Nueva Cuenta de Usuario para Extranet')}
      >
        <form onSubmit={handleCreateAccount} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Nombre de Usuario"
              value={accountForm.username}
              onChange={(val: string) => setAccountForm({ ...accountForm, username: val })}
              placeholder="cliente.walmart"
            />
            <VortexValidatedInput
              label={t('Correo Electrónico')}
              value={accountForm.email}
              onChange={(val: string) => setAccountForm({ ...accountForm, email: val })}
              placeholder="contacto@cliente.com"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('ID Cliente')}
              type="number"
              value={accountForm.customerId ? String(accountForm.customerId) : ''}
              onChange={(val: string) => setAccountForm({ ...accountForm, customerId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Razón Social Cliente')}
              value={accountForm.customerName}
              onChange={(val: string) => setAccountForm({ ...accountForm, customerName: val })}
              placeholder={t('Empresa cliente')}
            />
            <VortexValidatedInput
              label="Nombre de Contacto"
              value={accountForm.contactName}
              onChange={(val: string) => setAccountForm({ ...accountForm, contactName: val })}
              placeholder="Persona de contacto"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Teléfono')}
              value={accountForm.phoneNumber}
              onChange={(val: string) => setAccountForm({ ...accountForm, phoneNumber: val })}
              placeholder={t('10 dígitos')}
            />
            <VortexValidatedInput
              label="Módulos Permitidos"
              value={accountForm.allowedModules}
              onChange={(val: string) => setAccountForm({ ...accountForm, allowedModules: val })}
              placeholder="TRACKING,POD,INVOICES"
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsAccountModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Crear Cuenta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isResolveAlertModalOpen}
        onClose={() => {
          setIsResolveAlertModalOpen(false);
          setSelectedAlert(null);
        }}
        title="Resolución de Alerta de Seguridad SUAT"
      >
        <form onSubmit={handleResolveAlert} className="space-y-4 text-xs">
          {selectedAlert && (
            <div className="p-3 rounded-lg bg-[var(--vtx-bgElevated)] space-y-1">
              <p className="font-semibold">{selectedAlert.alertType}</p>
              <p className="text-[var(--vtx-textMuted)]">{t('Unidad:')} {selectedAlert.vehicleUnitEconomic} | Embarque: {selectedAlert.shipmentFolio}</p>
              <p className="text-[var(--vtx-textMuted)]">{t('Ubicación:')} {selectedAlert.locationDescription}</p>
            </div>
          )}
          <VortexValidatedInput
            label="Notas de Resolución / Causa de la Parada o Desvío"
            value={resolveForm.resolutionNotes}
            onChange={(val: string) => setResolveForm({ ...resolveForm, resolutionNotes: val })}
            placeholder={t('Detalle la justificación operativa o acción preventiva realizada...')}
          />
          <VortexValidatedInput
            label="Atendido Por"
            value={resolveForm.resolvedBy}
            onChange={(val: string) => setResolveForm({ ...resolveForm, resolvedBy: val })}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton
              variant="secondary"
              onClick={() => {
                setIsResolveAlertModalOpen(false);
                setSelectedAlert(null);
              }}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Cerrar Alerta
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
