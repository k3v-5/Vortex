import React from 'react';
import { useFiscalConfrontaOperations } from './useFiscalConfrontaOperations';
import { FiscalConfrontaBatchAndCedulaModals } from './FiscalConfrontaBatchAndCedulaModals';
import { FiscalConfrontaAdjustmentModals } from './FiscalConfrontaAdjustmentModals';
import { FiscalConfrontaXmlModals } from './FiscalConfrontaXmlModals';

interface FiscalConfrontaModalsProps {
  ops: ReturnType<typeof useFiscalConfrontaOperations>;
}

export const FiscalConfrontaModals: React.FC<FiscalConfrontaModalsProps> = ({ ops }) => {
  return (
    <>
      <FiscalConfrontaBatchAndCedulaModals
        isBatchModalOpen={ops.isBatchModalOpen}
        setIsBatchModalOpen={ops.setIsBatchModalOpen}
        batchFiscalYear={ops.batchFiscalYear}
        setBatchFiscalYear={ops.setBatchFiscalYear}
        batchFiscalMonth={ops.batchFiscalMonth}
        setBatchFiscalMonth={ops.setBatchFiscalMonth}
        batchType={ops.batchType}
        setBatchType={ops.setBatchType}
        batchFileName={ops.batchFileName}
        setBatchFileName={ops.setBatchFileName}
        batchRecordsCount={ops.batchRecordsCount}
        setBatchRecordsCount={ops.setBatchRecordsCount}
        batchDiscrepanciesCount={ops.batchDiscrepanciesCount}
        setBatchDiscrepanciesCount={ops.setBatchDiscrepanciesCount}
        batchErpSbc={ops.batchErpSbc}
        setBatchErpSbc={ops.setBatchErpSbc}
        batchImssSbc={ops.batchImssSbc}
        setBatchImssSbc={ops.setBatchImssSbc}
        batchNotes={ops.batchNotes}
        setBatchNotes={ops.setBatchNotes}
        handleCreateBatch={ops.handleCreateBatch}

        isResolveModalOpen={ops.isResolveModalOpen}
        setIsResolveModalOpen={ops.setIsResolveModalOpen}
        selectedDiscrepancy={ops.selectedDiscrepancy}
        resolveNotes={ops.resolveNotes}
        setResolveNotes={ops.setResolveNotes}
        resolvedBy={ops.resolvedBy}
        setResolvedBy={ops.setResolvedBy}
        handleResolveDiscrepancy={ops.handleResolveDiscrepancy}

        isCedulaModalOpen={ops.isCedulaModalOpen}
        setIsCedulaModalOpen={ops.setIsCedulaModalOpen}
        cedulaYear={ops.cedulaYear}
        setCedulaYear={ops.setCedulaYear}
        cedulaBimester={ops.cedulaBimester}
        setCedulaBimester={ops.setCedulaBimester}
        employerReg={ops.employerReg}
        setEmployerReg={ops.setEmployerReg}
        workersCount={ops.workersCount}
        setWorkersCount={ops.setWorkersCount}
        fixedPatronal={ops.fixedPatronal}
        setFixedPatronal={ops.setFixedPatronal}
        excedentQuota={ops.excedentQuota}
        setExcedentQuota={ops.setExcedentQuota}
        cashBenefits={ops.cashBenefits}
        setCashBenefits={ops.setCashBenefits}
        disabilityLife={ops.disabilityLife}
        setDisabilityLife={ops.setDisabilityLife}
        severanceOldAge={ops.severanceOldAge}
        setSeveranceOldAge={ops.setSeveranceOldAge}
        daycare={ops.daycare}
        setDaycare={ops.setDaycare}
        occupationalRisk={ops.occupationalRisk}
        setOccupationalRisk={ops.setOccupationalRisk}
        infonavitAmort={ops.infonavitAmort}
        setInfonavitAmort={ops.setInfonavitAmort}
        handleCreateCedula={ops.handleCreateCedula}

        isPayCedulaModalOpen={ops.isPayCedulaModalOpen}
        setIsPayCedulaModalOpen={ops.setIsPayCedulaModalOpen}
        selectedCedula={ops.selectedCedula}
        bankRef={ops.bankRef}
        setBankRef={ops.setBankRef}
        handleRegisterPayment={ops.handleRegisterPayment}
      />

      <FiscalConfrontaAdjustmentModals
        isAdjustmentModalOpen={ops.isAdjustmentModalOpen}
        setIsAdjustmentModalOpen={ops.setIsAdjustmentModalOpen}
        adjYear={ops.adjYear}
        setAdjYear={ops.setAdjYear}
        adjPeriod={ops.adjPeriod}
        setAdjPeriod={ops.setAdjPeriod}
        adjEmpNo={ops.adjEmpNo}
        setAdjEmpNo={ops.setAdjEmpNo}
        adjRfc={ops.adjRfc}
        setAdjRfc={ops.setAdjRfc}
        adjEmpName={ops.adjEmpName}
        setAdjEmpName={ops.setAdjEmpName}
        adjTaxable={ops.adjTaxable}
        setAdjTaxable={ops.setAdjTaxable}
        adjExempt={ops.adjExempt}
        setAdjExempt={ops.setAdjExempt}
        adjWithheld={ops.adjWithheld}
        setAdjWithheld={ops.setAdjWithheld}
        adjCalculated={ops.adjCalculated}
        setAdjCalculated={ops.setAdjCalculated}
        adjPresentsOwn={ops.adjPresentsOwn}
        setAdjPresentsOwn={ops.setAdjPresentsOwn}
        handleCreateAdjustment={ops.handleCreateAdjustment}

        isTaxModalOpen={ops.isTaxModalOpen}
        setIsTaxModalOpen={ops.setIsTaxModalOpen}
        taxCode={ops.taxCode}
        setTaxCode={ops.setTaxCode}
        taxSatCode={ops.taxSatCode}
        setTaxSatCode={ops.setTaxSatCode}
        taxName={ops.taxName}
        setTaxName={ops.setTaxName}
        taxTypeForm={ops.taxTypeForm}
        setTaxTypeForm={ops.setTaxTypeForm}
        taxRate={ops.taxRate}
        setTaxRate={ops.setTaxRate}
        taxAppliesFreight={ops.taxAppliesFreight}
        setTaxAppliesFreight={ops.setTaxAppliesFreight}
        taxDesc={ops.taxDesc}
        setTaxDesc={ops.setTaxDesc}
        handleCreateTax={ops.handleCreateTax}
      />

      <FiscalConfrontaXmlModals
        isXmlModalOpen={ops.isXmlModalOpen}
        setIsXmlModalOpen={ops.setIsXmlModalOpen}
        xmlUuid={ops.xmlUuid}
        setXmlUuid={ops.setXmlUuid}
        xmlSeries={ops.xmlSeries}
        setXmlSeries={ops.setXmlSeries}
        xmlFolio={ops.xmlFolio}
        setXmlFolio={ops.setXmlFolio}
        xmlType={ops.xmlType}
        setXmlType={ops.setXmlType}
        xmlIssuerRfc={ops.xmlIssuerRfc}
        setXmlIssuerRfc={ops.setXmlIssuerRfc}
        xmlIssuerName={ops.xmlIssuerName}
        setXmlIssuerName={ops.setXmlIssuerName}
        xmlReceiverRfc={ops.xmlReceiverRfc}
        setXmlReceiverRfc={ops.setXmlReceiverRfc}
        xmlReceiverName={ops.xmlReceiverName}
        setXmlReceiverName={ops.setXmlReceiverName}
        xmlPacRfc={ops.xmlPacRfc}
        setXmlPacRfc={ops.setXmlPacRfc}
        xmlSubtotal={ops.xmlSubtotal}
        setXmlSubtotal={ops.setXmlSubtotal}
        xmlTaxes={ops.xmlTaxes}
        setXmlTaxes={ops.setXmlTaxes}
        xmlTotal={ops.xmlTotal}
        setXmlTotal={ops.setXmlTotal}
        xmlSnippet={ops.xmlSnippet}
        setXmlSnippet={ops.setXmlSnippet}
        handleIngestXml={ops.handleIngestXml}

        isCancelModalOpen={ops.isCancelModalOpen}
        setIsCancelModalOpen={ops.setIsCancelModalOpen}
        selectedXml={ops.selectedXml}
        cancelDate={ops.cancelDate}
        setCancelDate={ops.setCancelDate}
        cancelReason={ops.cancelReason}
        setCancelReason={ops.setCancelReason}
        handleReconcileCancellation={ops.handleReconcileCancellation}
      />
    </>
  );
};
