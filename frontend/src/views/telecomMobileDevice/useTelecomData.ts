import { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  TelecomSummaryDto,
  TelecomAssignmentDto,
  TelecomMobileDeviceDto,
  TelecomSimCardDto,
  TelecomDataPlanDto,
  TelecomAccountDto,
  TelecomAccessoryDto,
  TelecomMobileAppAccessDto,
  TelecomBusinessLineDto,
} from './types';

export function useTelecomData(companyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [summary, setSummary] = useState<TelecomSummaryDto | null>(null);
  const [assignments, setAssignments] = useState<TelecomAssignmentDto[]>([]);
  const [devices, setDevices] = useState<TelecomMobileDeviceDto[]>([]);
  const [sims, setSims] = useState<TelecomSimCardDto[]>([]);
  const [plans, setPlans] = useState<TelecomDataPlanDto[]>([]);
  const [accounts, setAccounts] = useState<TelecomAccountDto[]>([]);
  const [accessories, setAccessories] = useState<TelecomAccessoryDto[]>([]);
  const [appAccesses, setAppAccesses] = useState<TelecomMobileAppAccessDto[]>([]);
  const [businessLines, setBusinessLines] = useState<TelecomBusinessLineDto[]>([]);

  const [assignmentSearch, setAssignmentSearch] = useState<string>('');
  const [assignmentStatusFilter, setAssignmentStatusFilter] = useState<string>('ALL');
  const [deviceSearch, setDeviceSearch] = useState<string>('');
  const [deviceStatusFilter, setDeviceStatusFilter] = useState<string>('ALL');
  const [simSearch, setSimSearch] = useState<string>('');
  const [browserSelection, setBrowserSelection] = useState<string>('brw-reporte-telefonia');

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [
        sumRes,
        assRes,
        devRes,
        simRes,
        planRes,
        accRes,
        accsRes,
        appRes,
        blRes,
      ] = await Promise.all([
        api.telecom.getSummary(),
        api.telecom.getAssignments(),
        api.telecom.getDevices(),
        api.telecom.getSims(),
        api.telecom.getPlans(),
        api.telecom.getAccounts(),
        api.telecom.getAccessories(),
        api.telecom.getAppAccess(),
        api.telecom.getBusinessLines(),
      ]);

      setSummary(sumRes);
      setAssignments(assRes || []);
      setDevices(devRes || []);
      setSims(simRes || []);
      setPlans(planRes || []);
      setAccounts(accRes || []);
      setAccessories(accsRes || []);
      setAppAccesses(appRes || []);
      setBusinessLines(blRes || []);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar información de telefonía y terminales móviles.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, companyId]);

  const filteredAssignments = useMemo(() => {
    return assignments.filter((a) => {
      const matchSearch =
        a.assignmentFolio.toLowerCase().includes(assignmentSearch.toLowerCase()) ||
        a.workerFullName.toLowerCase().includes(assignmentSearch.toLowerCase()) ||
        a.deviceImei.toLowerCase().includes(assignmentSearch.toLowerCase()) ||
        a.simPhoneNumber.toLowerCase().includes(assignmentSearch.toLowerCase());
      const matchStatus = assignmentStatusFilter === 'ALL' || a.status === assignmentStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [assignments, assignmentSearch, assignmentStatusFilter]);

  const filteredDevices = useMemo(() => {
    return devices.filter((d) => {
      const matchSearch =
        d.imei.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.brand.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.model.toLowerCase().includes(deviceSearch.toLowerCase()) ||
        d.serialNumber.toLowerCase().includes(deviceSearch.toLowerCase());
      const matchStatus = deviceStatusFilter === 'ALL' || d.status === deviceStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [devices, deviceSearch, deviceStatusFilter]);

  const filteredSims = useMemo(() => {
    return sims.filter((s) => {
      return (
        s.phoneNumber.toLowerCase().includes(simSearch.toLowerCase()) ||
        s.iccidSimNumber.toLowerCase().includes(simSearch.toLowerCase()) ||
        s.carrierProvider.toLowerCase().includes(simSearch.toLowerCase())
      );
    });
  }, [sims, simSearch]);

  return {
    loading,
    error,
    summary,
    assignments,
    devices,
    sims,
    plans,
    accounts,
    accessories,
    appAccesses,
    businessLines,
    assignmentSearch,
    setAssignmentSearch,
    assignmentStatusFilter,
    setAssignmentStatusFilter,
    deviceSearch,
    setDeviceSearch,
    deviceStatusFilter,
    setDeviceStatusFilter,
    simSearch,
    setSimSearch,
    browserSelection,
    setBrowserSelection,
    filteredAssignments,
    filteredDevices,
    filteredSims,
    loadData,
  };
}
