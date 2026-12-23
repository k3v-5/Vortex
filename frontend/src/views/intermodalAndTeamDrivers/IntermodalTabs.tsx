import React from 'react';
import { IntermodalTabContainersAndForeign } from './IntermodalTabContainersAndForeign';
import { IntermodalTabMovementsAndTeams } from './IntermodalTabMovementsAndTeams';
import { IntermodalTabBrowsers } from './IntermodalTabBrowsers';
import {
  IntermodalTabId,
  IntermodalContainerDto,
  ForeignUnitInterchangeDto,
  ForeignBoxMovementDto,
  TeamDriverCrewDto,
  DollyTrailerLinkDto,
  LookupItem,
} from './types';

interface IntermodalTabsProps {
  activeTab: IntermodalTabId;
  containerSearch: string;
  setContainerSearch: (val: string) => void;
  containerStatusFilter: string;
  setContainerStatusFilter: (val: string) => void;
  filteredContainers: IntermodalContainerDto[];
  onOpenContainerModal: () => void;

  foreignUnitSearch: string;
  setForeignUnitSearch: (val: string) => void;
  filteredForeignUnits: ForeignUnitInterchangeDto[];
  onOpenForeignUnitModal: () => void;

  movementTypeFilter: string;
  setMovementTypeFilter: (val: string) => void;
  filteredMovements: ForeignBoxMovementDto[];
  onOpenMovementModal: () => void;

  teamCrews: TeamDriverCrewDto[];
  onOpenTeamCrewModal: () => void;

  dollyLinks: DollyTrailerLinkDto[];
  onOpenDollyModal: () => void;

  browserSelection: string;
  setBrowserSelection: (key: string) => void;
  selectedLookupKey: string;
  setSelectedLookupKey: (key: string) => void;
  pickedItem: LookupItem | null;
  setPickedItem: (item: LookupItem | null) => void;
  selectedCompanyId: number;
}

export const IntermodalTabs: React.FC<IntermodalTabsProps> = ({
  activeTab,
  containerSearch,
  setContainerSearch,
  containerStatusFilter,
  setContainerStatusFilter,
  filteredContainers,
  onOpenContainerModal,
  foreignUnitSearch,
  setForeignUnitSearch,
  filteredForeignUnits,
  onOpenForeignUnitModal,
  movementTypeFilter,
  setMovementTypeFilter,
  filteredMovements,
  onOpenMovementModal,
  teamCrews,
  onOpenTeamCrewModal,
  dollyLinks,
  onOpenDollyModal,
  browserSelection,
  setBrowserSelection,
  selectedLookupKey,
  setSelectedLookupKey,
  pickedItem,
  setPickedItem,
  selectedCompanyId,
}) => {
  if (activeTab === 'containers' || activeTab === 'foreign-units') {
    return (
      <IntermodalTabContainersAndForeign
        activeTab={activeTab}
        containerSearch={containerSearch}
        setContainerSearch={setContainerSearch}
        containerStatusFilter={containerStatusFilter}
        setContainerStatusFilter={setContainerStatusFilter}
        filteredContainers={filteredContainers}
        onOpenContainerModal={onOpenContainerModal}
        foreignUnitSearch={foreignUnitSearch}
        setForeignUnitSearch={setForeignUnitSearch}
        filteredForeignUnits={filteredForeignUnits}
        onOpenForeignUnitModal={onOpenForeignUnitModal}
      />
    );
  }

  if (activeTab === 'movements' || activeTab === 'team-crews' || activeTab === 'dolly-full') {
    return (
      <IntermodalTabMovementsAndTeams
        activeTab={activeTab}
        movementTypeFilter={movementTypeFilter}
        setMovementTypeFilter={setMovementTypeFilter}
        filteredMovements={filteredMovements}
        onOpenMovementModal={onOpenMovementModal}
        teamCrews={teamCrews}
        onOpenTeamCrewModal={onOpenTeamCrewModal}
        dollyLinks={dollyLinks}
        onOpenDollyModal={onOpenDollyModal}
      />
    );
  }

  return (
    <IntermodalTabBrowsers
      browserSelection={browserSelection}
      setBrowserSelection={setBrowserSelection}
      selectedLookupKey={selectedLookupKey}
      setSelectedLookupKey={setSelectedLookupKey}
      pickedItem={pickedItem}
      setPickedItem={setPickedItem}
      selectedCompanyId={selectedCompanyId}
    />
  );
};
