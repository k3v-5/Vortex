import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { AutomotiveDealerDto } from '../../types/modular-engine';

interface DealerNetworkProjectAndPlacementModalsProps {
  dealers: AutomotiveDealerDto[];
  isProjectModalOpen: boolean;
  setIsProjectModalOpen: (open: boolean) => void;
  prjCode: string;
  setPrjCode: (val: string) => void;
  prjName: string;
  setPrjName: (val: string) => void;
  prjClientName: string;
  setPrjClientName: (val: string) => void;
  prjBudget: number;
  setPrjBudget: (val: number) => void;
  prjManager: string;
  setPrjManager: (val: string) => void;
  prjDescription: string;
  setPrjDescription: (val: string) => void;
  handleCreateProject: (e: React.FormEvent) => Promise<void>;

  isPlacementModalOpen: boolean;
  setIsPlacementModalOpen: (open: boolean) => void;
  plcDealerId: number;
  setPlcDealerId: (val: number) => void;
  plcOrderFolio: string;
  setPlcOrderFolio: (val: string) => void;
  plcVehiclePlate: string;
  setPlcVehiclePlate: (val: string) => void;
  plcDispatcher: string;
  setPlcDispatcher: (val: string) => void;
  plcNotes: string;
  setPlcNotes: (val: string) => void;
  handleCreatePlacement: (e: React.FormEvent) => Promise<void>;
}

export const DealerNetworkProjectAndPlacementModals: React.FC<DealerNetworkProjectAndPlacementModalsProps> = ({
  dealers,
  isProjectModalOpen,
  setIsProjectModalOpen,
  prjCode,
  setPrjCode,
  prjName,
  setPrjName,
  prjClientName,
  setPrjClientName,
  prjBudget,
  setPrjBudget,
  prjManager,
  setPrjManager,
  prjDescription,
  setPrjDescription,
  handleCreateProject,
  isPlacementModalOpen,
  setIsPlacementModalOpen,
  plcDealerId,
  setPlcDealerId,
  plcOrderFolio,
  setPlcOrderFolio,
  plcVehiclePlate,
  setPlcVehiclePlate,
  plcDispatcher,
  setPlcDispatcher,
  plcNotes,
  setPlcNotes,
  handleCreatePlacement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isProjectModalOpen}
        onClose={() => setIsProjectModalOpen(false)}
        title={t('Crear Proyecto Logístico Dedicado')}
      >
        <form onSubmit={handleCreateProject} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Proyecto *"
              required
              value={prjCode}
              onChange={(val) => setPrjCode(val)}
              placeholder="PRJ-AUTO-2026-01"
            />
            <VortexInput
              label="Nombre del Proyecto *"
              required
              value={prjName}
              onChange={(val) => setPrjName(val)}
              placeholder="Distribución Bajío Automotriz"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Cliente Beneficiario *"
              required
              value={prjClientName}
              onChange={(val) => setPrjClientName(val)}
              placeholder="Nissan Mexicana S.A."
            />
            <VortexInput
              label="Presupuesto Asignado ($) *"
              type="number"
              step="0.01"
              required
              value={String(prjBudget)}
              onChange={(val) => setPrjBudget(Number(val))}
            />
          </div>

          <VortexInput
            label="Gerente de Proyecto / Responsable *"
            required
            value={prjManager}
            onChange={(val) => setPrjManager(val)}
            placeholder="Ing. Carlos Mendoza"
          />

          <VortexTextarea
            label="Descripción y Alcance Operativo"
            rows={2}
            value={prjDescription}
            onChange={(val) => setPrjDescription(val)}
            placeholder={t('Alcance, corredores de entrega y especificaciones de flota dedicada...')}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsProjectModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Proyecto
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isPlacementModalOpen}
        onClose={() => setIsPlacementModalOpen(false)}
        title="Registrar Colocación de Nodriza en Concesionario"
      >
        <form onSubmit={handleCreatePlacement} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Concesionario Destino *"
              value={String(plcDealerId || (dealers[0]?.id ?? ''))}
              onChange={(val) => setPlcDealerId(Number(val))}
              options={dealers.map((d) => ({
                value: String(d.id),
                label: `${d.dealerCode} - ${d.name}`,
              }))}
            />
            <VortexInput
              label="Folio de Pedido / Embarque *"
              required
              value={plcOrderFolio}
              onChange={(val) => setPlcOrderFolio(val)}
              placeholder="ORD-AUTO-2026-001"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Placas Unidad / Nodriza *"
              required
              value={plcVehiclePlate}
              onChange={(val) => setPlcVehiclePlate(val)}
              placeholder="78-AB-9C"
            />
            <VortexInput
              label="Despachador Responsable *"
              required
              value={plcDispatcher}
              onChange={(val) => setPlcDispatcher(val)}
              placeholder="Juan Pérez"
            />
          </div>

          <VortexTextarea
            label="Notas de Colocación / Bahía Asignada"
            rows={2}
            value={plcNotes}
            onChange={(val) => setPlcNotes(val)}
            placeholder={t('Bahía 4, patio posterior de descarga...')}
          />

          <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="ghost" onClick={() => setIsPlacementModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Colocación
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
