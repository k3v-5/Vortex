import { useState, useCallback } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CreateSubcontractorCarrierRequest,
  CreateSubcontractorTripAgreementRequest,
  RequestSubcontractorAdvanceRequest,
  AssignSubcontractorVehicleRequest,
  ReconcileTripInvoiceRequest,
  SubcontractorTripAgreementDto,
} from '../../types/modular-engine';

interface UseSubcontractorCarrierOperationsProps {
  selectedCompanyId: number;
  selectedAgreementId: number | null;
  loadData: () => Promise<void>;
  handleSelectAgreementForAdvances: (agreementId: number) => Promise<void>;
  setErrorMsg: (msg: string | null) => void;
  setSuccessMsg: (msg: string | null) => void;
}

export function useSubcontractorCarrierOperations({
  selectedCompanyId,
  selectedAgreementId,
  loadData,
  handleSelectAgreementForAdvances,
  setErrorMsg,
  setSuccessMsg,
}: UseSubcontractorCarrierOperationsProps) {
  const { user } = useAuth();

  const [showCarrierModal, setShowCarrierModal] = useState<boolean>(false);
  const [showAgreementModal, setShowAgreementModal] = useState<boolean>(false);
  const [showAdvanceModal, setShowAdvanceModal] = useState<boolean>(false);
  const [showVehicleModal, setShowVehicleModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [reconcilingAgreement, setReconcilingAgreement] = useState<SubcontractorTripAgreementDto | null>(null);

  const [carrierForm, setCarrierForm] = useState<CreateSubcontractorCarrierRequest>({
    companyId: selectedCompanyId,
    code: '',
    legalName: '',
    tradeName: '',
    rfc: '',
    taxRegime: '',
    postalCode: '',
    street: '',
    exteriorNumber: '',
    interiorNumber: '',
    neighborhood: '',
    municipality: '',
    state: '',
    phoneNumber: '',
    email: '',
    sctPermitType: 'TPAF01',
    sctPermitNumber: '',
    defaultCommissionPercentage: 0,
    allowsAdvances: true,
    allowsFuelVouchers: true,
  });

  const [agreementForm, setAgreementForm] = useState<CreateSubcontractorTripAgreementRequest>({
    companyId: selectedCompanyId,
    subcontractorCarrierId: 0,
    orderId: 0,
    orderFolio: '',
    routeDescription: '',
    freightSubtotal: 0,
    vatRate: 0.16,
    vatRetentionRate: 0.04,
  });

  const [advanceForm, setAdvanceForm] = useState<RequestSubcontractorAdvanceRequest>({
    subcontractorTripAgreementId: 0,
    amount: 0,
    concept: '',
    disbursementMethod: 'SPEI',
    bankReference: '',
  });

  const [vehicleForm, setVehicleForm] = useState<AssignSubcontractorVehicleRequest>({
    subcontractorCarrierId: 0,
    assignmentOrderId: 0,
    unitEconomicNumber: '',
    unitPlate: '',
    unitYear: '2022',
    vehicleConfiguration: 'T3S2',
    insuranceCompany: '',
    insurancePolicyNumber: '',
    insuranceExpirationUtc: new Date(Date.now() + 180 * 24 * 3600 * 1000).toISOString().split('T')[0],
    operatorFullName: '',
    operatorRfc: '',
    operatorLicenseNumber: '',
    trailer1Plate: '',
    trailer1Subtype: '',
    trailer2Plate: '',
    trailer2Subtype: '',
  });

  const [reconcileForm, setReconcileForm] = useState<ReconcileTripInvoiceRequest>({
    agreementId: 0,
    providerInvoiceUuid: '',
    providerInvoiceAmount: 0,
    user: 'AUDITOR_FISCAL',
  });

  const handleCreateCarrier = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.createSubcontractorCarrier({ ...carrierForm, companyId: selectedCompanyId });
        setSuccessMsg('Transportista permisionario registrado y sellado con Control exitosamente.');
        setShowCarrierModal(false);
        setCarrierForm({
          companyId: selectedCompanyId,
          code: '',
          legalName: '',
          tradeName: '',
          rfc: '',
          taxRegime: '',
          postalCode: '',
          street: '',
          exteriorNumber: '',
          interiorNumber: '',
          neighborhood: '',
          municipality: '',
          state: '',
          phoneNumber: '',
          email: '',
          sctPermitType: 'TPAF01',
          sctPermitNumber: '',
          defaultCommissionPercentage: 0,
          allowsAdvances: true,
          allowsFuelVouchers: true,
        });
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al dar de alta el permisionario.');
      }
    },
    [carrierForm, selectedCompanyId, loadData, setErrorMsg, setSuccessMsg]
  );

  const handleCreateAgreement = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.createSubcontractorTripAgreement({ ...agreementForm, companyId: selectedCompanyId });
        setSuccessMsg('Convenio de flete subcontratado registrado con retención del 4% de IVA correctamente.');
        setShowAgreementModal(false);
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al pactar convenio de flete.');
      }
    },
    [agreementForm, selectedCompanyId, loadData, setErrorMsg, setSuccessMsg]
  );

  const handleRequestAdvance = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.requestSubcontractorAdvance(advanceForm);
        setSuccessMsg('Solicitud de anticipo en ruta registrada exitosamente.');
        setShowAdvanceModal(false);
        if (selectedAgreementId) {
          await handleSelectAgreementForAdvances(selectedAgreementId);
        }
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al solicitar anticipo.');
      }
    },
    [advanceForm, selectedAgreementId, handleSelectAgreementForAdvances, loadData, setErrorMsg, setSuccessMsg]
  );

  const handleAuthorizeAdvance = useCallback(
    async (advanceId: number) => {
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.authorizeSubcontractorAdvance(advanceId, user?.fullName || user?.username || '');
        setSuccessMsg('Anticipo autorizado y dispersado. Saldo del convenio actualizado.');
        if (selectedAgreementId) {
          await handleSelectAgreementForAdvances(selectedAgreementId);
        }
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al autorizar anticipo.');
      }
    },
    [user, selectedAgreementId, handleSelectAgreementForAdvances, loadData, setErrorMsg, setSuccessMsg]
  );

  const handleAssignVehicle = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.assignSubcontractorVehicle(vehicleForm);
        setSuccessMsg('Unidad y operador permisionario asignados exitosamente con validación SCT y póliza vigente.');
        setShowVehicleModal(false);
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al asignar unidad permisionaria.');
      }
    },
    [vehicleForm, loadData, setErrorMsg, setSuccessMsg]
  );

  const handleReconcileInvoice = useCallback(
    async (e: React.FormEvent) => {
      e.preventDefault();
      setErrorMsg(null);
      setSuccessMsg(null);
      try {
        await api.reconcileSubcontractorTripInvoice(reconcileForm);
        setSuccessMsg('Factura fiscal de proveedor permisionario conciliada contra convenio exitosamente.');
        setShowReconcileModal(false);
        await loadData();
      } catch (err: any) {
        setErrorMsg(err?.message || 'Error al conciliar factura.');
      }
    },
    [reconcileForm, loadData, setErrorMsg, setSuccessMsg]
  );

  const openReconcileModal = useCallback((agreement: SubcontractorTripAgreementDto) => {
    setReconcilingAgreement(agreement);
    setReconcileForm({
      agreementId: agreement.id,
      providerInvoiceUuid: '',
      providerInvoiceAmount: agreement.totalAgreedAmount,
      user: 'AUDITOR_FISCAL',
    });
    setShowReconcileModal(true);
  }, []);

  const openVehicleModal = useCallback((carrierId?: number) => {
    if (carrierId) {
      setVehicleForm((prev) => ({ ...prev, subcontractorCarrierId: carrierId }));
    }
    setShowVehicleModal(true);
  }, []);

  return {
    showCarrierModal,
    setShowCarrierModal,
    showAgreementModal,
    setShowAgreementModal,
    showAdvanceModal,
    setShowAdvanceModal,
    showVehicleModal,
    setShowVehicleModal,
    showReconcileModal,
    setShowReconcileModal,
    reconcilingAgreement,
    carrierForm,
    setCarrierForm,
    agreementForm,
    setAgreementForm,
    advanceForm,
    setAdvanceForm,
    vehicleForm,
    setVehicleForm,
    reconcileForm,
    setReconcileForm,
    handleCreateCarrier,
    handleCreateAgreement,
    handleRequestAdvance,
    handleAuthorizeAdvance,
    handleAssignVehicle,
    handleReconcileInvoice,
    openReconcileModal,
    openVehicleModal,
  };
}
