import { VortexStatusBadge } from '../../components/vortex';
import {
  CafeteriaMealTicketDto,
  OperatorAnnualSocialSecurityDeductionDto,
} from './employeeSavingsAndCafeteriaTypes';

export function getMealTicketColumns() {
  return [
    {
      header: 'Folio',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{t.ticketFolio}</span>
      ),
    },
    {
      header: 'Token QR',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{t.ticketToken}</span>
      ),
    },
    {
      header: 'Comensal',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{t.employeeFullName || 'Comensal Externo'}</span>
      ),
    },
    {
      header: 'Menú / Platillo',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="text-[var(--vtx-textPrimary)]">{t.menuItemName} (x{t.quantity})</span>
      ),
    },
    {
      header: 'Costo Total',
      accessor: (t: CafeteriaMealTicketDto) => `$${t.totalCost.toFixed(2)}`,
    },
    {
      header: 'Subsidio Empresa',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="text-[var(--vtx-semanticOkText)]">${t.companySubsidyAmount.toFixed(2)}</span>
      ),
    },
    {
      header: 'Cargo Nómina',
      accessor: (t: CafeteriaMealTicketDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">${t.employeePayrollDeductionAmount.toFixed(2)}</span>
      ),
    },
    {
      header: 'Exento IMSS',
      accessor: (t: CafeteriaMealTicketDto) => (
        <VortexStatusBadge status={t.meetsImssExemptionRule ? 'EXENTO_UMA' : 'INTEGRA_SBC'} />
      ),
    },
    {
      header: 'Estatus',
      accessor: (t: CafeteriaMealTicketDto) => (
        <VortexStatusBadge status={t.status} />
      ),
    },
  ];
}

export function getAnnualDeductionColumns() {
  return [
    {
      header: 'Ejercicio',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-bold text-[var(--vtx-textPrimary)]">{d.fiscalYear}</span>
      ),
    },
    {
      header: 'Operador',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-medium text-[var(--vtx-textPrimary)]">{d.employeeFullName} ({d.employeeNumber})</span>
      ),
    },
    {
      header: 'NSS',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-mono text-xs text-[var(--vtx-textSecondary)]">{d.socialSecurityNumber}</span>
      ),
    },
    {
      header: 'SBC Diario',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => `$${d.dailyIntegratedWageSbc.toFixed(2)}`,
    },
    {
      header: 'Deducción IMSS',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="text-[var(--vtx-semanticCritText)]">${d.totalImssWorkerDeduction.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Retención Infonavit',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="text-[var(--vtx-semanticWarnText)]">${d.totalInfonavitRetention.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Ahorro Fondo',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-medium text-[var(--vtx-semanticOkText)]">${d.totalSavingsContributionsEmployer.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Subsidio Comedor',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">${d.totalCafeteriaSubsidiesEmployer.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Beneficio Neto Previsión',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">${d.totalNetPrevisionSocialBenefit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
      ),
    },
    {
      header: 'Estatus',
      accessor: (d: OperatorAnnualSocialSecurityDeductionDto) => (
        <VortexStatusBadge status={d.conciliationStatus} />
      ),
    },
  ];
}
