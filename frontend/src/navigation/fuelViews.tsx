import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';

const BulkFuelStorageView = lazyNamedView(() => import('../views/BulkFuelStorageView'), 'BulkFuelStorageView');
const FuelCardAndDieselVoucherView = lazyNamedView(() => import('../views/FuelCardAndDieselVoucherView'), 'FuelCardAndDieselVoucherView');
const FuelDieselAuditView = lazyNamedView(() => import('../views/FuelDieselAuditView'), 'FuelDieselAuditView');
const FuelDieselDispatchView = lazyNamedView(() => import('../views/FuelDieselDispatchView'), 'FuelDieselDispatchView');
const FuelManagementView = lazyNamedView(() => import('../views/FuelManagementView'), 'FuelManagementView');

export function renderFuelView(
  currentView: string,
  companyId: number,
  _setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'fuel-diesel-audit':
    case 'combustible-auditoria':
    case 'vales-diesel':
    case 'auditoria-ecm':
      return (
      <PermissionGuard screenKey="Fuel.FuelecmperformanceauditV2Report">
      <FuelDieselAuditView />
      </PermissionGuard>
      );
    case 'bulk-fuel-storage':
    case 'combustible-granel':
    case 'tanques-patio':
    case 'tanks':
    case 'Fuel.BulkStorageTankBrowser':
    case 'dispensarios-calibracion':
    case 'sat-anexo-30':
      return (
      <PermissionGuard screenKey="Fuel.BulkStorageTankBrowser">
      <BulkFuelStorageView />
      </PermissionGuard>
      );
    case 'fuel-cards-vouchers':
    case 'tarjetas-combustible':
    case 'vales-combustible':
    case 'vales-diesel-2':
    case 'conciliacion-cargas':
    case 'vales-maniobra':
      return (
      <PermissionGuard screenKey="Fuel.FuelCardAndDieselVoucherManagement">
      <FuelCardAndDieselVoucherView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fuel-management':
      return (
      <PermissionGuard screenKey="Fuel.FuelstoragetankBrowser">
      <FuelManagementView />
      </PermissionGuard>
      );
    case 'fuel-diesel-dispatch':
    case 'cargas-diesel':
    case 'dispatch':
    case 'Fuel.FuelDispatchBrowser':
    case 'vales-combustible-diesel':
    case 'conciliacion-combustible':
    case 'estaciones-diesel':
      return (
      <PermissionGuard screenKey="Fuel.FuelDispatchBrowser">
      <FuelDieselDispatchView companyId={companyId} />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
