import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  CfdiBillingDocumentSummaryDto,
  CreateCfdiDocumentRequest,
  CreateCartaPorteRequest,
  CreateRetentionPaymentRequest,
  CreateCancellationRequest,
} from '../../types/modular-engine';

export function useBillingAndCfdiOperations(
  activeCompanyId: number,
  actorName: string,
  onDataChanged: () => void,
  setFeedback: (fb: { message: string; type: 'success' | 'error' } | null) => void,
  companyRfc: string = '',
  companyLegalName: string = ''
) {
  const [showNewCfdiModal, setShowNewCfdiModal] = useState<boolean>(false);
  const [showNewCartaPorteModal, setShowNewCartaPorteModal] = useState<boolean>(false);
  const [showNewRetentionModal, setShowNewRetentionModal] = useState<boolean>(false);
  const [showCancelModal, setShowCancelModal] = useState<boolean>(false);
  const [selectedCfdiForCancel, setSelectedCfdiForCancel] = useState<CfdiBillingDocumentSummaryDto | null>(null);

  const [newCfdi, setNewCfdi] = useState<CreateCfdiDocumentRequest>({
    companyId: activeCompanyId,
    serie: 'FAC',
    folio: '',
    tipoComprobante: 'I',
    rfcEmisor: companyRfc,
    razonSocialEmisor: companyLegalName,
    regimenFiscalEmisor: '601',
    rfcReceptor: '',
    razonSocialReceptor: '',
    domicilioFiscalReceptorCp: '',
    regimenFiscalReceptor: '601',
    usoCfdi: 'G03',
    subtotal: 0,
    descuento: 0,
    impuestosTrasladados: 0,
    impuestosRetenidos: 0,
    moneda: 'MXN',
    tipoCambio: 1.0,
    formaPago: '03',
    metodoPago: 'PPD',
    exportacion: '01',
  });

  const [newCartaPorte, setNewCartaPorte] = useState<CreateCartaPorteRequest>({
    companyId: activeCompanyId,
    cfdiBillingDocumentId: 0,
    transpInternac: 'No',
    totalDistRecKm: 0,
    origenRfc: companyRfc,
    origenNombre: companyLegalName,
    origenLatitud: 25.6866,
    origenLongitud: -100.3161,
    origenDireccion: '',
    origenFechaSalidaEstimada: new Date().toISOString().slice(0, 16),
    destinoRfc: '',
    destinoNombre: '',
    destinoLatitud: 20.5888,
    destinoLongitud: -100.3899,
    destinoDireccion: '',
    destinoFechaLlegadaEstimada: new Date(Date.now() + 28800000).toISOString().slice(0, 16),
    permisoSct: 'TPAF01',
    numPermisoSct: '',
    configVehicular: 'T3S2',
    placaTracto: '',
    anioModeloTracto: 2024,
    placaRemolque1: '',
    subtipoRemolque1: 'CTR001',
    aseguradoraRespCivil: '',
    polizaRespCivil: '',
    aseguradoraMedAmbiente: '',
    polizaMedAmbiente: '',
    operadorRfc: '',
    operadorCurp: '',
    operadorNombre: '',
    operadorNumLicencia: '',
    numTotalMercancias: 0,
    pesoBrutoTotalKg: 0,
    contieneMaterialPeligroso: false,
    mercanciasPayloadJson: '',
  });

  const [newRetention, setNewRetention] = useState<CreateRetentionPaymentRequest>({
    companyId: activeCompanyId,
    folioInt: '',
    cveRetenc: '',
    descRetenc: '',
    mesIni: new Date().getMonth() + 1,
    mesFin: new Date().getMonth() + 1,
    ejercicio: 2026,
    rfcReceptor: '',
    nombreReceptor: '',
    domicilioFiscalReceptorCp: '',
    montoTotOperacion: 0,
    montoTotGrav: 0,
    montoTotExent: 0,
    montoTotRet: 0,
    baseRetencionIva: 0,
    porcentajeRetencionIva: 4.0,
  });

  const [cancelData, setCancelData] = useState<CreateCancellationRequest>({
    companyId: activeCompanyId,
    cfdiBillingDocumentId: 0,
    motivoCancelacion: '',
    folioSustitucionUuid: '',
    justificacionCancelacion: '',
    solicitadoPor: 'OperadorFiscal',
  });

  useEffect(() => {
    setNewCfdi((prev) => ({
      ...prev,
      companyId: activeCompanyId,
      rfcEmisor: companyRfc,
      razonSocialEmisor: companyLegalName,
    }));
    setNewCartaPorte((prev) => ({
      ...prev,
      companyId: activeCompanyId,
      origenRfc: companyRfc,
      origenNombre: companyLegalName,
    }));
    setNewRetention((prev) => ({ ...prev, companyId: activeCompanyId }));
  }, [activeCompanyId, companyRfc, companyLegalName]);

  const handleStampCfdi = async (id: number) => {
    try {
      await api.billingCfdi.stampDocument(id, actorName);
      setFeedback({ message: 'Comprobante timbrado exitosamente ante el SAT (UUID emitido).', type: 'success' });
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al timbrar comprobante';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleStampCartaPorte = async (id: number) => {
    try {
      await api.billingCfdi.stampCartaPorte(id, actorName);
      setFeedback({ message: 'Complemento Carta Porte 3.1 timbrado exitosamente con IdCCP verificado.', type: 'success' });
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al timbrar Carta Porte';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleStampRetention = async (id: number) => {
    try {
      await api.billingCfdi.stampRetention(id, actorName);
      setFeedback({ message: 'Constancia de retención timbrada ante el SAT.', type: 'success' });
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al timbrar retención';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleCreateCfdi = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingCfdi.createDocument(newCfdi);
      setFeedback({ message: 'Comprobante CFDI 4.0 creado en modo Borrador listo para sellado.', type: 'success' });
      setShowNewCfdiModal(false);
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al crear CFDI';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleCreateCartaPorte = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingCfdi.createCartaPorte(newCartaPorte);
      setFeedback({ message: 'Complemento Carta Porte 3.1 creado exitosamente con IdCCP global.', type: 'success' });
      setShowNewCartaPorteModal(false);
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al crear Carta Porte';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleCreateRetention = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingCfdi.createRetention(newRetention);
      setFeedback({ message: 'Constancia de retención registrada exitosamente.', type: 'success' });
      setShowNewRetentionModal(false);
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al crear retención';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const openCancelModal = (doc: CfdiBillingDocumentSummaryDto) => {
    setSelectedCfdiForCancel(doc);
    setCancelData({
      companyId: activeCompanyId,
      cfdiBillingDocumentId: doc.id,
      motivoCancelacion: '02',
      folioSustitucionUuid: '',
      justificacionCancelacion: `Cancelación del comprobante ${doc.serie}-${doc.folio}`,
      solicitadoPor: 'OperadorFiscal',
    });
    setShowCancelModal(true);
  };

  const handleSendCancellation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.billingCfdi.createCancellation(cancelData);
      setFeedback({ message: 'Solicitud de cancelación enviada al SAT en espera de acuse de aceptación.', type: 'success' });
      setShowCancelModal(false);
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al solicitar cancelación';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  const handleProcessSatMock = async (reqId: number, statusSat: string) => {
    try {
      await api.billingCfdi.processSatCancellation(reqId, {
        estatusSat: statusSat,
        acuseXml: `<AcuseCancelacionSAT><UUID>OK</UUID><Estatus>${statusSat}</Estatus></AcuseCancelacionSAT>`,
      });
      setFeedback({ message: `Dictamen SAT procesado: ${statusSat}`, type: 'success' });
      onDataChanged();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al procesar acuse SAT';
      setFeedback({ message: errorMsg, type: 'error' });
    }
  };

  return {
    showNewCfdiModal,
    setShowNewCfdiModal,
    showNewCartaPorteModal,
    setShowNewCartaPorteModal,
    showNewRetentionModal,
    setShowNewRetentionModal,
    showCancelModal,
    setShowCancelModal,
    selectedCfdiForCancel,
    newCfdi,
    setNewCfdi,
    newCartaPorte,
    setNewCartaPorte,
    newRetention,
    setNewRetention,
    cancelData,
    setCancelData,
    handleStampCfdi,
    handleStampCartaPorte,
    handleStampRetention,
    handleCreateCfdi,
    handleCreateCartaPorte,
    handleCreateRetention,
    openCancelModal,
    handleSendCancellation,
    handleProcessSatMock,
  };
}
