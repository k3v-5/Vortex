import React, { useMemo } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexTabs,
  VortexEmptyState,
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  ShieldCheck,
  FileText,
  Building,
  Handshake,
  Wrench,
  Truck,
  PlusCircle,
  Search,
  MapPin,
  Phone,
} from 'lucide-react';
import type {
  FleetWarrantyClaimDto,
  RecoveredWorkshopPartDto,
} from '../../types/modular-engine';
import type { FleetWarrantyState, FleetWarrantyTab } from './useFleetWarrantyState';
import {
  policiesColumns,
  getClaimsColumns,
  agreementsColumns,
  getRecoveredPartsColumns,
  vinAssignmentsColumns,
} from './fleetWarrantyColumns';

interface FleetWarrantyTabsProps {
  state: FleetWarrantyState;
}

export const FleetWarrantyTabs: React.FC<FleetWarrantyTabsProps> = ({ state }) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    policies,
    policyFilter,
    setPolicyFilter,
    setShowPolicyModal,
    claims,
    claimFilter,
    setClaimFilter,
    setShowClaimModal,
    dealers,
    dealerFilter,
    setDealerFilter,
    setShowDealerModal,
    agreements,
    agreementFilter,
    setAgreementFilter,
    setShowAgreementModal,
    recoveredParts,
    recoveredPartFilter,
    setRecoveredPartFilter,
    setShowRecoveredPartModal,
    vinAssignments,
    vinFilter,
    setVinFilter,
    setShowVinModal,
    setSelectedClaimForSettle,
    setSettleForm,
    setShowSettleModal,
    setSelectedPartForInspect,
    setInspectForm,
    setShowInspectModal,
  } = state;

  const claimsColumns = useMemo(
    () =>
      getClaimsColumns((c: FleetWarrantyClaimDto) => {
        setSelectedClaimForSettle(c);
        setSettleForm({
          id: c.id,
          companyId: c.companyId || 1,
          approvedAmountMxn: c.totalClaimedMxn,
          status: 'APPROVED_CREDITED',
          approvalRejectionNotes: '',
        });
        setShowSettleModal(true);
      }),
    [setSelectedClaimForSettle, setSettleForm, setShowSettleModal]
  );

  const recoveredPartsColumns = useMemo(
    () =>
      getRecoveredPartsColumns((r: RecoveredWorkshopPartDto) => {
        setSelectedPartForInspect(r);
        setInspectForm({
          id: r.id,
          companyId: r.companyId || 1,
          physicalCondition: 'REFURBISHED_IN_STOCK',
          qualityInspectorNotes: '',
          finalRefurbishedValueMxn: r.estimatedRefurbishedValueMxn,
          warehouseBinLocation: r.warehouseBinLocation || '',
        });
        setShowInspectModal(true);
      }),
    [setSelectedPartForInspect, setInspectForm, setShowInspectModal]
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={[
          { id: 'polizas_garantia', label: 'Pólizas de Garantía OEM', icon: ShieldCheck, badge: `${policies.length}` },
          { id: 'reclamos_garantia', label: 'Reclamos y Dictámenes OEM', icon: FileText, badge: `${claims.length}` },
          { id: 'red_distribuidores', label: 'Red de Distribuidores Autorizados', icon: Building, badge: `${dealers.length}` },
          { id: 'acuerdos_sla', label: 'Acuerdos de Servicio (SLA)', icon: Handshake, badge: `${agreements.length}` },
          { id: 'piezas_recuperadas', label: 'Refacciones y Núcleos Taller', icon: Wrench, badge: `${recoveredParts.length}` },
          { id: 'cobertura_vins', label: 'Trazabilidad por VIN', icon: Truck, badge: `${vinAssignments.length}` },
        ]}
        activeTab={activeTab}
        onChange={(tab: string) => setActiveTab(tab as FleetWarrantyTab)}
      />

      {activeTab === 'polizas_garantia' && (
        <VortexBlockShell businessRulesKey="commercial" title={t('Catálogo Maestro de Pólizas de Garantía de Fábrica')}>
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar por folio, OEM o cobertura...')}
                value={policyFilter}
                onChange={(val) => setPolicyFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowPolicyModal(true)}
              icon={PlusCircle}
            >
              Nueva Póliza OEM
            </VortexButton>
          </div>

          {policies.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron pólizas de garantía"
              description="Registre pólizas emitidas por fabricantes (Kenworth, Freightliner, International, Utility) para proteger los tractos y remolques."
              actionLabel="Registrar Póliza"
              onAction={() => setShowPolicyModal(true)}
            />
          ) : (
            <VortexDataTable columns={policiesColumns} data={policies} />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'reclamos_garantia' && (
        <VortexBlockShell title={t('Gestión de Reclamos y Dictámenes de Garantía con Fabricantes OEM')}>
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar por folio, VIN, unidad o falla...')}
                value={claimFilter}
                onChange={(val) => setClaimFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowClaimModal(true)}
              icon={PlusCircle}
            >
              Nuevo Reclamo de Garantía
            </VortexButton>
          </div>

          {claims.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron reclamos de garantía"
              description="Registre reclamos ante fallas de componentes de tren motriz o sistemas cubiertos por OEM."
              actionLabel="Nuevo Reclamo"
              onAction={() => setShowClaimModal(true)}
            />
          ) : (
            <VortexDataTable columns={claimsColumns} data={claims} />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'red_distribuidores' && (
        <VortexBlockShell title={t('Directorio Oficial de Concesionarios y Agencias Autorizadas')}>
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar distribuidor, ciudad o marca...')}
                value={dealerFilter}
                onChange={(val) => setDealerFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowDealerModal(true)}
              icon={PlusCircle}
            >
              Registrar Distribuidor
            </VortexButton>
          </div>

          {dealers.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron concesionarios autorizados"
              description="Registre agencias de servicio para soporte en carretera y validación de garantías."
              actionLabel="Nuevo Distribuidor"
              onAction={() => setShowDealerModal(true)}
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {dealers.map((d) => (
                <div
                  key={d.id}
                  className="p-4 rounded-[8px] border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-accentPrimary)]/40 transition-colors space-y-2.5"
                >
                  <div className="flex items-center justify-between">
                    <span className="font-mono font-bold text-xs text-[var(--vtx-accentPrimary)]">
                      {d.dealerCode}
                    </span>
                    <VortexStatusBadge
                      status={d.agreementStatus === 'ACTIVE' ? 'ok' : 'info'}
                      labelOverride={d.agreementStatus}
                    />
                  </div>

                  <div>
                    <h3 className="font-bold text-sm text-[var(--vtx-textPrimary)]">{d.tradeName}</h3>
                    <p className="text-[11px] text-[var(--vtx-textMuted)]">{d.legalBusinessName}</p>
                  </div>

                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] text-xs space-y-1.5 text-[var(--vtx-textSecondary)]">
                    <div className="flex items-center gap-1.5">
                      <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)] shrink-0" />
                      <span className="truncate">{d.city}, {d.stateProvince}</span>
                    </div>
                    <div className="flex items-center gap-1.5">
                      <Phone className="w-3.5 h-3.5 text-[var(--vtx-textMuted)] shrink-0" />
                      <span className="font-mono text-[11px]">{d.emergencyPhone247}</span>
                    </div>
                    <div className="flex items-center justify-between text-[11px] pt-1">
                      <span className="text-[var(--vtx-textMuted)]">Crédito Pactado:</span>
                      <span className="font-mono font-bold">${d.creditLimitMxn.toLocaleString('es-MX')} ({d.creditDays} días)</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'acuerdos_sla' && (
        <VortexBlockShell title={t('Acuerdos de Nivel de Servicio (SLA) con Talleres y Concesionarios')}>
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar acuerdo por folio o marca...')}
                value={agreementFilter}
                onChange={(val) => setAgreementFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowAgreementModal(true)}
              icon={PlusCircle}
            >
              Nuevo Acuerdo SLA
            </VortexButton>
          </div>

          {agreements.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron acuerdos de nivel de servicio"
              description="Formalice tarifas preferenciales de mano de obra y tiempos de rescate vial con sus agencias aliadas."
              actionLabel="Crear Acuerdo SLA"
              onAction={() => setShowAgreementModal(true)}
            />
          ) : (
            <VortexDataTable columns={agreementsColumns} data={agreements} />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'piezas_recuperadas' && (
        <VortexBlockShell title={t('Control de Refacciones y Núcleos (Cores) Recuperados en Taller')}>
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar por folio, no. parte o unidad...')}
                value={recoveredPartFilter}
                onChange={(val) => setRecoveredPartFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowRecoveredPartModal(true)}
              icon={PlusCircle}
            >
              Registrar Pieza Taller
            </VortexButton>
          </div>

          {recoveredParts.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron refacciones recuperadas"
              description="Registre alternadores, compresores, turbos o cascos desmontados en órdenes de servicio para reacondicionamiento o crédito OEM."
              actionLabel="Registrar Pieza"
              onAction={() => setShowRecoveredPartModal(true)}
            />
          ) : (
            <VortexDataTable columns={recoveredPartsColumns} data={recoveredParts} />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'cobertura_vins' && (
        <VortexBlockShell title="Trazabilidad de Cobertura y Garantías de Flota por VIN (ISO 3779)">
          <div className="flex flex-col md:flex-row items-center justify-between gap-3 mb-4">
            <div className="w-full md:w-80">
              <VortexInput
                icon={Search}
                placeholder={t('Buscar por VIN de 17 caracteres o unidad...')}
                value={vinFilter}
                onChange={(val) => setVinFilter(val)}
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowVinModal(true)}
              icon={PlusCircle}
            >
              Asignar Cobertura a VIN
            </VortexButton>
          </div>

          {vinAssignments.length === 0 ? (
            <VortexEmptyState
              title="No se encontraron registros de VIN"
              description="Vincule los números de serie vehiculares ISO 3779 con sus pólizas de garantía de fábrica y extendida."
              actionLabel="Asignar Cobertura"
              onAction={() => setShowVinModal(true)}
            />
          ) : (
            <VortexDataTable columns={vinAssignmentsColumns} data={vinAssignments} />
          )}
        </VortexBlockShell>
      )}
    </div>
  );
};
