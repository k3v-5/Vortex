import React, { useMemo } from 'react';
import { Plus, MapPin, Warehouse } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import type { useYardBayState } from './useYardBayState';
import type { useYardBayOperations } from './useYardBayOperations';
import { createMovementColumns } from './yardBayMovementColumns';
import { gateColumns, rateColumns } from './yardBayGateRateColumns';
import { YardBaySlotGrid } from './YardBaySlotGrid';
import type { YardMovementOrderDto } from '../../types/modular-engine';

interface YardBayTabsProps {
  state: ReturnType<typeof useYardBayState>;
  operations: ReturnType<typeof useYardBayOperations>;
}

export const YardBayTabs: React.FC<YardBayTabsProps> = ({ state, operations }) => {
  const { t: vt } = useVortexI18n();
  const {
    activeTab,
    slots,
    slotSearch,
    setSlotSearch,
    slotTypeFilter,
    setSlotTypeFilter,
    slotOccupancyFilter,
    setSlotOccupancyFilter,
    slotTypeOptions,
    slotOccupancyOptions,
    setShowCreateSlotModal,
    movements,
    movementSearch,
    setMovementSearch,
    movementStatusFilter,
    setMovementStatusFilter,
    movementStatusOptions,
    setShowCreateMovementModal,
    setStartMovementId,
    setStartForm,
    setCompleteMovementId,
    setCompleteForm,
    gateAccesses,
    gateSearch,
    setGateSearch,
    gateTypeFilter,
    setGateTypeFilter,
    gateTypeOptions,
    setShowCreateGateModal,
    terminals,
    setShowCreateTerminalModal,
    rates,
    setShowCreateRateModal,
  } = state;

  const {
    handleOpenAssign,
    handleReleaseSlot,
    handleCancelMovement,
  } = operations;

  const movementColumns = useMemo(
    () =>
      createMovementColumns({
        onStart: (m: YardMovementOrderDto) => {
          setStartMovementId(m.id);
          setStartForm({
            yardMuleEconomicNumber: m.yardMuleEconomicNumber || 'MULA-01',
            yardOperatorFullName: m.yardOperatorFullName || 'Operador Maniobrista',
            notes: '',
          });
        },
        onCancel: (id: number, folio: string) => handleCancelMovement(id, folio),
        onComplete: (m: YardMovementOrderDto) => {
          setCompleteMovementId(m.id);
          setCompleteForm({
            cycleDurationMinutes: 15,
            notes: 'Maniobra concluida conforme a protocolo.',
          });
        },
      }),
    [handleCancelMovement, setStartMovementId, setStartForm, setCompleteMovementId, setCompleteForm]
  );

  const filteredMovements = useMemo(() => {
    return movements.filter((m) => {
      if (!movementSearch) return true;
      const q = movementSearch.toLowerCase();
      return (
        m.movementFolio.toLowerCase().includes(q) ||
        m.unitOrTrailerIdentifier.toLowerCase().includes(q) ||
        m.originSlotCode.toLowerCase().includes(q) ||
        m.destinationSlotCode.toLowerCase().includes(q)
      );
    });
  }, [movements, movementSearch]);

  const filteredGateAccesses = useMemo(() => {
    return gateAccesses.filter((g) => {
      if (!gateSearch) return true;
      const q = gateSearch.toLowerCase();
      return (
        g.accessFolio.toLowerCase().includes(q) ||
        g.unitEconomicNumber.toLowerCase().includes(q) ||
        g.driverFullName.toLowerCase().includes(q) ||
        (g.securitySealNumber && g.securitySealNumber.toLowerCase().includes(q))
      );
    });
  }, [gateAccesses, gateSearch]);

  const filteredSlots = useMemo(() => {
    return slots.filter((s) => {
      if (!slotSearch) return true;
      const q = slotSearch.toLowerCase();
      return (
        s.slotNumber.toLowerCase().includes(q) ||
        (s.currentUnitEconomicNumber && s.currentUnitEconomicNumber.toLowerCase().includes(q)) ||
        (s.currentTrailerEconomicNumber && s.currentTrailerEconomicNumber.toLowerCase().includes(q)) ||
        (s.currentVinOrContainer && s.currentVinOrContainer.toLowerCase().includes(q))
      );
    });
  }, [slots, slotSearch]);

  return (
    <>
      {activeTab === 'slots' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="flex flex-wrap items-center gap-3 flex-1">
              <div className="w-72">
                <VortexInput
                  placeholder={vt('Buscar por cajón, unidad, remolque o VIN...')}
                  value={slotSearch}
                  onChange={setSlotSearch}
                />
              </div>

              <VortexSelect
                value={slotTypeFilter}
                onChange={setSlotTypeFilter}
                options={slotTypeOptions}
              />

              <VortexSelect
                value={slotOccupancyFilter}
                onChange={setSlotOccupancyFilter}
                options={slotOccupancyOptions}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateSlotModal(true)}
            >
              Nueva Bahía / Cajón
            </VortexButton>
          </div>

          <YardBaySlotGrid
            slots={filteredSlots}
            onAssign={handleOpenAssign}
            onRelease={handleReleaseSlot}
          />
        </div>
      )}

      {activeTab === 'movements' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="flex flex-wrap items-center gap-3 flex-1">
              <div className="w-72">
                <VortexInput
                  placeholder={vt('Buscar por folio, unidad, origen o destino...')}
                  value={movementSearch}
                  onChange={setMovementSearch}
                />
              </div>

              <VortexSelect
                value={movementStatusFilter}
                onChange={setMovementStatusFilter}
                options={movementStatusOptions}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateMovementModal(true)}
            >
              Nueva Maniobra
            </VortexButton>
          </div>

          <VortexDataTable
            columns={movementColumns}
            data={filteredMovements}
            emptyMessage="No hay órdenes de maniobra registradas."
          />
        </div>
      )}

      {activeTab === 'gate' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div className="flex flex-wrap items-center gap-3 flex-1">
              <div className="w-72">
                <VortexInput
                  placeholder={vt('Buscar por folio, tracto, remolque o chofer...')}
                  value={gateSearch}
                  onChange={setGateSearch}
                />
              </div>

              <VortexSelect
                value={gateTypeFilter}
                onChange={setGateTypeFilter}
                options={gateTypeOptions}
              />
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateGateModal(true)}
            >
              Nuevo Registro de Caseta
            </VortexButton>
          </div>

          <VortexDataTable
            columns={gateColumns}
            data={filteredGateAccesses}
            emptyMessage="No hay registros de caseta disponibles."
          />
        </div>
      )}

      {activeTab === 'terminals' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Patios Logísticos</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Configuración de terminales de transbordo, depósitos y crossdock.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateTerminalModal(true)}
            >
              Nuevo Patio Logístico
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {terminals.map((t) => (
              <div key={t.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-xs space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded">
                      {t.yardCode}
                    </span>
                    <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mt-1">{t.yardName}</h3>
                  </div>
                  <VortexStatusBadge status="success" labelOverride={t.status} />
                </div>

                <div className="text-xs text-[var(--vtx-textSecondary)] space-y-1">
                  <div className="flex items-center gap-1.5">
                    <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                    <span>{t.address}, {t.city}, {t.state}</span>
                  </div>
                  <div className="flex items-center gap-1.5">
                    <Warehouse className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                    <span>{vt('Tipo:')} {t.yardType}</span>
                  </div>
                </div>

                <div className="pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-2 gap-2 text-center">
                  <div className="p-2 bg-[var(--vtx-bgElevated)] rounded-lg">
                    <div className="text-lg font-bold text-[var(--vtx-textPrimary)]">{t.totalSlotsCapacity}</div>
                    <div className="text-[11px] text-[var(--vtx-textMuted)]">Cajones Totales</div>
                  </div>
                  <div className="p-2 bg-[var(--vtx-bgElevated)] rounded-lg">
                    <div className="text-lg font-bold text-[var(--vtx-semanticCryoText)]">{t.totalRampBaysCapacity}</div>
                    <div className="text-[11px] text-[var(--vtx-textMuted)]">Rampas de Andén</div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'rates' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
            <div>
              <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Tarifario de Maniobras de Patio</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Costos internos de operación y facturación a clientes por shunting.</p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateRateModal(true)}
            >
              Nueva Tarifa
            </VortexButton>
          </div>

          <VortexDataTable
            columns={rateColumns}
            data={rates}
            emptyMessage="No hay tarifas de maniobra registradas."
          />
        </div>
      )}
    </>
  );
};
