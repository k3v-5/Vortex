import React from 'react';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface ReasonConceptMappingTabProps {
  companyId: number;
  textColor: string;
}

export const ReasonConceptMappingTab: React.FC<ReasonConceptMappingTabProps> = ({
  companyId,
  textColor,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <span className="text-xs font-semibold" style={{ color: textColor }}>
          Matriz de Homologación entre Motivos Operativos y Conceptos Contables de Gasto
        </span>
      </div>

      <DynamicBrowserGrid
        browserKey="relacion-motivo-concepto-grid"
        companyId={companyId}
      />
    </div>
  );
};
