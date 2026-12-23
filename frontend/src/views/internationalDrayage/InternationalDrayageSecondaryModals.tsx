import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import type {
  CreateCustomsPedimentoRegistrationDto,
  CreateCrossBorderBridgeTollRecordDto,
  GenerateInternationalInvoiceDto,
} from '../../types/modular-engine';

interface SecondaryModalsProps {
  isPedimentoModalOpen: boolean;
  setIsPedimentoModalOpen: (open: boolean) => void;
  newPedimento: CreateCustomsPedimentoRegistrationDto;
  setNewPedimento: React.Dispatch<React.SetStateAction<CreateCustomsPedimentoRegistrationDto>>;
  handleCreatePedimento: (e: React.FormEvent) => void;

  isTollModalOpen: boolean;
  setIsTollModalOpen: (open: boolean) => void;
  newToll: CreateCrossBorderBridgeTollRecordDto;
  setNewToll: React.Dispatch<React.SetStateAction<CreateCrossBorderBridgeTollRecordDto>>;
  handleRegisterToll: (e: React.FormEvent) => void;

  isInvoiceModalOpen: boolean;
  setIsInvoiceModalOpen: (open: boolean) => void;
  newInvoice: GenerateInternationalInvoiceDto;
  setNewInvoice: React.Dispatch<React.SetStateAction<GenerateInternationalInvoiceDto>>;
  handleGenerateInvoice: (e: React.FormEvent) => void;
}

export const InternationalDrayageSecondaryModals: React.FC<SecondaryModalsProps> = ({
  isPedimentoModalOpen,
  setIsPedimentoModalOpen,
  newPedimento,
  setNewPedimento,
  handleCreatePedimento,
  isTollModalOpen,
  setIsTollModalOpen,
  newToll,
  setNewToll,
  handleRegisterToll,
  isInvoiceModalOpen,
  setIsInvoiceModalOpen,
  newInvoice,
  setNewInvoice,
  handleGenerateInvoice,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isPedimentoModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsPedimentoModalOpen(false)}
          title={<>Registrar Pedimento Aduanal SAT</>}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreatePedimento} className="p-6 space-y-4">
            <VortexInput
              label="Número de Pedimento (15-21 dígitos)"
              value={newPedimento.pedimentoNumber}
              onChange={val => setNewPedimento(prev => ({ ...prev, pedimentoNumber: val }))}
              className="font-mono"
              placeholder="26 24 3450 6001234"
              required
            />

            <div className="grid grid-cols-3 gap-4">
              <VortexSelect
                label="Clave Pedimento"
                value={newPedimento.customsKey}
                onChange={val => setNewPedimento(prev => ({ ...prev, customsKey: val }))}
                options={[
                  { value: 'A1', label: 'A1 - Importación Definitiva' },
                  { value: 'IN', label: 'IN - Importación Maquiladora IMMEX' },
                  { value: 'RT', label: 'RT - Retorno de Mercancías' },
                  { value: 'AF', label: 'AF - Activo Fijo' },
                ]}
              />
              <VortexInput
                label="Aduana SAT"
                value={newPedimento.customsPortCode}
                onChange={val => setNewPedimento(prev => ({ ...prev, customsPortCode: val }))}
                placeholder="240, 800..."
                required
              />
              <VortexInput
                label="Patente Aduanal"
                value={newPedimento.customsBrokerPatent}
                onChange={val => setNewPedimento(prev => ({ ...prev, customsBrokerPatent: val }))}
                placeholder="3450..."
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Invoice Comercial"
                value={newPedimento.commercialInvoiceNumber}
                onChange={val => setNewPedimento(prev => ({ ...prev, commercialInvoiceNumber: val }))}
                required
              />
              <VortexInput
                label="Valor Comercial USD"
                type="number"
                step="0.01"
                value={newPedimento.commercialValueUsd}
                onChange={val => setNewPedimento(prev => ({ ...prev, commercialValueUsd: parseFloat(val) || 0 }))}
                required
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsPedimentoModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Pedimento
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isTollModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsTollModalOpen(false)}
          title={<>Registrar Peaje de Puente Internacional</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRegisterToll} className="p-6 space-y-4">
            <VortexSelect
              label={t('Puente Internacional')}
              value={newToll.bridgeName}
              onChange={val => setNewToll(prev => ({ ...prev, bridgeName: val }))}
              options={[
                { value: 'WORLD_TRADE_BRIDGE', label: 'World Trade Bridge (Nuevo Laredo / Laredo)' },
                { value: 'COLOMBIA_SOLIDARIDAD', label: 'Puente Solidaridad Colombia' },
                { value: 'PHARR_INTL', label: 'Pharr International Bridge' },
                { value: 'ZARAGOZA', label: 'Puente Zaragoza' },
              ]}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Sentido de Cruce"
                value={newToll.crossingDirection}
                onChange={val => setNewToll(prev => ({ ...prev, crossingDirection: val }))}
                options={[
                  { value: 'NORTHBOUND_MEX_TO_USA', label: 'Norte (Mex → USA)' },
                  { value: 'SOUTHBOUND_USA_TO_MEX', label: 'Sur (USA → Mex)' },
                ]}
              />
              <VortexInput
                label="Número de Ejes"
                type="number"
                value={newToll.axlesCount}
                onChange={val => setNewToll(prev => ({ ...prev, axlesCount: parseInt(val) || 5 }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Costo Peaje USD"
                type="number"
                step="0.01"
                value={newToll.tollCostUsd}
                onChange={val => setNewToll(prev => ({ ...prev, tollCostUsd: parseFloat(val) || 0 }))}
                required
              />
              <VortexInput
                label="Transponder / Tag AVI"
                value={newToll.transponderTagNumber}
                onChange={val => setNewToll(prev => ({ ...prev, transponderTagNumber: val }))}
                className="font-mono"
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsTollModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Peaje
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isInvoiceModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsInvoiceModalOpen(false)}
          title={<>Emitir Factura de Flete Internacional (CFDI 4.0)</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleGenerateInvoice} className="p-6 space-y-4">
            <VortexInput
              label="Cliente Receptor"
              value={newInvoice.customerName}
              onChange={val => setNewInvoice(prev => ({ ...prev, customerName: val }))}
              required
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="RFC / Tax ID"
                value={newInvoice.customerRfcOrTaxId}
                onChange={val => setNewInvoice(prev => ({ ...prev, customerRfcOrTaxId: val }))}
                className="font-mono"
                required
              />
              <VortexInput
                label={t('Moneda')}
                value={newInvoice.currency}
                readOnly
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tarifa Flete USD"
                type="number"
                step="0.01"
                value={newInvoice.baseRateUsd}
                onChange={val => setNewInvoice(prev => ({ ...prev, baseRateUsd: parseFloat(val) || 0 }))}
                required
              />
              <VortexInput
                label={t('Tipo de Cambio')}
                type="number"
                step="0.01"
                value={newInvoice.exchangeRate}
                onChange={val => setNewInvoice(prev => ({ ...prev, exchangeRate: parseFloat(val) || 18.5 }))}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)] text-xs text-[var(--vtx-semanticCryoText)]">
              <p className="font-semibold">Régimen Fiscal Transfronterizo:</p>
              <p>Aplica 0% de IVA bajo el Artículo 29, Fracción IV, Inciso d de la Ley del IVA (Exportación de servicios de flete internacional sin retención de IVA).</p>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setIsInvoiceModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Timbrar CFDI
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
