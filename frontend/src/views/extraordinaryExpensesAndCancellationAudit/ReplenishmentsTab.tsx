import React from 'react';
import { Plus, Ban } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface ReplenishmentsTabProps {
  companyId: number;
  textColor: string;
  onRequestReplenishment: () => void;
  onDisapproveReplenishment: () => void;
}

export const ReplenishmentsTab: React.FC<ReplenishmentsTabProps> = ({
  companyId,
  textColor,
  onRequestReplenishment,
  onDisapproveReplenishment,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <span className="text-xs font-semibold" style={{ color: textColor }}>
          Control de Fondos de Caja Chica y Mesa de Autorización/Desautorización
        </span>
        <div className="flex gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={onDisapproveReplenishment}
            icon={Ban}
          >
            Desautorizar Reposición
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={onRequestReplenishment}
            icon={Plus}
          >
            Solicitar Reposición
          </VortexButton>
        </div>
      </div>

      <DynamicBrowserGrid
        browserKey="movimientos-reposicion-aut-grid"
        companyId={companyId}
      />
    </div>
  );
};
