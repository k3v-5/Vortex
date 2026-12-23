import React, { useState } from 'react';
import {
  Truck,
  FileText,
  Plus,
  RefreshCw,
  X,
  CheckCircle,
  AlertTriangle,
  CreditCard,
  FileCheck,
} from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { InternationalDrayageTabId, InternationalDrayageViewProps } from './types';
import { useInternationalDrayageData } from './useInternationalDrayageData';
import { useInternationalDrayageOperations } from './useInternationalDrayageOperations';
import { useInternationalDrayageColumns } from './InternationalDrayageColumns';
import { InternationalDrayageSummaryCards } from './InternationalDrayageSummaryCards';
import { InternationalDrayageTabs } from './InternationalDrayageTabs';
import { InternationalDrayageModals } from './InternationalDrayageModals';

export const InternationalDrayageView: React.FC<InternationalDrayageViewProps> = ({ companyId: initialCompanyId }) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<InternationalDrayageTabId>('trips');

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    dashboard,
    trips,
    interchanges,
    pedimentos,
    bridgeTolls,
    invoices,
    loadData
  } = useInternationalDrayageData(initialCompanyId);

  const operations = useInternationalDrayageOperations(loadData, setError, setSuccessMessage);

  const {
    tripColumns,
    interchangeColumns,
    pedimentoColumns,
    tollColumns,
    invoiceColumns
  } = useInternationalDrayageColumns({
    onOpenStatusModal: (trip) => {
      operations.setSelectedTrip(trip);
      operations.setStatusUpdate({
        newStatus: trip.tripStatus,
        reason: '',
        dodaBarcodeSat: trip.dodaBarcodeSat || '',
        cbpAceManifestNumber: trip.cbpAceManifestNumber || ''
      });
      operations.setIsStatusModalOpen(true);
    }
  });

  return (
    <PermissionGuard screenKey="Fleet.DrayagetransfertripManagement">
      <VortexBlockShell
        blockId="blk-internationaldrayage"
        code="FLT-16"
        title={t('Drayage Transfronterizo & Facturación Internacional')}
        subtitle={t('Gestión de cruces de puente internacional, convenios TIR, pedimentos SAT y CFDIs con tasa 0% IVA (Art. 29 LIVA)')}
        businessRulesKey="Fleet.InternationalDrayage"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && (
              <div className="w-80">
                <VortexSelect
                  value={String(selectedCompanyId)}
                  onChange={(val) => setSelectedCompanyId(parseInt(val, 10))}
                  options={companyOptions}
                />
              </div>
            )}
            <VortexButton
              onClick={loadData}
              variant="secondary"
              icon={RefreshCw}
              loading={loading} disabled={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
            {activeTab === 'trips' && (
              <VortexButton
                onClick={() => operations.setIsTripModalOpen(true)}
                variant="primary"
                icon={Plus}
              >
                Nuevo Cruce
              </VortexButton>
            )}
            {activeTab === 'interchanges' && (
              <VortexButton
                onClick={() => operations.setIsTirModalOpen(true)}
                variant="primary"
                icon={Plus}
              >
                Registrar TIR
              </VortexButton>
            )}
            {activeTab === 'pedimentos' && (
              <VortexButton
                onClick={() => operations.setIsPedimentoModalOpen(true)}
                variant="primary"
                icon={Plus}
              >
                Pedimento SAT
              </VortexButton>
            )}
            {activeTab === 'bridge-tolls' && (
              <VortexButton
                onClick={() => operations.setIsTollModalOpen(true)}
                variant="primary"
                icon={CreditCard}
              >
                Peaje Puente
              </VortexButton>
            )}
            {activeTab === 'invoices' && (
              <VortexButton
                onClick={() => operations.setIsInvoiceModalOpen(true)}
                variant="primary"
                icon={FileCheck}
              >
                Factura Int.
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <div className="p-4 bg-[var(--vtx-semanticCritBg)] border-l-4 border-[var(--vtx-semanticCritBorder)] rounded-md flex items-start gap-3">
              <AlertTriangle className="h-5 w-5 text-[var(--vtx-semanticCritText)] flex-shrink-0 mt-0.5" />
              <div className="flex-1 text-sm text-[var(--vtx-semanticCritText)]">{error}</div>
              <VortexButton size="xs" variant="ghost" onClick={() => setError(null)} icon={X} />
            </div>
          )}

          {successMessage && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] rounded-md flex items-start gap-3">
              <CheckCircle className="h-5 w-5 text-[var(--vtx-semanticOkText)] flex-shrink-0 mt-0.5" />
              <div className="flex-1 text-sm text-[var(--vtx-semanticOkText)]">{successMessage}</div>
              <VortexButton size="xs" variant="ghost" onClick={() => setSuccessMessage(null)} icon={X} />
            </div>
          )}

          <InternationalDrayageSummaryCards
            loading={loading}
            dashboard={dashboard}
            tripsCount={trips.length}
            bridgeTollsCount={bridgeTolls.length}
          />

          <VortexTabs
            activeTab={activeTab}
            onChange={(tab) => setActiveTab(tab as InternationalDrayageTabId)}
            tabs={[
              { id: 'trips', label: 'Cruces Transfer', icon: Truck, badge: trips.length },
              { id: 'interchanges', label: 'Convenios TIR', icon: FileCheck, badge: interchanges.length },
              { id: 'pedimentos', label: 'Pedimentos SAT', icon: FileText, badge: pedimentos.length },
              { id: 'bridge-tolls', label: 'Peajes de Puente', icon: CreditCard, badge: bridgeTolls.length },
              { id: 'invoices', label: 'Facturación Internacional', icon: FileText, badge: invoices.length },
            ]}
          />

          <InternationalDrayageTabs
            activeTab={activeTab}
            trips={trips}
            interchanges={interchanges}
            pedimentos={pedimentos}
            bridgeTolls={bridgeTolls}
            invoices={invoices}
            tripColumns={tripColumns}
            interchangeColumns={interchangeColumns}
            pedimentoColumns={pedimentoColumns}
            tollColumns={tollColumns}
            invoiceColumns={invoiceColumns}
            onOpenTripModal={() => operations.setIsTripModalOpen(true)}
            onOpenTirModal={() => operations.setIsTirModalOpen(true)}
            onOpenPedimentoModal={() => operations.setIsPedimentoModalOpen(true)}
            onOpenTollModal={() => operations.setIsTollModalOpen(true)}
            onOpenInvoiceModal={() => operations.setIsInvoiceModalOpen(true)}
          />

          <InternationalDrayageModals
            isTripModalOpen={operations.isTripModalOpen}
            setIsTripModalOpen={operations.setIsTripModalOpen}
            newTrip={operations.newTrip}
            setNewTrip={operations.setNewTrip}
            handleCreateTrip={operations.handleCreateTrip}
            isStatusModalOpen={operations.isStatusModalOpen}
            setIsStatusModalOpen={operations.setIsStatusModalOpen}
            selectedTrip={operations.selectedTrip}
            statusUpdate={operations.statusUpdate}
            setStatusUpdate={operations.setStatusUpdate}
            handleUpdateStatus={operations.handleUpdateStatus}
            isTirModalOpen={operations.isTirModalOpen}
            setIsTirModalOpen={operations.setIsTirModalOpen}
            newTir={operations.newTir}
            setNewTir={operations.setNewTir}
            handleCreateTir={operations.handleCreateTir}
            isPedimentoModalOpen={operations.isPedimentoModalOpen}
            setIsPedimentoModalOpen={operations.setIsPedimentoModalOpen}
            newPedimento={operations.newPedimento}
            setNewPedimento={operations.setNewPedimento}
            handleCreatePedimento={operations.handleCreatePedimento}
            isTollModalOpen={operations.isTollModalOpen}
            setIsTollModalOpen={operations.setIsTollModalOpen}
            newToll={operations.newToll}
            setNewToll={operations.setNewToll}
            handleRegisterToll={operations.handleRegisterToll}
            isInvoiceModalOpen={operations.isInvoiceModalOpen}
            setIsInvoiceModalOpen={operations.setIsInvoiceModalOpen}
            newInvoice={operations.newInvoice}
            setNewInvoice={operations.setNewInvoice}
            handleGenerateInvoice={operations.handleGenerateInvoice}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
