import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import { YardManagementState } from './useYardManagementState';
import { YardManagementOperations } from './useYardManagementOperations';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
 useVortexI18n, } from '../../components/vortex';

interface YardManagementMoveVoucherModalsProps {
  state: YardManagementState;
  operations: YardManagementOperations;
}

export const YardManagementMoveVoucherModals: React.FC<YardManagementMoveVoucherModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    isExitModalOpen,
    setIsExitModalOpen,
    selectedStayForExit,
    exitForm,
    setExitForm,
    isSubmitting,
    isMoveModalOpen,
    setIsMoveModalOpen,
    moveForm,
    setMoveForm,
    isVoucherModalOpen,
    setIsVoucherModalOpen,
    voucherForm,
    setVoucherForm,
    isReconcileModalOpen,
    setIsReconcileModalOpen,
    selectedVoucherForRecon,
    reconForm,
    setReconForm,
  } = state;

  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && voucherForm.authorizedByUserName !== sessionAuthorizer) {
      setVoucherForm((prev) => ({ ...prev, authorizedByUserName: sessionAuthorizer }));
    }
  }, [sessionAuthorizer, voucherForm.authorizedByUserName]);

  const {
    handleRegisterExit,
    handleCreateMove,
    handleCreateVoucher,
    handleReconcileInvoice,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={isExitModalOpen}
        onClose={() => setIsExitModalOpen(false)}
        title={`Autorizar Salida - ${selectedStayForExit?.economicNumber || ''}`}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Sello Fiscal / Seguridad de Salida"
            value={exitForm.securitySealNumberOut}
            onChange={(val) => setExitForm((prev) => ({ ...prev, securitySealNumberOut: val }))}
            ruleType="REQUIRED"
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Diesel Salida %"
              value={String(exitForm.fuelLevelPercentageOut)}
              onChange={(val) => setExitForm((prev) => ({ ...prev, fuelLevelPercentageOut: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Odómetro Salida"
              value={String(exitForm.odometerReadingOut)}
              onChange={(val) => setExitForm((prev) => ({ ...prev, odometerReadingOut: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
          </div>

          <VortexValidatedInput
            label={t('Observaciones')}
            value={exitForm.remarks || ''}
            onChange={(val) => setExitForm((prev) => ({ ...prev, remarks: val }))}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsExitModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="danger" onClick={handleRegisterExit} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Procesando...' : 'Confirmar Salida de Patio'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isMoveModalOpen}
        onClose={() => setIsMoveModalOpen(false)}
        title={t('Crear Orden de Movimiento y Reubicación')}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Cajón / Andén Destino"
            value={moveForm.targetSlotNumber}
            onChange={(val) => setMoveForm((prev) => ({ ...prev, targetSlotNumber: val }))}
            ruleType="REQUIRED"
          />

          <VortexValidatedInput
            label="Maniobrista Asignado"
            value={moveForm.yardDriverEmployeeName}
            onChange={(val) => setMoveForm((prev) => ({ ...prev, yardDriverEmployeeName: val }))}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsMoveModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleCreateMove} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Generando...' : 'Emitir Orden de Movimiento'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isVoucherModalOpen}
        onClose={() => setIsVoucherModalOpen(false)}
        title={t('Emitir Vale de Maniobra de Carga/Descarga')}
      >
        <div className="space-y-4">
          <VortexValidatedInput
            label="Proveedor de Maniobras"
            value={voucherForm.maneuverProviderName}
            onChange={(val) => setVoucherForm((prev) => ({ ...prev, maneuverProviderName: val }))}
            ruleType="REQUIRED"
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Importe Convenido (Subtotal)"
              value={String(voucherForm.agreedAmount)}
              onChange={(val) => setVoucherForm((prev) => ({ ...prev, agreedAmount: Number(val) || 0 }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Cuadrilla (Personas)"
              value={String(voucherForm.laborPersonnelCount)}
              onChange={(val) => setVoucherForm((prev) => ({ ...prev, laborPersonnelCount: Number(val) || 1 }))}
              ruleType="DECIMAL"
            />
          </div>

          <VortexValidatedInput
            label={t('Autorizado Por')}
            readOnly
            disabled
            value={sessionAuthorizer}
            onChange={() => {}}
            ruleType="REQUIRED"
          />

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsVoucherModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleCreateVoucher} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Emitiendo...' : 'Firmar y Emitir Vale'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isReconcileModalOpen}
        onClose={() => setIsReconcileModalOpen(false)}
        title={`Conciliación SAT - Vale ${selectedVoucherForRecon?.voucherFolio || ''}`}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="RFC del Proveedor"
              value={reconForm.vendorTaxIdRfc}
              onChange={(val) => setReconForm((prev) => ({ ...prev, vendorTaxIdRfc: val.toUpperCase() }))}
              ruleType="REQUIRED"
            />
            <VortexValidatedInput
              label="Serie / Folio Factura"
              value={reconForm.invoiceSeriesFolio}
              onChange={(val) => setReconForm((prev) => ({ ...prev, invoiceSeriesFolio: val }))}
              ruleType="REQUIRED"
            />
          </div>

          <VortexValidatedInput
            label="UUID Fiscal SAT (36 caracteres)"
            value={reconForm.invoiceUuid}
            onChange={(val) => setReconForm((prev) => ({ ...prev, invoiceUuid: val }))}
            ruleType="REQUIRED"
          />

          <VortexValidatedInput
            label="Importe Facturado"
            value={String(reconForm.invoicedAmount)}
            onChange={(val) => setReconForm((prev) => ({ ...prev, invoicedAmount: Number(val) || 0 }))}
            ruleType="DECIMAL"
          />

          <div className="flex justify-end space-x-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" onClick={() => setIsReconcileModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="cryo" onClick={handleReconcileInvoice} loading={isSubmitting} disabled={isSubmitting}>
              {isSubmitting ? 'Conciliando...' : 'Validar y Conciliar SAT'}
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
