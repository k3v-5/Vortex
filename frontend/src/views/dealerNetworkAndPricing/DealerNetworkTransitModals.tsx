import React from 'react';
import {
  AutomotiveDealerDto,
  DealerTransitUnitDto,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface DealerNetworkTransitModalsProps {
  dealers: AutomotiveDealerDto[];

  isTransitModalOpen: boolean;
  setIsTransitModalOpen: (open: boolean) => void;
  trnDealerId: number;
  setTrnDealerId: (val: number) => void;
  trnOrderId: number;
  setTrnOrderId: (val: number) => void;
  trnOrderFolio: string;
  setTrnOrderFolio: (val: string) => void;
  trnPlate: string;
  setTrnPlate: (val: string) => void;
  trnEco: string;
  setTrnEco: (val: string) => void;
  trnTrailerEco: string;
  setTrnTrailerEco: (val: string) => void;
  trnDriver: string;
  setTrnDriver: (val: string) => void;
  trnVin: string;
  setTrnVin: (val: string) => void;
  trnEvidenceSlip: string;
  setTrnEvidenceSlip: (val: string) => void;
  handleRegisterTransit: (e: React.FormEvent) => Promise<void>;

  isUpdateTransitModalOpen: boolean;
  setIsUpdateTransitModalOpen: (open: boolean) => void;
  selectedTransitUnit: DealerTransitUnitDto | null;
  updStatus: string;
  setUpdStatus: (val: string) => void;
  updNotes: string;
  setUpdNotes: (val: string) => void;
  handleUpdateTransitStatus: (e: React.FormEvent) => Promise<void>;
}

export const DealerNetworkTransitModals: React.FC<DealerNetworkTransitModalsProps> = ({
  dealers,
  isTransitModalOpen,
  setIsTransitModalOpen,
  trnDealerId,
  setTrnDealerId,
  trnOrderId,
  setTrnOrderId,
  trnOrderFolio,
  setTrnOrderFolio,
  trnPlate,
  setTrnPlate,
  trnEco,
  setTrnEco,
  trnTrailerEco,
  setTrnTrailerEco,
  trnDriver,
  setTrnDriver,
  trnVin,
  setTrnVin,
  trnEvidenceSlip,
  setTrnEvidenceSlip,
  handleRegisterTransit,
  isUpdateTransitModalOpen,
  setIsUpdateTransitModalOpen,
  selectedTransitUnit,
  updStatus,
  setUpdStatus,
  updNotes,
  setUpdNotes,
  handleUpdateTransitStatus,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isTransitModalOpen}
        onClose={() => setIsTransitModalOpen(false)}
        title="Registrar Unidad / Nodriza en Tránsito a Concesionario"
      >
        <form onSubmit={handleRegisterTransit} className="space-y-4">
          <VortexSelect
            label="Concesionario Destino *"
            value={String(trnDealerId)}
            onChange={(val) => setTrnDealerId(Number(val))}
            options={dealers.map((d) => ({
              value: String(d.id),
              label: `${d.dealerCode} - ${d.name}`,
            }))}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Pedido *"
              required
              value={trnOrderFolio}
              onChange={(val) => setTrnOrderFolio(val)}
              placeholder="PED-2026-9002"
            />
            <VortexInput
              label="Placas Tracto / Nodriza *"
              required
              value={trnPlate}
              onChange={(val) => setTrnPlate(val)}
              placeholder="88-AA-1B"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="No. Económico Tracto"
              value={trnEco}
              onChange={(val) => setTrnEco(val)}
              placeholder="TR-550"
            />
            <VortexInput
              label="No. Económico Remolque"
              value={trnTrailerEco}
              onChange={(val) => setTrnTrailerEco(val)}
              placeholder="REM-102"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Operador Asignado')}
              value={trnDriver}
              onChange={(val) => setTrnDriver(val)}
              placeholder="Juan Morales"
            />
            <VortexInput
              label="VIN / Serie del Vehículo Transportado"
              value={trnVin}
              onChange={(val) => setTrnVin(val)}
              placeholder="3ALACWDT8KD123456"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Pedido / Asignación *"
              type="number"
              required
              value={String(trnOrderId)}
              onChange={(val) => setTrnOrderId(Number(val))}
            />
            <VortexInput
              label="Boleta de Evidencia"
              value={trnEvidenceSlip}
              onChange={(val) => setTrnEvidenceSlip(val)}
              placeholder="BOL-2026-001"
            />
          </div>

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsTransitModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Registrar Tránsito
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isUpdateTransitModalOpen}
        onClose={() => setIsUpdateTransitModalOpen(false)}
        title={`Actualizar Estatus de Unidad: ${selectedTransitUnit?.vehiclePlate || ''}`}
      >
        <form onSubmit={handleUpdateTransitStatus} className="space-y-4">
          <VortexSelect
            label="Nuevo Estatus Operativo *"
            value={updStatus}
            onChange={(val) => setUpdStatus(val)}
            options={[
              { value: 'EN_TRANSITO', label: 'EN_TRANSITO (En Ruta)' },
              { value: 'EN_RAMPA', label: 'EN_RAMPA (En Bahía de Descarga)' },
              { value: 'ENTREGADO', label: 'ENTREGADO (Recepción Concluida)' },
              { value: 'CON_DISCREPANCIA', label: 'CON_DISCREPANCIA (Daño o Incidencia)' },
            ]}
          />

          <VortexTextarea
            label="Notas de Entrega / Discrepancias"
            rows={3}
            value={updNotes}
            onChange={(val) => setUpdNotes(val)}
            placeholder="Unidad recibida en rampa 2 sin daños en chasis ni carrocería."
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsUpdateTransitModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Estatus
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
