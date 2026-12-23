import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import { GeographicAddressDto } from './types';
import { PlusCircle } from 'lucide-react';

interface AddressesAndYardsTabProps {
  addresses: GeographicAddressDto[];
  addressColumns: VortexDataTableColumn<GeographicAddressDto>[];
  onOpenAddressModal: () => void;
}

export const AddressesAndYardsTab: React.FC<AddressesAndYardsTabProps> = ({
  addresses,
  addressColumns,
  onOpenAddressModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Direcciones Georreferenciadas y Patios de Operación')}
      subtitle="Ubicación física validada, geocercas satelitales e instrucciones de acceso logístico"
      headerExtra={
        <VortexButton
          variant="primary"
          size="sm"
          icon={PlusCircle}
          onClick={onOpenAddressModal}
        >
          Nueva Dirección
        </VortexButton>
      }
    >
      <VortexDataTable
        columns={addressColumns}
        data={addresses}
        emptyMessage="No hay direcciones registradas."
      />
    </VortexBlockShell>
  );
};
