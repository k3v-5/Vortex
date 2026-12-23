import React from 'react';
import {
  AutomotiveDealerDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';

interface DealerNetworkDealerModalsProps {
  dealers: AutomotiveDealerDto[];

  isDealerModalOpen: boolean;
  setIsDealerModalOpen: (open: boolean) => void;
  dealerCode: string;
  setDealerCode: (val: string) => void;
  dealerName: string;
  setDealerName: (val: string) => void;
  dealerBrand: string;
  setDealerBrand: (val: string) => void;
  dealerSatLocation: string;
  setDealerSatLocation: (val: string) => void;
  dealerAddress: string;
  setDealerAddress: (val: string) => void;
  dealerState: string;
  setDealerState: (val: string) => void;
  dealerPostalCode: string;
  setDealerPostalCode: (val: string) => void;
  dealerContact: string;
  setDealerContact: (val: string) => void;
  dealerPhone: string;
  setDealerPhone: (val: string) => void;
  dealerEmail: string;
  setDealerEmail: (val: string) => void;
  dealerHasBay: boolean;
  setDealerHasBay: (val: boolean) => void;
  dealerHours: string;
  setDealerHours: (val: string) => void;
  dealerNotes: string;
  setDealerNotes: (val: string) => void;
  handleCreateDealer: (e: React.FormEvent) => Promise<void>;

  isRelationshipModalOpen: boolean;
  setIsRelationshipModalOpen: (open: boolean) => void;
  relDealerId: number;
  setRelDealerId: (val: number) => void;
  relClientId: number;
  setRelClientId: (val: number) => void;
  relClientName: string;
  setRelClientName: (val: string) => void;
  relOriginLocation: string;
  setRelOriginLocation: (val: string) => void;
  relDestLocation: string;
  setRelDestLocation: (val: string) => void;
  relContractRef: string;
  setRelContractRef: (val: string) => void;
  relIsPreferred: boolean;
  setRelIsPreferred: (val: boolean) => void;
  relNotes: string;
  setRelNotes: (val: string) => void;
  handleCreateRelationship: (e: React.FormEvent) => Promise<void>;
}

export const DealerNetworkDealerModals: React.FC<DealerNetworkDealerModalsProps> = ({
  dealers,
  isDealerModalOpen,
  setIsDealerModalOpen,
  dealerCode,
  setDealerCode,
  dealerName,
  setDealerName,
  dealerBrand,
  setDealerBrand,
  dealerSatLocation,
  setDealerSatLocation,
  dealerAddress,
  setDealerAddress,
  dealerState,
  setDealerState,
  dealerPostalCode,
  setDealerPostalCode,
  dealerContact,
  setDealerContact,
  dealerPhone,
  setDealerPhone,
  dealerEmail,
  setDealerEmail,
  dealerHasBay,
  setDealerHasBay,
  dealerHours,
  setDealerHours,
  dealerNotes,
  setDealerNotes,
  handleCreateDealer,
  isRelationshipModalOpen,
  setIsRelationshipModalOpen,
  relDealerId,
  setRelDealerId,
  relClientId,
  setRelClientId,
  relClientName,
  setRelClientName,
  relOriginLocation,
  setRelOriginLocation,
  relDestLocation,
  setRelDestLocation,
  relContractRef,
  setRelContractRef,
  relIsPreferred,
  setRelIsPreferred,
  relNotes,
  setRelNotes,
  handleCreateRelationship,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isDealerModalOpen}
        onClose={() => setIsDealerModalOpen(false)}
        title="Registrar Nuevo Concesionario Automotriz"
      >
        <form onSubmit={handleCreateDealer} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Concesionario *"
              required
              value={dealerCode}
              onChange={(val) => setDealerCode(val)}
              placeholder="DLR-GDL-002"
            />
            <VortexSelect
              label="Marca Comercial *"
              value={dealerBrand}
              onChange={(val) => setDealerBrand(val)}
              options={[
                { value: 'Kenworth', label: 'Kenworth' },
                { value: 'Freightliner', label: 'Freightliner' },
                { value: 'International', label: 'International' },
                { value: 'Volvo', label: 'Volvo Trucks' },
                { value: 'Scania', label: 'Scania' },
                { value: 'Mercedes-Benz', label: 'Mercedes-Benz' },
              ]}
            />
          </div>

          <VortexInput
            label="Razón Social / Nombre Comercial *"
            required
            value={dealerName}
            onChange={(val) => setDealerName(val)}
            placeholder="Agencia de Tractocamiones de Occidente S.A."
          />

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Ubicación SAT *"
              required
              value={dealerSatLocation}
              onChange={(val) => setDealerSatLocation(val)}
              placeholder="LOC-GDL-01"
            />
            <VortexInput
              label="Estado *"
              required
              value={dealerState}
              onChange={(val) => setDealerState(val)}
              placeholder="Jalisco"
            />
            <VortexInput
              label="C.P. *"
              required
              maxLength={5}
              value={dealerPostalCode}
              onChange={(val) => setDealerPostalCode(val)}
              placeholder="44100"
            />
          </div>

          <VortexInput
            label="Dirección Completa *"
            required
            value={dealerAddress}
            onChange={(val) => setDealerAddress(val)}
            placeholder="Calzada González Gallo 2500, Sector Reforma"
          />

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="Persona Contacto"
              value={dealerContact}
              onChange={(val) => setDealerContact(val)}
              placeholder="Lic. Mario Estrada"
            />
            <VortexInput
              label={t('Teléfono')}
              value={dealerPhone}
              onChange={(val) => setDealerPhone(val)}
              placeholder="3338123456"
            />
            <VortexInput
              label={t('Correo Electrónico')}
              type="email"
              value={dealerEmail}
              onChange={(val) => setDealerEmail(val)}
              placeholder="contacto@agencia.com"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Horario de Recepción"
              value={dealerHours}
              onChange={(val) => setDealerHours(val)}
              placeholder="08:00 - 18:00"
            />
            <VortexInput
              label={t('Notas / Observaciones')}
              value={dealerNotes}
              onChange={(val) => setDealerNotes(val)}
              placeholder={t('Acceso por lateral autopista...')}
            />
          </div>

          <div className="pt-1">
            <VortexCheckbox
              label="Cuenta con rampa / bahía de descarga para nodrizas"
              checked={dealerHasBay}
              onChange={(checked) => setDealerHasBay(checked)}
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsDealerModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Concesionario
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isRelationshipModalOpen}
        onClose={() => setIsRelationshipModalOpen(false)}
        title="Vincular Cliente Beneficiario con Concesionario"
      >
        <form onSubmit={handleCreateRelationship} className="space-y-4">
          <VortexSelect
            label="Concesionario Destino *"
            value={String(relDealerId)}
            onChange={(val) => setRelDealerId(Number(val))}
            options={dealers.map((d) => ({
              value: String(d.id),
              label: `${d.dealerCode} - ${d.name} (${d.commercialBrand})`,
            }))}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Cliente Beneficiario *"
              type="number"
              required
              value={String(relClientId)}
              onChange={(val) => setRelClientId(Number(val))}
            />
            <VortexInput
              label="Nombre Cliente *"
              required
              value={relClientName}
              onChange={(val) => setRelClientName(val)}
              placeholder="Nissan Mexicana S.A."
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Ubicación Origen SAT"
              value={relOriginLocation}
              onChange={(val) => setRelOriginLocation(val)}
            />
            <VortexInput
              label="Ubicación Destino SAT"
              value={relDestLocation}
              onChange={(val) => setRelDestLocation(val)}
            />
          </div>

          <VortexInput
            label="Referencia Contrato"
            value={relContractRef}
            onChange={(val) => setRelContractRef(val)}
            placeholder="CTR-2026-NIS-01"
          />

          <div className="pt-1">
            <VortexCheckbox
              label="Concesionario preferente para este cliente"
              checked={relIsPreferred}
              onChange={(checked) => setRelIsPreferred(checked)}
            />
          </div>

          <VortexInput
            label={t('Notas / Observaciones')}
            value={relNotes}
            onChange={(val) => setRelNotes(val)}
            placeholder={t('Condiciones específicas de entrega...')}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsRelationshipModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Relación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
