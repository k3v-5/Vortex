import React, { useState } from 'react';
import {
  RefreshCw,
  Plus,
  Layers,
  FileText,
  Boxes,
  ShieldCheck,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { IndustrialFormulasWarehouseAssemblyViewProps, IndustrialWarehouseTabId } from './types';
import { useIndustrialFormulasWarehouseData } from './useIndustrialFormulasWarehouseData';
import { useIndustrialFormulasWarehouseOperations } from './useIndustrialFormulasWarehouseOperations';
import { IndustrialFormulasWarehouseSummaryCards } from './IndustrialFormulasWarehouseSummaryCards';
import { IndustrialFormulasWarehouseTabs } from './IndustrialFormulasWarehouseTabs';
import { IndustrialFormulasWarehouseModals } from './IndustrialFormulasWarehouseModals';

export const IndustrialFormulasWarehouseAssemblyView: React.FC<IndustrialFormulasWarehouseAssemblyViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [activeTab, setActiveTab] = useState<IndustrialWarehouseTabId>('formulas');

  const data = useIndustrialFormulasWarehouseData(companyId);
  const ops = useIndustrialFormulasWarehouseOperations(data.selectedCompanyId, data.loadKpis);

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
    <PermissionGuard screenKey="Workshop.IndustrialFormulasWarehouseAssemblyManagement">
      <VortexBlockShell
        blockId="blk-industrial-formulas"
        code="WRK-04"
        title={t('Fórmulas de Transformación, Producción y Reabastecimiento de Almacén')}
        subtitle="Taller y Almacén · Gestión de Fórmulas Maestras (BOM), Órdenes de Revoltura, Kits de Ensamble y Puntos de Reorden"
        businessRulesKey="Workshop.IndustrialFormulas"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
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
              onClick={data.loadKpis}
              loading={data.loadingKpis}
              icon={RefreshCw}
            >
              
              {t('Sincronizar')}
            </VortexButton>

            {activeTab === 'formulas' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => ops.setShowFormulaModal(true)}
                icon={Plus}
              >
                Nueva Fórmula
              </VortexButton>
            )}

            {activeTab === 'revolturas' && (
              <div className="flex gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={() => ops.setShowMixModal(true)}
                  icon={Plus}
                >
                  Programar Revoltura
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={() => ops.setShowConfirmMixModal(true)}
                  icon={FileText}
                >
                  Confirmar Lote
                </VortexButton>
              </div>
            )}

            {activeTab === 'reorden' && (
              <div className="flex gap-2">
                <VortexButton
                  variant="primary"
                  size="sm"
                  onClick={ops.handleGenerateAutoRequisition}
                  icon={Layers}
                >
                  Generar Requisición Automática
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={() => ops.setShowKitModal(true)}
                  icon={Boxes}
                >
                  Nuevo Kit
                </VortexButton>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={() => ops.setShowCgiModal(true)}
                  icon={ShieldCheck}
                >
                  Tarjeta CGI
                </VortexButton>
              </div>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(data.error || (ops.actionFeedback && ops.actionFeedback.type === 'error')) && (
            <VortexErrorState
              title={t('Error en Fórmulas Industriales & Ensamble')}
              message={data.error || ops.actionFeedback?.message || ''}
              onRetry={data.loadKpis}
            />
          )}

          {ops.actionFeedback && ops.actionFeedback.type === 'success' && (
            <div
              className="p-3 rounded-lg border text-sm flex items-center justify-between"
              style={{
                backgroundColor: tokens.semanticOkBg,
                borderColor: tokens.semanticOkBorder,
                color: tokens.semanticOkText,
              }}
            >
              <span>{ops.actionFeedback.message}</span>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => ops.setActionFeedback(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <IndustrialFormulasWarehouseSummaryCards
            tokens={tokens}
            loading={data.loadingKpis}
            kpis={data.kpis}
          />

          <IndustrialFormulasWarehouseTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            selectedCompanyId={data.selectedCompanyId}
            tokens={tokens}
            onNewFormula={() => ops.setShowFormulaModal(true)}
            onProgramMix={() => ops.setShowMixModal(true)}
            onConfirmMix={() => ops.setShowConfirmMixModal(true)}
            onGenerateAutoRequisition={ops.handleGenerateAutoRequisition}
          />
        </div>

        <IndustrialFormulasWarehouseModals
          tokens={tokens}
          actionLoading={ops.actionLoading}
          showFormulaModal={ops.showFormulaModal}
          setShowFormulaModal={ops.setShowFormulaModal}
          formulaForm={ops.formulaForm}
          setFormulaForm={ops.setFormulaForm}
          handleCreateFormula={ops.handleCreateFormula}
          showMixModal={ops.showMixModal}
          setShowMixModal={ops.setShowMixModal}
          mixForm={ops.mixForm}
          setMixForm={ops.setMixForm}
          handleCreateMix={ops.handleCreateMix}
          showConfirmMixModal={ops.showConfirmMixModal}
          setShowConfirmMixModal={ops.setShowConfirmMixModal}
          confirmMixId={ops.confirmMixId}
          setConfirmMixId={ops.setConfirmMixId}
          confirmForm={ops.confirmForm}
          setConfirmForm={ops.setConfirmForm}
          handleConfirmMix={ops.handleConfirmMix}
          showKitModal={ops.showKitModal}
          setShowKitModal={ops.setShowKitModal}
          kitForm={ops.kitForm}
          setKitForm={ops.setKitForm}
          handleCreateKit={ops.handleCreateKit}
          showCgiModal={ops.showCgiModal}
          setShowCgiModal={ops.setShowCgiModal}
          cgiForm={ops.cgiForm}
          setCgiForm={ops.setCgiForm}
          handleCreateCgi={ops.handleCreateCgi}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};
