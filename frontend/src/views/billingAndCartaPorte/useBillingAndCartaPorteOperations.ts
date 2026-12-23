import { useState } from 'react';
import { api } from '../../api/client';
import type {
  InvoiceDetails,
  CreateInvoicePayload,
  AddInvoiceItemPayload,
  CancelInvoicePayload,
} from '../../types/modular-engine';

interface UseBillingOperationsProps {
  companyId: number;
  loadInvoices: () => Promise<void>;
  setErrorMsg: (msg: string | null) => void;
  setSuccessMsg: (msg: string | null) => void;
}

export const useBillingAndCartaPorteOperations = ({
  companyId,
  loadInvoices,
  setErrorMsg,
  setSuccessMsg,
}: UseBillingOperationsProps) => {
  const [selectedInvoice, setSelectedInvoice] = useState<InvoiceDetails | null>(null);
  const [showDetailModal, setShowDetailModal] = useState(false);
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showXmlModal, setShowXmlModal] = useState(false);
  const [showCancelModal, setShowCancelModal] = useState(false);
  const [showPacConsole, setShowPacConsole] = useState(false);

  const [xmlContent, setXmlContent] = useState<string>('');
  const [xmlTitle, setXmlTitle] = useState<string>('');

  const [newFolio, setNewFolio] = useState('');
  const [newSerie, setNewSerie] = useState('A');
  const [selectedClient, setSelectedClient] = useState<{ id: string; description: string; rfc?: string } | null>(null);
  const [clientRfc, setClientRfc] = useState('');
  const [clientName, setClientName] = useState('');
  const [clientPostalCode, setClientPostalCode] = useState('');
  const [clientTaxRegime, setClientTaxRegime] = useState('');
  const [cfdiUse, setCfdiUse] = useState('');
  const [paymentForm, setPaymentForm] = useState('');
  const [paymentMethod, setPaymentMethod] = useState('');

  const [includeCartaPorte, setIncludeCartaPorte] = useState(false);
  const [expeditionPlace, setExpeditionPlace] = useState('');
  const [cpOrigin, setCpOrigin] = useState('');
  const [cpDest, setCpDest] = useState('');
  const [cpDistance, setCpDistance] = useState('');
  const [cpPlate, setCpPlate] = useState('');
  const [cpOperator, setCpOperator] = useState('');
  const [cpGoods, setCpGoods] = useState('');
  const [cpWeight, setCpWeight] = useState('');
  const [cpOriginRfc, setCpOriginRfc] = useState('');
  const [cpOriginPostalCode, setCpOriginPostalCode] = useState('');
  const [cpDestinationPostalCode, setCpDestinationPostalCode] = useState('');
  const [cpDepartureDate, setCpDepartureDate] = useState('');
  const [cpArrivalDate, setCpArrivalDate] = useState('');
  const [cpVehicleConfig, setCpVehicleConfig] = useState('');
  const [cpVehicleModelYear, setCpVehicleModelYear] = useState('');
  const [cpSctPermitType, setCpSctPermitType] = useState('');
  const [cpSctPermitNumber, setCpSctPermitNumber] = useState('');
  const [cpInsuranceCompany, setCpInsuranceCompany] = useState('');
  const [cpInsurancePolicy, setCpInsurancePolicy] = useState('');
  const [cpOperatorRfc, setCpOperatorRfc] = useState('');
  const [cpOperatorLicense, setCpOperatorLicense] = useState('');

  const [newItemCode, setNewItemCode] = useState('');
  const [newItemDesc, setNewItemDesc] = useState('');
  const [newItemQty, setNewItemQty] = useState('');
  const [newItemPrice, setNewItemPrice] = useState('');
  const [newItemTaxRate, setNewItemTaxRate] = useState('0.16');
  const [newItemRetRate, setNewItemRetRate] = useState('0.04');

  const [cancelMotive, setCancelMotive] = useState<'01' | '02' | '03' | '04'>('02');
  const [cancelFolioSustitucion, setCancelFolioSustitucion] = useState('');

  const [pacStatusUuid, setPacStatusUuid] = useState('');
  const [pacStatusResult, setPacStatusResult] = useState<any>(null);

  const handleOpenDetail = async (id: number) => {
    try {
      const details = await api.getInvoiceById(id);
      setSelectedInvoice(details);
      setShowDetailModal(true);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al obtener detalle de factura.');
    }
  };

  const handleCreateInvoice = async (e: React.FormEvent) => {
    e.preventDefault();
    setErrorMsg(null);
    try {
      const payload: CreateInvoicePayload = {
        folio: newFolio,
        serie: newSerie,
        companyId,
        clientId: selectedClient ? parseInt(selectedClient.id, 10) || 0 : 0,
        clientRfc: clientRfc.toUpperCase(),
        clientBusinessName: clientName,
        clientPostalCode,
        clientTaxRegime,
        cfdiUse,
        paymentForm,
        paymentMethod,
        currency: 'MXN',
        expeditionPlace,
        cartaPorte: includeCartaPorte
          ? {
              totalDistanceKm: parseFloat(cpDistance) || 0,
              originLocation: cpOrigin,
              originRfc: cpOriginRfc.toUpperCase(),
              originPostalCode: cpOriginPostalCode,
              departureDateUtc: cpDepartureDate ? new Date(cpDepartureDate).toISOString() : new Date().toISOString(),
              destinationLocation: cpDest,
              destinationRfc: clientRfc.toUpperCase(),
              destinationPostalCode: cpDestinationPostalCode,
              arrivalDateUtc: cpArrivalDate ? new Date(cpArrivalDate).toISOString() : new Date(Date.now() + 3600000 * 12).toISOString(),
              vehiclePlate: cpPlate,
              vehicleConfig: cpVehicleConfig,
              vehicleModelYear: parseInt(cpVehicleModelYear, 10) || 0,
              sctPermitType: cpSctPermitType,
              sctPermitNumber: cpSctPermitNumber,
              insuranceCompany: cpInsuranceCompany,
              insurancePolicy: cpInsurancePolicy,
              operatorName: cpOperator,
              operatorRfc: cpOperatorRfc.toUpperCase(),
              operatorLicense: cpOperatorLicense,
              goodsDescription: cpGoods,
              weightInKg: parseFloat(cpWeight) || 0,
            }
          : undefined,
      };

      const created = await api.createInvoice(payload);
      setSuccessMsg(`Factura ${created.serie}-${created.folio} creada en estatus BORRADOR.`);
      setShowCreateModal(false);
      await loadInvoices();
      await handleOpenDetail(created.id);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al crear factura.');
    }
  };

  const handleAddItem = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInvoice) return;
    setErrorMsg(null);
    try {
      const payload: AddInvoiceItemPayload = {
        productServiceCode: newItemCode,
        description: newItemDesc,
        unitCode: 'E48',
        unit: 'Servicio',
        quantity: parseFloat(newItemQty) || 0,
        unitPrice: parseFloat(newItemPrice) || 0,
        taxRate: parseFloat(newItemTaxRate) || 0,
        retentionRate: parseFloat(newItemRetRate) || 0,
      };

      const updated = await api.addInvoiceItem(selectedInvoice.id, payload);
      setSelectedInvoice(updated);
      setSuccessMsg('Concepto agregado y totales recalculados.');
      await loadInvoices();
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al agregar concepto.');
    }
  };

  const handleStampInvoice = async (invoiceId: number) => {
    setErrorMsg(null);
    try {
      const updated = await api.stampInvoice(invoiceId);
      setSelectedInvoice(updated);
      setSuccessMsg(`Factura ${updated.serie}-${updated.folio} timbrada exitosamente. UUID: ${updated.timbre?.uuid}`);
      await loadInvoices();
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al timbrar factura.');
    }
  };

  const handleCancelInvoice = async () => {
    if (!selectedInvoice) return;
    setErrorMsg(null);
    try {
      const payload: CancelInvoicePayload = {
        motivoCancelacion: cancelMotive,
        folioSustitucion: cancelFolioSustitucion || undefined,
      };
      const updated = await api.cancelInvoice(selectedInvoice.id, payload);
      setSelectedInvoice(updated);
      setShowCancelModal(false);
      setSuccessMsg(`Factura ${updated.serie}-${updated.folio} cancelada exitosamente.`);
      await loadInvoices();
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al cancelar factura.');
    }
  };

  const handleViewXml = async (id: number) => {
    try {
      const xml = await api.getInvoiceXml(id);
      setXmlContent(xml);
      setXmlTitle(`XML CFDI 4.0 · Factura ID: ${id}`);
      setShowXmlModal(true);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al obtener XML fiscal.');
    }
  };

  const handleViewAcuse = async (id: number) => {
    try {
      const acuse = await api.getInvoiceAcuse(id);
      setXmlContent(acuse);
      setXmlTitle(`Acuse de Cancelación SAT · Factura ID: ${id}`);
      setShowXmlModal(true);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al obtener acuse de cancelación.');
    }
  };

  const handleCheckPacStatus = async () => {
    if (!pacStatusUuid) return;
    try {
      const res = await api.pacCheckStatus(pacStatusUuid);
      setPacStatusResult(res);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al consultar estado en el PAC.');
    }
  };

  return {
    selectedInvoice,
    showDetailModal,
    setShowDetailModal,
    showCreateModal,
    setShowCreateModal,
    showXmlModal,
    setShowXmlModal,
    showCancelModal,
    setShowCancelModal,
    showPacConsole,
    setShowPacConsole,
    xmlContent,
    xmlTitle,
    newFolio,
    setNewFolio,
    newSerie,
    setNewSerie,
    selectedClient,
    setSelectedClient,
    clientRfc,
    setClientRfc,
    clientName,
    setClientName,
    clientPostalCode,
    setClientPostalCode,
    clientTaxRegime,
    setClientTaxRegime,
    cfdiUse,
    setCfdiUse,
    paymentForm,
    setPaymentForm,
    paymentMethod,
    setPaymentMethod,
    includeCartaPorte,
    setIncludeCartaPorte,
    expeditionPlace,
    setExpeditionPlace,
    cpOrigin,
    setCpOrigin,
    cpDest,
    setCpDest,
    cpDistance,
    setCpDistance,
    cpPlate,
    setCpPlate,
    cpOperator,
    setCpOperator,
    cpGoods,
    setCpGoods,
    cpWeight,
    setCpWeight,
    cpOriginRfc,
    setCpOriginRfc,
    cpOriginPostalCode,
    setCpOriginPostalCode,
    cpDestinationPostalCode,
    setCpDestinationPostalCode,
    cpDepartureDate,
    setCpDepartureDate,
    cpArrivalDate,
    setCpArrivalDate,
    cpVehicleConfig,
    setCpVehicleConfig,
    cpVehicleModelYear,
    setCpVehicleModelYear,
    cpSctPermitType,
    setCpSctPermitType,
    cpSctPermitNumber,
    setCpSctPermitNumber,
    cpInsuranceCompany,
    setCpInsuranceCompany,
    cpInsurancePolicy,
    setCpInsurancePolicy,
    cpOperatorRfc,
    setCpOperatorRfc,
    cpOperatorLicense,
    setCpOperatorLicense,
    newItemCode,
    setNewItemCode,
    newItemDesc,
    setNewItemDesc,
    newItemQty,
    setNewItemQty,
    newItemPrice,
    setNewItemPrice,
    newItemTaxRate,
    setNewItemTaxRate,
    newItemRetRate,
    setNewItemRetRate,
    cancelMotive,
    setCancelMotive,
    cancelFolioSustitucion,
    setCancelFolioSustitucion,
    pacStatusUuid,
    setPacStatusUuid,
    pacStatusResult,
    handleOpenDetail,
    handleCreateInvoice,
    handleAddItem,
    handleStampInvoice,
    handleCancelInvoice,
    handleViewXml,
    handleViewAcuse,
    handleCheckPacStatus,
  };
};
