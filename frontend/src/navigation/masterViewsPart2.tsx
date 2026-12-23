import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AccountingBudgetAndXmlLedgerView = lazyNamedView(() => import('../views/AccountingBudgetAndXmlLedgerView'), 'AccountingBudgetAndXmlLedgerView');
const AdvancedFreightOrdersView = lazyNamedView(() => import('../views/AdvancedFreightOrdersView'), 'AdvancedFreightOrdersView');
const AdvancedInventoryView = lazyNamedView(() => import('../views/AdvancedInventoryView'), 'AdvancedInventoryView');
const BrowsersView = lazyNamedView(() => import('../views/BrowsersView'), 'BrowsersView');
const CorporateGovernanceAndHrView = lazyNamedView(() => import('../views/CorporateGovernanceAndHrView'), 'CorporateGovernanceAndHrView');
const EmployeeToolAssignmentView = lazyNamedView(() => import('../views/EmployeeToolAssignmentView'), 'EmployeeToolAssignmentView');
const EmployeeTrainingView = lazyNamedView(() => import('../views/EmployeeTrainingView'), 'EmployeeTrainingView');
const EmployeeUniformView = lazyNamedView(() => import('../views/EmployeeUniformView'), 'EmployeeUniformView');
const EmployeeVacationView = lazyNamedView(() => import('../views/EmployeeVacationView'), 'EmployeeVacationView');
const FixedAssetAndDepreciationView = lazyNamedView(() => import('../views/FixedAssetAndDepreciationView'), 'FixedAssetAndDepreciationView');
const GeographicTerritoryView = lazyNamedView(() => import('../views/GeographicTerritoryView'), 'GeographicTerritoryView');
const IndustrialMachineryWeighingCollectionView = lazyNamedView(() => import('../views/IndustrialMachineryWeighingCollectionView'), 'IndustrialMachineryWeighingCollectionView');
const LoadPlanningAndLogisticsView = lazyNamedView(() => import('../views/LoadPlanningAndLogisticsView'), 'LoadPlanningAndLogisticsView');
const LookupsView = lazyNamedView(() => import('../views/LookupsView'), 'LookupsView');
const OccupationalHealthAndQualityView = lazyNamedView(() => import('../views/OccupationalHealthAndQualityView'), 'OccupationalHealthAndQualityView');
const SavingsAndLoansManagementView = lazyNamedView(() => import('../views/SavingsAndLoansManagementView'), 'SavingsAndLoansManagementView');
const ServiceDeskView = lazyNamedView(() => import('../views/ServiceDeskView'), 'ServiceDeskView');
const SystemAdministrationAndAccessControlView = lazyNamedView(() => import('../views/SystemAdministrationAndAccessControlView'), 'SystemAdministrationAndAccessControlView');
const TelecomMobileDeviceManagementView = lazyNamedView(() => import('../views/TelecomMobileDeviceManagementView'), 'TelecomMobileDeviceManagementView');

export function renderMasterViewPart2(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'employee-uniforms-and-ppe':
      return (
      <PermissionGuard screenKey="Master.UniformissuanceorderManagement">
      <EmployeeUniformView companyId={companyId} />
      </PermissionGuard>
      );
    case 'employee-training-and-certifications':
      return (
      <PermissionGuard screenKey="Master.TrainingcourseManagement">
      <EmployeeTrainingView />
      </PermissionGuard>
      );
    case 'employee-tools-and-equipment-assignment':
      return (
      <PermissionGuard screenKey="Master.ToolequipmentassignmentBrowser">
      <EmployeeToolAssignmentView />
      </PermissionGuard>
      );
    case 'employee-vacations-and-incidents':
      return (
      <PermissionGuard screenKey="Master.EmployeevacationrequestBrowser">
      <EmployeeVacationView />
      </PermissionGuard>
      );
    case 'accounting-budget-and-xml-ledger':
    case 'accounting-budget':
    case 'presupuesto-contabilidad':
    case 'contabilidad-electronica-sat':
      return (
      <PermissionGuard screenKey="Master.AccountingBudgetAndXmlLedgerManagement">
      <AccountingBudgetAndXmlLedgerView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fixed-assets-depreciation-and-asset-tracking':
    case 'activos-fijos-enajenacion':
    case 'fixed-assets-depreciation':
    case 'depreciacion-activos-telemetria':
      return (
      <PermissionGuard screenKey="Master.FixedAssetAndDepreciationManagement">
      <FixedAssetAndDepreciationView companyId={companyId} />
      </PermissionGuard>
      );
    case 'service-desk':
    case 'it-service-desk':
    case 'mesa-de-ayuda':
    case 'workboard-ti':
    case 'tickets-soporte':
      return (
      <PermissionGuard screenKey="Master.ServicedesktaskBrowser">
      <ServiceDeskView />
      </PermissionGuard>
      );
    case 'advanced-inventory':
    case 'almacenes-avanzados':
    case 'inventario-fisico':
    case 'traspasos-almacen':
    case 'urea':
    case 'valuacion-inventario':
    case 'kits-refacciones':
      return (
      <PermissionGuard screenKey="Master.AdvancedinventoryphysicalauditBrowser">
      <AdvancedInventoryView companyId={companyId} />
      </PermissionGuard>
      );
    case 'browsers':
      return (
      <PermissionGuard screenKey="Master.GridBrowserBrowser">
      <BrowsersView companyId={companyId} />
      </PermissionGuard>
      );
    case 'lookups':
      return (
      <PermissionGuard screenKey="Master.LookupSelectorLookup">
      <LookupsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'telecom-mobile-device-management':
    case 'telecom-and-mobile-device-management':
    case 'telecom':
    case 'mobile-devices':
      return (
      <PermissionGuard screenKey="Master.TelecomaccountManagement">
      <TelecomMobileDeviceManagementView />
      </PermissionGuard>
      );
    case 'savings-and-loans':
    case 'caja-de-ahorro':
    case 'prestamos-caja-ahorro':
    case 'apoyos-sindicales':
    case 'convenios-proveedores':
      return (
      <PermissionGuard screenKey="Master.AgreementvehiclerateManagement">
      <SavingsAndLoansManagementView />
      </PermissionGuard>
      );
    case 'advanced-freight-orders':
    case 'advanced-freight-orders-edi-sois-and-dispatch-audit':
    case 'pedidos-carga-avanzados':
    case 'integracion-edi-sois':
    case 'planes-maestros-carga':
    case 'auditoria-despacho-sin-po':
      return (
      <PermissionGuard screenKey="Master.EditransactionbatchManagement">
      <AdvancedFreightOrdersView />
      </PermissionGuard>
      );
    case 'occupational-health-quality':
    case 'occupational-health-clinical-records-training-and-workforce-assignment':
    case 'salud-ocupacional-capacitacion-talento':
    case 'historial-medico-operadores':
    case 'recetas-medicas-trabajadores':
    case 'capacitacion-laboral-stps':
    case 'requisiciones-personal-asignacion':
    case 'acuerdos-incidencias-actas':
      return (
      <PermissionGuard screenKey="Master.WorkerclinicalhistoryManagement">
      <OccupationalHealthAndQualityView />
      </PermissionGuard>
      );
    case 'load-planning':
    case 'planes-carga':
    case 'pedidos-transporte':
    case 'madrinas-patio':
    case 'rastreo-vines':
      return (
      <PermissionGuard screenKey="Master.LogisticsloadplanV3Browser">
      <LoadPlanningAndLogisticsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'geographic-territory':
    case 'catalogo-paises':
    case 'estados-sat':
    case 'municipios-demarcaciones':
    case 'codigos-postales':
    case 'corredores-rutas':
    case 'geocodificacion':
    case 'suelos-pavimento':
    case 'direcciones-georreferenciadas':
      return (
      <PermissionGuard screenKey="Master.CountryrecordManagement">
      <GeographicTerritoryView />
      </PermissionGuard>
      );
    case 'gobernanza-corporativa':
    case 'accionistas':
    case 'parametros-empresa':
    case 'companies':
    case 'Master.CompanyBrowser':
      return (
      <PermissionGuard screenKey="Master.CompanyBrowser">
      <CorporateGovernanceAndHrView />
      </PermissionGuard>
      );
    case 'tenant-rules':
    case 'Master.TenantBusinessRuleBrowser':
    case 'bases-operativas':
    case 'departamentos-puestos':
    case 'requisiciones-personal':
    case 'checklists-personal':
      return (
      <PermissionGuard screenKey="Master.TenantBusinessRuleBrowser">
      <CorporateGovernanceAndHrView />
      </PermissionGuard>
      );
    case 'system-admin':
    case 'users':
    case 'Master.UserBrowser':
    case 'administracion-sistema':
    case 'jerarquia-modulos':
    case 'perfiles-seguridad':
    case 'ponderacion-pantallas':
    case 'avisos-inicio':
    case 'auditoria-visitas':
    case 'configuracion-sistema':
      return (
      <PermissionGuard screenKey="Master.UserBrowser">
      <SystemAdministrationAndAccessControlView />
      </PermissionGuard>
      );
    case 'ventas-bascula':
    case 'registro-venta-bascula':
    case 'recolecciones':
    case 'maquinaria-pesada':
    case 'tareas-maquinaria':
    case 'cruces-ferri':
    case 'relleno-sanitario':
    case 'cofepris-pipas':
    case 'industrial-machinery':
      return (
      <PermissionGuard screenKey="Master.WeighingscaleticketrecordBrowser">
      <IndustrialMachineryWeighingCollectionView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
