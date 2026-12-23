import React from 'react';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CustomerCreditState, CustomerCreditOperations } from './customerCreditTypes';

interface CustomerCreditCustomerModalsProps {
  state: CustomerCreditState;
  operations: CustomerCreditOperations;
}

export const CustomerCreditCustomerModals: React.FC<CustomerCreditCustomerModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { loading } = state;
  const {
    showCreateModal,
    setShowCreateModal,
    newCustomer,
    setNewCustomer,
    handleCreateCustomer,
    showBlockModal,
    setShowBlockModal,
    selectedCustomerForBlock,
    blockReason,
    setBlockReason,
    handleToggleBlock,
  } = operations;

  return (
    <>
      {/* Modal: New Customer */}
      {showCreateModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateModal(false)}
          title="Registrar Cliente Comercial y Línea de Crédito"
          subtitle={t('Alta de cliente comercial y definición de condiciones crediticias')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={handleCreateCustomer}
                loading={loading} disabled={loading}
              >
                Guardar Cliente
              </VortexButton>
            </div>
          }
        >
          <form onSubmit={handleCreateCustomer} className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Código Único *
                </label>
                <VortexInput
                  required
                  placeholder={t('Ej. CUST-005')}
                  value={newCustomer.customerCode}
                  onChange={(val) => setNewCustomer({ ...newCustomer, customerCode: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Tipo de Cliente *
                </label>
                <VortexSelect
                  value={newCustomer.customerType}
                  onChange={(val) => setNewCustomer({ ...newCustomer, customerType: val as any })}
                  options={[
                    { value: 'NACIONAL', label: 'NACIONAL / DOMÉSTICO' },
                    { value: 'EXTRANJERO', label: 'INTERNACIONAL / EXTRANJERO' },
                    { value: 'INTERCOMPAÑIA', label: 'INTERCOMPAÑÍA' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                Razón Social Oficial *
              </label>
              <VortexInput
                required
                placeholder={t('Ej. Acero y Estructuras de México S.A. de C.V.')}
                value={newCustomer.legalName}
                onChange={(val) => setNewCustomer({ ...newCustomer, legalName: val })}
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Nombre Comercial')}
                </label>
                <VortexInput
                  placeholder={t('Ej. Aceromex')}
                  value={newCustomer.tradeName}
                  onChange={(val) => setNewCustomer({ ...newCustomer, tradeName: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  RFC Fiscal *
                </label>
                <VortexInput
                  required
                  placeholder={t('Ej. AEM120304XYZ')}
                  value={newCustomer.rfc}
                  onChange={(val) => setNewCustomer({ ...newCustomer, rfc: val.toUpperCase() })}
                  className="font-mono uppercase"
                />
              </div>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Límite de Crédito Autorizado (MXN) *
                </label>
                <VortexInput
                  type="number"
                  step="1000"
                  min="0"
                  value={newCustomer.creditLimit.toString()}
                  onChange={(val) => setNewCustomer({ ...newCustomer, creditLimit: parseFloat(val) || 0 })}
                  className="font-bold font-mono"
                  required
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Días de Crédito Acordados *
                </label>
                <VortexInput
                  type="number"
                  min="0"
                  value={newCustomer.creditDays.toString()}
                  onChange={(val) => setNewCustomer({ ...newCustomer, creditDays: parseInt(val) || 0 })}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Régimen Fiscal SAT
                </label>
                <VortexSelect
                  value={newCustomer.fiscalRegime}
                  onChange={(val) => setNewCustomer({ ...newCustomer, fiscalRegime: val })}
                  options={[
                    { value: '601', label: '601 General de Ley Personas Morales' },
                    { value: '612', label: '612 Personas Físicas con Actividades Empresariales' },
                    { value: '626', label: '626 RESICO' },
                  ]}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Código Postal Fiscal
                </label>
                <VortexInput
                  value={newCustomer.fiscalPostalCode}
                  onChange={(val) => setNewCustomer({ ...newCustomer, fiscalPostalCode: val })}
                  className="font-mono"
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Uso de CFDI
                </label>
                <VortexSelect
                  value={newCustomer.defaultCfdiUsage}
                  onChange={(val) => setNewCustomer({ ...newCustomer, defaultCfdiUsage: val })}
                  options={[
                    { value: 'G03', label: 'G03 Gastos en general' },
                    { value: 'CP01', label: 'CP01 Pagos' },
                    { value: 'S01', label: 'S01 Sin efectos fiscales' },
                  ]}
                />
              </div>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Correo de Cobranza / Contacto
                </label>
                <VortexInput
                  type="email"
                  value={newCustomer.contactEmail}
                  placeholder="cobranza@cliente.com"
                  onChange={(val) => setNewCustomer({ ...newCustomer, contactEmail: val })}
                />
              </div>
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Teléfono')}
                </label>
                <VortexInput
                  value={newCustomer.contactPhone}
                  placeholder="8183000000"
                  onChange={(val) => setNewCustomer({ ...newCustomer, contactPhone: val })}
                />
              </div>
            </div>
          </form>
        </VortexModal>
      )}

      {/* Modal: Bloquear / Desbloquear Crédito */}
      {showBlockModal && selectedCustomerForBlock && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBlockModal(false)}
          title={
            selectedCustomerForBlock.creditProfile?.isCreditBlocked
              ? 'Reactivar Crédito de Cliente'
              : 'Aplicar Restricción de Parada de Crédito (Stop)'
          }
          subtitle={selectedCustomerForBlock.legalName}
          maxWidthClass="max-w-sm"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowBlockModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant={selectedCustomerForBlock.creditProfile?.isCreditBlocked ? 'success' : 'danger'}
                size="sm"
                onClick={handleToggleBlock}
              >
                {selectedCustomerForBlock.creditProfile?.isCreditBlocked
                  ? 'Confirmar Reactivación'
                  : 'Aplicar Parada'}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4 text-xs">
            <p style={{ color: tokens.textPrimary }}>
              {selectedCustomerForBlock.creditProfile?.isCreditBlocked
                ? `¿Reactivar línea de crédito para "${selectedCustomerForBlock.legalName}"? El cliente quedará habilitado de inmediato para solicitar nuevos despachos de flete y emisión de cartas porte.`
                : `¿Aplicar Parada de Crédito inmediata a "${selectedCustomerForBlock.legalName}"? Se prohibirá la generación de nuevas órdenes de asignación y timbrado de comprobantes fiscales.`}
            </p>

            {!selectedCustomerForBlock.creditProfile?.isCreditBlocked && (
              <div>
                <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
                  Motivo de la Parada de Crédito *
                </label>
                <VortexTextarea
                  value={blockReason}
                  onChange={(val) => setBlockReason(val)}
                  placeholder={t('Ej. Cartera vencida mayor al periodo de gracia, límite de crédito excedido...')}
                  rows={3}
                  required
                />
              </div>
            )}
          </div>
        </VortexModal>
      )}
    </>
  );
};
