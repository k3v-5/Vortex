import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  ElectronicTollBoothDto,
  TollCrossingEventDto,
  TollDiscrepancyAuditDto,
  TollConcessionaireStatementDto,
} from '../types/modular-engine';
import {
  useTollAuditState,
  useTollAuditOperations,
  TollAuditTab,
  TollAuditSummaryCards,
  TollAuditCrossingsTab,
  TollAuditDiscrepanciesTab,
  TollAuditBoothsTab,
  TollAuditTagsTab,
  TollAuditStatementsTab,
  TollAuditBoothAndTagModals,
  TollAuditCrossingModals,
  TollAuditDiscrepancyAndStatementModals,
} from './tollAudit';

export interface TollAuditViewProps {
  companyId?: number;
}

const TABS = [
  { id: 'crossings', label: 'Cruces Electrónicos' },
  { id: 'discrepancies', label: 'Discrepancias & Desvíos' },
  { id: 'tags', label: 'Dispositivos TAG & Asignaciones' },
  { id: 'booths', label: 'Casetas & Tarifas' },
  { id: 'statements', label: 'Estados de Cuenta Concesionarias' },
];

export const TollAuditView: React.FC<TollAuditViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useTollAuditState();
  const ops = useTollAuditOperations(state);

  const {
    activeTab,
    setActiveTab,
    kpis,
    loading,
    errorMsg,
    successMsg,
    setSuccessMsg,
    setBoothForm,
    setEditingBooth,
    setShowBoothModal,
    setShowTagModal,
    setShowAssignModal,
    setReconcilingCrossing,
    setReconcileCrossingForm,
    setShowReconcileCrossingModal,
    setResolvingDiscrepancy,
    setResolveDiscrepancyForm,
    setShowResolveDiscrepancyModal,
    setStatementForm,
    setShowStatementModal,
    setReconcilingStatement,
    setReconcileStatementForm,
    setShowReconcileStatementModal,
  } = state;

  useEffect(() => {
    ops.loadAllData();
  }, [companyId]);

  const handleOpenReconcileCrossing = (c: TollCrossingEventDto) => {
    setReconcilingCrossing(c);
    setReconcileCrossingForm({
      crossingId: c.id,
      tripAssignmentId: c.tripAssignmentId || 0,
      tripFolio: c.tripFolio || '',
      driverId: c.driverId || 0,
      driverName: c.driverName || '',
      authorizedAxleClass: c.authorizedAxleClass || c.billedAxleClass || '',
      gpsStatus: c.gpsVerificationStatus || 'Matched',
      notes: 'Conciliación de cruce carretero contra bitácora de viaje.',
    });
    setShowReconcileCrossingModal(true);
  };

  const handleOpenResolveDiscrepancy = (d: TollDiscrepancyAuditDto) => {
    setResolvingDiscrepancy(d);
    setResolveDiscrepancyForm({
      discrepancyId: d.id,
      resolution: 'OperatorDeduction',
      settlementFolio: `DED-${Date.now().toString().slice(-6)}`,
      notes: 'Resolución de discrepancia de caseta con base en política de auditoría.',
    });
    setShowResolveDiscrepancyModal(true);
  };

  const handleOpenNewBooth = () => {
    setEditingBooth(null);
    setBoothForm({
      code: '',
      name: '',
      sctName: '',
      concessionaireProviderId: 0,
      providerName: '',
      routeType: 'Autopista Federal',
      standardAxleClass: 'T3-S2 (5 Ejes)',
      rate2Axles: 0,
      rate3Axles: 0,
      rate4Axles: 0,
      rate5Axles: 0,
      rate6Axles: 0,
      rate7Axles: 0,
      rate8Axles: 0,
      rate9Axles: 0,
      taxRate: 0.16,
      latitude: 0,
      longitude: 0,
      comments: '',
    });
    setShowBoothModal(true);
  };

  const handleEditBooth = (b: ElectronicTollBoothDto) => {
    setEditingBooth(b);
    setBoothForm({
      code: b.code,
      name: b.name,
      sctName: b.sctName,
      concessionaireProviderId: b.concessionaireProviderId,
      providerName: b.providerName,
      routeType: b.routeType,
      standardAxleClass: b.standardAxleClass,
      rate2Axles: b.rate2Axles,
      rate3Axles: b.rate3Axles,
      rate4Axles: b.rate4Axles,
      rate5Axles: b.rate5Axles,
      rate6Axles: b.rate6Axles,
      rate7Axles: b.rate7Axles,
      rate8Axles: b.rate8Axles,
      rate9Axles: b.rate9Axles,
      taxRate: b.taxRate,
      latitude: b.latitude,
      longitude: b.longitude,
      comments: b.comments || '',
    });
    setShowBoothModal(true);
  };

  const handleOpenNewStatement = () => {
    setStatementForm({
      providerId: 0,
      providerName: '',
      statementFolio: '',
      statementDateUtc: new Date().toISOString().substring(0, 10),
      invoiceUuid: '',
      totalGrossAmount: 0,
      totalVatAmount: 0,
      totalNetAmount: 0,
      crossingCount: 0,
      notes: '',
    });
    setShowStatementModal(true);
  };

  const handleOpenReconcileStatement = (s: TollConcessionaireStatementDto) => {
    setReconcilingStatement(s);
    setReconcileStatementForm({
      invoiceUuid: s.invoiceUuid || '',
      notes: `Conciliación de estado de cuenta ${s.statementFolio} contra timbrado CFDI.`,
    });
    setShowReconcileStatementModal(true);
  };

  return (
    <PermissionGuard screenKey="Fleet.ElectronictollboothManagement">
      <VortexBlockShell
        blockId="blk-tollaudit"
        code="MST-16"
        title={t('Auditoría y Conciliación de Peajes y TAGs Carreteros')}
        subtitle={t('Gobernanza Maestra y Auditoría Operativa · Auditoría IAVE/PASE/TeleVía, Validación GPS de Cruces, Discrepancias de Ejes y Conciliación Fiscal CFDI SAT')}
        businessRulesKey="Master.TollAudit"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            onClick={ops.loadAllData}
            disabled={loading}
            variant="secondary"
            size="sm"
          >
            <RefreshCw className={`w-3.5 h-3.5 mr-1.5 ${loading ? 'animate-spin' : ''}`} />
            {loading ? 'Sincronizando...' : 'Refrescar'}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {errorMsg && (
            <VortexErrorState
              title={t('Error de Auditoría')}
              message={errorMsg}
            />
          )}

          {successMsg && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] rounded-xl flex items-center justify-between">
              <div className="flex items-center gap-2">
                <span>✅</span>
                <span>{successMsg}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => setSuccessMsg(null)}>
                &times;
              </VortexButton>
            </div>
          )}

          <TollAuditSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={TABS}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as TollAuditTab)}
          />

          <div className="bg-[var(--vtx-bgSurface)] rounded-b-xl rounded-tr-xl shadow-sm border border-[var(--vtx-borderDefault)] p-6 min-h-[400px]">
            {activeTab === 'crossings' && (
              <TollAuditCrossingsTab
                state={state}
                onRefresh={ops.loadAllData}
                onOpenReconcileCrossing={handleOpenReconcileCrossing}
              />
            )}

            {activeTab === 'discrepancies' && (
              <TollAuditDiscrepanciesTab
                state={state}
                onOpenResolveDiscrepancy={handleOpenResolveDiscrepancy}
              />
            )}

            {activeTab === 'tags' && (
              <TollAuditTagsTab
                state={state}
                onOpenRegisterTag={() => setShowTagModal(true)}
                onOpenAssignTag={() => setShowAssignModal(true)}
              />
            )}

            {activeTab === 'booths' && (
              <TollAuditBoothsTab
                state={state}
                onOpenNewBooth={handleOpenNewBooth}
                onEditBooth={handleEditBooth}
              />
            )}

            {activeTab === 'statements' && (
              <TollAuditStatementsTab
                state={state}
                onOpenNewStatement={handleOpenNewStatement}
                onOpenReconcileStatement={handleOpenReconcileStatement}
              />
            )}
          </div>

          <TollAuditBoothAndTagModals
            state={state}
            onSubmitBooth={ops.handleCreateOrUpdateBooth}
            onSubmitTag={ops.handleRegisterTag}
          />

          <TollAuditCrossingModals
            state={state}
            onSubmitAssignTag={ops.handleAssignTag}
            onSubmitImportCrossings={ops.handleImportCrossings}
            onSubmitReconcileCrossing={ops.handleReconcileCrossing}
          />

          <TollAuditDiscrepancyAndStatementModals
            state={state}
            onSubmitResolveDiscrepancy={ops.handleResolveDiscrepancy}
            onSubmitCreateStatement={ops.handleCreateStatement}
            onSubmitReconcileStatement={ops.handleReconcileStatement}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
