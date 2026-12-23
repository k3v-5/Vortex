import React from 'react';
import { Scale, Truck, Cpu } from 'lucide-react';
import { VortexButton, VortexValidatedInput, VortexModal, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import type { TicketFormState, CollectionFormState, MachineryFormState } from './types';

interface IndustrialMachineryPrimaryModalsProps {
  selectedCompanyId: number;
  isSubmitting: boolean;
  modalError?: string | null;
  onClearError?: () => void;

  isNewTicketModalOpen: boolean;
  onCloseTicketModal: () => void;
  ticketForm: TicketFormState;
  setTicketForm: React.Dispatch<React.SetStateAction<TicketFormState>>;
  handleCreateTicket: () => Promise<void>;

  isNewCollectionModalOpen: boolean;
  onCloseCollectionModal: () => void;
  collectionForm: CollectionFormState;
  setCollectionForm: React.Dispatch<React.SetStateAction<CollectionFormState>>;
  handleCreateCollection: () => Promise<void>;

  isNewMachineryModalOpen: boolean;
  onCloseMachineryModal: () => void;
  machineryForm: MachineryFormState;
  setMachineryForm: React.Dispatch<React.SetStateAction<MachineryFormState>>;
  handleRegisterMachinery: () => Promise<void>;
}

export const IndustrialMachineryPrimaryModals: React.FC<IndustrialMachineryPrimaryModalsProps> = ({
  selectedCompanyId,
  isSubmitting,
  modalError,
  onClearError,

  isNewTicketModalOpen,
  onCloseTicketModal,
  ticketForm,
  setTicketForm,
  handleCreateTicket,

  isNewCollectionModalOpen,
  onCloseCollectionModal,
  collectionForm,
  setCollectionForm,
  handleCreateCollection,

  isNewMachineryModalOpen,
  onCloseMachineryModal,
  machineryForm,
  setMachineryForm,
  handleRegisterMachinery,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewTicketModalOpen}
        onClose={onCloseTicketModal}
        title="Registrar Ticket de Pesaje en Báscula"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio Ticket"
              value={ticketForm.ticketFolio}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, ticketFolio: val }))}
              placeholder="Ej. TCK-9901"
            />
            <VortexValidatedInput
              label="Placas del Vehículo"
              value={ticketForm.vehiclePlates}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, vehiclePlates: val }))}
              placeholder={t('Ej. 77-AB-2C')}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Peso Bruto (kg)"
              value={ticketForm.grossWeightKg}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, grossWeightKg: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Peso Tara (kg)"
              value={ticketForm.tareWeightKg}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, tareWeightKg: val }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Precio por Tonelada ($)"
              value={ticketForm.pricePerTon}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, pricePerTon: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Producto / Material"
              value={ticketForm.productName}
              onChange={(val: string) => setTicketForm((prev) => ({ ...prev, productName: val }))}
              placeholder={t('Ej. Granito triturado')}
            />
          </div>
          <VortexValidatedInput
            label={t('Cliente / Razón Social')}
            value={ticketForm.clientBusinessName}
            onChange={(val: string) => setTicketForm((prev) => ({ ...prev, clientBusinessName: val }))}
            placeholder="Minera del Norte SA de CV"
          />
          <LookupPicker
            lookupKey="operadores"
            label={t('Nombre del Operador')}
            companyId={selectedCompanyId}
            value={ticketForm.driverName}
            placeholder={t('Seleccionar operador...')}
            onSelect={(item: LookupItem | null) =>
              setTicketForm((prev) => ({ ...prev, driverName: item ? (item.description || item.code || item.id) : '' }))
            }
          />
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={onCloseTicketModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCreateTicket} icon={Scale} loading={isSubmitting} disabled={isSubmitting}>
              Guardar Ticket
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewCollectionModalOpen}
        onClose={onCloseCollectionModal}
        title={t('Crear Orden de Recolección de Residuos')}
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Folio Recolección"
              value={collectionForm.collectionFolio}
              onChange={(val: string) => setCollectionForm((prev) => ({ ...prev, collectionFolio: val }))}
              placeholder="Ej. REC-2026-10"
            />
            <VortexValidatedInput
              label={t('Cliente')}
              value={collectionForm.clientName}
              onChange={(val: string) => setCollectionForm((prev) => ({ ...prev, clientName: val }))}
              placeholder="Industrias del Reciclaje"
            />
          </div>
          <VortexValidatedInput
            label="Dirección de Recolección"
            value={collectionForm.collectionAddress}
            onChange={(val: string) => setCollectionForm((prev) => ({ ...prev, collectionAddress: val }))}
            placeholder={t('Calle y Parque Industrial')}
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Peso Estimado (kg)"
              value={collectionForm.estimatedWeightKg}
              onChange={(val: string) => setCollectionForm((prev) => ({ ...prev, estimatedWeightKg: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Tarifa Acordada ($)"
              value={collectionForm.agreedAmount}
              onChange={(val: string) => setCollectionForm((prev) => ({ ...prev, agreedAmount: val }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={onCloseCollectionModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleCreateCollection} icon={Truck} loading={isSubmitting} disabled={isSubmitting}>
              Programar Recolección
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={isNewMachineryModalOpen}
        onClose={onCloseMachineryModal}
        title="Registrar Maquinaria Pesada o Grúa"
        errorMessage={modalError}
        onClearError={onClearError}
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('No. Económico')}
              value={machineryForm.economicNumber}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, economicNumber: val }))}
              placeholder="Ej. EXC-05"
            />
            <VortexValidatedInput
              label="Tipo de Maquinaria"
              value={machineryForm.machineryType}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, machineryType: val }))}
              placeholder={t('EXCAVADORA / GRUA')}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label={t('Marca')}
              value={machineryForm.brand}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, brand: val }))}
              placeholder="Caterpillar"
            />
            <VortexValidatedInput
              label={t('Modelo')}
              value={machineryForm.model}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, model: val }))}
              placeholder="320D"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexValidatedInput
              label="Horómetro Inicial"
              value={machineryForm.currentHourMeter}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, currentHourMeter: val }))}
              ruleType="DECIMAL"
            />
            <VortexValidatedInput
              label="Tarifa por Hora ($)"
              value={machineryForm.hourlyRentalRate}
              onChange={(val: string) => setMachineryForm((prev) => ({ ...prev, hourlyRentalRate: val }))}
              ruleType="DECIMAL"
            />
          </div>
          <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={onCloseMachineryModal}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" onClick={handleRegisterMachinery} icon={Cpu} loading={isSubmitting} disabled={isSubmitting}>
              Guardar Maquinaria
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
