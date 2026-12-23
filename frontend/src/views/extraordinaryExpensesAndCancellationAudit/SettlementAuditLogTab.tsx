import React from 'react';
import { FileText } from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface SettlementAuditLogTabProps {
  companyId: number;
  textColor: string;
  onAddComment: () => void;
}

export const SettlementAuditLogTab: React.FC<SettlementAuditLogTabProps> = ({
  companyId,
  textColor,
  onAddComment,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <span className="text-xs font-semibold" style={{ color: textColor }}>
          Historial de Eventos de Cierre, Desautorización y Reversión de Liquidación
        </span>
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={onAddComment}
          icon={FileText}
        >
          Agregar Aclaración
        </VortexButton>
      </div>

      <DynamicBrowserGrid
        browserKey="bitacora-liquidacion-audit-grid"
        companyId={companyId}
      />
    </div>
  );
};
