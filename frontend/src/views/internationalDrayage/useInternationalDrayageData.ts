import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  DrayageTransferTripDto,
  InterchangeContractTirDto,
  CustomsPedimentoRegistrationDto,
  CrossBorderBridgeTollRecordDto,
  InternationalFreightInvoiceDto,
  InternationalDrayageDashboardDto
} from '../../types/modular-engine';

export function useInternationalDrayageData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId()
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
    }
    return availableCompanies.map(c => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`
    }));
  }, [availableCompanies, selectedCompanyId]);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [dashboard, setDashboard] = useState<InternationalDrayageDashboardDto | null>(null);
  const [trips, setTrips] = useState<DrayageTransferTripDto[]>([]);
  const [interchanges, setInterchanges] = useState<InterchangeContractTirDto[]>([]);
  const [pedimentos, setPedimentos] = useState<CustomsPedimentoRegistrationDto[]>([]);
  const [bridgeTolls, setBridgeTolls] = useState<CrossBorderBridgeTollRecordDto[]>([]);
  const [invoices, setInvoices] = useState<InternationalFreightInvoiceDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [dashRes, tripsRes, tirRes, pedRes, tollRes, invRes] = await Promise.all([
        api.getInternationalDrayageDashboard(),
        api.getDrayageTransferTrips({ pageSize: 25 }),
        api.getInterchangeContractTirs({ pageSize: 25 }),
        api.getCustomsPedimentos({ pageSize: 25 }),
        api.getCrossBorderBridgeTolls({ pageSize: 25 }),
        api.getInternationalFreightInvoices({ pageSize: 25 })
      ]);

      setDashboard(dashRes);
      setTrips(tripsRes.items);
      setInterchanges(tirRes.items);
      setPedimentos(pedRes.items);
      setBridgeTolls(tollRes.items);
      setInvoices(invRes.items);
    } catch (err: any) {
      setError(err?.message || 'Error cargando datos de facturación internacional y transfer drayage.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    dashboard,
    trips,
    interchanges,
    pedimentos,
    bridgeTolls,
    invoices,
    loadData
  };
}
