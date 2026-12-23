import React from 'react';
import type { InvoiceDetails } from '../../types/modular-engine';
import type { BillingCancelForm } from './types';
import { BillingCreateInvoiceModal } from './BillingCreateInvoiceModal';
import { BillingInvoiceDetailModal } from './BillingInvoiceDetailModal';
import { BillingSecondaryModals } from './BillingSecondaryModals';

interface BillingModalsProps {
  showCreateModal: boolean;
  setShowCreateModal: (show: boolean) => void;
  handleCreateInvoice: (e: React.FormEvent) => Promise<void>;
  newSerie: string;
  setNewSerie: (val: string) => void;
  newFolio: string;
  setNewFolio: (val: string) => void;
  setSelectedClient: (client: any) => void;
  clientName: string;
  setClientName: (val: string) => void;
  clientRfc: string;
  setClientRfc: (val: string) => void;
  clientPostalCode: string;
  setClientPostalCode: (val: string) => void;
  clientTaxRegime: string;
  setClientTaxRegime: (val: string) => void;
  cfdiUse: string;
  setCfdiUse: (val: string) => void;
  paymentMethod: string;
  setPaymentMethod: (val: string) => void;
  paymentForm: string;
  setPaymentForm: (val: string) => void;
  expeditionPlace: string;
  setExpeditionPlace: (val: string) => void;
  includeCartaPorte: boolean;
  setIncludeCartaPorte: (val: boolean) => void;
  cpDistance: string;
  setCpDistance: (val: string) => void;
  cpOrigin: string;
  setCpOrigin: (val: string) => void;
  cpOriginRfc: string;
  setCpOriginRfc: (val: string) => void;
  cpOriginPostalCode: string;
  setCpOriginPostalCode: (val: string) => void;
  cpDepartureDate: string;
  setCpDepartureDate: (val: string) => void;
  cpDest: string;
  setCpDest: (val: string) => void;
  cpDestinationPostalCode: string;
  setCpDestinationPostalCode: (val: string) => void;
  cpArrivalDate: string;
  setCpArrivalDate: (val: string) => void;
  cpPlate: string;
  setCpPlate: (val: string) => void;
  cpVehicleConfig: string;
  setCpVehicleConfig: (val: string) => void;
  cpVehicleModelYear: string;
  setCpVehicleModelYear: (val: string) => void;
  cpSctPermitType: string;
  setCpSctPermitType: (val: string) => void;
  cpSctPermitNumber: string;
  setCpSctPermitNumber: (val: string) => void;
  cpInsuranceCompany: string;
  setCpInsuranceCompany: (val: string) => void;
  cpInsurancePolicy: string;
  setCpInsurancePolicy: (val: string) => void;
  cpOperator: string;
  setCpOperator: (val: string) => void;
  cpOperatorRfc: string;
  setCpOperatorRfc: (val: string) => void;
  cpOperatorLicense: string;
  setCpOperatorLicense: (val: string) => void;
  cpGoods: string;
  setCpGoods: (val: string) => void;
  cpWeight: string;
  setCpWeight: (val: string) => void;
  showDetailModal: boolean;
  setShowDetailModal: (show: boolean) => void;
  selectedInvoice: InvoiceDetails | null;
  handleAddItem: (e: React.FormEvent) => Promise<void>;
  handleStampInvoice: (id: number) => Promise<void>;
  handleViewXml: (id: number) => Promise<void>;
  showCancelModal: boolean;
  setShowCancelModal: (show: boolean) => void;
  newItemCode: string;
  setNewItemCode: (val: string) => void;
  newItemDesc: string;
  setNewItemDesc: (val: string) => void;
  newItemQty: string;
  setNewItemQty: (val: string) => void;
  newItemPrice: string;
  setNewItemPrice: (val: string) => void;
  newItemTaxRate: string;
  setNewItemTaxRate: (val: string) => void;
  newItemRetRate: string;
  setNewItemRetRate: (val: string) => void;
  showXmlModal: boolean;
  setShowXmlModal: (val: boolean) => void;
  xmlTitle: string;
  xmlContent: string;
  cancelMotive: BillingCancelForm['motive'];
  setCancelMotive: (val: BillingCancelForm['motive']) => void;
  cancelFolioSustitucion: string;
  setCancelFolioSustitucion: (val: string) => void;
  handleCancelInvoice: () => Promise<void>;
  showPacConsole: boolean;
  setShowPacConsole: (val: boolean) => void;
  pacStatusUuid: string;
  setPacStatusUuid: (val: string) => void;
  pacStatusResult: any;
  handleCheckPacStatus: () => Promise<void>;
}

export const BillingAndCartaPorteModals: React.FC<BillingModalsProps> = (props) => {
  return (
    <>
      <BillingCreateInvoiceModal
        isOpen={props.showCreateModal}
        onClose={() => props.setShowCreateModal(false)}
        handleCreateInvoice={props.handleCreateInvoice}
        newSerie={props.newSerie}
        setNewSerie={props.setNewSerie}
        newFolio={props.newFolio}
        setNewFolio={props.setNewFolio}
        setSelectedClient={props.setSelectedClient}
        clientName={props.clientName}
        setClientName={props.setClientName}
        clientRfc={props.clientRfc}
        setClientRfc={props.setClientRfc}
        clientPostalCode={props.clientPostalCode}
        setClientPostalCode={props.setClientPostalCode}
        clientTaxRegime={props.clientTaxRegime}
        setClientTaxRegime={props.setClientTaxRegime}
        cfdiUse={props.cfdiUse}
        setCfdiUse={props.setCfdiUse}
        paymentMethod={props.paymentMethod}
        setPaymentMethod={props.setPaymentMethod}
        paymentForm={props.paymentForm}
        setPaymentForm={props.setPaymentForm}
        expeditionPlace={props.expeditionPlace}
        setExpeditionPlace={props.setExpeditionPlace}
        includeCartaPorte={props.includeCartaPorte}
        setIncludeCartaPorte={props.setIncludeCartaPorte}
        cpDistance={props.cpDistance}
        setCpDistance={props.setCpDistance}
        cpOrigin={props.cpOrigin}
        setCpOrigin={props.setCpOrigin}
        cpOriginRfc={props.cpOriginRfc}
        setCpOriginRfc={props.setCpOriginRfc}
        cpOriginPostalCode={props.cpOriginPostalCode}
        setCpOriginPostalCode={props.setCpOriginPostalCode}
        cpDepartureDate={props.cpDepartureDate}
        setCpDepartureDate={props.setCpDepartureDate}
        cpDest={props.cpDest}
        setCpDest={props.setCpDest}
        cpDestinationPostalCode={props.cpDestinationPostalCode}
        setCpDestinationPostalCode={props.setCpDestinationPostalCode}
        cpArrivalDate={props.cpArrivalDate}
        setCpArrivalDate={props.setCpArrivalDate}
        cpPlate={props.cpPlate}
        setCpPlate={props.setCpPlate}
        cpVehicleConfig={props.cpVehicleConfig}
        setCpVehicleConfig={props.setCpVehicleConfig}
        cpVehicleModelYear={props.cpVehicleModelYear}
        setCpVehicleModelYear={props.setCpVehicleModelYear}
        cpSctPermitType={props.cpSctPermitType}
        setCpSctPermitType={props.setCpSctPermitType}
        cpSctPermitNumber={props.cpSctPermitNumber}
        setCpSctPermitNumber={props.setCpSctPermitNumber}
        cpInsuranceCompany={props.cpInsuranceCompany}
        setCpInsuranceCompany={props.setCpInsuranceCompany}
        cpInsurancePolicy={props.cpInsurancePolicy}
        setCpInsurancePolicy={props.setCpInsurancePolicy}
        cpOperator={props.cpOperator}
        setCpOperator={props.setCpOperator}
        cpOperatorRfc={props.cpOperatorRfc}
        setCpOperatorRfc={props.setCpOperatorRfc}
        cpOperatorLicense={props.cpOperatorLicense}
        setCpOperatorLicense={props.setCpOperatorLicense}
        cpGoods={props.cpGoods}
        setCpGoods={props.setCpGoods}
        cpWeight={props.cpWeight}
        setCpWeight={props.setCpWeight}
      />

      <BillingInvoiceDetailModal
        isOpen={props.showDetailModal}
        onClose={() => props.setShowDetailModal(false)}
        selectedInvoice={props.selectedInvoice}
        handleAddItem={props.handleAddItem}
        handleStampInvoice={props.handleStampInvoice}
        handleViewXml={props.handleViewXml}
        setShowCancelModal={props.setShowCancelModal}
        newItemCode={props.newItemCode}
        setNewItemCode={props.setNewItemCode}
        newItemDesc={props.newItemDesc}
        setNewItemDesc={props.setNewItemDesc}
        newItemQty={props.newItemQty}
        setNewItemQty={props.setNewItemQty}
        newItemPrice={props.newItemPrice}
        setNewItemPrice={props.setNewItemPrice}
        newItemTaxRate={props.newItemTaxRate}
        setNewItemTaxRate={props.setNewItemTaxRate}
        newItemRetRate={props.newItemRetRate}
        setNewItemRetRate={props.setNewItemRetRate}
      />

      <BillingSecondaryModals
        showXmlModal={props.showXmlModal}
        setShowXmlModal={props.setShowXmlModal}
        xmlTitle={props.xmlTitle}
        xmlContent={props.xmlContent}
        showCancelModal={props.showCancelModal}
        setShowCancelModal={props.setShowCancelModal}
        selectedInvoice={props.selectedInvoice}
        cancelMotive={props.cancelMotive}
        setCancelMotive={props.setCancelMotive}
        cancelFolioSustitucion={props.cancelFolioSustitucion}
        setCancelFolioSustitucion={props.setCancelFolioSustitucion}
        handleCancelInvoice={props.handleCancelInvoice}
        showPacConsole={props.showPacConsole}
        setShowPacConsole={props.setShowPacConsole}
        pacStatusUuid={props.pacStatusUuid}
        setPacStatusUuid={props.setPacStatusUuid}
        pacStatusResult={props.pacStatusResult}
        handleCheckPacStatus={props.handleCheckPacStatus}
      />
    </>
  );
};
