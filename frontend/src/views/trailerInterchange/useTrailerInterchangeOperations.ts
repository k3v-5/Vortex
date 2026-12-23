import { api } from '../../api/client';
import { ForeignTrailerYardMovementDto } from '../../types/modular-engine';
import { TrailerInterchangeState } from './useTrailerInterchangeState';

export function useTrailerInterchangeOperations(state: TrailerInterchangeState) {
  const fetchData = async () => {
    try {
      state.setLoading(true);
      const [sumRes, interRes, damRes, movRes, lineRes, tracRes, availRes] = await Promise.all([
        api.trailerInterchange.getSummary(state.selectedCompanyId),
        api.trailerInterchange.getInterchanges(state.selectedCompanyId, 1, 50, state.searchTerm, state.typeFilter),
        api.trailerInterchange.getDamages(state.selectedCompanyId, 1, 50),
        api.trailerInterchange.getYardMovements(state.selectedCompanyId, 1, 50),
        api.trailerInterchange.getTrailerLines(state.selectedCompanyId, 1, 50),
        api.trailerInterchange.getAuthorizedTractors(state.selectedCompanyId, 1, 50),
        api.trailerInterchange.getTrailerAvailability(state.selectedCompanyId)
      ]);

      state.setSummary(sumRes);
      state.setInterchanges(interRes.items || []);
      state.setDamages(damRes.items || []);
      state.setYardMovements(movRes.items || []);
      state.setTrailerLines(lineRes.items || []);
      state.setTractors(tracRes.items || []);
      state.setAvailability(availRes || []);

      if (lineRes.items && lineRes.items.length > 0) {
        state.setInterchangeForm(prev => ({ ...prev, trailerLineOwnerId: lineRes.items[0].id }));
        state.setMovementForm(prev => ({ ...prev, trailerLineOwnerId: lineRes.items[0].id }));
      }
    } catch (err: any) {
      state.setError(err?.message || 'Error al cargar datos de intercambio de remolques');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateInterchange = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.createInterchange({ ...state.interchangeForm, companyId: state.selectedCompanyId });
      state.setShowInterchangeModal(false);
      state.setInterchangeForm(prev => ({
        ...prev,
        trailerNumber: '',
        plateNumber: '',
        sealNumber1: '',
        sealNumber2: '',
        notes: ''
      }));
      state.setSuccessMsg('Intercambio EIR registrado exitosamente.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al registrar intercambio EIR: ${err?.message || 'Error'}`);
    }
  };

  const handleAddDamage = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.addDamage(state.damageForm.trailerInterchangeRecordId, {
        ...state.damageForm,
        companyId: state.selectedCompanyId
      });
      state.setShowDamageModal(false);
      state.setSuccessMsg('Daño TIR registrado y vinculado al intercambio.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al registrar daño: ${err?.message || 'Error'}`);
    }
  };

  const handleCloseInterchange = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.closeInterchange(state.closeForm.interchangeId, {
        ...state.closeForm,
        companyId: state.selectedCompanyId
      });
      state.setShowCloseModal(false);
      state.setSuccessMsg('Intercambio EIR cerrado formalmente.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al cerrar intercambio: ${err?.message || 'Error'}`);
    }
  };

  const handleRegisterMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.registerYardMovement({
        ...state.movementForm,
        companyId: state.selectedCompanyId
      });
      state.setShowMovementModal(false);
      state.setSuccessMsg('Movimiento de remolque en patio registrado.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al registrar movimiento: ${err?.message || 'Error'}`);
    }
  };

  const handleCreateLine = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.createTrailerLine({
        ...state.lineForm,
        companyId: state.selectedCompanyId
      });
      state.setShowLineModal(false);
      state.setLineForm({
        companyId: state.selectedCompanyId,
        lineCode: '',
        lineName: '',
        scacCode: '',
        country: 'US',
        contactEmail: '',
        contactPhone: '',
        freeDaysAllowed: 5,
        defaultDailyPerDiemUsd: 50
      });
      state.setSuccessMsg('Línea propietaria registrada correctamente.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al crear línea de remolque: ${err?.message || 'Error'}`);
    }
  };

  const handleRegisterTractor = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.trailerInterchange.registerAuthorizedTractor({
        ...state.tractorForm,
        companyId: state.selectedCompanyId
      });
      state.setShowTractorModal(false);
      state.setTractorForm({
        companyId: state.selectedCompanyId,
        unitEconomicNumber: '',
        vinNumber: '',
        plateNumber: '',
        dotNumber: '',
        mcNumber: '',
        hasCtpatCertification: true,
        hasFastApprovedPermit: true,
        axleCount: 3,
        notes: ''
      });
      state.setSuccessMsg('Tractocamión autorizado registrado.');
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al registrar tracto autorizado: ${err?.message || 'Error'}`);
    }
  };

  const handleCalculateDemurrage = async (movement: ForeignTrailerYardMovementDto) => {
    state.setSelectedMovementForDemurrage(movement);
    state.setDemurrageResult(null);
    try {
      const res = await api.trailerInterchange.calculateDemurrage(movement.id, {
        movementId: movement.id,
        companyId: state.selectedCompanyId,
        calculationAsOfDateUtc: new Date().toISOString()
      });
      state.setDemurrageResult(res);
      state.setShowDemurrageModal(true);
      await fetchData();
    } catch (err: any) {
      state.setError(`Error al calcular demoras: ${err?.message || 'Error'}`);
    }
  };

  const formatCurrency = (amount: number) => {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount);
  };

  return {
    fetchData,
    handleCreateInterchange,
    handleAddDamage,
    handleCloseInterchange,
    handleRegisterMovement,
    handleCreateLine,
    handleRegisterTractor,
    handleCalculateDemurrage,
    formatCurrency
  };
}
