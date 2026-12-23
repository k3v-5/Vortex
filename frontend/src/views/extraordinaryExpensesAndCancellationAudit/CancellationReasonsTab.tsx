import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface CancellationReasonsTabProps {
  companyId: number;
  textColor: string;
  onNewReason: () => void;
}

export const CancellationReasonsTab: React.FC<CancellationReasonsTabProps> = ({
  companyId,
  textColor,
  onNewReason,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <span className="text-xs font-semibold" style={{ color: textColor }}>
          Catálogo Canónico de Causales de Cancelación y Desautorización
        </span>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewReason}
          icon={Plus}
        >
          Nuevo Motivo
        </VortexButton>
      </div>

      <DynamicBrowserGrid
        browserKey="motivos-cancelacion-grid"
        companyId={companyId}
      />
    </div>
  );
};
