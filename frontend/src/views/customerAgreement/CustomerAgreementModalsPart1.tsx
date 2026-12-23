import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CustomerCommercialAgreementDto } from '../../types/modular-engine';
import { CustomerAgreementOperationsState } from './useCustomerAgreementOperations';

interface CustomerAgreementModalsPart1Props {
  operations: CustomerAgreementOperationsState;
  agreements: CustomerCommercialAgreementDto[];
}

export const CustomerAgreementModalsPart1: React.FC<CustomerAgreementModalsPart1Props> = ({
  operations,
  agreements,
}) => {
  const { t } = useVortexI18n();
  const {
    showCreateAgreementModal,
    setShowCreateAgreementModal,
    newAgreement,
    setNewAgreement,
    handleCreateAgreement,
    showAuthorizeAgreementModal,
    setShowAuthorizeAgreementModal,
    selectedAgreementForAuth,
    authAgreementNotes,
    setAuthAgreementNotes,
    handleAuthorizeAgreement,
    showCreateTariffModal,
    setShowCreateTariffModal,
    newTariff,
    setNewTariff,
    handleCreateTariff,
  } = operations;

  return (
    <>
      {showCreateAgreementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateAgreementModal(false)}
          title="Nuevo Convenio Comercial con Cliente"
        >
          <form onSubmit={handleCreateAgreement} className="space-y-3 text-xs">
            <VortexInput
              label="Nombre / Razón Social del Cliente"
              required
              value={newAgreement.customerName}
              onChange={(val) => setNewAgreement({ ...newAgreement, customerName: val })}
              placeholder={t('Ej: Logística Fronteriza Internacional SA de CV')}
            />
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('RFC Cliente')}
                required
                maxLength={13}
                className="font-mono uppercase"
                value={newAgreement.customerRfc}
                onChange={(val) => setNewAgreement({ ...newAgreement, customerRfc: val.toUpperCase() })}
                placeholder="LFI990101XYZ"
              />
              <VortexSelect
                label="Divisa"
                value={newAgreement.currency}
                onChange={(val) => setNewAgreement({ ...newAgreement, currency: val })}
                options={[
                  { value: 'MXN', label: 'MXN (Pesos Mexicanos)' },
                  { value: 'USD', label: 'USD (Dólares USA)' },
                ]}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Fecha Inicio Vigencia"
                type="date"
                required
                value={newAgreement.effectiveStartDate}
                onChange={(val) => setNewAgreement({ ...newAgreement, effectiveStartDate: val })}
              />
              <VortexInput
                label="Fecha Expiración"
                type="date"
                required
                value={newAgreement.expirationDate}
                onChange={(val) => setNewAgreement({ ...newAgreement, expirationDate: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Días de Crédito')}
                type="number"
                min={1}
                max={180}
                value={String(newAgreement.billingCycleDays)}
                onChange={(val) => setNewAgreement({ ...newAgreement, billingCycleDays: Number(val) || 0 })}
              />
              <VortexInput
                label="Límite de Crédito ($)"
                type="number"
                min={0}
                className="font-mono"
                value={String(newAgreement.creditLimitMxn)}
                onChange={(val) => setNewAgreement({ ...newAgreement, creditLimitMxn: Number(val) || 0 })}
              />
            </div>
            <div className="flex gap-4 pt-1">
              <VortexCheckbox
                label="Carga Hazmat (Peligrosa)"
                checked={newAgreement.hasHazmatCargo}
                onChange={(checked) => setNewAgreement({ ...newAgreement, hasHazmatCargo: checked })}
              />
              <VortexCheckbox
                label="Refrigerado"
                checked={newAgreement.requiresRefrigeration}
                onChange={(checked) => setNewAgreement({ ...newAgreement, requiresRefrigeration: checked })}
              />
            </div>
            <VortexTextarea
              label={t('Notas / Observaciones')}
              rows={2}
              value={newAgreement.notes}
              onChange={(val) => setNewAgreement({ ...newAgreement, notes: val })}
              placeholder={t('Detalles sobre rutas y requerimientos de cliente')}
            />

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateAgreementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Guardar Convenio')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthorizeAgreementModal && selectedAgreementForAuth && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthorizeAgreementModal(false)}
          title="Visto Bueno y Autorización de Convenio"
        >
          <div className="space-y-3">
            <p className="text-xs text-[var(--vtx-textSecondary)]">
              Está a punto de autorizar el convenio <strong className="text-[var(--vtx-textPrimary)]">{selectedAgreementForAuth.agreementFolio}</strong> para el cliente <strong className="text-[var(--vtx-textPrimary)]">{selectedAgreementForAuth.customerName}</strong>.
            </p>

            <VortexTextarea
              label={t('Notas de Autorización')}
              rows={3}
              value={authAgreementNotes}
              onChange={(val) => setAuthAgreementNotes(val)}
            />

            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAuthorizeAgreementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="cryo"
                onClick={handleAuthorizeAgreement}
              >
                
                {t('Confirmar Autorización')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showCreateTariffModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTariffModal(false)}
          title={t('Alta de Tarifa por Tramo / Ruta')}
        >
          <form onSubmit={handleCreateTariff} className="space-y-3 text-xs">
            <VortexSelect
              label="Convenio Comercial Asociado"
              required
              value={String(newTariff.agreementId)}
              onChange={(val) => setNewTariff({ ...newTariff, agreementId: Number(val) })}
              options={[
                { value: '0', label: 'Seleccione un Convenio...' },
                ...agreements.map((a) => ({
                  value: String(a.id),
                  label: `${a.agreementFolio} - ${a.customerName} (${a.status})`,
                })),
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código de Ruta"
                required
                className="font-mono uppercase"
                value={newTariff.routeCode}
                onChange={(val) => setNewTariff({ ...newTariff, routeCode: val.toUpperCase() })}
                placeholder="MEX-MTY-01"
              />
              <VortexInput
                label="Distancia (Km)"
                type="number"
                min={1}
                value={String(newTariff.distanceKm)}
                onChange={(val) => setNewTariff({ ...newTariff, distanceKm: Number(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Origen')}
                required
                value={newTariff.originName}
                onChange={(val) => setNewTariff({ ...newTariff, originName: val })}
                placeholder={t('Ciudad de México')}
              />
              <VortexInput
                label={t('Destino')}
                required
                value={newTariff.destinationName}
                onChange={(val) => setNewTariff({ ...newTariff, destinationName: val })}
                placeholder="Monterrey, NL"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Tarifa Base ($)"
                type="number"
                min={1}
                className="font-mono"
                value={String(newTariff.baseFreightRate)}
                onChange={(val) => setNewTariff({ ...newTariff, baseFreightRate: Number(val) || 0 })}
              />
              <VortexInput
                label="Costo Operativo Directo ($)"
                type="number"
                min={0}
                className="font-mono"
                value={String(newTariff.directOperatingCostMxn)}
                onChange={(val) => setNewTariff({ ...newTariff, directOperatingCostMxn: Number(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="% Sobrecargo FSC (Diésel)"
                type="number"
                step="0.1"
                value={String(newTariff.fuelSurchargePercentage)}
                onChange={(val) => setNewTariff({ ...newTariff, fuelSurchargePercentage: Number(val) || 0 })}
              />
              <VortexSelect
                label={t('Tipo de Equipo')}
                value={newTariff.equipmentCategory}
                onChange={(val) => setNewTariff({ ...newTariff, equipmentCategory: val })}
                options={[
                  { value: 'SECO_53', label: "Caja Seca 53'" },
                  { value: 'REFRIGERADO_53', label: "Refrigerado 53'" },
                  { value: 'PLATAFORMA', label: 'Plataforma' },
                  { value: 'FULL_DOBLE_REMOLQUE', label: 'Full Doble Remolque' },
                  { value: 'TORTON', label: 'Torton / Rabón' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateTariffModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Tarifa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
