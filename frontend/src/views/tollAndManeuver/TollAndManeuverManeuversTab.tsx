import React, { useMemo } from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import { LoadingUnloadingManeuverVoucherDto } from '../../types/modular-engine';
import { getManeuverColumns } from './tollAndManeuverColumns';

interface TollAndManeuverManeuversTabProps {
  maneuvers: LoadingUnloadingManeuverVoucherDto[];
  onOpenNewManeuverModal: () => void;
  onAuthorizeManeuver: (id: number) => void;
}

export const TollAndManeuverManeuversTab: React.FC<TollAndManeuverManeuversTabProps> = ({
  maneuvers,
  onOpenNewManeuverModal,
  onAuthorizeManeuver,
}) => {
  const columns = useMemo(
    () => getManeuverColumns(onAuthorizeManeuver),
    [onAuthorizeManeuver]
  );

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
            Vales de Maniobra & Cruces Ferroviarios Intermodales
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Carga/descarga, estiba en patio, y rampas intermodales (Ferromex / CPKC) con desglose de retención 4% IVA
          </p>
        </div>
        <VortexButton
          onClick={onOpenNewManeuverModal}
          variant="primary"
          icon={Plus}
        >
          Nuevo Vale de Maniobra
        </VortexButton>
      </div>

      <VortexDataTable<LoadingUnloadingManeuverVoucherDto>
        columns={columns}
        data={maneuvers}
        emptyText="No hay vales de maniobra emitidos."
      />
    </div>
  );
};
