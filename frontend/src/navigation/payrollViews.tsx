import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const DriverSettlementView = lazyNamedView(() => import('../views/DriverSettlementView'), 'DriverSettlementView');
const EmployeeDiningView = lazyNamedView(() => import('../views/EmployeeDiningView'), 'EmployeeDiningView');
const EmployeePersonalLoanView = lazyNamedView(() => import('../views/EmployeePersonalLoanView'), 'EmployeePersonalLoanView');
const EmployeeSavingsAndCafeteriaView = lazyNamedView(() => import('../views/EmployeeSavingsAndCafeteriaView'), 'EmployeeSavingsAndCafeteriaView');
const EmployeeSavingsFundView = lazyNamedView(() => import('../views/EmployeeSavingsFundView'), 'EmployeeSavingsFundView');
const EmployeeSeveranceView = lazyNamedView(() => import('../views/EmployeeSeveranceView'), 'EmployeeSeveranceView');
const EmployeeSocialSecurityView = lazyNamedView(() => import('../views/EmployeeSocialSecurityView'), 'EmployeeSocialSecurityView');
const EmployeesAndPayrollView = lazyNamedView(() => import('../views/EmployeesAndPayrollView'), 'EmployeesAndPayrollView');
const ImssIdseAndUserSecurityView = lazyNamedView(() => import('../views/ImssIdseAndUserSecurityView'), 'ImssIdseAndUserSecurityView');
const ImssLaborAffiliationManagementView = lazyNamedView(() => import('../views/ImssLaborAffiliationManagementView'), 'ImssLaborAffiliationManagementView');
const OccupationalHealthView = lazyNamedView(() => import('../views/OccupationalHealthView'), 'OccupationalHealthView');
const PayrollCompensationManagementView = lazyNamedView(() => import('../views/PayrollCompensationManagementView'), 'PayrollCompensationManagementView');
const PayrollExecutionView = lazyNamedView(() => import('../views/PayrollExecutionView'), 'PayrollExecutionView');
const PayrollFiscalAndSocialSecurityView = lazyNamedView(() => import('../views/PayrollFiscalAndSocialSecurityView'), 'PayrollFiscalAndSocialSecurityView');
const PayrollIncidentsAndAdjustmentsView = lazyNamedView(() => import('../views/PayrollIncidentsAndAdjustmentsView'), 'PayrollIncidentsAndAdjustmentsView');
const PayrollManagementView = lazyNamedView(() => import('../views/PayrollManagementView'), 'PayrollManagementView');
const PayrollRunsAndTaxAuditView = lazyNamedView(() => import('../views/PayrollRunsAndTaxAuditView'), 'PayrollRunsAndTaxAuditView');
const ProfitSharingView = lazyNamedView(() => import('../views/ProfitSharingView'), 'ProfitSharingView');
const SeveranceSettlementsView = lazyNamedView(() => import('../views/SeveranceSettlementsView'), 'SeveranceSettlementsView');
const SpecializedOperationsPayrollView = lazyNamedView(() => import('../views/SpecializedOperationsPayrollView'), 'SpecializedOperationsPayrollView');
const SpecializedPayrollAndTaxView = lazyNamedView(() => import('../views/SpecializedPayrollAndTaxView'), 'SpecializedPayrollAndTaxView');
const WorkAreasView = lazyNamedView(() => import('../views/WorkAreasView'), 'WorkAreasView');
const WorkforceAttendanceView = lazyNamedView(() => import('../views/WorkforceAttendanceView'), 'WorkforceAttendanceView');
const WorkforceMasterView = lazyNamedView(() => import('../views/WorkforceMasterView'), 'WorkforceMasterView');

export function renderPayrollView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'payroll':
    case 'nomina':
    case 'empleados':
    case 'employees':
    case 'Payroll.EmployeeBrowser':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeBrowser">
      <EmployeesAndPayrollView companyId={companyId} />
      </PermissionGuard>
      );
    case 'payroll-execution':
      return (
      <PermissionGuard screenKey="Payroll.PayrollreceiptManagement">
      <PayrollExecutionView />
      </PermissionGuard>
      );
    case 'payroll-engine':
    case 'nomina-cfdi':
    case 'recibos-nomina':
      return (
      <PermissionGuard screenKey="Payroll.PayrollenginereceiptManagement">
      <PayrollManagementView />
      </PermissionGuard>
      );
    case 'occupational-health':
      return (
      <PermissionGuard screenKey="Payroll.OccupationalHealthManagement">
      <OccupationalHealthView companyId={companyId} />
      </PermissionGuard>
      );
    case 'employee-savings-fund':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeSavingsFundManagement">
      <EmployeeSavingsFundView />
      </PermissionGuard>
      );
    case 'employee-severance-and-settlements':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeSeveranceManagement">
      <EmployeeSeveranceView companyId={companyId} />
      </PermissionGuard>
      );
    case 'employee-dining-and-meal-vouchers':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeDiningManagement">
      <EmployeeDiningView companyId={companyId} />
      </PermissionGuard>
      );
    case 'employee-social-security-and-imss':
      return (
      <PermissionGuard screenKey="Payroll.SocialsecuritymovementManagement">
      <EmployeeSocialSecurityView />
      </PermissionGuard>
      );
    case 'employee-loans-and-advances':
    case 'loans':
    case 'Payroll.EmployeePersonalLoanBrowser':
      return (
      <PermissionGuard screenKey="Payroll.EmployeePersonalLoanBrowser">
      <EmployeePersonalLoanView />
      </PermissionGuard>
      );
    case 'specialized-payroll-aguinaldo-ptu':
    case 'payroll-aguinaldo-ptu-fonacot-and-state-tax':
    case 'aguinaldos-ptu-prestaciones':
    case 'aguinaldo-ptu':
      return (
      <PermissionGuard screenKey="Payroll.SpecializedPayrollAndTaxManagement">
      <SpecializedPayrollAndTaxView companyId={companyId} />
      </PermissionGuard>
      );
    case 'payroll-fiscal-and-social-security':
    case 'tablas-fiscales-imss-sua':
    case 'fiscal-imss-sua':
      return (
      <PermissionGuard screenKey="Payroll.PayrollFiscalAndSocialSecurityManagement">
      <PayrollFiscalAndSocialSecurityView companyId={companyId} />
      </PermissionGuard>
      );
    case 'specialized-operations-payroll':
    case 'payroll-specialized-operations':
    case 'nomina-operativa-especializada':
    case 'escuelita-amarradores':
      return (
      <PermissionGuard screenKey="Payroll.SpecializedOperationsPayrollManagement">
      <SpecializedOperationsPayrollView companyId={companyId} />
      </PermissionGuard>
      );
    case 'payroll-incidents-and-adjustments':
    case 'payroll-incidents-adjustments':
    case 'incidencias-nomina-ajustes':
    case 'bonos-layouts-tesoreria':
      return (
      <PermissionGuard screenKey="Payroll.PayrollIncidentsAndAdjustmentsManagement">
      <PayrollIncidentsAndAdjustmentsView />
      </PermissionGuard>
      );
    case 'payroll-severance-settlements-and-terminations':
    case 'payroll-severance-terminations':
    case 'finiquitos-liquidaciones':
    case 'finiquitos':
    case 'bajas-trabajador':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeSeveranceManagement">
      <SeveranceSettlementsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'settlements':
    case 'Payroll.TripSettlementBrowser':
      return (
      <PermissionGuard screenKey="Payroll.TripSettlementBrowser">
      <DriverSettlementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'payroll-savings-funds-loans-and-cafeteria':
    case 'payroll-savings-cafeteria':
    case 'caja-ahorro-comedor':
    case 'caja-ahorro':
    case 'comedor-industrial':
      return (
      <PermissionGuard screenKey="Payroll.EmployeeSavingsAndCafeteriaManagement">
      <EmployeeSavingsAndCafeteriaView />
      </PermissionGuard>
      );
    case 'profit-sharing':
    case 'ptu-reparto':
    case 'provisiones-nomina':
    case 'marbetes-ptu':
    case 'nomina-ptu':
      return (
      <PermissionGuard screenKey="Payroll.ProfitsharingreceiptManagement">
      <ProfitSharingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'workforce':
    case 'workforce-management':
    case 'trabajadores':
    case 'expediente-trabajadores':
      return (
      <PermissionGuard screenKey="Payroll.WorkforceMasterManagement">
      <WorkforceMasterView companyId={companyId} />
      </PermissionGuard>
      );
    case 'work-areas':
      return (
      <PermissionGuard screenKey="Payroll.AreatrabajoManagement">
      <WorkAreasView companyId={companyId} />
      </PermissionGuard>
      );
    case 'imss-affiliation':
    case 'movimientos-afiliatorios':
    case 'incapacidades-imss':
    case 'tabulador-sueldos':
    case 'pensiones-alimenticias':
      return (
      <PermissionGuard screenKey="Payroll.ImssLaborAffiliationManagementManagement">
      <ImssLaborAffiliationManagementView />
      </PermissionGuard>
      );
    case 'payroll-compensation':
    case 'payroll-bonuses-settlements-and-deductions':
    case 'aguinaldos-fiscales':
    case 'finiquitos-laborales':
    case 'deducciones-fonacot-pension':
      return (
      <PermissionGuard screenKey="Payroll.AnnualbonusbatchManagement">
      <PayrollCompensationManagementView />
      </PermissionGuard>
      );
    case 'payroll-runs':
    case 'payroll-runs-tax-audit-and-banking-dispersal':
    case 'nomina-ordinaria':
    case 'lista-raya-timbrada':
    case 'variabilidad-imss':
    case 'confronta-infonavit':
    case 'impuestos-estatales-isn':
    case 'nomina-transfronteriza':
      return (
      <PermissionGuard screenKey="Payroll.PayrollRunsAndTaxAuditManagement">
      <PayrollRunsAndTaxAuditView />
      </PermissionGuard>
      );
    case 'imss-idse-security':
    case 'imss-idse-afiliatory-movements-and-user-security-reporting':
    case 'movimientos-afiliatorios-imss':
    case 'lotes-dispmag':
    case 'usuarios-seguridad':
      return (
      <PermissionGuard screenKey="Payroll.ImssafiliatorymovementBrowser">
      <ImssIdseAndUserSecurityView companyId={companyId} />
      </PermissionGuard>
      );
    case 'workforce-attendance':
    case 'horas-extras':
    case 'home-office':
    case 'time-off':
    case 'checadas-reloj':
    case 'deducciones-nomina':
    case 'salarios-minimos':
      return (
      <PermissionGuard screenKey="Payroll.WorkforceAttendanceManagement">
      <WorkforceAttendanceView companyId={companyId} />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
