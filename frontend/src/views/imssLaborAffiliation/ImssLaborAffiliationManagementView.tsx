import {
  VortexButton,
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  RefreshCw,
  Plus,
  Send,
  Building,
} from 'lucide-react';
import { ImssLaborAffiliationManagementViewProps } from './imssLaborAffiliationTypes';
import { useImssLaborAffiliationData } from './useImssLaborAffiliationData';
import { useImssLaborAffiliationOperations } from './useImssLaborAffiliationOperations';
import { useMovementColumns, useDisabilityColumns } from './imssLaborAffiliationColumns';
import {
  useSalaryCategoryColumns,
  useDeductionColumns,
  useGroupRuleColumns,
  useAlimonyColumns,
} from './imssLaborAffiliationCategoriesColumns';
import { ImssLaborAffiliationSummaryCards } from './ImssLaborAffiliationSummaryCards';
import { ImssLaborAffiliationTabs } from './ImssLaborAffiliationTabs';
import { ImssAffiliationAndDisabilityModals } from './ImssAffiliationAndDisabilityModals';
import { ImssCategoryAndAlimonyModals } from './ImssCategoryAndAlimonyModals';

export function ImssLaborAffiliationManagementView({
  companyId,
}: ImssLaborAffiliationManagementViewProps) {
  const { t } = useVortexI18n();
  const data = useImssLaborAffiliationData(companyId);
  const ops = useImssLaborAffiliationOperations(data.loadData, data.setError);

  const movementColumns = useMovementColumns(
    ops.selectedMovementIds,
    ops.setSelectedMovementIds,
    data.filteredMovements
  );

  const disabilityColumns = useDisabilityColumns((d) => {
    ops.setSelectedDisability(d);
    ops.setIsAuditModalOpen(true);
  });

  const salaryCategoryColumns = useSalaryCategoryColumns();
  const deductionColumns = useDeductionColumns();
  const groupRuleColumns = useGroupRuleColumns();
  const alimonyColumns = useAlimonyColumns();

  const dynamicCompanyOptions = data.availableCompanies?.map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  })) || [
    { value: String(data.selectedCompanyId), label: `Empresa ${data.selectedCompanyId}` },
  ];

  const currentCompanyName =
    data.availableCompanies?.find((c) => c.id === data.selectedCompanyId)?.name ||
    `Empresa ${data.selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Payroll.ImssLaborAffiliationManagementManagement">
      <VortexBlockShell
        blockId="blk-imsslaboraffiliationmanagement"
        code="PAY-11"
        title={t('Afiliación IMSS, Incapacidades y Pensiones')}
        subtitle="Nómina y Relaciones Laborales · Movimientos Afiliatorios IDSE, Tabuladores Salariales, Incapacidades Médicas y Pensiones Alimenticias"
        businessRulesKey="Payroll.ImssLaborAffiliationManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {data.isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.selectedCompanyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {currentCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {data.activeTab === 'movements' && (
              <>
                {ops.selectedMovementIds.length > 0 && (
                  <VortexButton
                    variant="secondary"
                    size="sm"
                    onClick={ops.handleGenerateIdseBatch}
                    icon={Send}
                  >
                    Generar Lote IDSE ({ops.selectedMovementIds.length})
                  </VortexButton>
                )}
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => ops.setIsMovementModalOpen(true)}
                  icon={Plus}
                >
                  Nuevo Movimiento
                </VortexButton>
              </>
            )}

            {data.activeTab === 'disabilities' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setIsDisabilityModalOpen(true)}
                icon={Plus}
              >
                Registrar Incapacidad
              </VortexButton>
            )}

            {data.activeTab === 'salaryCategories' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setIsCategoryModalOpen(true)}
                icon={Plus}
              >
                Nueva Categoría
              </VortexButton>
            )}

            {data.activeTab === 'alimony' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setIsAlimonyModalOpen(true)}
                icon={Plus}
              >
                Nuevo Mandato Judicial
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Afiliación IMSS & Relaciones Laborales')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}

          <ImssLaborAffiliationSummaryCards
            summary={data.summary}
            movements={data.movements}
            disabilities={data.disabilities}
            salaryCategories={data.salaryCategories}
            alimonyOrders={data.alimonyOrders}
          />

          <div className="flex items-center gap-4">
            <div className="flex-1">
              <VortexInput
                placeholder={t('Buscar por trabajador, NSS, folio o categoría...')}
                value={data.searchFilter}
                onChange={(val) => data.setSearchFilter(val)}
              />
            </div>
          </div>

          <ImssLaborAffiliationTabs
            activeTab={data.activeTab}
            setActiveTab={data.setActiveTab}
            movementsCount={data.movements.length}
            disabilitiesCount={data.disabilities.length}
            salaryCategoriesCount={data.salaryCategories.length}
            deductionsCount={data.deductions.length + data.groupRules.length}
            alimonyCount={data.alimonyOrders.length}
            isLoading={data.isLoading}
            filteredMovements={data.filteredMovements}
            movementColumns={movementColumns}
            filteredDisabilities={data.filteredDisabilities}
            disabilityColumns={disabilityColumns}
            filteredCategories={data.filteredCategories}
            salaryCategoryColumns={salaryCategoryColumns}
            deductions={data.deductions}
            deductionColumns={deductionColumns}
            groupRules={data.groupRules}
            groupRuleColumns={groupRuleColumns}
            filteredAlimony={data.filteredAlimony}
            alimonyColumns={alimonyColumns}
          />

          <ImssAffiliationAndDisabilityModals
            isMovementModalOpen={ops.isMovementModalOpen}
            setIsMovementModalOpen={ops.setIsMovementModalOpen}
            movementForm={ops.movementForm}
            setMovementForm={ops.setMovementForm}
            handleCreateMovement={ops.handleCreateMovement}
            isDisabilityModalOpen={ops.isDisabilityModalOpen}
            setIsDisabilityModalOpen={ops.setIsDisabilityModalOpen}
            disabilityForm={ops.disabilityForm}
            setDisabilityForm={ops.setDisabilityForm}
            handleCreateDisability={ops.handleCreateDisability}
            isAuditModalOpen={ops.isAuditModalOpen}
            setIsAuditModalOpen={ops.setIsAuditModalOpen}
            selectedDisability={ops.selectedDisability}
            handleAuditDisability={ops.handleAuditDisability}
          />

          <ImssCategoryAndAlimonyModals
            isCategoryModalOpen={ops.isCategoryModalOpen}
            setIsCategoryModalOpen={ops.setIsCategoryModalOpen}
            categoryForm={ops.categoryForm}
            setCategoryForm={ops.setCategoryForm}
            handleCreateCategory={ops.handleCreateCategory}
            isAlimonyModalOpen={ops.isAlimonyModalOpen}
            setIsAlimonyModalOpen={ops.setIsAlimonyModalOpen}
            alimonyForm={ops.alimonyForm}
            setAlimonyForm={ops.setAlimonyForm}
            handleCreateAlimony={ops.handleCreateAlimony}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
}
