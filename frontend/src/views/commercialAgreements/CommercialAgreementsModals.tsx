import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { VortexThemeTokens } from '../../components/vortex/vortex-tokens';
import {
  CommercialAgreementDto,
  CreateCommercialAgreementPayload,
  CreateRouteRateItemPayload,
} from '../../types/modular-engine';

interface CommercialAgreementsModalsProps {
  tokens: VortexThemeTokens;
  loading: boolean;
  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (val: boolean) => void;
  newAgreement: CreateCommercialAgreementPayload;
  setNewAgreement: React.Dispatch<React.SetStateAction<CreateCommercialAgreementPayload>>;
  handleCreateAgreement: (e?: React.FormEvent) => Promise<void>;
  isRouteModalOpen: boolean;
  setIsRouteModalOpen: (val: boolean) => void;
  newRoute: CreateRouteRateItemPayload;
  setNewRoute: React.Dispatch<React.SetStateAction<CreateRouteRateItemPayload>>;
  agreements: CommercialAgreementDto[];
  handleCreateRoute: (e?: React.FormEvent) => Promise<void>;
}

export const CommercialAgreementsModals: React.FC<CommercialAgreementsModalsProps> = ({
  tokens,
  loading,
  isAgreementModalOpen,
  setIsAgreementModalOpen,
  newAgreement,
  setNewAgreement,
  handleCreateAgreement,
  isRouteModalOpen,
  setIsRouteModalOpen,
  newRoute,
  setNewRoute,
  agreements,
  handleCreateRoute,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isAgreementModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsAgreementModalOpen(false)}
          title="Nuevo Convenio Comercial Marco"
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Cliente / Razón Social')}
                </label>
                <VortexInput
                  size="sm"
                  value={newAgreement.customerName}
                  onChange={(val) => setNewAgreement({ ...newAgreement, customerName: val })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('RFC')}
                </label>
                <VortexInput
                  size="sm"
                  value={newAgreement.customerRfc}
                  onChange={(val) => setNewAgreement({ ...newAgreement, customerRfc: val })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Tipo de Convenio
                </label>
                <VortexSelect
                  size="sm"
                  value={newAgreement.agreementType}
                  onChange={(val) => setNewAgreement({ ...newAgreement, agreementType: val })}
                  options={[
                    { value: 'DEDICADO', label: 'Dedicado' },
                    { value: 'CONTRATO_MARCO', label: 'Contrato Marco Anual' },
                    { value: 'SPOT', label: 'Spot por Evento' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Moneda')}
                </label>
                <VortexSelect
                  size="sm"
                  value={newAgreement.currency}
                  onChange={(val) => setNewAgreement({ ...newAgreement, currency: val })}
                  options={[
                    { value: 'MXN', label: 'Pesos Mexicanos (MXN)' },
                    { value: 'USD', label: 'Dólares Americanos (USD)' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Días de Crédito')}
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newAgreement.creditDays)}
                  onChange={(val) => setNewAgreement({ ...newAgreement, creditDays: parseInt(val, 10) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Límite de Crédito ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newAgreement.creditLimit)}
                  onChange={(val) => setNewAgreement({ ...newAgreement, creditLimit: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Diésel Base de Contrato ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newAgreement.baseDieselPrice)}
                  onChange={(val) => setNewAgreement({ ...newAgreement, baseDieselPrice: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Tarifa Estadía Excedente ($/hr)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newAgreement.layoverHourlyRate)}
                  onChange={(val) => setNewAgreement({ ...newAgreement, layoverHourlyRate: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div>
              <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                
                {t('Notas / Observaciones')}
              </label>
              <VortexTextarea
                rows={2}
                value={newAgreement.notes}
                onChange={(val) => setNewAgreement({ ...newAgreement, notes: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setIsAgreementModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                onClick={() => handleCreateAgreement()}
              >
                
                {t('Guardar Convenio')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {isRouteModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsRouteModalOpen(false)}
          title="Nueva Tarifa por Ruta"
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4 text-xs">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Convenio Comercial Asociado
                </label>
                <VortexSelect
                  size="sm"
                  value={newRoute.commercialAgreementId}
                  onChange={(val) => setNewRoute({ ...newRoute, commercialAgreementId: parseInt(val, 10) || 0 })}
                  options={agreements.map((a) => ({
                    value: a.id,
                    label: `${a.agreementFolio} - ${a.customerName}`,
                  }))}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Clave de Ruta
                </label>
                <VortexInput
                  size="sm"
                  value={newRoute.routeCode}
                  onChange={(val) => setNewRoute({ ...newRoute, routeCode: val })}
                  placeholder="ej. RT-MEX-GDL-01"
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Ciudad de Origen
                </label>
                <VortexInput
                  size="sm"
                  value={newRoute.originCity}
                  onChange={(val) => setNewRoute({ ...newRoute, originCity: val })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Ciudad de Destino
                </label>
                <VortexInput
                  size="sm"
                  value={newRoute.destinationCity}
                  onChange={(val) => setNewRoute({ ...newRoute, destinationCity: val })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Distancia (kms)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newRoute.distanceKm)}
                  onChange={(val) => setNewRoute({ ...newRoute, distanceKm: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  
                  {t('Configuración Vehicular')}
                </label>
                <VortexSelect
                  size="sm"
                  value={newRoute.vehicleConfiguration}
                  onChange={(val) => setNewRoute({ ...newRoute, vehicleConfiguration: val })}
                  options={[
                    { value: 'FULL_DOBLE_ARTICULADO', label: 'FULL Doble Articulado' },
                    { value: 'SENCILLO_53', label: "Sencillo Caja Seca 53'" },
                    { value: 'PLATAFORMA', label: 'Plataforma' },
                    { value: 'REFRIGERADO', label: 'Refrigerado' },
                  ]}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Tarifa Flete Base ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newRoute.baseFreightRate)}
                  onChange={(val) => setNewRoute({ ...newRoute, baseFreightRate: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Casetas IAVE Estimadas ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newRoute.tollsAmount)}
                  onChange={(val) => setNewRoute({ ...newRoute, tollsAmount: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Costo Operativo Estimado ($)
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newRoute.estimatedCostAmount)}
                  onChange={(val) => setNewRoute({ ...newRoute, estimatedCostAmount: parseFloat(val) || 0 })}
                />
              </div>

              <div>
                <label className="block font-medium mb-1" style={{ color: tokens.textPrimary }}>
                  Margen Utilidad Meta %
                </label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newRoute.targetProfitMarginPercentage)}
                  onChange={(val) => setNewRoute({ ...newRoute, targetProfitMarginPercentage: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setIsRouteModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                loading={loading} disabled={loading}
                onClick={() => handleCreateRoute()}
              >
                Guardar Tarifa
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
