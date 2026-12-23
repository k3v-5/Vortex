import React from 'react';
import { ShieldCheck } from 'lucide-react';
import {
  VortexStatusBadge,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { DriverPayrollSettlementDto } from '../../types/modular-engine';

interface DriverSettlementPayrollSidePanelProps {
  activeSettlement: DriverPayrollSettlementDto | null;
  onOpenAddBonus: () => void;
  onOpenAddExpense: () => void;
  onOpenAuditDoc: () => void;
  onOpenAuthorize: () => void;
  onOpenRevoke: () => void;
  onOpenCancel: () => void;
}

export const DriverSettlementPayrollSidePanel: React.FC<DriverSettlementPayrollSidePanelProps> = ({
  activeSettlement,
  onOpenAddBonus,
  onOpenAddExpense,
  onOpenAuditDoc,
  onOpenAuthorize,
  onOpenRevoke,
  onOpenCancel,
}) => {
  const { t } = useVortexI18n();
  if (!activeSettlement) {
    return (
      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm">
        <div className="p-8 text-center text-[var(--vtx-textMuted)] text-xs">
          Selecciona una liquidación para ver su desglose.
        </div>
      </div>
    );
  }

  return (
    <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-sm space-y-4">
      <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-3">
        <div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Detalle de Liquidación</div>
          <div className="text-lg font-bold text-[var(--vtx-textPrimary)]">{activeSettlement.settlementFolio}</div>
        </div>
        <VortexStatusBadge status={activeSettlement.status} />
      </div>

      <div className="space-y-1.5 text-xs">
        <div className="flex justify-between text-[var(--vtx-textMuted)]">
          <span>{t('Operador:')}</span>
          <span className="text-[var(--vtx-textPrimary)] font-semibold">{activeSettlement.driverFullName}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-textMuted)]">
          <span>{t('RFC:')}</span>
          <span className="text-[var(--vtx-textSecondary)] font-mono">{activeSettlement.driverRfc}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-textMuted)]">
          <span>Tractor:</span>
          <span className="text-[var(--vtx-textPrimary)]">{activeSettlement.tractorUnitCode}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-textMuted)]">
          <span>Kms Totales:</span>
          <span className="text-[var(--vtx-textPrimary)]">{activeSettlement.totalDistanceKm} km ({activeSettlement.totalLoadedKm} cargados)</span>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] space-y-2 text-xs">
        <div className="font-semibold text-[var(--vtx-textSecondary)] text-[11px] uppercase tracking-wider">
          Desglose de Percepciones & Deducciones
        </div>
        <div className="flex justify-between text-[var(--vtx-textSecondary)]">
          <span>Sueldo Base de Viaje:</span>
          <span>${activeSettlement.tripBaseSalary.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-textSecondary)]">
          <span>Comisiones por Kilometraje:</span>
          <span>${activeSettlement.mileageCommissions.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticOkText)] font-medium">
          <span>Bonos de Rendimiento:</span>
          <span>+${activeSettlement.performanceBonuses.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticOkText)] font-medium">
          <span>Gastos Extraordinarios Reembolsables:</span>
          <span>+${activeSettlement.extraordinaryReimbursements.toFixed(2)}</span>
        </div>
        <div className="flex justify-between font-bold text-[var(--vtx-textPrimary)] border-t border-[var(--vtx-borderDefault)] pt-1">
          <span>Total Percepciones:</span>
          <span>${activeSettlement.totalPerceptions.toFixed(2)}</span>
        </div>

        <div className="flex justify-between text-[var(--vtx-semanticCritText)] pt-1">
          <span>Amortización de Anticipos:</span>
          <span>-${activeSettlement.advanceAmortizations.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
          <span>Castigo / Exceso de Diésel:</span>
          <span>-${activeSettlement.dieselExcessDeductions.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
          <span>Deducciones Patio / Daños:</span>
          <span>-${activeSettlement.yardAndDamageDeductions.toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
          <span>Préstamos y Fondo de Ahorro:</span>
          <span>-${(activeSettlement.personalLoanDeductions + activeSettlement.savingsFundDeductions).toFixed(2)}</span>
        </div>
        <div className="flex justify-between text-[var(--vtx-semanticCritText)]">
          <span>Retenciones Fiscales (ISR/IMSS):</span>
          <span>-${activeSettlement.taxWithholdings.toFixed(2)}</span>
        </div>
        <div className="flex justify-between font-bold text-[var(--vtx-semanticCritText)] border-t border-[var(--vtx-borderDefault)] pt-1">
          <span>Total Deducciones:</span>
          <span>-${activeSettlement.totalDeductions.toFixed(2)}</span>
        </div>

        <div className="flex justify-between text-sm font-bold text-[var(--vtx-textPrimary)] border-t-2 border-[var(--vtx-borderDefault)] pt-2">
          <span>Neto a Pagar:</span>
          <span className="text-[var(--vtx-semanticOkText)] font-black">${activeSettlement.netPayableAmount.toFixed(2)}</span>
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)] text-[11px] text-[var(--vtx-textMuted)] space-y-1">
        <div className="flex items-center gap-1 text-[var(--vtx-textSecondary)] font-semibold">
          <ShieldCheck className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
          <span>Folio de Autorización</span>
        </div>
        <div className="font-mono break-all text-[10px] text-[var(--vtx-textMuted)]">
          {activeSettlement.digitalSecurityHashSha256 || 'Pendiente de generación'}
        </div>
      </div>

      <div className="space-y-2 pt-2">
        <div className="grid grid-cols-2 gap-2">
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={onOpenAddBonus}
          >
            + Agregar Bono
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="xs"
            onClick={onOpenAddExpense}
          >
            + Comprobar Gasto
          </VortexButton>
        </div>

        <VortexButton
          variant="secondary"
          size="xs"
          className="w-full"
          onClick={onOpenAuditDoc}
        >
          Auditar Documentos / POD
        </VortexButton>

        <div className="flex gap-2 pt-1">
          {activeSettlement.status !== 'Authorized' && activeSettlement.status !== 'DisbursedSpei' && (
            <VortexButton
              variant="success"
              size="sm"
              className="flex-1"
              onClick={onOpenAuthorize}
            >
              
              {t('Autorizar')}
            </VortexButton>
          )}

          {activeSettlement.status === 'Authorized' && (
            <VortexButton
              variant="cryo"
              size="sm"
              className="flex-1"
              onClick={onOpenRevoke}
            >
              Revocar a Revisión
            </VortexButton>
          )}

          {activeSettlement.status !== 'Cancelled' && (
            <VortexButton
              variant="danger"
              size="sm"
              onClick={onOpenCancel}
            >
              
              {t('Cancelar')}
            </VortexButton>
          )}
        </div>
      </div>
    </div>
  );
};
