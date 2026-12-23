import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface ReceiptsTabProps {
  companyId: number;
  textColor: string;
  onNewReceipt: () => void;
}

export const ReceiptsTab: React.FC<ReceiptsTabProps> = ({
  companyId,
  textColor,
  onNewReceipt,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <span className="text-xs font-semibold" style={{ color: textColor }}>
          Navegador y Auditoría de Recibos de Gastos Extraordinarios
        </span>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onNewReceipt}
          icon={Plus}
        >
          Registrar Recibo
        </VortexButton>
      </div>

      <DynamicBrowserGrid
        browserKey="recibos-gastos-extraordinarios-grid"
        companyId={companyId}
      />
    </div>
  );
};
