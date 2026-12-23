import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AccountingView = lazyNamedView(() => import('../views/AccountingView'), 'AccountingView');
const AccountsPayableAndVendorView = lazyNamedView(() => import('../views/AccountsPayableAndVendorView'), 'AccountsPayableAndVendorView');
const BankReconciliationAndCashFlowView = lazyNamedView(() => import('../views/BankReconciliationAndCashFlowView'), 'BankReconciliationAndCashFlowView');
const BankingAndReconciliationView = lazyNamedView(() => import('../views/BankingAndReconciliationView'), 'BankingAndReconciliationView');
const BankingTreasuryView = lazyNamedView(() => import('../views/BankingTreasuryView'), 'BankingTreasuryView');
const BeneficiaryMasterView = lazyNamedView(() => import('../views/BeneficiaryMasterView'), 'BeneficiaryMasterView');
const CollectionsAndAgingView = lazyNamedView(() => import('../views/CollectionsAndAgingView'), 'CollectionsAndAgingView');
const CostAccountingAndBudgetView = lazyNamedView(() => import('../views/CostAccountingAndBudgetView'), 'CostAccountingAndBudgetView');
const CustomerCreditAndAgingView = lazyNamedView(() => import('../views/CustomerCreditAndAgingView'), 'CustomerCreditAndAgingView');
const DirectDepositReimbursementView = lazyNamedView(() => import('../views/DirectDepositReimbursementView'), 'DirectDepositReimbursementView');
const DriverSettlementPayrollView = lazyNamedView(() => import('../views/DriverSettlementPayrollView'), 'DriverSettlementPayrollView');
const DriverSettlementView = lazyNamedView(() => import('../views/DriverSettlementView'), 'DriverSettlementView');
const ElectronicAccountingView = lazyNamedView(() => import('../views/ElectronicAccountingView'), 'ElectronicAccountingView');
const ErpAccountingAndFinancialView = lazyNamedView(() => import('../views/ErpAccountingAndFinancialView'), 'ErpAccountingAndFinancialView');
const OperationsExcellenceView = lazyNamedView(() => import('../views/OperationsExcellenceView'), 'OperationsExcellenceView');
const FinancialFactoringView = lazyNamedView(() => import('../views/FinancialFactoringView'), 'FinancialFactoringView');
const FinancialStatementsView = lazyNamedView(() => import('../views/FinancialStatementsView'), 'FinancialStatementsView');
const FuelAndDieselView = lazyNamedView(() => import('../views/FuelAndDieselView'), 'FuelAndDieselView');
const GeneralLedgerView = lazyNamedView(() => import('../views/GeneralLedgerView'), 'GeneralLedgerView');
const LegalDebtCollectionView = lazyNamedView(() => import('../views/LegalDebtCollectionView'), 'LegalDebtCollectionView');
const OperationalExpenseVerificationView = lazyNamedView(() => import('../views/OperationalExpenseVerificationView'), 'OperationalExpenseVerificationView');
const PartnerSettlementView = lazyNamedView(() => import('../views/PartnerSettlementView'), 'PartnerSettlementView');
const TreasuryAndDisabilitiesView = lazyNamedView(() => import('../views/TreasuryAndDisabilitiesView'), 'TreasuryAndDisabilitiesView');
const TreasuryAndPaymentComplementView = lazyNamedView(() => import('../views/TreasuryAndPaymentComplementView'), 'TreasuryAndPaymentComplementView');
const TripCashAdvanceView = lazyNamedView(() => import('../views/TripCashAdvanceView'), 'TripCashAdvanceView');
const TripSettlementAndFuelView = lazyNamedView(() => import('../views/TripSettlementAndFuelView'), 'TripSettlementAndFuelView');
const TripSettlementsView = lazyNamedView(() => import('../views/TripSettlementsView'), 'TripSettlementsView');
const VendorAccountsPayableView = lazyNamedView(() => import('../views/VendorAccountsPayableView'), 'VendorAccountsPayableView');

export function renderTreasuryView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'settlement':
    case 'liquidaciones':
    case 'monitor-liquidaciones-viaje':
    case 'control-cargas-diesel':
      return (
      <PermissionGuard screenKey="Treasury.TripsettlementBrowser">
      <TripSettlementAndFuelView companyId={companyId} />
      </PermissionGuard>
      );
    case 'treasury':
    case 'accounts':
    case 'Treasury.BankAccountBrowser':
      return (
      <PermissionGuard screenKey="Treasury.BankAccountBrowser">
      <TreasuryAndPaymentComplementView companyId={companyId} />
      </PermissionGuard>
      );
    case 'customer-credit':
      return (
      <PermissionGuard screenKey="Treasury.CustomerManagement">
      <CustomerCreditAndAgingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'accounts-payable':
      return (
      <PermissionGuard screenKey="Treasury.VendorinvoiceManagement">
      <AccountsPayableAndVendorView companyId={companyId} />
      </PermissionGuard>
      );
    case 'bank-reconciliation':
    case 'reconciliation':
    case 'Treasury.BankReconciliationBrowser':
      return (
      <PermissionGuard screenKey="Treasury.BankReconciliationBrowser">
      <BankReconciliationAndCashFlowView companyId={companyId} />
      </PermissionGuard>
      );
    case 'trip-settlements':
    case 'liquidaciones-viaje':
    case 'liquidaciones-operadores':
    case 'liquidaciones-socios':
    case 'settlements':
      return (
      <PermissionGuard screenKey="Treasury.PartnertripsettlementBrowser">
      <TripSettlementsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'beneficiaries':
    case 'padron-beneficiarios':
    case 'beneficiary-master':
    case 'cuentas-banco-beneficiario':
      return (
      <PermissionGuard screenKey="Treasury.BeneficiarymasterBrowser">
      <BeneficiaryMasterView companyId={companyId} />
      </PermissionGuard>
      );
    case 'vendor-payables':
    case 'cuentas-por-pagar':
    case 'facturas-proveedores':
    case 'conciliacion-cxp':
    case 'vendor-invoice-matching':
      return (
      <PermissionGuard screenKey="Treasury.VendorpayablesplitrecordManagement">
      <VendorAccountsPayableView companyId={companyId} />
      </PermissionGuard>
      );
    case 'collections-aging':
    case 'mesa-control-cobranza':
    case 'pronostico-cobranza':
    case 'aging-ar':
      return (
      <PermissionGuard screenKey="Treasury.CollectionsAndAgingManagement">
      <CollectionsAndAgingView />
      </PermissionGuard>
      );
    case 'banking-treasury':
    case 'bancos-tesoreria':
    case 'conciliacion-bancaria':
    case 'tesoreria-avanzada':
      return (
      <PermissionGuard screenKey="Treasury.BankmovementreconciliationProcess">
      <BankingTreasuryView />
      </PermissionGuard>
      );
    case 'legal-debt-collection':
    case 'cobranza-judicial':
    case 'demandas-mercantiles':
    case 'embargos-convenios':
      return (
      <PermissionGuard screenKey="Treasury.LegalDebtCollectionManagement">
      <LegalDebtCollectionView />
      </PermissionGuard>
      );
    case 'trip-cash-advances':
    case 'petty-cash':
    case 'Treasury.PettyCashFundBrowser':
    case 'anticipos-operativos':
    case 'dispersion-tesoreria':
    case 'layouts-tesoreria':
    case 'anticipos-permisionarios':
    case 'cobro-anticipos-team':
      return (
      <PermissionGuard screenKey="Treasury.PettyCashFundBrowser">
      <TripCashAdvanceView />
      </PermissionGuard>
      );
    case 'partner-settlement':
    case 'liquidacion-socios':
    case 'autorizacion-liquidaciones-socios':
    case 'liquidacion-aliados':
    case 'liquidacion-movimiento-patio':
    case 'liquidacion-amarradores':
    case 'layout-liquidaciones-socios':
      return (
      <PermissionGuard screenKey="Treasury.PartnersettlementauthorizationlogManagement">
      <PartnerSettlementView />
      </PermissionGuard>
      );
    case 'financial-factoring':
    case 'factoraje':
    case 'depositos-cliente':
    case 'aplicaciones-pago':
    case 'reporte-aplicacion-pagos':
      return (
      <PermissionGuard screenKey="Treasury.FinancialfactoringcontractManagement">
      <FinancialFactoringView />
      </PermissionGuard>
      );
    case 'direct-deposit-reimbursements':
    case 'depositos-directos':
    case 'reembolsos-ruta':
    case 'devolucion-deposito':
    case 'viaticos-adicionales':
    case 'caja-chica-layout':
      return (
      <PermissionGuard screenKey="Treasury.DirectdepositrequestManagement">
      <DirectDepositReimbursementView />
      </PermissionGuard>
      );
    case 'accounting':
      return (
      <PermissionGuard screenKey="Treasury.TrialbalanceManagement">
      <AccountingView />
      </PermissionGuard>
      );
    case 'driver-settlements':
      return (
      <PermissionGuard screenKey="Treasury.DrivertripsettlementManagement">
      <DriverSettlementView />
      </PermissionGuard>
      );
    case 'electronic-accounting':
    case 'contabilidad-electronica':
    case 'polizas-contables':
    case 'balanza-comprobacion':
      return (
      <PermissionGuard screenKey="Treasury.ElectronicAccountingManagement">
      <ElectronicAccountingView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fuel-and-diesel':
      return (
      <PermissionGuard screenKey="Treasury.FuelchargeManagement">
      <FuelAndDieselView />
      </PermissionGuard>
      );
    case 'driver-settlement-payroll':
      return (
      <PermissionGuard screenKey="Treasury.DriverpayrollsettlementBrowser">
      <DriverSettlementPayrollView />
      </PermissionGuard>
      );
    case 'banking-treasury-and-bank-reconciliation':
    case 'bancos-cuentas':
    case 'conciliacion-bancaria-avanzada':
    case 'bancos-sat-tesoreria':
      return (
      <PermissionGuard screenKey="Treasury.BankingAndReconciliationManagement">
      <BankingAndReconciliationView companyId={companyId} />
      </PermissionGuard>
      );
    case 'operational-expense-verification':
    case 'gastos-comprobar':
    case 'comprobacion-gastos':
    case 'gastos-patios':
      return (
      <PermissionGuard screenKey="Treasury.OperationalexpensevoucherManagement">
      <OperationalExpenseVerificationView />
      </PermissionGuard>
      );
    case 'financial-statements':
    case 'estados-financieros':
    case 'balance-general':
    case 'estado-resultados':
    case 'balanza-fiscal':
      return (
      <PermissionGuard screenKey="Treasury.FinancialstatementconfigurationManagement">
      <FinancialStatementsView />
      </PermissionGuard>
      );
    case 'vendor-accounts-payable-neteo':
    case 'vendor-accounts-payable':
    case 'cxp-neteo':
      return (
      <PermissionGuard screenKey="Treasury.VendorpayablesplitrecordManagement">
      <VendorAccountsPayableView companyId={companyId} />
      </PermissionGuard>
      );
    case 'general-ledger-accounting':
    case 'general-ledger':
    case 'contabilidad-polizas':
      return (
      <PermissionGuard screenKey="Treasury.AccountingjournalentryManagement">
      <GeneralLedgerView companyId={companyId} />
      </PermissionGuard>
      );
    case 'treasury-and-disabilities':
    case 'banking-treasury-transfers-manual-reconciliation-and-worker-disabilities':
    case 'tesoreria-conciliacion-incapacidades':
    case 'cuentas-bancarias-corporativas':
    case 'conciliacion-bancaria-manual':
    case 'flujo-efectivo-tesoreria':
    case 'layouts-dispersion-bancaria':
    case 'incapacidades-medicas-imss':
      return (
      <PermissionGuard screenKey="Treasury.WorkermedicaldisabilityV2Management">
      <TreasuryAndDisabilitiesView />
      </PermissionGuard>
      );
    case 'cost-accounting':
    case 'costos-presupuestos':
    case 'centros-costo':
    case 'presupuesto-anual':
    case 'metas-operativas':
    case 'razones-financieras':
    case 'pronosticos-flujo':
      return (
      <PermissionGuard screenKey="Treasury.CostAccountingAndBudgetManagement">
      <CostAccountingAndBudgetView companyId={companyId} />
      </PermissionGuard>
      );
    case 'erp-accounting':
    case 'contabilidad-sap':
    case 'periodos-contables':
    case 'polizas-en-proceso':
    case 'presupuesto-contable':
    case 'transferencias-interbancarias':
    case 'cortes-tarjetas':
      return (
      <PermissionGuard screenKey="Treasury.LogisticsagingbalanceitemManagement">
      <ErpAccountingAndFinancialView companyId={companyId} />
      </PermissionGuard>
      );
    case 'monolith-completion':
    case 'cierre-monolito':
    case 'incidencias-operativas':
    case 'inspeccion-ctpat':
    case 'evidencias-digitales':
    case 'ayuda-sistema':
      return (
      <PermissionGuard screenKey="Treasury.ExpenseconsolidatedbatchV2Browser">
      <OperationsExcellenceView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
