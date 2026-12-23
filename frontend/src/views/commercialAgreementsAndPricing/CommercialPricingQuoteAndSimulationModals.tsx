import React from 'react';
import { Send } from 'lucide-react';
import { VortexModal, VortexValidatedInput, VortexButton, useVortexI18n } from '../../components/vortex';
import { QuoteFormState, SimulationFormState, EmailFormState } from './types';

interface CommercialPricingQuoteAndSimulationModalsProps {
  isQuoteModalOpen: boolean;
  setIsQuoteModalOpen: (open: boolean) => void;
  quoteForm: QuoteFormState;
  setQuoteForm: React.Dispatch<React.SetStateAction<QuoteFormState>>;
  handleCreateQuote: (e: React.FormEvent) => Promise<void>;

  isSimulationModalOpen: boolean;
  setIsSimulationModalOpen: (open: boolean) => void;
  simulationForm: SimulationFormState;
  setSimulationForm: React.Dispatch<React.SetStateAction<SimulationFormState>>;
  handleRunSimulation: (e: React.FormEvent) => Promise<void>;

  isEmailModalOpen: boolean;
  setIsEmailModalOpen: (open: boolean) => void;
  emailForm: EmailFormState;
  setEmailForm: React.Dispatch<React.SetStateAction<EmailFormState>>;
  handleSendEmail: (e: React.FormEvent) => Promise<void>;
}

export const CommercialPricingQuoteAndSimulationModals: React.FC<CommercialPricingQuoteAndSimulationModalsProps> = ({
  isQuoteModalOpen,
  setIsQuoteModalOpen,
  quoteForm,
  setQuoteForm,
  handleCreateQuote,
  isSimulationModalOpen,
  setIsSimulationModalOpen,
  simulationForm,
  setSimulationForm,
  handleRunSimulation,
  isEmailModalOpen,
  setIsEmailModalOpen,
  emailForm,
  setEmailForm,
  handleSendEmail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isQuoteModalOpen}
        onClose={() => setIsQuoteModalOpen(false)}
        title="Nueva Cotización Formal de Flete"
      >
        <form onSubmit={handleCreateQuote} className="space-y-4 text-xs">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('ID Cliente')}
              type="number"
              value={quoteForm.customerId ? String(quoteForm.customerId) : ''}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, customerId: Number(val) || 0 })}
              validationRule="REQUIRED"
            />
            <VortexValidatedInput
              label="Cliente o Razón Social"
              value={quoteForm.customerName}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, customerName: val })}
              placeholder={t('Ej: Ternium México S.A. de C.V.')}
            />
            <VortexValidatedInput
              label="Nombre de Contacto"
              value={quoteForm.contactName}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, contactName: val })}
              placeholder="Lic. Roberto Sada"
            />
            <VortexValidatedInput
              label={t('Correo Electrónico')}
              value={quoteForm.contactEmail}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, contactEmail: val })}
              placeholder="contacto@cliente.com"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label={t('Teléfono')}
              value={quoteForm.contactPhone}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, contactPhone: val })}
              placeholder={t('10 dígitos')}
            />
            <VortexValidatedInput
              label={t('Configuración Vehicular')}
              value={quoteForm.vehicleType}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, vehicleType: val })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Origen (Dirección o Ciudad)"
              value={quoteForm.originAddress}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, originAddress: val })}
              placeholder="Monterrey, NL"
            />
            <VortexValidatedInput
              label="Destino (Dirección o Ciudad)"
              value={quoteForm.destinationAddress}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, destinationAddress: val })}
              placeholder="Guadalajara, JAL"
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Distancia Est. (km)"
              value={quoteForm.estimatedDistanceKm.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, estimatedDistanceKm: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Peso Bruto (Ton)"
              value={quoteForm.cargoWeightTons.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, cargoWeightTons: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Vigencia (Días)"
              value={quoteForm.validityDays.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, validityDays: parseInt(val, 10) || 15 })}
            />
          </div>
          <VortexValidatedInput
            label="Descripción de Mercancía"
            value={quoteForm.cargoDescription}
            onChange={(val: string) => setQuoteForm({ ...quoteForm, cargoDescription: val })}
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Flete Base ($)"
              value={quoteForm.baseRateAmount.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, baseRateAmount: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Escalatoria Diésel ($)"
              value={quoteForm.fuelSurchargeAmount.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, fuelSurchargeAmount: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Casetas Peaje ($)"
              value={quoteForm.tollsAmount.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, tollsAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Maniobras Andén ($)"
              value={quoteForm.manueversAmount.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, manueversAmount: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Seguro de Carga ($)"
              value={quoteForm.insuranceFeeAmount.toString()}
              onChange={(val: string) => setQuoteForm({ ...quoteForm, insuranceFeeAmount: parseFloat(val) || 0 })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsQuoteModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Generar Cotización
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isSimulationModalOpen}
        onClose={() => setIsSimulationModalOpen(false)}
        title="Simulador de Costeo y Margen Operativo"
      >
        <form onSubmit={handleRunSimulation} className="space-y-4 text-xs">
          <VortexValidatedInput
            label="Kilómetros Totales (Ida y Retorno)"
            value={simulationForm.totalKmRoundTrip.toString()}
            onChange={(val: string) => setSimulationForm({ ...simulationForm, totalKmRoundTrip: parseFloat(val) || 0 })}
          />
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Costo Diésel ($/L)"
              value={simulationForm.dieselCostPerLiter.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, dieselCostPerLiter: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Rendimiento (km/L)"
              value={simulationForm.fuelEfficiencyKmPerLiter.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, fuelEfficiencyKmPerLiter: parseFloat(val) || 0 })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Casetas Peaje ($)"
              value={simulationForm.estimatedTollsCost.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, estimatedTollsCost: parseFloat(val) || 0 })}
            />
            <VortexValidatedInput
              label="Sueldo Operador ($)"
              value={simulationForm.driverWagesEstimated.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, driverWagesEstimated: parseFloat(val) || 0 })}
            />
          </div>
          <VortexValidatedInput
            label="Margen de Utilidad Objetivo (%)"
            value={simulationForm.targetProfitMarginPercentage.toString()}
            onChange={(val: string) => setSimulationForm({ ...simulationForm, targetProfitMarginPercentage: parseFloat(val) || 0 })}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsSimulationModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Calcular
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isEmailModalOpen}
        onClose={() => setIsEmailModalOpen(false)}
        title={t('Enviar Cotización por Correo Electrónico')}
      >
        <form onSubmit={handleSendEmail} className="space-y-4 text-xs">
          <VortexValidatedInput
            label="Correo Destinatario"
            value={emailForm.recipientEmail}
            onChange={(val: string) => setEmailForm({ ...emailForm, recipientEmail: val })}
            placeholder="cliente@empresa.com"
          />
          <VortexValidatedInput
            label="Asunto"
            value={emailForm.subject}
            onChange={(val: string) => setEmailForm({ ...emailForm, subject: val })}
          />
          <VortexValidatedInput
            label="Nota / Mensaje"
            value={emailForm.bodyNote}
            onChange={(val: string) => setEmailForm({ ...emailForm, bodyNote: val })}
          />
          <div className="flex justify-end gap-2 pt-3">
            <VortexButton variant="secondary" onClick={() => setIsEmailModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" icon={Send}>
              Transmitir Correo
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
