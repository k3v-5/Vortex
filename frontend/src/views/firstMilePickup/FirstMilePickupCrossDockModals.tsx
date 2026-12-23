import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import type { useFirstMilePickupState } from './useFirstMilePickupState';
import type { useFirstMilePickupOperations } from './useFirstMilePickupOperations';

export interface FirstMilePickupCrossDockModalsProps {
  state: ReturnType<typeof useFirstMilePickupState>;
  ops: ReturnType<typeof useFirstMilePickupOperations>;
}

export const FirstMilePickupCrossDockModals: React.FC<FirstMilePickupCrossDockModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    showNewCrossDockModal,
    setShowNewCrossDockModal,
    showNewTariffModal,
    setShowNewTariffModal,
    cdFolio,
    setCdFolio,
    cdSourceHubName,
    setCdSourceHubName,
    cdDestHubName,
    setCdDestHubName,
    cdSortingDock,
    setCdSortingDock,
    cdOutboundDock,
    setCdOutboundDock,
    cdTotalPkgs,
    setCdTotalPkgs,
    cdTotalWeight,
    setCdTotalWeight,
    cdSupervisor,
    setCdSupervisor,
    tariffCode,
    setTariffCode,
    tariffZoneName,
    setTariffZoneName,
    tariffBaseFee,
    setTariffBaseFee,
    tariffIncWeight,
    setTariffIncWeight,
    tariffExcessPrice,
    setTariffExcessPrice,
    tariffFreeWait,
    setTariffFreeWait,
    tariffDetentionFee,
    setTariffDetentionFee,
  } = state;

  const {
    handleCreateCrossDock,
    handleCreateTariff,
  } = ops;

  return (
    <>
      {showNewCrossDockModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewCrossDockModal(false)}
          title={t('Crear Manifiesto Hub Cross-Dock')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateCrossDock} className="space-y-4">
            <VortexInput
              label="Folio Manifiesto Hub"
              required
              value={cdFolio}
              onChange={(val) => setCdFolio(val)}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Hub Origen"
                required
                value={cdSourceHubName}
                onChange={(val) => setCdSourceHubName(val)}
              />
              <VortexInput
                label="Hub Destino"
                required
                value={cdDestHubName}
                onChange={(val) => setCdDestHubName(val)}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Andén Clasificación"
                required
                value={cdSortingDock}
                onChange={(val) => setCdSortingDock(val)}
              />
              <VortexInput
                label="Andén Salida Troncal"
                required
                value={cdOutboundDock}
                onChange={(val) => setCdOutboundDock(val)}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                label="Bultos Consolidados"
                value={String(cdTotalPkgs)}
                onChange={(val) => setCdTotalPkgs(Number(val))}
              />
              <VortexInput
                type="number"
                label="Peso Consolidado (kg)"
                value={String(cdTotalWeight)}
                onChange={(val) => setCdTotalWeight(Number(val))}
              />
            </div>

            <VortexInput
              label="Supervisor Responsable de Hub"
              required
              value={cdSupervisor}
              onChange={(val) => setCdSupervisor(val)}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowNewCrossDockModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Crear Manifiesto Hub
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showNewTariffModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewTariffModal(false)}
          title={t('Crear Convenio Tarifario de Zona')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateTariff} className="space-y-4">
            <VortexInput
              label="Código de Convenio"
              required
              value={tariffCode}
              onChange={(val) => setTariffCode(val)}
            />

            <VortexInput
              label="Nombre de Zona o Cobertura"
              required
              value={tariffZoneName}
              onChange={(val) => setTariffZoneName(val)}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                type="number"
                label="Tarifa Base (MXN)"
                value={String(tariffBaseFee)}
                onChange={(val) => setTariffBaseFee(Number(val))}
              />
              <VortexInput
                type="number"
                label="Peso Base Incluido (kg)"
                value={String(tariffIncWeight)}
                onChange={(val) => setTariffIncWeight(Number(val))}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                type="number"
                label="Precio / kg Excedente"
                value={String(tariffExcessPrice)}
                onChange={(val) => setTariffExcessPrice(Number(val))}
              />
              <VortexInput
                type="number"
                label="Minutos Libres"
                value={String(tariffFreeWait)}
                onChange={(val) => setTariffFreeWait(Number(val))}
              />
              <VortexInput
                type="number"
                label="Demora / Hora"
                value={String(tariffDetentionFee)}
                onChange={(val) => setTariffDetentionFee(Number(val))}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                type="button"
                variant="secondary"
                onClick={() => setShowNewTariffModal(false)}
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
    </>
  );
};
