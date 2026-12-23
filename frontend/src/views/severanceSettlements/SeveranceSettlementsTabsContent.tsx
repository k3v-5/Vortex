import React from 'react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  PayrollEmployeeSeveranceDto,
  EmployeeTerminationRequestDto,
  EmployeeTerminationCauseDto,
  SeveranceTreasuryDisbursementDto,
  SeveranceDepartmentSummaryDto,
  SeverancePayrollListReportDto,
} from '../../types/modular-engine';
import { statusFilterOptions } from './types';
import {
  getSettlementColumns,
  getRequestColumns,
  getCauseColumns,
} from './severanceSettlementsColumns';
import {
  getDisbursementColumns,
  getDeptSummaryColumns,
  getPayrollListColumns,
} from './severanceReportsColumns';
import { Plus } from 'lucide-react';

interface SeveranceSettlementsTabsContentProps {
  activeTab: 'settlements' | 'requests' | 'causes' | 'treasury' | 'reports';
  tokens: any;
  filterSearch: string;
  setFilterSearch: (val: string) => void;
  filterStatus: string;
  setFilterStatus: (val: string) => void;
  filteredSettlements: PayrollEmployeeSeveranceDto[];
  requests: EmployeeTerminationRequestDto[];
  causes: EmployeeTerminationCauseDto[];
  disbursements: SeveranceTreasuryDisbursementDto[];
  deptSummaries: SeveranceDepartmentSummaryDto[];
  payrollList: SeverancePayrollListReportDto[];
  onOpenCalcModal: () => void;
  onOpenRequestModal: () => void;
  onOpenCauseModal: () => void;
  onViewDetail: (s: PayrollEmployeeSeveranceDto) => void;
  onOpenAuthModal: (s: PayrollEmployeeSeveranceDto) => void;
  onOpenDisburseModal: (s: PayrollEmployeeSeveranceDto) => void;
  onStampCfdi: (id: number) => void;
  onAuthorizeRequest: (id: number) => void;
}

export const SeveranceSettlementsTabsContent: React.FC<SeveranceSettlementsTabsContentProps> = ({
  activeTab,
  tokens,
  filterSearch,
  setFilterSearch,
  filterStatus,
  setFilterStatus,
  filteredSettlements,
  requests,
  causes,
  disbursements,
  deptSummaries,
  payrollList,
  onOpenCalcModal,
  onOpenRequestModal,
  onOpenCauseModal,
  onViewDetail,
  onOpenAuthModal,
  onOpenDisburseModal,
  onStampCfdi,
  onAuthorizeRequest,
}) => {
  const { t } = useVortexI18n();
  const settlementColumns = getSettlementColumns(tokens, onViewDetail, onOpenAuthModal, onOpenDisburseModal, onStampCfdi);
  const requestColumns = getRequestColumns(tokens, onAuthorizeRequest);
  const causeColumns = getCauseColumns(tokens);
  const disbursementColumns = getDisbursementColumns(tokens);
  const deptSummaryColumns = getDeptSummaryColumns(tokens);
  const payrollListColumns = getPayrollListColumns(tokens);

  return (
    <>
      {activeTab === 'settlements' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-3">
            <div className="flex items-center gap-3 flex-1 max-w-md">
              <div className="flex-1">
                <VortexInput
                  placeholder={t('Buscar por folio, código, nombre o depto...')}
                  value={filterSearch}
                  onChange={(val) => setFilterSearch(String(val))}
                />
              </div>
              <div className="w-48">
                <VortexSelect
                  value={filterStatus}
                  options={statusFilterOptions}
                  onChange={(val) => setFilterStatus(String(val))}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              onClick={onOpenCalcModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nuevo Cálculo de Finiquito
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredSettlements}
            columns={settlementColumns}
            emptyMessage="No se encontraron registros de finiquito."
          />
        </div>
      )}

      {activeTab === 'requests' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold" style={{ color: tokens.textPrimary }}>Solicitudes y Expedientes de Baja de Personal</h2>
            <VortexButton
              variant="primary"
              onClick={onOpenRequestModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Solicitud de Baja
            </VortexButton>
          </div>

          <VortexDataTable
            data={requests}
            columns={requestColumns}
            emptyMessage="No hay solicitudes de baja registradas."
          />
        </div>
      )}

      {activeTab === 'causes' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold" style={{ color: tokens.textPrimary }}>Catálogo Maestro de Causas de Baja LFT</h2>
            <VortexButton
              variant="primary"
              onClick={onOpenCauseModal}
            >
              <Plus className="w-4 h-4 mr-1.5" />
              Nueva Causa de Baja
            </VortexButton>
          </div>

          <VortexDataTable
            data={causes}
            columns={causeColumns}
            emptyMessage="No hay causas de baja configuradas."
          />
        </div>
      )}

      {activeTab === 'treasury' && (
        <div className="space-y-4">
          <div>
            <h2 className="text-base font-bold" style={{ color: tokens.textPrimary }}>Tesorería y Dispersión Bancaria de Finiquitos</h2>
            <p className="text-xs" style={{ color: tokens.textSecondary }}>Historial de dispersiones electrónicas SPEI y afectación contable.</p>
          </div>

          <VortexDataTable
            data={disbursements}
            columns={disbursementColumns}
            emptyMessage="No hay dispersiones registradas en este periodo."
          />
        </div>
      )}

      {activeTab === 'reports' && (
        <div className="space-y-6">
          <div className="p-4 rounded-xl border space-y-3" style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}>
            <h3 className="text-sm font-bold" style={{ color: tokens.textPrimary }}>Resumen y Costo Laboral de Liquidaciones por Departamento</h3>
            <VortexDataTable
              data={deptSummaries}
              columns={deptSummaryColumns}
              emptyMessage="Sin datos."
            />
          </div>

          <div className="p-4 rounded-xl border space-y-3" style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}>
            <h3 className="text-sm font-bold" style={{ color: tokens.textPrimary }}>Lista de Raya Analítica de Finiquitos (LFT & CFDI 4.0)</h3>
            <VortexDataTable
              data={payrollList}
              columns={payrollListColumns}
              emptyMessage="Sin datos."
            />
          </div>
        </div>
      )}
    </>
  );
};
