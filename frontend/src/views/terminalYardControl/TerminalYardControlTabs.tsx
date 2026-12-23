import React, { useMemo } from 'react';
import {
  Warehouse,
  MapPin,
  ShieldCheck,
  ArrowRightLeft,
  DollarSign,
  Plus,
} from 'lucide-react';
import {
  TerminalYardFacilityDto,
  TerminalYardParkingSpotDto,
  TerminalYardGateEventDto,
  TerminalYardSpottingMovementDto,
  TerminalYardOperationExpenseDto,
  TerminalSpotOccupancyStatus,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { TerminalYardTabType } from './useTerminalYardControlState';
import {
  createFacilityColumns,
  createSpotColumns,
  createGateColumns,
} from './terminalYardControlColumns';
import {
  createSpottingColumns,
  createExpenseColumns,
} from './terminalYardControlOperationColumns';

export interface TerminalYardControlTabsProps {
  activeTab: TerminalYardTabType;
  setActiveTab: (tab: TerminalYardTabType) => void;
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  selectedSpotTypeFilter: string;
  setSelectedSpotTypeFilter: (val: string) => void;
  selectedSpotOccupancyFilter: string;
  setSelectedSpotOccupancyFilter: (val: string) => void;
  selectedGateTypeFilter: string;
  setSelectedGateTypeFilter: (val: string) => void;
  selectedMovementStatusFilter: string;
  setSelectedMovementStatusFilter: (val: string) => void;
  facilities: TerminalYardFacilityDto[];
  parkingSpots: TerminalYardParkingSpotDto[];
  gateEvents: TerminalYardGateEventDto[];
  spottingMovements: TerminalYardSpottingMovementDto[];
  expenses: TerminalYardOperationExpenseDto[];
  onSelectFacility: (facId: number) => void;
  onToggleSpotStatus: (spot: TerminalYardParkingSpotDto, nextStatus: TerminalSpotOccupancyStatus) => void;
  onShowGateDetail: (event: TerminalYardGateEventDto) => void;
  onStartSpotting: (move: TerminalYardSpottingMovementDto) => void;
  onCompleteSpotting: (move: TerminalYardSpottingMovementDto) => void;
  onExpenseForMove: (move: TerminalYardSpottingMovementDto) => void;
  onOpenFacilityModal: () => void;
  onOpenSpotModal: () => void;
  onOpenGateModal: () => void;
  onOpenSpottingModal: () => void;
  onOpenExpenseModal: () => void;
}

export const TerminalYardControlTabs: React.FC<TerminalYardControlTabsProps> = ({
  activeTab,
  setActiveTab,
  searchTerm,
  setSearchTerm,
  selectedSpotTypeFilter,
  setSelectedSpotTypeFilter,
  selectedSpotOccupancyFilter,
  setSelectedSpotOccupancyFilter,
  selectedGateTypeFilter,
  setSelectedGateTypeFilter,
  selectedMovementStatusFilter,
  setSelectedMovementStatusFilter,
  facilities,
  parkingSpots,
  gateEvents,
  spottingMovements,
  expenses,
  onSelectFacility,
  onToggleSpotStatus,
  onShowGateDetail,
  onStartSpotting,
  onCompleteSpotting,
  onExpenseForMove,
  onOpenFacilityModal,
  onOpenSpotModal,
  onOpenGateModal,
  onOpenSpottingModal,
  onOpenExpenseModal,
}) => {
  const { t } = useVortexI18n();
  const filteredFacilities = useMemo(() => {
    return facilities.filter(fac => {
      return (
        searchTerm === '' ||
        fac.code.toLowerCase().includes(searchTerm.toLowerCase()) ||
        fac.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
        fac.locationAddress.toLowerCase().includes(searchTerm.toLowerCase())
      );
    });
  }, [facilities, searchTerm]);

  const filteredSpots = useMemo(() => {
    return parkingSpots.filter(spot => {
      const matchSearch =
        searchTerm === '' ||
        spot.spotName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        spot.blockZone.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (spot.occupyingUnitNumber && spot.occupyingUnitNumber.toLowerCase().includes(searchTerm.toLowerCase())) ||
        (spot.occupyingTrailerNumber && spot.occupyingTrailerNumber.toLowerCase().includes(searchTerm.toLowerCase()));
      const matchType = selectedSpotTypeFilter === 'ALL' || spot.spotType === selectedSpotTypeFilter;
      const matchOccupancy = selectedSpotOccupancyFilter === 'ALL' || spot.occupancyStatus === selectedSpotOccupancyFilter;
      return matchSearch && matchType && matchOccupancy;
    });
  }, [parkingSpots, searchTerm, selectedSpotTypeFilter, selectedSpotOccupancyFilter]);

  const filteredGateEvents = useMemo(() => {
    return gateEvents.filter(event => {
      const matchSearch =
        searchTerm === '' ||
        event.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        event.tractorUnitNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
        event.tractorPlates.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (event.trailerNumber && event.trailerNumber.toLowerCase().includes(searchTerm.toLowerCase())) ||
        event.driverName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        event.carrierName.toLowerCase().includes(searchTerm.toLowerCase());
      const matchType = selectedGateTypeFilter === 'ALL' || event.eventType === selectedGateTypeFilter;
      return matchSearch && matchType;
    });
  }, [gateEvents, searchTerm, selectedGateTypeFilter]);

  const filteredMovements = useMemo(() => {
    return spottingMovements.filter(move => {
      const matchSearch =
        searchTerm === '' ||
        move.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        move.unitOrTrailerIdentifier.toLowerCase().includes(searchTerm.toLowerCase()) ||
        move.hostlerOperatorName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (move.spotterTruckUnitNumber && move.spotterTruckUnitNumber.toLowerCase().includes(searchTerm.toLowerCase()));
      const matchStatus = selectedMovementStatusFilter === 'ALL' || move.status === selectedMovementStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [spottingMovements, searchTerm, selectedMovementStatusFilter]);

  const filteredExpenses = useMemo(() => {
    return expenses.filter(exp => {
      return (
        searchTerm === '' ||
        exp.expenseType.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (exp.receiptOrTicketNumber && exp.receiptOrTicketNumber.toLowerCase().includes(searchTerm.toLowerCase())) ||
        (exp.authorizedBy && exp.authorizedBy.toLowerCase().includes(searchTerm.toLowerCase())) ||
        (exp.expenseDescription && exp.expenseDescription.toLowerCase().includes(searchTerm.toLowerCase()))
      );
    });
  }, [expenses, searchTerm]);

  const facilityCols = useMemo(() => createFacilityColumns(onSelectFacility), [onSelectFacility]);
  const spotCols = useMemo(() => createSpotColumns(onToggleSpotStatus), [onToggleSpotStatus]);
  const gateCols = useMemo(() => createGateColumns(onShowGateDetail), [onShowGateDetail]);
  const spottingCols = useMemo(
    () => createSpottingColumns(onStartSpotting, onCompleteSpotting, onExpenseForMove),
    [onStartSpotting, onCompleteSpotting, onExpenseForMove]
  );
  const expenseCols = useMemo(() => createExpenseColumns(), []);

  return (
    <VortexBlockShell
      title={t('Centro de Control de Patios y Bahías Operativas')}
      subtitle={t('Monitoreo de disponibilidad, accesos en caseta y movimientos de hostler')}
      code="YRD-OPS"
    >
      <VortexTabs
        activeTab={activeTab}
        onChange={(tab) => {
          setActiveTab(tab as TerminalYardTabType);
          setSearchTerm('');
        }}
        tabs={[
          { id: 'facilities', label: 'Terminales e Instalaciones', icon: Warehouse },
          { id: 'spots', label: 'Cajones y Bahías', icon: MapPin },
          { id: 'gate', label: 'Control Caseta (Gate In / Out)', icon: ShieldCheck },
          { id: 'spotting', label: 'Maniobras Hostler (Spotting)', icon: ArrowRightLeft },
          { id: 'expenses', label: 'Gastos a Comprobar', icon: DollarSign }
        ]}
      />

      <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center md:justify-between gap-3 bg-[var(--vtx-bgElevated)]">
        <div className="flex-1 max-w-md">
          <VortexInput
            value={searchTerm}
            onChange={(val) => setSearchTerm(val)}
            placeholder={t('Buscar por código, unidad, placas, operador o folio...')}
          />
        </div>

        <div className="flex flex-wrap items-center gap-2">
          {activeTab === 'facilities' && (
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onOpenFacilityModal}
              icon={Plus}
            >
              Nuevo Patio
            </VortexButton>
          )}

          {activeTab === 'spots' && (
            <>
              <VortexSelect
                value={selectedSpotTypeFilter}
                onChange={(val) => setSelectedSpotTypeFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos los Tipos de Bahía' },
                  { value: 'GeneralParking', label: 'Estacionamiento General' },
                  { value: 'TractorOnly', label: 'Solo Tractos' },
                  { value: 'TrailerOnly', label: 'Solo Remolques' },
                  { value: 'ContainerChassis', label: 'Chasis Contenedor' },
                  { value: 'StagingDock', label: 'Rampa de Andén' },
                  { value: 'MaintenanceBay', label: 'Bahía de Taller' },
                  { value: 'WashBay', label: 'Bahía de Lavado' },
                ]}
              />

              <VortexSelect
                value={selectedSpotOccupancyFilter}
                onChange={(val) => setSelectedSpotOccupancyFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos los Estatus' },
                  { value: 'Available', label: 'Disponible' },
                  { value: 'Occupied', label: 'Ocupado' },
                  { value: 'Reserved', label: 'Reservado' },
                  { value: 'BlockedMaintenance', label: 'Mantenimiento' },
                ]}
              />

              <VortexButton
                variant="secondary"
                size="sm"
                onClick={onOpenSpotModal}
                icon={Plus}
              >
                Agregar Cajón
              </VortexButton>
            </>
          )}

          {activeTab === 'gate' && (
            <>
              <VortexSelect
                value={selectedGateTypeFilter}
                onChange={(val) => setSelectedGateTypeFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos los Accesos' },
                  { value: 'GateIn', label: 'Entradas (Gate In)' },
                  { value: 'GateOut', label: 'Salidas (Gate Out)' },
                ]}
              />

              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenGateModal}
                icon={ShieldCheck}
              >
                Registrar Acceso
              </VortexButton>
            </>
          )}

          {activeTab === 'spotting' && (
            <>
              <VortexSelect
                value={selectedMovementStatusFilter}
                onChange={(val) => setSelectedMovementStatusFilter(String(val))}
                options={[
                  { value: 'ALL', label: 'Todos los Estatus' },
                  { value: 'Requested', label: 'Solicitadas' },
                  { value: 'InProgress', label: 'En Tránsito' },
                  { value: 'Completed', label: 'Completadas' },
                  { value: 'Cancelled', label: 'Canceladas' },
                ]}
              />

              <VortexButton
                variant="primary"
                size="sm"
                onClick={onOpenSpottingModal}
                icon={ArrowRightLeft}
              >
                Nueva Maniobra
              </VortexButton>
            </>
          )}

          {activeTab === 'expenses' && (
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={onOpenExpenseModal}
              icon={Plus}
            >
              Registrar Gasto
            </VortexButton>
          )}
        </div>
      </div>

      <div className="p-4">
        {activeTab === 'facilities' && (
          filteredFacilities.length === 0 ? (
            <div className="py-8">
              <VortexEmptyState
                title="No se encontraron terminales o patios registrados"
                description="Agregue una nueva instalación para comenzar a gestionar el control de accesos y andenes."
                actionLabel="Registrar Nuevo Patio"
                onAction={onOpenFacilityModal}
              />
            </div>
          ) : (
            <VortexDataTable columns={facilityCols} data={filteredFacilities} />
          )
        )}

        {activeTab === 'spots' && (
          filteredSpots.length === 0 ? (
            <div className="py-8">
              <VortexEmptyState
                title="No se encontraron bahías o cajones de estacionamiento"
                description="Configure cajones para esta terminal para habilitar el control de asignación y tiempo de estancia."
                actionLabel="Agregar Primer Cajón"
                onAction={onOpenSpotModal}
              />
            </div>
          ) : (
            <VortexDataTable columns={spotCols} data={filteredSpots} />
          )
        )}

        {activeTab === 'gate' && (
          filteredGateEvents.length === 0 ? (
            <div className="py-8">
              <VortexEmptyState
                title="No se registran eventos de acceso en caseta hoy"
                description="Haga clic en Registrar Acceso para documentar la entrada o salida de unidades con checklist de seguridad."
                actionLabel="Registrar Evento de Caseta"
                onAction={onOpenGateModal}
              />
            </div>
          ) : (
            <VortexDataTable columns={gateCols} data={filteredGateEvents} />
          )
        )}

        {activeTab === 'spotting' && (
          filteredMovements.length === 0 ? (
            <div className="py-8">
              <VortexEmptyState
                title={t('No hay maniobras de hostler registradas')}
                description="Programe un movimiento interno de reubicación o posicionamiento en rampa de andén."
                actionLabel="Programar Maniobra"
                onAction={onOpenSpottingModal}
              />
            </div>
          ) : (
            <VortexDataTable columns={spottingCols} data={filteredMovements} />
          )
        )}

        {activeTab === 'expenses' && (
          filteredExpenses.length === 0 ? (
            <div className="py-8">
              <VortexEmptyState
                title={t('No hay gastos operativos registrados')}
                description="Documente gastos de combustible de mula, sanitización o maniobra externa para su reembolso."
                actionLabel="Registrar Gasto Operativo"
                onAction={onOpenExpenseModal}
              />
            </div>
          ) : (
            <VortexDataTable columns={expenseCols} data={filteredExpenses} />
          )
        )}
      </div>
    </VortexBlockShell>
  );
};
