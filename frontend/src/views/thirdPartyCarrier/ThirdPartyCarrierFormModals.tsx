import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';
import { ThirdPartyCarrierOperations } from './useThirdPartyCarrierOperations';

export interface FormModalsProps {
  state: ThirdPartyCarrierState;
  operations: ThirdPartyCarrierOperations;
}

export const ThirdPartyCarrierFormModals: React.FC<FormModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    loading,
    showCarrierModal,
    setShowCarrierModal,
    newCarrier,
    setNewCarrier,
    showBankModal,
    setShowBankModal,
    selectedCarrierForBank,
    bankAccounts,
    newBank,
    setNewBank,
  } = state;

  const {
    handleCreateCarrier,
    handleAddBankAccount,
  } = operations;

  return (
    <>
      {showCarrierModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCarrierModal(false)}
          title={t('Alta de Transportista Permisionario / Tercero')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateCarrier} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Código Único *
                </label>
                <VortexInput
                  value={newCarrier.code}
                  onChange={(val) => setNewCarrier({ ...newCarrier, code: val })}
                  placeholder="PERM-003"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  RFC Fiscal (12 o 13) *
                </label>
                <VortexInput
                  value={newCarrier.taxIdRfc}
                  onChange={(val) => setNewCarrier({ ...newCarrier, taxIdRfc: val.toUpperCase() })}
                  placeholder="ABC901201XY1"
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                Razón Social Fiscal *
              </label>
              <VortexInput
                value={newCarrier.businessName}
                onChange={(val) => setNewCarrier({ ...newCarrier, businessName: val })}
                placeholder="TRANSPORTES LOGISTICOS DEL NOROESTE SA DE CV"
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Tipo Transportista
                </label>
                <VortexSelect
                  value={newCarrier.carrierType}
                  onChange={(val) => setNewCarrier({ ...newCarrier, carrierType: String(val) })}
                  options={[
                    { value: 'HombreCamion', label: 'Hombre-Camión' },
                    { value: 'Flotillero', label: 'Flotillero' },
                    { value: 'LineaTransportista', label: 'Línea Transportista' },
                    { value: 'SocioLogistico', label: 'Socio Logístico' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Permiso SCT *
                </label>
                <VortexInput
                  value={newCarrier.sctPermitNumber}
                  onChange={(val) => setNewCarrier({ ...newCarrier, sctPermitNumber: val })}
                  placeholder="SCT-NL-99120"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  % Comisión
                </label>
                <VortexInput
                  type="number"
                  value={newCarrier.commissionPercentage.toString()}
                  onChange={(val) => setNewCarrier({ ...newCarrier, commissionPercentage: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Ciudad *
                </label>
                <VortexInput
                  value={newCarrier.city}
                  onChange={(val) => setNewCarrier({ ...newCarrier, city: val })}
                  placeholder="Monterrey"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Estado *
                </label>
                <VortexInput
                  value={newCarrier.state}
                  onChange={(val) => setNewCarrier({ ...newCarrier, state: val })}
                  placeholder="Nuevo León"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
                  Código Postal *
                </label>
                <VortexInput
                  value={newCarrier.postalCode}
                  onChange={(val) => setNewCarrier({ ...newCarrier, postalCode: val })}
                  placeholder="64000"
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                label="Requiere / Cumple Certificación Seguridad & FAST Lane"
                checked={newCarrier.requiresCtpatCertification}
                onChange={(checked) => setNewCarrier({ ...newCarrier, requiresCtpatCertification: checked })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="ghost"
                size="sm"
                onClick={() => setShowCarrierModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                type="submit"
                loading={loading}
              >
                Guardar Transportista
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBankModal && selectedCarrierForBank && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBankModal(false)}
          title={t('Cuentas Bancarias para Dispersión SPEI')}
          subtitle={selectedCarrierForBank.businessName}
          maxWidthClass="max-w-xl"
        >
          <div className="mb-4">
            <h4 className="text-xs font-semibold text-[var(--vtx-textMuted)] mb-2 uppercase">
              Cuentas Registradas
            </h4>
            <div className="space-y-2">
              {bankAccounts.length === 0 ? (
                <div className="text-xs text-[var(--vtx-textMuted)] italic">
                  No hay cuentas bancarias registradas.
                </div>
              ) : (
                bankAccounts.map((b) => (
                  <div
                    key={b.id}
                    className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded flex justify-between items-center text-xs"
                  >
                    <div>
                      <div className="font-semibold text-[var(--vtx-textPrimary)]">
                        {b.bankName} - {b.accountHolder}
                      </div>
                      <div className="font-mono text-[var(--vtx-textMuted)]">
                        CLABE: {b.clabeInterbancaria}
                      </div>
                    </div>
                    {b.isPrimary && (
                      <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded text-[10px] font-bold">
                        PRINCIPAL
                      </span>
                    )}
                  </div>
                ))
              )}
            </div>
          </div>

          <form
            onSubmit={handleAddBankAccount}
            className="space-y-3 pt-3 border-t border-[var(--vtx-borderDefault)]"
          >
            <h4 className="text-xs font-semibold text-[var(--vtx-textPrimary)] uppercase">
              Agregar Nueva Cuenta CLABE
            </h4>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-[11px] text-[var(--vtx-textSecondary)] mb-1">
                  Banco *
                </label>
                <VortexInput
                  value={newBank.bankName}
                  onChange={(val) => setNewBank({ ...newBank, bankName: val })}
                />
              </div>
              <div>
                <label className="block text-[11px] text-[var(--vtx-textSecondary)] mb-1">
                  CLABE Interbancaria (18 dígitos) *
                </label>
                <VortexInput
                  value={newBank.clabeInterbancaria}
                  onChange={(val) => setNewBank({ ...newBank, clabeInterbancaria: val })}
                  placeholder="012580001234567890"
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                variant="primary"
                size="xs"
                type="submit"
                loading={loading}
              >
                Agregar Cuenta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
