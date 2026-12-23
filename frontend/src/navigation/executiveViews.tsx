import React from 'react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { lazyNamedView } from './lazyView';
const AutomatedReportsAndBiView = lazyNamedView(() => import('../views/AutomatedReportsAndBiView'), 'AutomatedReportsAndBiView');
const CargoInsuranceView = lazyNamedView(() => import('../views/CargoInsuranceView'), 'CargoInsuranceView');
const CorporateSecurityAndUserCredentialsView = lazyNamedView(() => import('../views/CorporateSecurityAndUserCredentialsView'), 'CorporateSecurityAndUserCredentialsView');
const DashboardView = lazyNamedView(() => import('../views/DashboardView'), 'DashboardView');
const DriverShiftAndAvailabilityView = lazyNamedView(() => import('../views/DriverShiftAndAvailabilityView'), 'DriverShiftAndAvailabilityView');
const EnvironmentalEmissionsView = lazyNamedView(() => import('../views/EnvironmentalEmissionsView'), 'EnvironmentalEmissionsView');
const ExecutiveBiView = lazyNamedView(() => import('../views/ExecutiveBiView'), 'ExecutiveBiView');
const FiscalAuditView = lazyNamedView(() => import('../views/FiscalAuditView'), 'FiscalAuditView');
const IsoQualityAndComplianceView = lazyNamedView(() => import('../views/IsoQualityAndComplianceView'), 'IsoQualityAndComplianceView');
const IsoQualityDocumentView = lazyNamedView(() => import('../views/IsoQualityDocumentView'), 'IsoQualityDocumentView');
const MobileTelephonyView = lazyNamedView(() => import('../views/MobileTelephonyView'), 'MobileTelephonyView');
const NormativeComplianceView = lazyNamedView(() => import('../views/NormativeComplianceView'), 'NormativeComplianceView');
const SecurityAndRiskManagementView = lazyNamedView(() => import('../views/SecurityAndRiskManagementView'), 'SecurityAndRiskManagementView');
const SupportAndAiGovernanceDashboardView = lazyNamedView(() => import('../views/SupportAndAiGovernanceDashboardView'), 'SupportAndAiGovernanceDashboardView');
const TripInTransitAuditView = lazyNamedView(() => import('../views/TripInTransitAuditView'), 'TripInTransitAuditView');

export function renderExecutiveView(
  currentView: string,
  companyId: number,
  setCurrentView: (view: string) => void
): React.ReactNode | null {
  switch (currentView) {
    case 'dashboard':
    case 'bi-dashboard':
    case 'Executive.ExecutiveBiDashboard':
      return (
      <PermissionGuard screenKey="Executive.ExecutiveBiDashboard">
      <DashboardView onNavigate={setCurrentView} companyId={companyId} />
      </PermissionGuard>
      );
    case 'support-governance-dashboard':
      return (
      <PermissionGuard screenKey="Executive.ExecutiveBiDashboard">
      <SupportAndAiGovernanceDashboardView />
      </PermissionGuard>
      );
    case 'system-cutover':
      return (
      <PermissionGuard screenKey="Executive.ExecutiveBiDashboard">
      <DashboardView onNavigate={setCurrentView} companyId={companyId} />
      </PermissionGuard>
      );
    case 'security-risk':
      return (
      <PermissionGuard screenKey="Executive.AccidentclaimrecordManagement">
      <SecurityAndRiskManagementView />
      </PermissionGuard>
      );
    case 'driver-availability':
    case 'control-descansos-nom087':
    case 'celulas-operativas':
    case 'incidencias-operadores':
    case 'roles-turnos':
      return (
      <PermissionGuard screenKey="Executive.DriverdailyavailabilityrecordManagement">
      <DriverShiftAndAvailabilityView />
      </PermissionGuard>
      );
    case 'trip-transit-audit':
    case 'modificacion-viaje-transito':
    case 'modifica-fechas-viaje':
    case 'dispersion-viajes':
    case 'bitacora-viajes':
      return (
      <PermissionGuard screenKey="Executive.TripscheduleadjustmentManagement">
      <TripInTransitAuditView companyId={companyId} />
      </PermissionGuard>
      );
    case 'fiscal-audit':
      return (
      <PermissionGuard screenKey="Executive.FiscalreconciliationBrowser">
      <FiscalAuditView companyId={companyId} />
      </PermissionGuard>
      );
    case 'executive-bi':
      return (
      <PermissionGuard screenKey="Executive.ExecutivekpitargetBrowser">
      <ExecutiveBiView />
      </PermissionGuard>
      );
    case 'normative-compliance':
      return (
      <PermissionGuard screenKey="Executive.VehicleweightanddimensionauditBrowser">
      <NormativeComplianceView />
      </PermissionGuard>
      );
    case 'cargo-insurance':
      return (
      <PermissionGuard screenKey="Executive.VehiclecargoinsurancepolicyManagement">
      <CargoInsuranceView />
      </PermissionGuard>
      );
    case 'environmental-emissions':
      return (
      <PermissionGuard screenKey="Executive.EnvironmentalEmissionsManagement">
      <EnvironmentalEmissionsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'mobile-telephony':
      return (
      <PermissionGuard screenKey="Executive.MobileTelephonyManagement">
      <MobileTelephonyView companyId={companyId} />
      </PermissionGuard>
      );
    case 'iso-quality-documents':
    case 'quality-documents':
    case 'iso-documents':
    case 'iso-sgc':
      return (
      <PermissionGuard screenKey="Executive.IsoQualityDocumentManagement">
      <IsoQualityDocumentView />
      </PermissionGuard>
      );
    case 'iso-quality-compliance':
    case 'quality-management-iso-document-control-and-security-permissions':
    case 'calidad-iso-sgc':
    case 'boveda-documentos-iso':
    case 'permisos-seguridad-sgc':
    case 'controles-volumetricos-tanques':
    case 'geocercas-localidades-entrega':
      return (
      <PermissionGuard screenKey="Executive.IsodocumentheaderManagement">
      <IsoQualityAndComplianceView companyId={companyId} />
      </PermissionGuard>
      );
    case 'corporate-security':
    case 'seguridad-corporativa':
    case 'mi-perfil-usuario':
    case 'mensajeria-notificaciones':
    case 'repositorio-multimedia':
    case 'gobierno-accionistas':
      return (
      <PermissionGuard screenKey="Executive.UsersecuritycredentialManagement">
      <CorporateSecurityAndUserCredentialsView companyId={companyId} />
      </PermissionGuard>
      );
    case 'reportes-automaticos-bi':
    case 'reportes-automaticos':
    case 'reportes-asincronos':
    case 'bi-analytics':
    case 'tableros-graficas':
    case 'bandeja-notificaciones':
      return (
      <PermissionGuard screenKey="Executive.AutomatedReportsAndBiManagement">
      <AutomatedReportsAndBiView />
      </PermissionGuard>
      );
    default:
      return null;
  }
}
