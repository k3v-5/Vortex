import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';

interface BillingCreateInvoiceModalProps {
  isOpen: boolean;
  onClose: () => void;
  handleCreateInvoice: (e: React.FormEvent) => Promise<void>;
  newSerie: string;
  setNewSerie: (val: string) => void;
  newFolio: string;
  setNewFolio: (val: string) => void;
  setSelectedClient: (client: any) => void;
  clientName: string;
  setClientName: (val: string) => void;
  clientRfc: string;
  setClientRfc: (val: string) => void;
  clientPostalCode: string;
  setClientPostalCode: (val: string) => void;
  clientTaxRegime: string;
  setClientTaxRegime: (val: string) => void;
  cfdiUse: string;
  setCfdiUse: (val: string) => void;
  paymentMethod: string;
  setPaymentMethod: (val: string) => void;
  paymentForm: string;
  setPaymentForm: (val: string) => void;
  expeditionPlace: string;
  setExpeditionPlace: (val: string) => void;
  includeCartaPorte: boolean;
  setIncludeCartaPorte: (val: boolean) => void;
  cpDistance: string;
  setCpDistance: (val: string) => void;
  cpOrigin: string;
  setCpOrigin: (val: string) => void;
  cpOriginRfc: string;
  setCpOriginRfc: (val: string) => void;
  cpOriginPostalCode: string;
  setCpOriginPostalCode: (val: string) => void;
  cpDepartureDate: string;
  setCpDepartureDate: (val: string) => void;
  cpDest: string;
  setCpDest: (val: string) => void;
  cpDestinationPostalCode: string;
  setCpDestinationPostalCode: (val: string) => void;
  cpArrivalDate: string;
  setCpArrivalDate: (val: string) => void;
  cpPlate: string;
  setCpPlate: (val: string) => void;
  cpVehicleConfig: string;
  setCpVehicleConfig: (val: string) => void;
  cpVehicleModelYear: string;
  setCpVehicleModelYear: (val: string) => void;
  cpSctPermitType: string;
  setCpSctPermitType: (val: string) => void;
  cpSctPermitNumber: string;
  setCpSctPermitNumber: (val: string) => void;
  cpInsuranceCompany: string;
  setCpInsuranceCompany: (val: string) => void;
  cpInsurancePolicy: string;
  setCpInsurancePolicy: (val: string) => void;
  cpOperator: string;
  setCpOperator: (val: string) => void;
  cpOperatorRfc: string;
  setCpOperatorRfc: (val: string) => void;
  cpOperatorLicense: string;
  setCpOperatorLicense: (val: string) => void;
  cpGoods: string;
  setCpGoods: (val: string) => void;
  cpWeight: string;
  setCpWeight: (val: string) => void;
}

export const BillingCreateInvoiceModal: React.FC<BillingCreateInvoiceModalProps> = (props) => {
  const { t } = useVortexI18n();
  if (!props.isOpen) return null;

  return (
    <VortexModal
      isOpen={props.isOpen}
      onClose={props.onClose}
      title="Nueva Factura CFDI 4.0"
      subtitle={t('Generar factura de ingreso con complemento SAT Carta Porte 3.1 opcional')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={props.handleCreateInvoice} className="p-6 space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3">
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">{t('Serie:')}</label>
            <VortexInput
              value={props.newSerie}
              onChange={(val) => props.setNewSerie(val)}
              className="font-mono"
              required
            />
          </div>
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">{t('Folio:')}</label>
            <VortexInput
              value={props.newFolio}
              onChange={(val) => props.setNewFolio(val)}
              className="font-mono font-bold"
              required
            />
          </div>
        </div>

        <div>
          <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Cliente Comercial / Receptor:</label>
          <LookupPicker
            lookupKey="clientes"
            placeholder={t('Buscar cliente comercial...')}
            onSelect={(item) => {
              props.setSelectedClient(item);
              if (item && item.additionalData?.RFC) props.setClientRfc(String(item.additionalData.RFC));
              if (item && item.additionalData?.Razon) props.setClientName(String(item.additionalData.Razon));
            }}
          />
        </div>

        <div>
          <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Razón Social:</label>
          <VortexInput
            value={props.clientName}
            onChange={(val) => props.setClientName(val)}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">RFC Receptor:</label>
            <VortexInput
              value={props.clientRfc}
              onChange={(val) => props.setClientRfc(val)}
              className="font-mono uppercase"
              required
            />
          </div>
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Código Postal:</label>
            <VortexInput
              value={props.clientPostalCode}
              onChange={(val) => props.setClientPostalCode(val)}
              className="font-mono"
              required
            />
          </div>
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Régimen Fiscal:</label>
            <VortexInput
              value={props.clientTaxRegime}
              onChange={(val) => props.setClientTaxRegime(val)}
              placeholder="ej. 601"
              className="font-mono"
              required
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-3">
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Uso de CFDI:</label>
            <VortexSelect
              value={props.cfdiUse}
              onChange={(val) => props.setCfdiUse(val)}
              options={[
                { value: 'G03', label: 'G03 - Gastos en general' },
                { value: 'G01', label: 'G01 - Adquisición de mercancías' },
                { value: 'S01', label: 'S01 - Sin efectos fiscales' },
                { value: 'CP01', label: 'CP01 - Pagos' },
              ]}
              placeholder="Seleccionar uso..."
            />
          </div>
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Método de Pago:</label>
            <VortexSelect
              value={props.paymentMethod}
              onChange={(val) => props.setPaymentMethod(val)}
              options={[
                { value: 'PPD', label: 'PPD - En parcialidades o diferido' },
                { value: 'PUE', label: 'PUE - En una sola exhibición' },
              ]}
              placeholder="Seleccionar método..."
            />
          </div>
          <div>
            <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Forma de Pago:</label>
            <VortexSelect
              value={props.paymentForm}
              onChange={(val) => props.setPaymentForm(val)}
              options={[
                { value: '03', label: '03 - Transferencia electrónica' },
                { value: '01', label: '01 - Efectivo' },
                { value: '99', label: '99 - Por definir' },
              ]}
              placeholder="Seleccionar forma..."
            />
          </div>
        </div>

        <div>
          <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Lugar de Expedición (Código Postal):</label>
          <VortexInput
            value={props.expeditionPlace}
            onChange={(val) => props.setExpeditionPlace(val)}
            className="font-mono"
            required
          />
        </div>

        <div className="pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexCheckbox
            checked={props.includeCartaPorte}
            onChange={(val) => props.setIncludeCartaPorte(val)}
            label="Incorporar Complemento Carta Porte 3.1 (Transporte Federal de Carga)"
          />
        </div>

        {props.includeCartaPorte && (
          <div className="space-y-3 p-4 rounded-xl border border-[var(--vtx-semanticCryoBorder)] bg-[var(--vtx-semanticCryoBg)] text-xs">
            <h4 className="font-bold text-[var(--vtx-semanticCryoText)]">Atributos del Complemento Carta Porte 3.1</h4>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Ubicación Origen:</label>
                <VortexInput
                  value={props.cpOrigin}
                  onChange={(val) => props.setCpOrigin(val)}
                  placeholder="ej. Monterrey Centro, NL"
                  required
                />
              </div>
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Ubicación Destino:</label>
                <VortexInput
                  value={props.cpDest}
                  onChange={(val) => props.setCpDest(val)}
                  placeholder="ej. Nuevo Laredo, TAMPS"
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-3">
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Distancia Recorrida (Km):</label>
                <VortexInput
                  type="number"
                  value={props.cpDistance}
                  onChange={(val) => props.setCpDistance(val)}
                  className="font-mono"
                  required
                />
              </div>
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Placas del Vehículo:</label>
                <VortexInput
                  value={props.cpPlate}
                  onChange={(val) => props.setCpPlate(val)}
                  className="font-mono uppercase"
                  required
                />
              </div>
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Nombre del Operador:</label>
                <VortexInput
                  value={props.cpOperator}
                  onChange={(val) => props.setCpOperator(val)}
                  required
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Descripción de Bienes Transportados:</label>
                <VortexInput
                  value={props.cpGoods}
                  onChange={(val) => props.setCpGoods(val)}
                  placeholder="ej. Refacciones automotrices"
                  required
                />
              </div>
              <div>
                <label className="block font-medium mb-1 text-[var(--vtx-textSecondary)]">Peso Bruto Total (Kg):</label>
                <VortexInput
                  type="number"
                  value={props.cpWeight}
                  onChange={(val) => props.setCpWeight(val)}
                  className="font-mono"
                  required
                />
              </div>
            </div>
          </div>
        )}

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            type="button"
            variant="secondary"
            size="sm"
            onClick={props.onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary" size="sm">
            Generar Factura (Borrador)
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
