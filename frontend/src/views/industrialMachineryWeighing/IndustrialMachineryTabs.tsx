import React from 'react';
import {
  Scale,
  Truck,
  Cpu,
  Ship,
  Trash2,
  ShieldAlert,
} from 'lucide-react';
import { VortexTabs } from '../../components/vortex';
import { IndustrialMachineryTabScaleAndCollections } from './IndustrialMachineryTabScaleAndCollections';
import { IndustrialMachineryTabEquipmentAndTransport } from './IndustrialMachineryTabEquipmentAndTransport';
import type {
  WeighingScaleTicketDto,
  MaterialCollectionOrderDto,
  IndustrialMachineryUnitDto,
  FerryCrossingTransitRecordDto,
  SanitaryLandfillHaulageUnitDto,
} from '../../types/modular-engine';
import type { IndustrialMachineryTabId } from './types';

interface IndustrialMachineryTabsProps {
  activeTab: IndustrialMachineryTabId;
  setActiveTab: (tab: IndustrialMachineryTabId) => void;
  selectedCompanyId: number;
  recentTickets: WeighingScaleTicketDto[];
  pendingCollections: MaterialCollectionOrderDto[];
  machineryUnits: IndustrialMachineryUnitDto[];
  ferryCrossings: FerryCrossingTransitRecordDto[];
  landfillUnits: SanitaryLandfillHaulageUnitDto[];
  onOpenNewTicket: () => void;
  onOpenNewCollection: () => void;
  onOpenNewMachinery: () => void;
  onOpenNewFerry: () => void;
  onOpenNewLandfill: () => void;
  onOpenCofepris: () => void;
}

export const IndustrialMachineryTabs: React.FC<IndustrialMachineryTabsProps> = ({
  activeTab,
  setActiveTab,
  selectedCompanyId,
  recentTickets,
  pendingCollections,
  machineryUnits,
  ferryCrossings,
  landfillUnits,
  onOpenNewTicket,
  onOpenNewCollection,
  onOpenNewMachinery,
  onOpenNewFerry,
  onOpenNewLandfill,
  onOpenCofepris,
}) => {
  const tabItems = [
    { id: 'ventas_bascula', label: 'Ventas en Báscula', icon: Scale, badge: 'Pesaje' },
    { id: 'pedidos_recoleccion', label: 'Recolecciones de Residuos', icon: Truck, badge: 'Logística' },
    { id: 'maquinaria_pesada', label: 'Maquinaria Pesada & Grúas', icon: Cpu, badge: 'Equipos' },
    { id: 'cruces_ferri', label: 'Cruces en Ferri', icon: Ship, badge: 'Marítimo' },
    { id: 'relleno_sanitario', label: 'Relleno Sanitario', icon: Trash2, badge: 'Disposición' },
    { id: 'regulacion_cofepris', label: 'Regulación COFEPRIS & Pipas', icon: ShieldAlert, badge: 'Sanitario' },
  ];

  return (
    <div className="space-y-6">
      <VortexTabs
        tabs={tabItems}
        activeTab={activeTab}
        onChange={(id) => setActiveTab(id as IndustrialMachineryTabId)}
      />

      {(activeTab === 'ventas_bascula' || activeTab === 'pedidos_recoleccion') && (
        <IndustrialMachineryTabScaleAndCollections
          activeTab={activeTab}
          selectedCompanyId={selectedCompanyId}
          recentTickets={recentTickets}
          pendingCollections={pendingCollections}
          onOpenNewTicket={onOpenNewTicket}
          onOpenNewCollection={onOpenNewCollection}
        />
      )}

      {(activeTab === 'maquinaria_pesada' ||
        activeTab === 'cruces_ferri' ||
        activeTab === 'relleno_sanitario' ||
        activeTab === 'regulacion_cofepris') && (
        <IndustrialMachineryTabEquipmentAndTransport
          activeTab={activeTab}
          selectedCompanyId={selectedCompanyId}
          machineryUnits={machineryUnits}
          ferryCrossings={ferryCrossings}
          landfillUnits={landfillUnits}
          onOpenNewMachinery={onOpenNewMachinery}
          onOpenNewFerry={onOpenNewFerry}
          onOpenNewLandfill={onOpenNewLandfill}
          onOpenCofepris={onOpenCofepris}
        />
      )}
    </div>
  );
};
