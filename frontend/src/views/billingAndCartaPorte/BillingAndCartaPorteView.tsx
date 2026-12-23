import React, { useMemo } from 'react';
import {
  Plus,
  RefreshCw,
  Search,
  CheckCircle,
  Activity,
  Building,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
  VortexEmptyState,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import type { BillingViewProps, BillingStatusFilter } from './types';
import { useBillingAndCartaPorteData } from './useBillingAndCartaPorteData';
import { useBillingAndCartaPorteOperations } from './useBillingAndCartaPorteOperations';
import { createBillingInvoiceColumns } from './billingInvoiceColumns';
import { BillingAndCartaPorteModals } from './BillingAndCartaPorteModals';

export const BillingAndCartaPorteView: React.FC<BillingViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const data = useBillingAndCartaPorteData(propCompanyId);
  const ops = useBillingAndCartaPorteOperations({
    companyId: data.selectedCompanyId,
    loadInvoices: data.loadInvoices,
    setErrorMsg: data.setErrorMsg,
    setSuccessMsg: data.setSuccessMsg,
  });

  const columns = useMemo(
    () =>
      createBillingInvoiceColumns({
        onOpenDetail: ops.handleOpenDetail,
        onStampInvoice: ops.handleStampInvoice,
        onViewXml: ops.handleViewXml,
        onCancelInvoice: (inv) => {
          ops.handleOpenDetail(inv.id);
          ops.setShowCancelModal(true);
        },
        onViewAcuse: ops.handleViewAcuse,
      }),
    [ops.handleOpenDetail, ops.handleStampInvoice, ops.handleViewXml, ops.handleViewAcuse, ops.setShowCancelModal]
  );

  const tabsList = [
    { id: 'TODAS', label: 'Todas las Facturas' },
    { id: 'BORRADOR', label: 'Borrador' },
    { id: 'TIMBRADO', label: 'Timbradas (SAT)' },
    { id: 'CANCELADO', label: 'Canceladas' },
    { id: 'CON_CP', label: 'Con Carta Porte' },
  ];

  return (
      <div className="space-y-6">
        <VortexBlockShell
          blockId="blk-billing-cfdi"
          code="BIL-01"
          title={t('Facturación Electrónica y Carta Porte 3.1')}
          subtitle={t('Facturación CFDI 4.0 de ingreso y traslado, complemento Carta Porte y motor de timbrado PAC')}
          businessRulesKey="Billing.CfdiInvoice"
          showBusinessRules={true}
          headerExtra={
            <div className="flex items-center gap-3 flex-wrap">
              {data.isPlatformOwner ? (
                <div className="w-80">
                  <VortexSelect
                    size="sm"
                    value={String(data.selectedCompanyId)}
                    onChange={(val) => data.handleCompanyChange(Number(val))}
                    options={data.companyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                  <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">
                    {data.companyOptions.find((c) => c.value === String(data.selectedCompanyId))?.label ||
                      `Empresa ${data.selectedCompanyId}`}
                  </span>
                </div>
              )}

              <VortexButton
                variant="secondary"
                size="sm"
                icon={Activity}
                onClick={() => ops.setShowPacConsole(true)}
              >
                Consola PAC
              </VortexButton>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => ops.setShowCreateModal(true)}
              >
                Nueva Factura CFDI
              </VortexButton>

              <VortexButton
                variant="secondary"
                size="sm"
                icon={RefreshCw}
                onClick={data.loadInvoices}
                loading={data.loading} disabled={data.loading}
              >
                
                {t('Actualizar')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-5">
            {data.errorMsg && (
              <VortexErrorState
                title={t('Error de Facturación')}
                message={data.errorMsg}
                onRetry={data.loadInvoices}
              />
            )}

            {data.successMsg && (
              <div className="p-3.5 rounded-xl border flex items-center justify-between text-xs font-medium bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
                <div className="flex items-center gap-2">
                  <CheckCircle className="w-4 h-4 shrink-0" />
                  <span>{data.successMsg}</span>
                </div>
                <VortexButton
                  variant="ghost"
                  size="sm"
                  onClick={() => data.setSuccessMsg(null)}
                >
                  
                  {t('Cerrar')}
                </VortexButton>
              </div>
            )}

            <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
              <VortexTabs
                tabs={tabsList}
                activeTab={data.statusFilter}
                onChangeTab={(id) => data.setStatusFilter(id as BillingStatusFilter)}
              />

              <div className="flex items-center gap-2">
                <div className="w-64">
                  <VortexInput
                    leadingIcon={Search}
                    placeholder={t('Buscar por Folio, RFC o UUID...')}
                    value={data.searchTerm}
                    onChange={(val) => data.setSearchTerm(val)}
                    onKeyDown={(e) => e.key === 'Enter' && data.loadInvoices()}
                    className="font-mono"
                  />
                </div>
                <VortexButton
                  variant="secondary"
                  size="sm"
                  onClick={data.loadInvoices}
                  loading={data.loading} disabled={data.loading}
                >
                  
                  {t('Buscar')}
                </VortexButton>
              </div>
            </div>

            <div>
              {data.loading ? (
                <div className="py-12 text-center">
                  <VortexSpinner label="Cargando comprobantes fiscales..." size="md" />
                </div>
              ) : data.invoices.length === 0 ? (
                <div className="py-12">
                  <VortexEmptyState
                    title={t('No se encontraron facturas')}
                    description="No existen comprobantes fiscales que coincidan con el estatus seleccionado."
                  />
                </div>
              ) : (
                <VortexDataTable
                  data={data.invoices}
                  rowKey="id"
                  columns={columns}
                />
              )}
            </div>
          </div>
        </VortexBlockShell>

        <BillingAndCartaPorteModals
          showCreateModal={ops.showCreateModal}
          setShowCreateModal={ops.setShowCreateModal}
          handleCreateInvoice={ops.handleCreateInvoice}
          newSerie={ops.newSerie}
          setNewSerie={ops.setNewSerie}
          newFolio={ops.newFolio}
          setNewFolio={ops.setNewFolio}
          setSelectedClient={ops.setSelectedClient}
          clientName={ops.clientName}
          setClientName={ops.setClientName}
          clientRfc={ops.clientRfc}
          setClientRfc={ops.setClientRfc}
          clientPostalCode={ops.clientPostalCode}
          setClientPostalCode={ops.setClientPostalCode}
          clientTaxRegime={ops.clientTaxRegime}
          setClientTaxRegime={ops.setClientTaxRegime}
          cfdiUse={ops.cfdiUse}
          setCfdiUse={ops.setCfdiUse}
          paymentMethod={ops.paymentMethod}
          setPaymentMethod={ops.setPaymentMethod}
          paymentForm={ops.paymentForm}
          setPaymentForm={ops.setPaymentForm}
          expeditionPlace={ops.expeditionPlace}
          setExpeditionPlace={ops.setExpeditionPlace}
          includeCartaPorte={ops.includeCartaPorte}
          setIncludeCartaPorte={ops.setIncludeCartaPorte}
          cpDistance={ops.cpDistance}
          setCpDistance={ops.setCpDistance}
          cpOrigin={ops.cpOrigin}
          setCpOrigin={ops.setCpOrigin}
          cpOriginRfc={ops.cpOriginRfc}
          setCpOriginRfc={ops.setCpOriginRfc}
          cpOriginPostalCode={ops.cpOriginPostalCode}
          setCpOriginPostalCode={ops.setCpOriginPostalCode}
          cpDepartureDate={ops.cpDepartureDate}
          setCpDepartureDate={ops.setCpDepartureDate}
          cpDest={ops.cpDest}
          setCpDest={ops.setCpDest}
          cpDestinationPostalCode={ops.cpDestinationPostalCode}
          setCpDestinationPostalCode={ops.setCpDestinationPostalCode}
          cpArrivalDate={ops.cpArrivalDate}
          setCpArrivalDate={ops.setCpArrivalDate}
          cpPlate={ops.cpPlate}
          setCpPlate={ops.setCpPlate}
          cpVehicleConfig={ops.cpVehicleConfig}
          setCpVehicleConfig={ops.setCpVehicleConfig}
          cpVehicleModelYear={ops.cpVehicleModelYear}
          setCpVehicleModelYear={ops.setCpVehicleModelYear}
          cpSctPermitType={ops.cpSctPermitType}
          setCpSctPermitType={ops.setCpSctPermitType}
          cpSctPermitNumber={ops.cpSctPermitNumber}
          setCpSctPermitNumber={ops.setCpSctPermitNumber}
          cpInsuranceCompany={ops.cpInsuranceCompany}
          setCpInsuranceCompany={ops.setCpInsuranceCompany}
          cpInsurancePolicy={ops.cpInsurancePolicy}
          setCpInsurancePolicy={ops.setCpInsurancePolicy}
          cpOperator={ops.cpOperator}
          setCpOperator={ops.setCpOperator}
          cpOperatorRfc={ops.cpOperatorRfc}
          setCpOperatorRfc={ops.setCpOperatorRfc}
          cpOperatorLicense={ops.cpOperatorLicense}
          setCpOperatorLicense={ops.setCpOperatorLicense}
          cpGoods={ops.cpGoods}
          setCpGoods={ops.setCpGoods}
          cpWeight={ops.cpWeight}
          setCpWeight={ops.setCpWeight}
          showDetailModal={ops.showDetailModal}
          setShowDetailModal={ops.setShowDetailModal}
          selectedInvoice={ops.selectedInvoice}
          handleAddItem={ops.handleAddItem}
          handleStampInvoice={ops.handleStampInvoice}
          handleViewXml={ops.handleViewXml}
          showCancelModal={ops.showCancelModal}
          setShowCancelModal={ops.setShowCancelModal}
          newItemCode={ops.newItemCode}
          setNewItemCode={ops.setNewItemCode}
          newItemDesc={ops.newItemDesc}
          setNewItemDesc={ops.setNewItemDesc}
          newItemQty={ops.newItemQty}
          setNewItemQty={ops.setNewItemQty}
          newItemPrice={ops.newItemPrice}
          setNewItemPrice={ops.setNewItemPrice}
          newItemTaxRate={ops.newItemTaxRate}
          setNewItemTaxRate={ops.setNewItemTaxRate}
          newItemRetRate={ops.newItemRetRate}
          setNewItemRetRate={ops.setNewItemRetRate}
          showXmlModal={ops.showXmlModal}
          setShowXmlModal={ops.setShowXmlModal}
          xmlTitle={ops.xmlTitle}
          xmlContent={ops.xmlContent}
          cancelMotive={ops.cancelMotive}
          setCancelMotive={ops.setCancelMotive}
          cancelFolioSustitucion={ops.cancelFolioSustitucion}
          setCancelFolioSustitucion={ops.setCancelFolioSustitucion}
          handleCancelInvoice={ops.handleCancelInvoice}
          showPacConsole={ops.showPacConsole}
          setShowPacConsole={ops.setShowPacConsole}
          pacStatusUuid={ops.pacStatusUuid}
          setPacStatusUuid={ops.setPacStatusUuid}
          pacStatusResult={ops.pacStatusResult}
          handleCheckPacStatus={ops.handleCheckPacStatus}
        />
      </div>
  );
};
