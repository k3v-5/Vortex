import React from 'react';
import { api } from '../../api/client';
import { useCommercialPortalState } from './useCommercialPortalState';

type State = ReturnType<typeof useCommercialPortalState>;

export function useCommercialPortalOperations(state: State) {
  const {
    setLoading,
    setRefreshing,
    setError,
    setKpis,
    setAccounts,
    selectedAccountId,
    setSelectedAccountId,
    activeTab,
    selectedIncidentStatusFilter,
    setPortalUsers,
    setEvidences,
    setIncidents,
    setBillingRequirement,
    setStatements,
    accountForm,
    setAccountForm,
    setShowAccountModal,
    creditForm,
    setShowCreditModal,
    userForm,
    setUserForm,
    setShowUserModal,
    evidenceForm,
    setEvidenceForm,
    setShowEvidenceModal,
    incidentForm,
    setIncidentForm,
    setShowIncidentModal,
    resolveForm,
    setShowResolveModal,
    billingForm,
    setShowBillingModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpisRes, accountsRes] = await Promise.all([
        api.commercialPortal.getKpis(),
        api.commercialPortal.getAccounts(),
      ]);

      if (kpisRes) {
        setKpis(kpisRes);
      }
      if (accountsRes) {
        setAccounts(accountsRes);
        if (accountsRes.length > 0 && !selectedAccountId) {
          setSelectedAccountId(accountsRes[0].id);
        }
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos comerciales');
    } finally {
      setLoading(false);
    }
  };

  const loadTabDetails = async () => {
    try {
      if (activeTab === 'portalUsers') {
        const res = await api.commercialPortal.getPortalUsers(selectedAccountId);
        if (res) setPortalUsers(res);
      } else if (activeTab === 'evidences') {
        const res = await api.commercialPortal.getEvidences(selectedAccountId);
        if (res) setEvidences(res);
      } else if (activeTab === 'incidents') {
        const statusParam = selectedIncidentStatusFilter === 'ALL' ? undefined : selectedIncidentStatusFilter;
        const res = await api.commercialPortal.getIncidents(selectedAccountId, statusParam);
        if (res) setIncidents(res);
      } else if (activeTab === 'billing' && selectedAccountId) {
        const [billingRes, statementsRes] = await Promise.all([
          api.commercialPortal.getBillingRequirement(selectedAccountId),
          api.commercialPortal.getStatements(selectedAccountId),
        ]);
        if (billingRes) setBillingRequirement(billingRes);
        if (statementsRes) setStatements(statementsRes);
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar detalles de pestaña');
    }
  };

  const handleRefresh = async () => {
    setRefreshing(true);
    await loadData();
    await loadTabDetails();
    setRefreshing(false);
  };

  const handleCreateAccount = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.createAccount(accountForm);
      setShowAccountModal(false);
      setAccountForm({
        accountCode: '',
        legalBusinessName: '',
        commercialTradeName: '',
        taxIdRfc: '',
        fiscalRegimeCode: '601',
        postalCode: '',
        fiscalAddress: '',
        accountType: 'Client',
        creditLimitAmount: 0,
        creditDaysAllowed: 0,
        primaryContactName: '',
        primaryEmail: '',
        primaryPhone: '',
        defaultCurrency: 'MXN',
        notes: '',
      });
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al crear cuenta comercial');
    }
  };

  const handleUpdateCredit = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.updateAccountCredit(creditForm);
      setShowCreditModal(false);
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al actualizar condiciones de crédito');
    }
  };

  const handleRegisterUser = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.registerPortalUser(userForm);
      setShowUserModal(false);
      setUserForm({
        commercialAccountId: selectedAccountId || 0,
        username: '',
        fullName: '',
        email: '',
        initialPassword: '',
        userRole: 'Billing',
        isMfaRequired: false,
        assignedExecutiveEmployeeName: '',
        phoneNumber: '',
      });
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar usuario del portal');
    }
  };

  const handleUploadEvidence = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.uploadEvidence(evidenceForm);
      setShowEvidenceModal(false);
      setEvidenceForm({
        commercialAccountId: selectedAccountId || 0,
        shippingOrderFolio: '',
        invoiceFolio: '',
        evidenceType: 'SignedPod',
        fileName: '',
        storageUrl: '',
        receiverPersonName: '',
        deliveryLocationAddress: '',
        latitude: 0,
        longitude: 0,
        notes: '',
      });
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar evidencia digital');
    }
  };

  const handleReportIncident = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.reportIncident(incidentForm);
      setShowIncidentModal(false);
      setIncidentForm({
        commercialAccountId: selectedAccountId || 0,
        title: '',
        incidentCategory: 'LOGISTICA',
        severity: 'Medium',
        associatedOrderOrInvoiceFolio: '',
        reportedBy: '',
        incidentDescription: '',
        financialImpactAmount: 0,
      });
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al reportar incidencia');
    }
  };

  const handleResolveIncident = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.resolveIncident(resolveForm);
      setShowResolveModal(false);
      await handleRefresh();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al resolver incidencia');
    }
  };

  const handleSaveBilling = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    setError(null);
    try {
      await api.commercialPortal.setBillingRequirement(billingForm);
      setShowBillingModal(false);
      await loadTabDetails();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al configurar requisitos fiscales');
    }
  };

  return {
    loadData,
    loadTabDetails,
    handleRefresh,
    handleCreateAccount,
    handleUpdateCredit,
    handleRegisterUser,
    handleUploadEvidence,
    handleReportIncident,
    handleResolveIncident,
    handleSaveBilling,
  };
}
