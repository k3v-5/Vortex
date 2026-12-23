import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FuelDieselDispatchState } from './useFuelDieselDispatchState';

export interface FuelDieselDispatchOperations {
  loadData: () => Promise<void>;
  handleCreateVoucher: (e: React.FormEvent) => Promise<void>;
  handleAuthorizeVoucherSubmit: (e: React.FormEvent) => Promise<void>;
  handleCancelVoucher: (id: number) => Promise<void>;
  handleRegisterLoading: (e: React.FormEvent) => Promise<void>;
  handleCreateStation: (e: React.FormEvent) => Promise<void>;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;
  handleConciliateSubmit: (e: React.FormEvent) => Promise<void>;
  handlePassToCxp: (matchId: number) => Promise<void>;
  handleRegisterEcm: (e: React.FormEvent) => Promise<void>;
}

export const useFuelDieselDispatchOperations = (
  state: FuelDieselDispatchState,
  currentUserFullName?: string
): FuelDieselDispatchOperations => {
  const loadData = useCallback(async () => {
    state.setIsLoading(true);
    state.setErrorMessage(null);
    try {
      const [
        kpiRes,
        vouchersRes,
        loadingsRes,
        stationsRes,
        agreementsRes,
        conciliationsRes,
        telemetryRes,
      ] = await Promise.all([
        api.fuelDiesel.getKpis(),
        api.fuelDiesel.getVouchers(),
        api.fuelDiesel.getLoadings(),
        api.fuelDiesel.getStations(),
        api.fuelDiesel.getAgreements(),
        api.fuelDiesel.getConciliations(),
        api.fuelDiesel.getTelemetryEcm(),
      ]);

      if (kpiRes) state.setKpis(kpiRes);
      state.setVouchers(vouchersRes || []);
      state.setLoadings(loadingsRes || []);
      state.setStations(stationsRes || []);
      state.setAgreements(agreementsRes || []);
      state.setConciliations(conciliationsRes || []);
      state.setTelemetries(telemetryRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al conectar con los servicios de combustible.';
      state.setErrorMessage(msg);
    } finally {
      state.setIsLoading(false);
    }
  }, [state.selectedCompanyId]);

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.fuelDiesel.createVoucher(state.voucherForm);
      if (created) {
        state.setVouchers((prev) => [created, ...prev]);
        state.setSuccessMessage(`Vale ${created.folio} generado exitosamente.`);
      }
      state.setIsNewVoucherModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al emitir el vale de combustible.');
    }
  };

  const handleAuthorizeVoucherSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const updated = await api.fuelDiesel.authorizeVoucher(state.authVoucherForm);
      if (updated) {
        state.setVouchers((prev) => prev.map((v) => (v.id === updated.id ? updated : v)));
        state.setSuccessMessage(`Vale ${updated.folio} autorizado.`);
      }
      state.setIsAuthVoucherModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al autorizar el vale de combustible.');
    }
  };

  const handleCancelVoucher = async (id: number) => {
    const reason = window.prompt('Motivo de cancelación del vale de combustible:');
    if (!reason) return;
    try {
      await api.fuelDiesel.cancelVoucher(id, currentUserFullName || 'USUARIO', reason);
      state.setSuccessMessage('Vale de combustible cancelado.');
      await loadData();
    } catch {
      state.setErrorMessage('Error al cancelar el vale de combustible.');
    }
  };

  const handleRegisterLoading = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.fuelDiesel.registerLoading(state.loadingForm);
      if (created) {
        state.setLoadings((prev) => [created, ...prev]);
        state.setSuccessMessage(`Carga ${created.loadingFolio} registrada exitosamente.`);
      }
      state.setIsNewLoadingModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al registrar la carga de combustible.');
    }
  };

  const handleCreateStation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.fuelDiesel.createStation(state.stationForm);
      if (created) {
        state.setStations((prev) => [created, ...prev]);
        state.setSuccessMessage(`Estación ${created.stationName} registrada.`);
      }
      state.setIsNewStationModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al registrar la estación de combustible.');
    }
  };

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const created = await api.fuelDiesel.createAgreement(state.agreementForm);
      if (created) {
        state.setAgreements((prev) => [created, ...prev]);
        state.setSuccessMessage(`Convenio ${created.agreementCode} registrado.`);
      }
      state.setIsNewAgreementModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al crear el convenio de precios.');
    }
  };

  const handleConciliateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.fuelDiesel.conciliateInvoice(state.conciliationForm);
      if (res) {
        state.setConciliations((prev) => [res, ...prev]);
        state.setSuccessMessage('Factura de combustible conciliada exitosamente.');
      }
      state.setIsConciliateModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al conciliar la factura de combustible.');
    }
  };

  const handlePassToCxp = async (matchId: number) => {
    const cxpFolio = prompt('Ingresa el Folio de Cuenta por Pagar CXP:', '');
    if (!cxpFolio) return;
    try {
      await api.fuelDiesel.passToAccountsPayable({
        conciliationMatchId: matchId,
        cxpFolio,
        approvedBy: currentUserFullName || 'USUARIO',
      });
      state.setSuccessMessage(`Factura turnada a CXP con folio ${cxpFolio}.`);
      await loadData();
    } catch {
      state.setErrorMessage('Error al turnar factura a cuentas por pagar.');
    }
  };

  const handleRegisterEcm = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.fuelDiesel.registerTelemetryEcm(state.ecmForm);
      if (res) {
        state.setTelemetries((prev) => [res, ...prev]);
        state.setSuccessMessage('Telemetría ECM registrada exitosamente.');
      }
      state.setIsNewEcmModalOpen(false);
      await loadData();
    } catch {
      state.setErrorMessage('Error al registrar telemetría ECM.');
    }
  };

  return {
    loadData,
    handleCreateVoucher,
    handleAuthorizeVoucherSubmit,
    handleCancelVoucher,
    handleRegisterLoading,
    handleCreateStation,
    handleCreateAgreement,
    handleConciliateSubmit,
    handlePassToCxp,
    handleRegisterEcm,
  };
};
