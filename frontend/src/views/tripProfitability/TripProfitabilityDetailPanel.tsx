import React from 'react';
import { VortexButton } from '../../components/vortex';
import { TripProfitabilityAnalysisDto } from '../../types/modular-engine';
import { FileText } from 'lucide-react';
import { getRatingBadge, getStatusBadge } from './tripProfitabilityColumns';

interface Props {
  selectedTrip: TripProfitabilityAnalysisDto;
  onClose: () => void;
}

export const TripProfitabilityDetailPanel: React.FC<Props> = ({ selectedTrip, onClose }) => {
  return (
    <div className="mt-4 p-5 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] rounded-xl space-y-4">
      <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
        <div className="flex items-center gap-2">
          <FileText className="h-5 w-5 text-[var(--vtx-semanticCryoText)]" />
          <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)]">
            Desglose de Costos Operativos & Auditoría Financiera - {selectedTrip.tripFolio}
          </h3>
          {getStatusBadge(selectedTrip.closureStatus)}
          {getRatingBadge(selectedTrip.profitabilityStatus)}
        </div>
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={onClose}
        >
          Ocultar Detalle ✕
        </VortexButton>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 text-xs">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Combustible Diésel:</span>
          <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
            ${selectedTrip.dieselFuelCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Base parametrizada</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Casetas de Peaje:</span>
          <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
            ${selectedTrip.tollCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Comprobado / IAVE</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Comisión Operador:</span>
          <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
            ${selectedTrip.driverPayrollCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Sueldo y bonos de ruta</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Mtto Proyectado:</span>
          <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
            ${selectedTrip.maintenanceProjectedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Por desgaste de km</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Gastos Administrativos:</span>
          <span className="text-base font-bold text-[var(--vtx-textPrimary)]">
            ${selectedTrip.administrativeExpensesCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Overhead corporativo</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Costo Total Operativo:</span>
          <span className="text-base font-bold text-[var(--vtx-semanticCritText)]">
            ${selectedTrip.totalOperatingCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Suma fijos + variables</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Margen de Contribución:</span>
          <span className="text-base font-bold text-[var(--vtx-semanticOkText)]">
            ${selectedTrip.contributionMargin.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Flete - Costo Operativo</span>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
          <span className="text-[var(--vtx-textMuted)] block">Firma Digital Cierre (Control):</span>
          <span className="text-[11px] font-mono text-[var(--vtx-textSecondary)] truncate block mt-1" title={selectedTrip.closingDigitalSignatureSha256 || 'Sin firma'}>
            {selectedTrip.closingDigitalSignatureSha256 ? `${selectedTrip.closingDigitalSignatureSha256.substring(0, 18)}...` : 'Pendiente de formalizar'}
          </span>
          <span className="text-[10px] text-[var(--vtx-textMuted)] block mt-0.5">Inmutabilidad operativa</span>
        </div>
      </div>

      {selectedTrip.closureNotes && (
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)] text-xs">
          <span className="font-semibold text-[var(--vtx-textSecondary)]">Notas de Cierre: </span>
          <span className="text-[var(--vtx-textMuted)]">{selectedTrip.closureNotes}</span>
        </div>
      )}
    </div>
  );
};
