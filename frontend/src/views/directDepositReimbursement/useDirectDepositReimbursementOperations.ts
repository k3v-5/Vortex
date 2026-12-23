import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { DirectDepositReimbursementState } from './directDepositReimbursementTypes';

export function useDirectDepositReimbursementOperations(state: DirectDepositReimbursementState) {
  const {
    selectedCompanyId,
    actorName,
    loadAllData,
    showNotification,
    setError,
    newDeposit,
    setShowCreateDepositModal,
    newReimbursement,
    setShowCreateReimbursementModal,
    reimbursements,
    agreements,
    newReturn,
    setShowCreateReturnModal,
    newViatico,
    setShowCreateViaticoModal,
    newPettyCash,
    setShowCreatePettyCashModal,
  } = state;

  const handleCreateDeposit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.directDepositReimbursements.createDirectDeposit(newDeposit, selectedCompanyId, actorName);
      setShowCreateDepositModal(false);
      showNotification('Solicitud de depósito directo registrada con éxito.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar solicitud de depósito.');
    }
  };

  const handleAuthorizeDeposit = async (id: number) => {
    try {
      await api.directDepositReimbursements.authorizeDirectDeposit(
        { id, approved: true, comments: '' },
        selectedCompanyId,
        actorName
      );
      showNotification('Depósito autorizado con éxito.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al autorizar depósito.');
    }
  };

  const handleDisperseDeposit = async (id: number) => {
    const ref = window.prompt('Referencia bancaria SPEI de la dispersión:');
    if (!ref) return;
    const dispersalAccount = agreements.find((a) => a.isActive)?.dispersalAccount || '';
    if (!dispersalAccount) {
      setError('No hay un convenio bancario activo con cuenta de dispersión configurada.');
      return;
    }
    try {
      await api.directDepositReimbursements.disperseDirectDeposit(
        { id, bankReference: ref, dispersalAccount },
        selectedCompanyId,
        actorName
      );
      showNotification(`Depósito dispersado vía SPEI con folio ${ref}.`);
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al dispersar depósito.');
    }
  };

  const handleCreateReimbursement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.directDepositReimbursements.createReimbursement(newReimbursement, selectedCompanyId, actorName);
      setShowCreateReimbursementModal(false);
      showNotification('Comprobante de reembolso en ruta registrado con éxito.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar reembolso.');
    }
  };

  const handleReviewReimbursement = async (id: number, approved: boolean, amount: number) => {
    try {
      await api.directDepositReimbursements.reviewReimbursement(
        { id, approved, approvedAmount: amount, comments: '' },
        selectedCompanyId,
        actorName
      );
      showNotification(approved ? 'Reembolso aprobado para dispersión.' : 'Reembolso rechazado.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al revisar reembolso.');
    }
  };

  const handlePurgeUnfunded = async () => {
    const unappliedIds = reimbursements
      .filter((r) => r.directDepositRequestId === null || r.directDepositRequestId === undefined)
      .map((r) => r.id);
    if (unappliedIds.length === 0) {
      showNotification('No hay gastos comprobados huérfanos sin depósito para depurar.');
      return;
    }
    if (!(await vortexConfirm(`¿Desea depurar ${unappliedIds.length} gastos comprobados que nunca tuvieron dispersión bancaria?`, { tone: 'danger' }))) {
      return;
    }
    try {
      const res = await api.directDepositReimbursements.purgeUnfundedExpenses(unappliedIds, selectedCompanyId, actorName);
      showNotification(`Se depuraron exitosamente ${res.purgedCount} comprobantes sin dispersión.`);
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al depurar comprobantes.');
    }
  };

  const handleCreateReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.directDepositReimbursements.createReturn(newReturn, selectedCompanyId, actorName);
      setShowCreateReturnModal(false);
      showNotification('Devolución de saldo aplicada correctamente.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al aplicar devolución.');
    }
  };

  const handleCreateViatico = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.directDepositReimbursements.createAdditionalViatico(newViatico, selectedCompanyId, actorName);
      setShowCreateViaticoModal(false);
      showNotification('Solicitud de viático adicional registrada.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al solicitar viático adicional.');
    }
  };

  const handleAuthorizeViatico = async (id: number, amount: number) => {
    try {
      await api.directDepositReimbursements.authorizeAdditionalViatico(
        { id, approved: true, authorizedAmount: amount, comments: '' },
        selectedCompanyId,
        actorName
      );
      showNotification('Viático adicional autorizado para dispersión.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al autorizar viático adicional.');
    }
  };

  const handleCreatePettyCash = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.directDepositReimbursements.createPettyCashDisbursement(newPettyCash, selectedCompanyId, actorName);
      setShowCreatePettyCashModal(false);
      showNotification('Solicitud de reposición de caja chica registrada.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al solicitar reposición de caja chica.');
    }
  };

  const handleGenerateLayout = async (id: number) => {
    const securityToken = window.prompt('Token de seguridad bancario:');
    if (!securityToken) return;
    try {
      await api.directDepositReimbursements.generatePettyCashLayout(
        { id, securityToken },
        selectedCompanyId,
        actorName
      );
      showNotification('Layout bancario generado exitosamente y listo para dispersión.');
      loadAllData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al generar layout bancario.');
    }
  };

  return {
    handleCreateDeposit,
    handleAuthorizeDeposit,
    handleDisperseDeposit,
    handleCreateReimbursement,
    handleReviewReimbursement,
    handlePurgeUnfunded,
    handleCreateReturn,
    handleCreateViatico,
    handleAuthorizeViatico,
    handleCreatePettyCash,
    handleGenerateLayout,
  };
}
