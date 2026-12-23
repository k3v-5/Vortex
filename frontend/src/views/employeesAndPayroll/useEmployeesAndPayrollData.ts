import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  EmployeeSummary,
  EmployeeDetails,
  LicenseExpiryAlert,
  PayrollCalculationResult,
  OperatorEligibilityResult,
} from '../../types/modular-engine';
import { EmployeesTabId } from './employeesAndPayrollTypes';

export function useEmployeesAndPayrollData(initialCompanyId?: number) {
  const { user } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId()
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const [activeTab, setActiveTab] = useState<EmployeesTabId>('employees');
  const [employees, setEmployees] = useState<EmployeeSummary[]>([]);
  const [loadingEmployees, setLoadingEmployees] = useState(false);
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [onlyDriversFilter, setOnlyDriversFilter] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [selectedEmployee, setSelectedEmployee] = useState<EmployeeDetails | null>(null);
  const [showDetailModal, setShowDetailModal] = useState(false);
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showIncidentModal, setShowIncidentModal] = useState(false);
  const [incidentTargetEmployeeId, setIncidentTargetEmployeeId] = useState<number | null>(null);
  const [incidentTargetEmployeeName, setIncidentTargetEmployeeName] = useState<string>('');
  const [eligibilityResult, setEligibilityResult] = useState<OperatorEligibilityResult | null>(null);
  const [showEligibilityModal, setShowEligibilityModal] = useState(false);

  const [licenseAlerts, setLicenseAlerts] = useState<LicenseExpiryAlert[]>([]);
  const [loadingAlerts, setLoadingAlerts] = useState(false);
  const [licenseThreshold, setLicenseThreshold] = useState<number>(60);

  const [calcEmployeeId, setCalcEmployeeId] = useState<number>(0);
  const [calcResult, setCalcResult] = useState<PayrollCalculationResult | null>(null);
  const [calculating, setCalculating] = useState(false);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const loadEmployees = useCallback(async () => {
    setLoadingEmployees(true);
    setErrorMsg(null);
    try {
      const res = await api.getEmployees({
        status: statusFilter === 'TODOS' ? undefined : statusFilter,
        onlyDrivers: onlyDriversFilter ? true : undefined,
        search: searchTerm || undefined,
        pageSize: 50,
      });
      setEmployees(res.items);
      if (res.items.length > 0 && calcEmployeeId === 0) {
        const firstDriver = res.items.find((e) => e.isDriver);
        if (firstDriver) setCalcEmployeeId(firstDriver.id);
        else setCalcEmployeeId(res.items[0].id);
      }
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to load employee records');
    } finally {
      setLoadingEmployees(false);
    }
  }, [statusFilter, onlyDriversFilter, searchTerm, calcEmployeeId]);

  const loadLicenseAlerts = useCallback(async () => {
    setLoadingAlerts(true);
    setErrorMsg(null);
    try {
      const res = await api.getLicensesExpiringSoon(licenseThreshold);
      setLicenseAlerts(res);
    } catch (err: any) {
      setErrorMsg(err.message || 'Failed to load SICT license monitor');
    } finally {
      setLoadingAlerts(false);
    }
  }, [licenseThreshold]);

  useEffect(() => {
    if (initialCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadEmployees();
    if (activeTab === 'licenses') {
      loadLicenseAlerts();
    }
  }, [selectedCompanyId, statusFilter, onlyDriversFilter, activeTab, loadEmployees, loadLicenseAlerts]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    employees,
    loadingEmployees,
    statusFilter,
    setStatusFilter,
    onlyDriversFilter,
    setOnlyDriversFilter,
    searchTerm,
    setSearchTerm,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    selectedEmployee,
    setSelectedEmployee,
    showDetailModal,
    setShowDetailModal,
    showCreateModal,
    setShowCreateModal,
    showIncidentModal,
    setShowIncidentModal,
    incidentTargetEmployeeId,
    setIncidentTargetEmployeeId,
    incidentTargetEmployeeName,
    setIncidentTargetEmployeeName,
    eligibilityResult,
    setEligibilityResult,
    showEligibilityModal,
    setShowEligibilityModal,
    licenseAlerts,
    loadingAlerts,
    licenseThreshold,
    setLicenseThreshold,
    calcEmployeeId,
    setCalcEmployeeId,
    calcResult,
    setCalcResult,
    calculating,
    setCalculating,
    loadEmployees,
    loadLicenseAlerts,
  };
}
