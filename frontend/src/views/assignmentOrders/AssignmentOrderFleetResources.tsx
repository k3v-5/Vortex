import React from 'react';
import { ShieldCheck } from 'lucide-react';
import { LookupItem } from '../../types/modular-engine';
import { useVortexTheme } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';

export interface AssignmentOrderFleetResourcesProps {
  companyId: number;
  trailer1Number: string;
  trailer2Number: string;
  onUnitSelect: (unitId?: number) => void;
  onDriverSelect: (driverId?: number) => void;
  onTrailer1Select: (trailer: string) => void;
  onTrailer2Select: (trailer: string) => void;
}

export const AssignmentOrderFleetResources: React.FC<AssignmentOrderFleetResourcesProps> = ({
  companyId,
  trailer1Number,
  trailer2Number,
  onUnitSelect,
  onDriverSelect,
  onTrailer1Select,
  onTrailer2Select,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div
      className="p-4 rounded-[6px] border space-y-4"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      <h4
        className="font-mono font-bold uppercase tracking-wider flex items-center gap-1.5"
        style={{ color: tokens.textSecondary }}
      >
        <ShieldCheck className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
        <span>Recursos de Flota Asignados</span>
      </h4>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div>
          <LookupPicker
            lookupKey="unidades-tracto"
            label="Tractocamión / Unidad"
            companyId={companyId}
            placeholder="Seleccionar unidad disponible..."
            onSelect={(item: LookupItem | null) =>
              onUnitSelect(item ? Number(item.id) : undefined)
            }
          />
        </div>

        <div>
          <LookupPicker
            lookupKey="operadores"
            label="Operador / Conductor"
            companyId={companyId}
            placeholder="Seleccionar operador certificado..."
            onSelect={(item: LookupItem | null) =>
              onDriverSelect(item ? Number(item.id) : undefined)
            }
          />
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div>
          <LookupPicker
            lookupKey="remolques"
            label="Remolque 1 (Caja / Plataforma Principal)"
            companyId={companyId}
            value={trailer1Number}
            placeholder="Seleccionar remolque principal..."
            onSelect={(item: LookupItem | null) =>
              onTrailer1Select(item ? (item.description || item.code || item.id) : '')
            }
          />
        </div>

        <div>
          <LookupPicker
            lookupKey="remolques"
            label="Remolque 2 (Para Configuración Full)"
            companyId={companyId}
            value={trailer2Number}
            placeholder="Seleccionar segundo remolque..."
            onSelect={(item: LookupItem | null) =>
              onTrailer2Select(item ? (item.description || item.code || item.id) : '')
            }
          />
        </div>
      </div>
    </div>
  );
};
