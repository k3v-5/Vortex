import { useCallback } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { CommercialCrmState } from './useCommercialCrmState';
import { CrmCompanyAccountDto } from '../../types/modular-engine';

export function useCommercialCrmOperations(state: CommercialCrmState) {
  const { user } = useAuth();
  const {
    selectedCompanyId,
    activeTab,
    setKpis,
    setAccounts,
    setQuotations,
    setAgreements,
    setActivities,
    setExecutives,
    setSelectedAccountContacts,
    selectedAccountForContacts,
    setSelectedAccountForContacts,
    setIsLoadingKpis,
    setIsLoadingData,
    setIsSubmitting,
    setErrorMessage,
    setSuccessMessage,
    setIsAccountModalOpen,
    setIsContactModalOpen,
    setIsQuotationModalOpen,
    setIsAgreementModalOpen,
    setIsActivityModalOpen,
    setIsExecutiveModalOpen,
    setIsAuthorizeQuoteModalOpen,
    setIsAuthorizeAgreeModalOpen,
    selectedQuotationToAuthorize,
    selectedAgreementToAuthorize,
    simDistanceKm,
    simVehicleConfig,
    simIsHazMat,
    simIsRefrigerated,
    simRequiresCofepris,
    simTargetMargin,
    setSimResult,
    accountForm,
    contactForm,
    setContactForm,
    executiveForm,
    quotationForm,
    agreementForm,
    activityForm,
    authComment,
  } = state;

  const loadKpis = useCallback(async () => {
    setIsLoadingKpis(true);
    try {
      const data = await api.commercialCrm.getKpis(selectedCompanyId);
      setKpis(data);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar KPIs de CRM.');
    } finally {
      setIsLoadingKpis(false);
    }
  }, [selectedCompanyId, setIsLoadingKpis, setKpis, setErrorMessage]);

  const loadData = useCallback(async () => {
    setIsLoadingData(true);
    setErrorMessage(null);
    try {
      if (activeTab === 'accounts') {
        const paged = await api.commercialCrm.getAccounts({ companyId: selectedCompanyId, page: 1, pageSize: 50 });
        setAccounts(paged.items || []);
        const execs = await api.commercialCrm.getExecutives(selectedCompanyId);
        setExecutives(execs || []);
      } else if (activeTab === 'quotations') {
        const paged = await api.commercialCrm.getQuotations({ companyId: selectedCompanyId, page: 1, pageSize: 50 });
        setQuotations(paged.items || []);
      } else if (activeTab === 'agreements') {
        const paged = await api.commercialCrm.getAgreements({ companyId: selectedCompanyId, page: 1, pageSize: 50 });
        setAgreements(paged.items || []);
      } else if (activeTab === 'activities') {
        const acts = await api.commercialCrm.getActivities({ companyId: selectedCompanyId });
        setActivities(acts || []);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al consultar registros.');
    } finally {
      setIsLoadingData(false);
    }
  }, [selectedCompanyId, activeTab, setIsLoadingData, setErrorMessage, setAccounts, setExecutives, setQuotations, setAgreements, setActivities]);

  const handleSelectAccountForContacts = async (acc: CrmCompanyAccountDto) => {
    setSelectedAccountForContacts(acc);
    setContactForm((prev) => ({ ...prev, crmCompanyAccountId: acc.id }));
    try {
      const contacts = await api.commercialCrm.getAccountContacts(acc.id, selectedCompanyId);
      setSelectedAccountContacts(contacts || []);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar contactos de la cuenta.');
    }
  };

  const handleCreateAccount = async () => {
    if (!accountForm.accountCode || !accountForm.taxIdRfc || !accountForm.legalName) {
      setErrorMessage('Código, RFC y Razón Social son obligatorios.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.createAccount(accountForm, selectedCompanyId);
      setIsAccountModalOpen(false);
      setSuccessMessage('Cuenta comercial creada con éxito.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar cuenta.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateContact = async () => {
    if (!contactForm.crmCompanyAccountId || !contactForm.firstName || !contactForm.lastName || !contactForm.emailAddress) {
      setErrorMessage('Seleccione la cuenta y proporcione nombre, apellido y correo.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.registerContact(contactForm.crmCompanyAccountId, contactForm, selectedCompanyId);
      setIsContactModalOpen(false);
      setSuccessMessage('Contacto registrado con éxito.');
      if (selectedAccountForContacts) {
        handleSelectAccountForContacts(selectedAccountForContacts);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar contacto.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRegisterExecutive = async () => {
    if (!executiveForm.employeeNumber || !executiveForm.fullName || !executiveForm.corporateEmail) {
      setErrorMessage('Número de empleado, nombre y correo son obligatorios.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.registerExecutive(executiveForm, selectedCompanyId);
      setIsExecutiveModalOpen(false);
      setSuccessMessage('Ejecutivo comercial registrado con éxito.');
      const execs = await api.commercialCrm.getExecutives(selectedCompanyId);
      setExecutives(execs || []);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar ejecutivo.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateQuotation = async () => {
    if (!quotationForm.crmCompanyAccountId || !quotationForm.originCity || !quotationForm.destinationCity) {
      setErrorMessage('Seleccione cliente, origen y destino.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.createQuotation(quotationForm, selectedCompanyId, user?.fullName || user?.username || '');
      setIsQuotationModalOpen(false);
      setSuccessMessage('Cotización generada y registrada en el pipeline.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al crear cotización.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAuthorizeQuotation = async () => {
    if (!selectedQuotationToAuthorize) return;
    setIsSubmitting(true);
    try {
      await api.commercialCrm.authorizeQuotation(
        {
          quotationId: selectedQuotationToAuthorize.id,
          authorizedBy: user?.fullName || user?.username || '',
          comments: authComment,
        },
        selectedCompanyId
      );
      setIsAuthorizeQuoteModalOpen(false);
      setSuccessMessage('Cotización autorizada con firma criptográfica.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al autorizar cotización.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateAgreement = async () => {
    if (!agreementForm.crmCompanyAccountId || !agreementForm.agreementTitle || agreementForm.agreedFreightRate <= 0) {
      setErrorMessage('Cliente, título y tarifa pactada son requeridos.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.createAgreement(agreementForm, selectedCompanyId, user?.fullName || user?.username || '');
      setIsAgreementModalOpen(false);
      setSuccessMessage('Convenio de venta creado exitosamente.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar convenio.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAuthorizeAgreement = async () => {
    if (!selectedAgreementToAuthorize) return;
    setIsSubmitting(true);
    try {
      await api.commercialCrm.authorizeAgreement(
        {
          agreementId: selectedAgreementToAuthorize.id,
          approvedBy: user?.fullName || user?.username || '',
          comments: authComment,
        },
        selectedCompanyId
      );
      setIsAuthorizeAgreeModalOpen(false);
      setSuccessMessage('Convenio de venta aprobado y firmado digitalmente.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al autorizar convenio.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleScheduleActivity = async () => {
    if (!activityForm.crmCompanyAccountId || !activityForm.subject) {
      setErrorMessage('Seleccione cliente y asunto.');
      return;
    }
    setIsSubmitting(true);
    try {
      await api.commercialCrm.scheduleActivity(activityForm, selectedCompanyId);
      setIsActivityModalOpen(false);
      setSuccessMessage('Actividad comercial agendada.');
      loadData();
      loadKpis();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al agendar actividad.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleSimulatePricing = async () => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const res = await api.commercialCrm.simulatePricing(
        {
          distanceKm: simDistanceKm,
          vehicleConfiguration: simVehicleConfig,
          isHazMat: simIsHazMat,
          isRefrigerated: simIsRefrigerated,
          requiresCofepris: simRequiresCofepris,
          targetMarginPercentage: simTargetMargin,
        },
        selectedCompanyId
      );
      setSimResult(res);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error en simulación de pricing.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    loadKpis,
    loadData,
    handleSelectAccountForContacts,
    handleCreateAccount,
    handleCreateContact,
    handleRegisterExecutive,
    handleCreateQuotation,
    handleAuthorizeQuotation,
    handleCreateAgreement,
    handleAuthorizeAgreement,
    handleScheduleActivity,
    handleSimulatePricing,
  };
}
