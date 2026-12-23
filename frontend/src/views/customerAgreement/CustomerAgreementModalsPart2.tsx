import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { PartnerCarrierAgreementDto } from '../../types/modular-engine';
import { CustomerAgreementOperationsState } from './useCustomerAgreementOperations';

interface CustomerAgreementModalsPart2Props {
  operations: CustomerAgreementOperationsState;
  partners: PartnerCarrierAgreementDto[];
}

export const CustomerAgreementModalsPart2: React.FC<CustomerAgreementModalsPart2Props> = ({
  operations,
  partners,
}) => {
  const { t } = useVortexI18n();
  const {
    showCreatePartnerModal,
    setShowCreatePartnerModal,
    newPartner,
    setNewPartner,
    handleCreatePartner,
    showCreateSettlementModal,
    setShowCreateSettlementModal,
    newSettlement,
    setNewSettlement,
    handleCreateSettlement,
    showAuthorizeSettlementModal,
    setShowAuthorizeSettlementModal,
    selectedSettlementForAuth,
    authSettlementUuid,
    setAuthSettlementUuid,
    handleAuthorizeSettlement,
    showAuditModal,
    setShowAuditModal,
    auditLogs,
  } = operations;

  return (
    <>
      {showCreatePartnerModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePartnerModal(false)}
          title="Nuevo Convenio con Aliado B1"
        >
          <form onSubmit={handleCreatePartner} className="space-y-3 text-xs">
            <VortexInput
              label="Nombre / Razón Social del Aliado"
              required
              value={newPartner.partnerName}
              onChange={(val) => setNewPartner({ ...newPartner, partnerName: val })}
              placeholder="Transportes y Enlaces del Centro SA de CV"
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('RFC')}
                required
                maxLength={13}
                className="font-mono uppercase"
                value={newPartner.partnerRfc}
                onChange={(val) => setNewPartner({ ...newPartner, partnerRfc: val.toUpperCase() })}
                placeholder="TEC040510ABC"
              />
              <VortexSelect
                label="Tipo de Convenio"
                value={newPartner.agreementType}
                onChange={(val) => setNewPartner({ ...newPartner, agreementType: val })}
                options={[
                  { value: 'PERMISIONARIO_B1', label: 'Permisionario B1' },
                  { value: 'SUBARRENDADO', label: 'Subarrendado' },
                  { value: 'TRANSFER_FRONTERIZO', label: 'Transfer Fronterizo' },
                ]}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="% Comisión"
                type="number"
                step="0.5"
                value={String(newPartner.commissionPercentage)}
                onChange={(val) => setNewPartner({ ...newPartner, commissionPercentage: Number(val) || 0 })}
              />
              <VortexInput
                label="% Anticipo Máximo"
                type="number"
                value={String(newPartner.maxAdvancePercentage)}
                onChange={(val) => setNewPartner({ ...newPartner, maxAdvancePercentage: Number(val) || 0 })}
              />
            </div>
            <div className="flex gap-4 pt-1">
              <VortexCheckbox
                label="Certificado de Seguridad"
                checked={newPartner.requiresCtpatCertification}
                onChange={(checked) => setNewPartner({ ...newPartner, requiresCtpatCertification: checked })}
              />
              <VortexCheckbox
                label="GPS Activo"
                checked={newPartner.requiresGpsTracking}
                onChange={(checked) => setNewPartner({ ...newPartner, requiresGpsTracking: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreatePartnerModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Aliado
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateSettlementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateSettlementModal(false)}
          title={t('Generar Liquidación de Flete B1')}
        >
          <form onSubmit={handleCreateSettlement} className="space-y-3 text-xs">
            <VortexSelect
              label="Aliado Transportista"
              required
              value={String(newSettlement.partnerAgreementId)}
              onChange={(val) => {
                const sel = partners.find((p) => p.id === Number(val));
                if (sel) {
                  setNewSettlement({
                    ...newSettlement,
                    partnerAgreementId: sel.id,
                    partnerId: sel.partnerId,
                    partnerName: sel.partnerName,
                  });
                }
              }}
              options={[
                { value: '0', label: 'Seleccione un Aliado...' },
                ...partners.map((p) => ({
                  value: String(p.id),
                  label: `${p.partnerCarrierFolio} - ${p.partnerName}`,
                })),
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Carta Porte"
                required
                className="font-mono uppercase"
                value={newSettlement.waybillFolio}
                onChange={(val) => setNewSettlement({ ...newSettlement, waybillFolio: val.toUpperCase() })}
                placeholder="CP-2026-0044"
              />
              <VortexInput
                label="Subtotal de Flete ($)"
                type="number"
                min={1}
                className="font-mono"
                value={String(newSettlement.subtotalMxn)}
                onChange={(val) => setNewSettlement({ ...newSettlement, subtotalMxn: Number(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Anticipo Diésel ($)"
                type="number"
                min={0}
                className="font-mono"
                value={String(newSettlement.dieselAdvanceMxn)}
                onChange={(val) => setNewSettlement({ ...newSettlement, dieselAdvanceMxn: Number(val) || 0 })}
              />
              <VortexInput
                label="Anticipo Casetas ($)"
                type="number"
                min={0}
                className="font-mono"
                value={String(newSettlement.tollAdvanceMxn)}
                onChange={(val) => setNewSettlement({ ...newSettlement, tollAdvanceMxn: Number(val) || 0 })}
              />
            </div>

            <div className="flex gap-4 pt-1">
              <VortexCheckbox
                label="GPS Activo en Viaje"
                checked={newSettlement.hasActiveGps}
                onChange={(checked) => setNewSettlement({ ...newSettlement, hasActiveGps: checked })}
              />
              <VortexCheckbox
                label="Certificación Seguridad"
                checked={newSettlement.isCtpatCertified}
                onChange={(checked) => setNewSettlement({ ...newSettlement, isCtpatCertified: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateSettlementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Calcular y Liquidar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeSettlementModal && selectedSettlementForAuth && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeSettlementModal(false)}
          title={t('Autorización y Conciliación CXP')}
        >
          <div className="space-y-3">
            <p className="text-xs text-[var(--vtx-textSecondary)]">
              Vincular la factura del aliado para autorizar el pago de <strong className="text-[var(--vtx-textPrimary)]">${selectedSettlementForAuth.netPayableMxn.toLocaleString('es-MX')} MXN</strong> correspondientes al folio <strong className="text-[var(--vtx-textPrimary)]">{selectedSettlementForAuth.settlementFolio}</strong>.
            </p>

            <VortexInput
              label="UUID / Folio Fiscal Factura CXP"
              required
              className="font-mono uppercase"
              value={authSettlementUuid}
              onChange={(val) => setAuthSettlementUuid(val)}
              placeholder="4F82C9E1-839A-4022-8321-123456789ABC"
            />

            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAuthorizeSettlementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={handleAuthorizeSettlement}
              >
                Autorizar Pago
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showAuditModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuditModal(false)}
          title={t('Historial de Autorizaciones y Auditoría')}
        >
          <div className="space-y-3 max-h-96 overflow-y-auto">
            {auditLogs.map((log) => (
              <div key={log.id} className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)] text-xs">
                <div className="flex justify-between items-center mb-1">
                  <span className="font-bold text-[var(--vtx-semanticCryoText)]">{log.actionType}</span>
                  <span className="text-[var(--vtx-textMuted)] font-mono">{log.timestampUtc?.replace('T', ' ').slice(0, 19)}</span>
                </div>
                <div className="text-[var(--vtx-textSecondary)]">{log.comments}</div>
                <div className="text-[11px] text-[var(--vtx-textMuted)] mt-1">
                  Usuario: <strong className="text-[var(--vtx-textPrimary)]">{log.performedBy}</strong> | Estatus: {log.previousStatus} → <strong className="text-[var(--vtx-semanticOkText)]">{log.newStatus}</strong>
                </div>
                {log.digitalSealSha256 && (
                  <div className="mt-2 p-1.5 bg-[var(--vtx-bgCanvas)] rounded font-mono text-[10px] text-[var(--vtx-semanticWarnText)] break-all border border-[var(--vtx-semanticWarnBorder)]">
                    Folio de Aprobación: {log.digitalSealSha256}
                  </div>
                )}
              </div>
            ))}
            {auditLogs.length === 0 && (
              <div className="text-center py-6 text-[var(--vtx-textMuted)] italic">No hay registros de auditoría aún.</div>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
