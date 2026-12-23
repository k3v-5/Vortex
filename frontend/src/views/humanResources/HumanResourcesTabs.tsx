import {
  CalendarCheck,
  AlertTriangle,
  Stethoscope,
  Gift,
  UserCheck,
  DollarSign
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexDataTable, useVortexI18n } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  HumanResourcesTab,
  EmployeeVacationBalanceResponseDto,
  EmployeeVacationRequestResponseDto,
  EmployeeLaborIncidentResponseDto,
  EmployeeMedicalDisabilityResponseDto,
  AnnualBonusResponseDto,
  ProfitSharingDistributionResponseDto
} from './humanResourcesTypes';

interface HumanResourcesTabsProps {
  activeTab: HumanResourcesTab;
  setActiveTab: (tab: HumanResourcesTab) => void;
  searchTerm: string;
  setSearchTerm: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  fiscalYear: number;
  setFiscalYear: (val: number) => void;

  vacationBalances: EmployeeVacationBalanceResponseDto[];
  vacationRequests: EmployeeVacationRequestResponseDto[];
  incidents: EmployeeLaborIncidentResponseDto[];
  disabilities: EmployeeMedicalDisabilityResponseDto[];
  bonuses: AnnualBonusResponseDto[];
  ptus: ProfitSharingDistributionResponseDto[];

  vacationColumns: VortexDataTableColumn<EmployeeVacationBalanceResponseDto>[];
  requestColumns: VortexDataTableColumn<EmployeeVacationRequestResponseDto>[];
  incidentColumns: VortexDataTableColumn<EmployeeLaborIncidentResponseDto>[];
  disabilityColumns: VortexDataTableColumn<EmployeeMedicalDisabilityResponseDto>[];
  bonusColumns: VortexDataTableColumn<AnnualBonusResponseDto>[];
  ptuColumns: VortexDataTableColumn<ProfitSharingDistributionResponseDto>[];
}

export function HumanResourcesTabs({
  activeTab,
  setActiveTab,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  fiscalYear,
  setFiscalYear,
  vacationBalances,
  vacationRequests,
  incidents,
  disabilities,
  bonuses,
  ptus,
  vacationColumns,
  requestColumns,
  incidentColumns,
  disabilityColumns,
  bonusColumns,
  ptuColumns
}: HumanResourcesTabsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as HumanResourcesTab)}
        tabs={[
          { id: 'vacations', label: `Vacaciones Dignas LFT (${vacationBalances.length})`, icon: CalendarCheck },
          { id: 'requests', label: `Solicitudes & Aprobaciones (${vacationRequests.length})`, icon: UserCheck },
          { id: 'incidents', label: `Incidencias Laborales (${incidents.length})`, icon: AlertTriangle },
          { id: 'disabilities', label: `Incapacidades IMSS (${disabilities.length})`, icon: Stethoscope },
          { id: 'benefits', label: `Prestaciones Anuales (${bonuses.length + ptus.length})`, icon: Gift },
        ]}
      />

      {activeTab === 'vacations' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4 shadow-xs">
            <div className="flex-1 max-w-md">
              <VortexInput
                placeholder={t('Buscar por colaborador, número de empleado, puesto...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)] font-medium">
              Reforma Vacaciones Dignas DOF: 1 año = 12 días, 2 = 14, 3 = 16, 4 = 18, 5 = 20, 6-10 = 22...
            </div>
          </div>

          <VortexDataTable
            columns={vacationColumns}
            data={vacationBalances.filter(b => b.employeeFullName?.toLowerCase().includes(searchTerm.toLowerCase()) || b.employeeNumber?.toLowerCase().includes(searchTerm.toLowerCase()))}
            emptyMessage="No se encontraron saldos vacacionales"
          />
        </div>
      )}

      {activeTab === 'requests' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4 shadow-xs">
            <div className="flex items-center gap-3">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Buscar folio o solicitante...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                />
              </div>
              <VortexSelect
                value={statusFilter}
                onChange={(val) => setStatusFilter(String(val))}
                options={[
                  { value: '', label: 'Todos los estatus' },
                  { value: 'Solicitada', label: 'Solicitada' },
                  { value: 'AprobadaJefe', label: 'Aprobada por Jefe' },
                  { value: 'AutorizadaRH', label: 'Autorizada por RH' },
                  { value: 'Rechazada', label: 'Rechazada' },
                ]}
              />
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)]">
              Flujo de Autorización: 1° Vo.Bo. Jefe Directo &rarr; 2° Autorización RH (Descuento de saldo)
            </div>
          </div>

          <VortexDataTable
            columns={requestColumns}
            data={vacationRequests
              .filter(r => (statusFilter ? r.status === statusFilter : true))
              .filter(r => r.employeeFullName?.toLowerCase().includes(searchTerm.toLowerCase()) || r.requestFolio?.toLowerCase().includes(searchTerm.toLowerCase()))}
            emptyMessage="No se encontraron solicitudes de vacaciones"
          />
        </div>
      )}

      {activeTab === 'incidents' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4 shadow-xs">
            <div className="flex-1 max-w-md">
              <VortexInput
                placeholder={t('Buscar incidencia por empleado, folio o causa...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)]">
              Códigos Normalizados SAT Nómina 1.2 (01-Falta, 02-Incapacidad, 03-Permiso)
            </div>
          </div>

          <VortexDataTable
            columns={incidentColumns}
            data={incidents.filter(i => i.employeeFullName?.toLowerCase().includes(searchTerm.toLowerCase()) || i.incidentFolio?.toLowerCase().includes(searchTerm.toLowerCase()) || i.reasonOrCause?.toLowerCase().includes(searchTerm.toLowerCase()))}
            emptyMessage="No se encontraron incidencias laborales"
          />
        </div>
      )}

      {activeTab === 'disabilities' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4 shadow-xs">
            <div className="flex-1 max-w-md">
              <VortexInput
                placeholder={t('Buscar certificado IMSS, NSS o trabajador...')}
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
              />
            </div>
            <div className="text-xs text-[var(--vtx-textMuted)] font-medium">
              Subsidios IMSS: Riesgo de Trabajo (100%), Maternidad (100%), Enfermedad General (60%)
            </div>
          </div>

          <VortexDataTable
            columns={disabilityColumns}
            data={disabilities.filter(d => d.employeeFullName?.toLowerCase().includes(searchTerm.toLowerCase()) || d.imssCertificateFolio?.toLowerCase().includes(searchTerm.toLowerCase()) || d.nssNumber?.includes(searchTerm))}
            emptyMessage="No se encontraron certificados de incapacidad"
          />
        </div>
      )}

      {activeTab === 'benefits' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden shadow-xs">
            <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex items-center justify-between">
              <div>
                <h3 className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Gift className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                  Cálculo y Dispersión de Aguinaldo Anual (LFT Art. 87 / RLISR Art. 174)
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Exención fiscal de 30 UMAs ($3,257.10 MXN). Prestación legal: 15 días (Base) vs 30 días (Superior).
                </p>
              </div>
              <div className="flex items-center gap-2">
                <span className="text-xs text-[var(--vtx-textMuted)] font-medium">Ejercicio Fiscal:</span>
                <div className="w-24">
                  <VortexInput
                    type="number"
                    value={String(fiscalYear)}
                    onChange={(val) => setFiscalYear(Number(val))}
                  />
                </div>
              </div>
            </div>

            <VortexDataTable
              columns={bonusColumns}
              data={bonuses}
              emptyMessage="No se encontraron cálculos de aguinaldo"
            />
          </div>

          <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden shadow-xs">
            <div className="p-4 border-b border-[var(--vtx-borderDefault)]">
              <h3 className="font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <DollarSign className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
                Reparto de Utilidades PTU (LFT Art. 117-131)
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Distribución obligatoria: 50% en función de días laborados + 50% en proporción a los salarios devengados en el año fiscal. Exención fiscal de 15 UMAs ($1,628.55 MXN).
              </p>
            </div>

            <VortexDataTable
              columns={ptuColumns}
              data={ptus}
              emptyMessage="No se encontraron cálculos de reparto de utilidades"
            />
          </div>
        </div>
      )}
    </div>
  );
}
