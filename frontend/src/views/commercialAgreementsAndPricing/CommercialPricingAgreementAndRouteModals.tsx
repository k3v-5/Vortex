import React from 'react';
import { VortexModal, VortexValidatedInput, VortexButton, useVortexI18n } from '../../components/vortex';
import { AgreementFormState, RouteFormState, ApprovalFormState } from './types';

interface CommercialPricingAgreementAndRouteModalsProps {
  isAgreementModalOpen: boolean;
  setIsAgreementModalOpen: (open: boolean) => void;
  agreementForm: AgreementFormState;
  setAgreementForm: React.Dispatch<React.SetStateAction<AgreementFormState>>;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;

  isRouteModalOpen: boolean;
  setIsRouteModalOpen: (open: boolean) => void;
  routeForm: RouteFormState;
  setRouteForm: React.Dispatch<React.SetStateAction<RouteFormState>>;
  handleAddRoute: (e: React.FormEvent) => Promise<void>;

  isApprovalModalOpen: boolean;
  setIsApprovalModalOpen: (open: boolean) => void;
  approvalForm: ApprovalFormState;
  setApprovalForm: React.Dispatch<React.SetStateAction<ApprovalFormState>>;
  handleProcessApproval: (e: React.FormEvent) => Promise<void>;
}

export const CommercialPricingAgreementAndRouteModals: React.FC<CommercialPricingAgreementAndRouteModalsProps> = ({
  isAgreementModalOpen,
  setIsAgreementModalOpen,
  agreementForm,
  setAgreementForm,
  handleCreateAgreement,
  isRouteModalOpen,
  setIsRouteModalOpen,
  routeForm,
  setRouteForm,
  handleAddRoute,
  isApprovalModalOpen,
  setIsApprovalModalOpen,
  approvalForm,
  setApprovalForm,
  handleProcessApproval,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isAgreementModalOpen}
        onClose={() => setIsAgreementModalOpen(false)}
        title="Nuevo Convenio Comercial de Flete"
      >
        <form onSubmit={handleCreateAgreement} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('ID Cliente')}
              type="number"
              value={agreementForm.customerId ? String(agreementForm.customerId) : ''}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, customerId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
            <VortexValidatedInput
              label={t('Razón Social Cliente')}
              value={agreementForm.customerName}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, customerName: val })}
              placeholder={t('Empresa cliente')}
            />
          </div>
          <VortexValidatedInput
            label="Nombre del Convenio"
            value={agreementForm.agreementName}
            onChange={(val: string) => setAgreementForm({ ...agreementForm, agreementName: val })}
            placeholder={t('Convenio Anual Distribución 2026')}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Modalidad"
              value={agreementForm.agreementType}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, agreementType: val })}
            />
            <VortexValidatedInput
              label="Plazo de Crédito"
              value={agreementForm.paymentCreditTermsDays}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, paymentCreditTermsDays: val })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Fecha Inicio')}
              value={agreementForm.startDateUtc}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, startDateUtc: val })}
            />
            <VortexValidatedInput
              label="Fecha Término"
              value={agreementForm.endDateUtc}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, endDateUtc: val })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Escalatoria Diésel (%)"
              value={agreementForm.fuelSurchargeBasePercentage.toString()}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, fuelSurchargeBasePercentage: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Facturación Mínima ($)"
              value={agreementForm.minimumMonthlyBillingAmount.toString()}
              onChange={(val: string) => setAgreementForm({ ...agreementForm, minimumMonthlyBillingAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsAgreementModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Convenio')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isRouteModalOpen}
        onClose={() => setIsRouteModalOpen(false)}
        title={t('Agregar Renglón Tarifario al Convenio')}
      >
        <form onSubmit={handleAddRoute} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Ciudad Origen')}
              value={routeForm.originCity}
              onChange={(val: string) => setRouteForm({ ...routeForm, originCity: val })}
            />
            <VortexValidatedInput
              label={t('Ciudad Destino')}
              value={routeForm.destinationCity}
              onChange={(val: string) => setRouteForm({ ...routeForm, destinationCity: val })}
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label={t('Distancia (km)')}
              value={routeForm.distanceKm.toString()}
              onChange={(val: string) => setRouteForm({ ...routeForm, distanceKm: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Tarifa Base ($)"
              value={routeForm.agreedBaseRate.toString()}
              onChange={(val: string) => setRouteForm({ ...routeForm, agreedBaseRate: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label={t('Configuración')}
              value={routeForm.vehicleType}
              onChange={(val: string) => setRouteForm({ ...routeForm, vehicleType: val })}
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Horas Libres Carga"
              value={routeForm.loadingHoursFree.toString()}
              onChange={(val: string) => setRouteForm({ ...routeForm, loadingHoursFree: parseInt(val, 10) || 0 })}
            />
            <VortexValidatedInput
              label="Horas Libres Descarga"
              value={routeForm.unloadingHoursFree.toString()}
              onChange={(val: string) => setRouteForm({ ...routeForm, unloadingHoursFree: parseInt(val, 10) || 0 })}
            />
            <VortexValidatedInput
              label="Estadía ($/Hora)"
              value={routeForm.demurrageRatePerHour.toString()}
              onChange={(val: string) => setRouteForm({ ...routeForm, demurrageRatePerHour: parseFloat(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsRouteModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Ruta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isApprovalModalOpen}
        onClose={() => setIsApprovalModalOpen(false)}
        title={t('Autorización Multinivel de Convenio Comercial')}
      >
        <form onSubmit={handleProcessApproval} className="space-y-4 text-xs">
          <VortexValidatedInput
            label="Nivel de Autorización"
            value={approvalForm.approvalLevel}
            onChange={(val: string) => setApprovalForm({ ...approvalForm, approvalLevel: val })}
          />
          <VortexValidatedInput
            label="Usuario Aprobador"
            value={approvalForm.approverUser}
            onChange={(val: string) => setApprovalForm({ ...approvalForm, approverUser: val })}
          />
          <VortexValidatedInput
            label="Observaciones y Dictamen"
            value={approvalForm.decisionNotes}
            onChange={(val: string) => setApprovalForm({ ...approvalForm, decisionNotes: val })}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsApprovalModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Dictaminar Aprobación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
