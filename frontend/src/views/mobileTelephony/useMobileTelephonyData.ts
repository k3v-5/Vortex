import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  MobileTelephonyDeviceDto,
  MobileTelephonySimChipDto,
  MobileTelephonyDataPlanDto,
  MobileTelephonyAssignmentDto,
  MobileTelephonyCorporateAccountDto,
  MobileTelephonyAccessoryDto,
  MobileTelephonyDashboardSummaryDto,
} from '../../types/modular-engine';
import type { MobileTelephonyTabId } from './types';

export function useMobileTelephonyData(propCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const initialCompany = propCompanyId || getActiveCompanyId();
  const [companyId, setCompanyId] = useState<number>(initialCompany);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map(c => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || 'Empresa ' + c.id}`,
      }));
    }
    return [
      { value: String(companyId), label: `Empresa ${companyId}` }
    ];
  }, [availableCompanies, companyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<MobileTelephonyTabId>('devices');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<MobileTelephonyDashboardSummaryDto | null>(null);
  const [devices, setDevices] = useState<MobileTelephonyDeviceDto[]>([]);
  const [chips, setChips] = useState<MobileTelephonySimChipDto[]>([]);
  const [assignments, setAssignments] = useState<MobileTelephonyAssignmentDto[]>([]);
  const [plans, setPlans] = useState<MobileTelephonyDataPlanDto[]>([]);
  const [accounts, setAccounts] = useState<MobileTelephonyCorporateAccountDto[]>([]);
  const [accessories, setAccessories] = useState<MobileTelephonyAccessoryDto[]>([]);

  const [deviceSearch, setDeviceSearch] = useState<string>('');
  const [deviceStatusFilter, setDeviceStatusFilter] = useState<string>('');
  const [deviceTypeFilter, setDeviceTypeFilter] = useState<string>('');

  const [chipSearch, setChipSearch] = useState<string>('');
  const [chipCarrierFilter, setChipCarrierFilter] = useState<string>('');
  const [chipStatusFilter, setChipStatusFilter] = useState<string>('');

  const [assignmentSearch, setAssignmentSearch] = useState<string>('');
  const [assignmentStatusFilter, setAssignmentStatusFilter] = useState<string>('');

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const [summaryRes, devicesRes, chipsRes, assignmentsRes, plansRes, accountsRes, accessoriesRes] = await Promise.all([
        api.getMobileTelephonyDashboardSummary(companyId),
        api.getMobileTelephonyDevices({ companyId }),
        api.getMobileTelephonyChips({ companyId }),
        api.getMobileTelephonyAssignments({ companyId }),
        api.getMobileTelephonyPlans({ companyId }),
        api.getMobileTelephonyCorporateAccounts(companyId),
        api.getMobileTelephonyAccessories({ companyId }),
      ]);

      setSummary(summaryRes);
      setDevices(devicesRes);
      setChips(chipsRes);
      setAssignments(assignmentsRes);
      setPlans(plansRes);
      setAccounts(accountsRes);
      setAccessories(accessoriesRes);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos de telefonía y activos móviles');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredDevices = useMemo(() => {
    return devices.filter(d => {
      const matchSearch = !deviceSearch ||
        d.brand.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.model.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.imei.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.serialNumber.toLowerCase().includes(deviceSearch.toLowerCase());
      const matchStatus = !deviceStatusFilter || d.status === deviceStatusFilter;
      const matchType = !deviceTypeFilter || d.deviceType === deviceTypeFilter;
      return matchSearch && matchStatus && matchType;
    });
  }, [devices, deviceSearch, deviceStatusFilter, deviceTypeFilter]);

  const filteredChips = useMemo(() => {
    return chips.filter(c => {
      const matchSearch = !chipSearch ||
        c.phoneNumber.includes(chipSearch) ||
        c.simCardIccid.toLowerCase().includes(chipSearch.toLowerCase());
      const matchCarrier = !chipCarrierFilter || c.carrierCompany === chipCarrierFilter;
      const matchStatus = !chipStatusFilter || c.status === chipStatusFilter;
      return matchSearch && matchCarrier && matchStatus;
    });
  }, [chips, chipSearch, chipCarrierFilter, chipStatusFilter]);

  const filteredAssignments = useMemo(() => {
    return assignments.filter(a => {
      const matchSearch = !assignmentSearch ||
        a.assignmentFolio.toLowerCase().includes(assignmentSearch.toLowerCase()) ||
        a.employeeFullName.toLowerCase().includes(assignmentSearch.toLowerCase()) ||
        (a.utilityVehicleEconomicNumber && a.utilityVehicleEconomicNumber.toLowerCase().includes(assignmentSearch.toLowerCase())) ||
        (a.deviceModelAndImei && a.deviceModelAndImei.toLowerCase().includes(assignmentSearch.toLowerCase()));
      const matchStatus = !assignmentStatusFilter || a.status === assignmentStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [assignments, assignmentSearch, assignmentStatusFilter]);

  return {
    companyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    devices,
    chips,
    assignments,
    plans,
    accounts,
    accessories,
    deviceSearch,
    setDeviceSearch,
    deviceStatusFilter,
    setDeviceStatusFilter,
    deviceTypeFilter,
    setDeviceTypeFilter,
    chipSearch,
    setChipSearch,
    chipCarrierFilter,
    setChipCarrierFilter,
    chipStatusFilter,
    setChipStatusFilter,
    assignmentSearch,
    setAssignmentSearch,
    assignmentStatusFilter,
    setAssignmentStatusFilter,
    filteredDevices,
    filteredChips,
    filteredAssignments,
    loadData,
  };
}
