import React from 'react';
import {
  VortexDataTable,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  EmployeeSalaryAdvanceDto,
  PersonalLoanSettlementDto,
  EmployeePersonalLoanTabId,
} from './employeePersonalLoanTypes';
import {
  Banknote,
  CheckCircle2,
  Plus,
  FileText,
  ShieldCheck,
  Calendar,
  Search,
} from 'lucide-react';
import {
  getAutorizaColumns,
  getLoanColumns,
  getAdvanceColumns,
  getSettlementColumns,
  ColumnActions,
  AdvanceColumnActions,
} from './employeePersonalLoanColumns';

interface EmployeePersonalLoanTabsProps {
  activeTab: EmployeePersonalLoanTabId;
  setActiveTab: (tab: EmployeePersonalLoanTabId) => void;
  loans: EmployeePersonalLoanDto[];
  agreements: LoanAgreementTypeDto[];
  advances: EmployeeSalaryAdvanceDto[];
  settlements: PersonalLoanSettlementDto[];
  pendingApprovalsCount: number;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  searchTerm: string;
  setSearchTerm: (val: string) => void;
  setShowNewLoanModal: (val: boolean) => void;
  setShowNewAgreementModal: (val: boolean) => void;
  setShowNewAdvanceModal: (val: boolean) => void;
  setShowSettlementModal: (val: boolean) => void;
  columnActions: ColumnActions;
  advanceColumnActions: AdvanceColumnActions;
}

export const EmployeePersonalLoanTabs: React.FC<EmployeePersonalLoanTabsProps> = ({
  activeTab,
  setActiveTab,
  loans,
  agreements,
  advances,
  settlements,
  pendingApprovalsCount,
  statusFilter,
  setStatusFilter,
  searchTerm,
  setSearchTerm,
  setShowNewLoanModal,
  setShowNewAgreementModal,
  setShowNewAdvanceModal,
  setShowSettlementModal,
  columnActions,
  advanceColumnActions,
}) => {
  const { t } = useVortexI18n();
  const tabsConfig = [
    { id: 'autoriza', label: 'Bandeja de Autorización Ejecutiva', icon: ShieldCheck, badge: pendingApprovalsCount },
    { id: 'prestamos', label: 'Catálogo de Préstamos & Pagarés', icon: Banknote, badge: loans.length },
    { id: 'convenios', label: 'Convenios & Tipos de Crédito', icon: FileText, badge: agreements.length },
    { id: 'anticipos', label: 'Anticipos de Sueldo', icon: Calendar, badge: advances.length },
    { id: 'finiquitos', label: 'Liquidación & Finiquito de Préstamos', icon: CheckCircle2, badge: settlements.length }
  ];

  const filteredLoans = loans.filter((l) => {
    const matchStatus = statusFilter === 'Todos' || l.status === statusFilter;
    const matchSearch =
      searchTerm === '' ||
      l.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
      l.employeeFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      l.loanAgreementTypeName.toLowerCase().includes(searchTerm.toLowerCase());
    return matchStatus && matchSearch;
  });

  return (
    <div className="space-y-6">
      <div className="mb-6">
        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChangeTab={(id) => setActiveTab(id as EmployeePersonalLoanTabId)}
        />
      </div>

      {activeTab === 'autoriza' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Solicitudes Pendientes de Autorización</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Flujo multinivel: Aprobación por supervisor o doble firma mancomunada con firma digital Control
              </p>
            </div>
          </div>

          <VortexDataTable
            data={loans.filter((l) => l.status === 'Solicitado' || l.status === 'AprobadoJefe')}
            columns={getAutorizaColumns(columnActions)}
            emptyMessage="No hay solicitudes pendientes de autorización en esta empresa."
          />
        </div>
      )}

      {activeTab === 'prestamos' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3 bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-full sm:w-72">
                <VortexInput
                  placeholder={t('Buscar por folio, operador o convenio...')}
                  value={searchTerm}
                  onChange={setSearchTerm}
                  leadingIcon={Search}
                />
              </div>
              <div className="w-56">
                <VortexSelect
                  value={statusFilter}
                  onChange={setStatusFilter}
                  options={[
                    { value: 'Todos', label: 'Todos los Estatus' },
                    { value: 'ActivoEnCobro', label: 'Activo en Cobro' },
                    { value: 'Solicitado', label: 'Solicitado' },
                    { value: 'AprobadoJefe', label: 'Aprobado Jefe' },
                    { value: 'Liquidado', label: 'Liquidado' },
                    { value: 'Rechazado', label: 'Rechazado' }
                  ]}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowNewLoanModal(true)}
            >
              Nueva Solicitud de Préstamo
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredLoans}
            columns={getLoanColumns(columnActions)}
            emptyMessage="No se encontraron préstamos con los filtros aplicados."
          />
        </div>
      )}

      {activeTab === 'convenios' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Catálogo Maestro de Tipos de Préstamo & Convenios</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Límites máximos de endeudamiento, tasas de interés institucional, plazos máximos y deducciones fiscales
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowNewAgreementModal(true)}
            >
              
              {t('Nuevo Convenio')}
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {agreements.map((a) => (
              <div key={a.id} className="p-4 rounded-xl border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] space-y-3">
                <div className="flex justify-between items-start">
                  <div>
                    <span className="text-[10px] font-mono font-bold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] px-2 py-0.5 rounded">
                      {a.code}
                    </span>
                    <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-1">{a.conceptName}</h3>
                  </div>
                  <span
                    className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
                      a.isActive ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]' : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'
                    }`}
                  >
                    {a.isActive ? 'Activo' : 'Inactivo'}
                  </span>
                </div>

                <p className="text-xs text-[var(--vtx-textMuted)]">{a.description || 'Sin descripción'}</p>

                <div className="grid grid-cols-2 gap-2 text-xs border-t border-[var(--vtx-borderStrong)] pt-2 text-[var(--vtx-textSecondary)]">
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block text-[10px]">Monto Máximo:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">${a.maxAmount.toLocaleString('es-MX')}</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block text-[10px]">Plazo Máximo:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{a.maxInstallments} parcialidades</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block text-[10px]">Tasa Anual:</span>
                    <span className="font-bold text-[var(--vtx-semanticCryoText)]">{a.defaultAnnualInterestRatePercentage}%</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)] block text-[10px]">Frecuencia:</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{a.deductionFrequency}</span>
                  </div>
                </div>

                <div className="flex items-center justify-between text-[11px] text-[var(--vtx-textMuted)] pt-1">
                  <span>Aval: {a.requiresGuarantor ? 'Requerido' : 'No'}</span>
                  <span>Deducible: {a.isFiscalDeductible ? 'Sí (ISR)' : 'No'}</span>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'anticipos' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Anticipos de Sueldo y Gastos sin Viaje Asignado</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Adelantos para emergencias médicas, auxilios viales y gastos menores con deducción directa en nómina
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowNewAdvanceModal(true)}
            >
              Solicitar Anticipo
            </VortexButton>
          </div>

          <VortexDataTable
            data={advances}
            columns={getAdvanceColumns(advanceColumnActions)}
            emptyMessage="No hay registros de anticipos para esta empresa."
          />
        </div>
      )}

      {activeTab === 'finiquitos' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Finiquitos Mercantiles y Cancelación de Pagarés</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Conciliación y saldado de préstamos por liquidación anticipada, finiquito de relación laboral o condonación patronal
              </p>
            </div>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowSettlementModal(true)}
            >
              Finiquitar Préstamo
            </VortexButton>
          </div>

          <VortexDataTable
            data={settlements}
            columns={getSettlementColumns()}
            emptyMessage="No hay registros de finiquitos de pagarés para esta empresa."
          />
        </div>
      )}
    </div>
  );
};
