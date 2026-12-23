import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useTripIncidentsOperations } from './useTripIncidentsOperations';
import type {
  TripOperationalIncidentDto,
  CreateTripOperationalIncidentDto,
  UpdateTripOperationalIncidentStatusDto,
  ResolveTripOperationalIncidentDto,
  CustomerIncidentNotificationDto,
  CreateCustomerIncidentNotificationDto,
  AcknowledgeCustomerNotificationDto,
  CustomerSlaIncidentDto,
  CreateCustomerSlaIncidentDto,
  TripIncidentTypeCatalogDto,
  CreateTripIncidentTypeCatalogDto,
  TripIncidentsDashboardSummaryDto,
} from '../../types/modular-engine';

export function useTripIncidentsState(initialCompanyId: number = getActiveCompanyId()) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<'incidents' | 'notifications' | 'slas' | 'types'>('incidents');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<TripIncidentsDashboardSummaryDto | null>(null);

  const [incidents, setIncidents] = useState<TripOperationalIncidentDto[]>([]);
  const [incidentFilter, setIncidentFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [severityFilter, setSeverityFilter] = useState<string>('');
  const [showCreateIncidentModal, setShowCreateIncidentModal] = useState<boolean>(false);
  const [showStatusModal, setShowStatusModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [selectedIncident, setSelectedIncident] = useState<TripOperationalIncidentDto | null>(null);

  const [incidentForm, setIncidentForm] = useState<CreateTripOperationalIncidentDto>({
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    unitId: 0,
    unitEconomicNumber: '',
    trailerId: 0,
    trailerEconomicNumber: '',
    operatorId: 0,
    operatorFullName: '',
    customerId: 0,
    customerName: '',
    incidentDateUtc: new Date().toISOString(),
    incidentLocation: '',
    latitude: 0,
    longitude: 0,
    incidentTypeId: 0,
    incidentTypeCode: 'MEC_PONCHADURA',
    estimatedDelayMinutes: 45,
    estimatedEconomicCost: 1500,
    description: '',
    immediateActionTaken: '',
  });

  const [statusForm, setStatusForm] = useState<UpdateTripOperationalIncidentStatusDto>({
    incidentId: 0,
    newStatus: 'EN_INVESTIGACION',
    notes: '',
  });

  const [resolveForm, setResolveForm] = useState<ResolveTripOperationalIncidentDto>({
    incidentId: 0,
    resolutionSummary: '',
    rootCauseCategory: 'EQUIPO_VEHICULAR',
  });

  const [notifications, setNotifications] = useState<CustomerIncidentNotificationDto[]>([]);
  const [notifFilter, setNotifFilter] = useState<string>('');
  const [showNotifModal, setShowNotifModal] = useState<boolean>(false);
  const [showAckModal, setShowAckModal] = useState<boolean>(false);
  const [selectedNotification, setSelectedNotification] = useState<CustomerIncidentNotificationDto | null>(null);

  const [notifForm, setNotifForm] = useState<CreateCustomerIncidentNotificationDto>({
    incidentId: 0,
    incidentFolio: '',
    customerId: 0,
    customerName: '',
    customerContactName: '',
    customerContactEmail: '',
    notificationMethod: 'CORREO_AUTOMATICO',
    originalDeliveryEtaUtc: new Date().toISOString(),
    rescheduledDeliveryEtaUtc: new Date(Date.now() + 7200000).toISOString(),
    delayImpactMinutes: 60,
    justificationReason: '',
  });

  const [ackForm, setAckForm] = useState<AcknowledgeCustomerNotificationDto>({
    notificationId: 0,
    acknowledgmentStatus: 'EXCEPCION_ACEPTADA_SIN_PENALIZACION',
    acknowledgedByContact: '',
    notes: '',
  });

  const [slas, setSlas] = useState<CustomerSlaIncidentDto[]>([]);
  const [slaFilter, setSlaFilter] = useState<string>('');
  const [showSlaModal, setShowSlaModal] = useState<boolean>(false);

  const [slaForm, setSlaForm] = useState<CreateCustomerSlaIncidentDto>({
    customerId: 0,
    customerName: '',
    incidentTypeCode: 'MEC_PONCHADURA',
    allowedGracePeriodMinutes: 60,
    penaltyPerHourExcessAmount: 500,
    maxPenaltyCapAmount: 10000,
    requiresPoliceReportForForceMajeure: false,
    allowDeductionFromFreightInvoice: true,
    description: 'SLA estándar con ventana de gracia',
  });

  const [types, setTypes] = useState<TripIncidentTypeCatalogDto[]>([]);
  const [typeFilter, setTypeFilter] = useState<string>('');
  const [showTypeModal, setShowTypeModal] = useState<boolean>(false);

  const [typeForm, setTypeForm] = useState<CreateTripIncidentTypeCatalogDto>({
    typeCode: '',
    typeName: '',
    category: 'MECANICA',
    defaultSeverityLevel: 'MEDIA',
    requiresImmediateCustomerAlert: true,
    requiresSupervisorIntervention: false,
    description: '',
  });

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [sumRes, incRes, notRes, slaRes, typRes] = await Promise.all([
        api.getTripIncidentsDashboardSummary(selectedCompanyId),
        api.getTripOperationalIncidents({
          companyId: selectedCompanyId,
          status: statusFilter || undefined,
          severity: severityFilter || undefined,
        }),
        api.getCustomerIncidentNotifications({ companyId: selectedCompanyId }),
        api.getCustomerIncidentSlas({ companyId: selectedCompanyId }),
        api.getTripIncidentTypesCatalog(selectedCompanyId),
      ]);

      setSummary(sumRes);
      setIncidents(incRes || []);
      setNotifications(notRes || []);
      setSlas(slaRes || []);
      setTypes(typRes || []);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos operativos de incidencias en ruta.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, statusFilter, severityFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const operations = useTripIncidentsOperations({
    selectedCompanyId,
    incidentForm,
    statusForm,
    resolveForm,
    notifForm,
    ackForm,
    slaForm,
    typeForm,
    selectedIncident,
    setLoading,
    setError,
    setSuccessMessage,
    setShowCreateIncidentModal,
    setShowStatusModal,
    setShowResolveModal,
    setShowNotifModal,
    setShowAckModal,
    setShowSlaModal,
    setShowTypeModal,
    setSelectedIncident,
    loadData,
  });

  const filteredIncidents = useMemo(() => {
    if (!incidentFilter) return incidents;
    const term = incidentFilter.toLowerCase();
    return incidents.filter(
      (i) =>
        i.incidentFolio.toLowerCase().includes(term) ||
        i.assignmentOrderFolio.toLowerCase().includes(term) ||
        i.unitEconomicNumber.toLowerCase().includes(term) ||
        i.operatorFullName.toLowerCase().includes(term) ||
        i.customerName.toLowerCase().includes(term) ||
        i.incidentTypeCode.toLowerCase().includes(term)
    );
  }, [incidents, incidentFilter]);

  const filteredNotifications = useMemo(() => {
    if (!notifFilter) return notifications;
    const term = notifFilter.toLowerCase();
    return notifications.filter(
      (n) =>
        n.notificationFolio.toLowerCase().includes(term) ||
        n.incidentFolio.toLowerCase().includes(term) ||
        n.customerName.toLowerCase().includes(term) ||
        n.customerContactName.toLowerCase().includes(term)
    );
  }, [notifications, notifFilter]);

  const filteredSlas = useMemo(() => {
    if (!slaFilter) return slas;
    const term = slaFilter.toLowerCase();
    return slas.filter(
      (s) =>
        s.agreementFolio.toLowerCase().includes(term) ||
        s.customerName.toLowerCase().includes(term) ||
        s.incidentTypeCode.toLowerCase().includes(term)
    );
  }, [slas, slaFilter]);

  const filteredTypes = useMemo(() => {
    if (!typeFilter) return types;
    const term = typeFilter.toLowerCase();
    return types.filter(
      (t) =>
        t.typeCode.toLowerCase().includes(term) ||
        t.typeName.toLowerCase().includes(term) ||
        t.category.toLowerCase().includes(term)
    );
  }, [types, typeFilter]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    loadData,

    incidents,
    filteredIncidents,
    incidentFilter,
    setIncidentFilter,
    statusFilter,
    setStatusFilter,
    severityFilter,
    setSeverityFilter,
    showCreateIncidentModal,
    setShowCreateIncidentModal,
    showStatusModal,
    setShowStatusModal,
    showResolveModal,
    setShowResolveModal,
    selectedIncident,
    setSelectedIncident,
    incidentForm,
    setIncidentForm,
    statusForm,
    setStatusForm,
    resolveForm,
    setResolveForm,

    notifications,
    filteredNotifications,
    notifFilter,
    setNotifFilter,
    showNotifModal,
    setShowNotifModal,
    showAckModal,
    setShowAckModal,
    selectedNotification,
    setSelectedNotification,
    notifForm,
    setNotifForm,
    ackForm,
    setAckForm,

    slas,
    filteredSlas,
    slaFilter,
    setSlaFilter,
    showSlaModal,
    setShowSlaModal,
    slaForm,
    setSlaForm,

    types,
    filteredTypes,
    typeFilter,
    setTypeFilter,
    showTypeModal,
    setShowTypeModal,
    typeForm,
    setTypeForm,

    operations,
  };
}
