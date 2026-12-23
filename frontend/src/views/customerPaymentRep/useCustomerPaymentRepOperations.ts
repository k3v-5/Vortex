import { useState } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import {
  CustomerBankDepositDto,
  CustomerPaymentApplicationDto,
  RegisterCustomerBankDepositRequest,
  ReconcileDepositSpeiRequest,
  CreateCustomerPaymentApplicationRequest,
  GeneratePaymentComplementRepRequest,
  CancelPaymentComplementRepRequest,
} from '../../types/modular-engine';
import { CustomerPaymentRepState, CustomerPaymentRepOperations } from './customerPaymentRepTypes';

export function useCustomerPaymentRepOperations(state: CustomerPaymentRepState): CustomerPaymentRepOperations {
  const {
    selectedCompanyId,
    pendingInvoices,
    setPendingInvoices,
    setActionError,
    setActionSuccess,
    loadData,
  } = state;

  const [showNewDepositModal, setShowNewDepositModal] = useState<boolean>(false);
  const [showNewAppModal, setShowNewAppModal] = useState<boolean>(false);
  const [showReconcileModal, setShowReconcileModal] = useState<boolean>(false);
  const [showStampModal, setShowStampModal] = useState<boolean>(false);
  const [showCancelCompModal, setShowCancelCompModal] = useState<boolean>(false);

  const [newDeposit, setNewDeposit] = useState<RegisterCustomerBankDepositRequest>({
    beneficiarioId: 0,
    clienteNombre: '',
    rfcCliente: '',
    bancoCuentaId: 0,
    bancoNombre: '',
    cuentaBancaria: '',
    clabeInterbancaria: '',
    fechaDeposito: new Date().toISOString().slice(0, 10),
    referenciaSpei: '',
    claveRastreo: '',
    importeTotal: 0,
    comisionBancaria: 0,
    compensacionReserva: 0,
    factoraje: 0,
    moneda: 'MXN',
    tipoCambio: 1.0,
    tipoDeposito: '',
    notas: '',
  });

  const [reconcileData, setReconcileData] = useState<ReconcileDepositSpeiRequest>({
    depositoId: 0,
    claveRastreoSpei: '',
    bancoEmisorRfc: '',
    fechaOperacionBanco: new Date().toISOString().slice(0, 10),
    observaciones: '',
  });

  const [appDepositId, setAppDepositId] = useState<number>(0);
  const [appClientName, setAppClientName] = useState<string>('');
  const [appClientId, setAppClientId] = useState<number>(101);
  const [appliedAmounts, setAppliedAmounts] = useState<Record<number, number>>({});

  const [stampAppId, setStampAppId] = useState<number>(0);
  const [stampSerie, setStampSerie] = useState<string>('PAG');
  const [stampFormaPago, setStampFormaPago] = useState<string>('03');

  const [cancelCompId, setCancelCompId] = useState<number>(0);
  const [cancelMotivo, setCancelMotivo] = useState<string>('02');
  const [cancelUuidSustitucion, setCancelUuidSustitucion] = useState<string>('');

  const handleAmountChange = (facturaId: number, val: string) => {
    const num = parseFloat(val) || 0;
    setAppliedAmounts((prev) => ({ ...prev, [facturaId]: num }));
  };

  const totalToApply = Object.values(appliedAmounts).reduce((acc, v) => acc + v, 0);

  const handleCreateDeposit = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.customerPaymentApplications.createDeposit(newDeposit, selectedCompanyId);
      setActionSuccess('Depósito bancario registrado exitosamente.');
      setShowNewDepositModal(false);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al registrar depósito bancario.');
    }
  };

  const handleOpenReconcile = (dep: CustomerBankDepositDto) => {
    setReconcileData({
      depositoId: dep.id,
      claveRastreoSpei: dep.claveRastreo,
      bancoEmisorRfc: 'BNM840515ED1',
      fechaOperacionBanco: new Date().toISOString().slice(0, 10),
      observaciones: 'Confirmación de fondos SPEI Banxico CEP',
    });
    setShowReconcileModal(true);
  };

  const handleReconcileSpei = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.customerPaymentApplications.reconcileSpei(reconcileData, selectedCompanyId);
      setActionSuccess('Depósito conciliado con Banxico SPEI exitosamente.');
      setShowReconcileModal(false);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al conciliar SPEI.');
    }
  };

  const handleOpenNewApplication = async (dep: CustomerBankDepositDto) => {
    setAppDepositId(dep.id);
    setAppClientName(dep.clienteNombre);
    setAppClientId(dep.beneficiarioId);
    setAppliedAmounts({});
    try {
      const invs = await api.customerPaymentApplications.getPendingInvoices(dep.beneficiarioId, selectedCompanyId);
      setPendingInvoices(invs);
      setShowNewAppModal(true);
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al obtener facturas pendientes del cliente.');
    }
  };

  const handleCreateApplication = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);

    const partidas = pendingInvoices
      .filter((inv) => (appliedAmounts[inv.facturaId] || 0) > 0)
      .map((inv) => ({
        facturaId: inv.facturaId,
        serieDR: inv.serie,
        folioDR: inv.folio,
        uuidFactura: inv.uuid,
        monedaDR: inv.moneda,
        equivalenciaDR: 1.0,
        numParcialidad: inv.proximaParcialidad,
        impSaldoAnt: inv.saldoInsoluto,
        impPagado: appliedAmounts[inv.facturaId],
      }));

    if (partidas.length === 0) {
      setActionError('Debe ingresar un monto a pagar en al menos una factura.');
      return;
    }

    const payload: CreateCustomerPaymentApplicationRequest = {
      depositoId: appDepositId,
      beneficiarioId: appClientId,
      clienteNombre: appClientName,
      montoComision: 0,
      montoCompensacion: 0,
      notas: `Aplicación multi-factura contra depósito #${appDepositId}`,
      partidas,
    };

    try {
      await api.customerPaymentApplications.createApplication(payload, selectedCompanyId);
      setActionSuccess('Aplicación de pago multi-factura aplicada exitosamente.');
      setShowNewAppModal(false);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al aplicar pago.');
    }
  };

  const handleCancelApplication = async (appId: number) => {
    if (!(await vortexConfirm('¿Está seguro de cancelar esta aplicación de pago contable? El saldo volverá al depósito bancario.', { tone: 'danger' }))) return;
    try {
      await api.customerPaymentApplications.cancelApplication(appId, 'Cancelado por usuario supervisor', selectedCompanyId);
      setActionSuccess('Aplicación cancelada y saldo devuelto al depósito.');
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al cancelar aplicación.');
    }
  };

  const handleOpenStamp = (appItem: CustomerPaymentApplicationDto) => {
    setStampAppId(appItem.id);
    setStampSerie('PAG');
    setStampFormaPago('03');
    setShowStampModal(true);
  };

  const handleGenerateStamp = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      const payload: GeneratePaymentComplementRepRequest = {
        depositoId: 0,
        aplicacionId: stampAppId,
        serie: stampSerie,
        formaPagoSat: stampFormaPago,
        monedaPago: 'MXN',
        tipoCambioPago: 1.0,
      };
      await api.customerPaymentApplications.generateComplement(payload, selectedCompanyId);
      setActionSuccess('Complemento REP 2.0 timbrado exitosamente ante el SAT (CFDI 4.0).');
      setShowStampModal(false);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al timbrar complemento REP.');
    }
  };

  const handleOpenCancelComp = (compId: number) => {
    setCancelCompId(compId);
    setCancelMotivo('02');
    setCancelUuidSustitucion('');
    setShowCancelCompModal(true);
  };

  const handleCancelComplement = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      const payload: CancelPaymentComplementRepRequest = {
        complementoId: cancelCompId,
        motivoCancelacionSat: cancelMotivo,
        folioSustitucionUuid: cancelUuidSustitucion || undefined,
      };
      await api.customerPaymentApplications.cancelComplement(payload, selectedCompanyId);
      setActionSuccess('Comprobante fiscal cancelado ante el SAT exitosamente.');
      setShowCancelCompModal(false);
      loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al cancelar comprobante SAT.');
    }
  };

  return {
    showNewDepositModal,
    setShowNewDepositModal,
    showNewAppModal,
    setShowNewAppModal,
    showReconcileModal,
    setShowReconcileModal,
    showStampModal,
    setShowStampModal,
    showCancelCompModal,
    setShowCancelCompModal,
    newDeposit,
    setNewDeposit,
    reconcileData,
    setReconcileData,
    appDepositId,
    appClientName,
    appClientId,
    appliedAmounts,
    totalToApply,
    handleAmountChange,
    stampAppId,
    stampSerie,
    setStampSerie,
    stampFormaPago,
    setStampFormaPago,
    cancelCompId,
    cancelMotivo,
    setCancelMotivo,
    cancelUuidSustitucion,
    setCancelUuidSustitucion,
    handleCreateDeposit,
    handleOpenReconcile,
    handleReconcileSpei,
    handleOpenNewApplication,
    handleCreateApplication,
    handleCancelApplication,
    handleOpenStamp,
    handleGenerateStamp,
    handleOpenCancelComp,
    handleCancelComplement,
  };
}
